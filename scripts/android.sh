#!/bin/sh
# Builds the Android app as a family gets it, for Google Play, checks it, and with "upload" sends it to Play's internal
# testing. Sending isn't publishing: only the testers named there get it.
#   scripts/android.sh             build/release/daisycube.aab, and daisycube.apk made from it, for trying on a phone;
#                                  nothing leaves this Mac
#   scripts/android.sh upload      the same, then sends the bundle: only what's committed
# Daisy Cube is in Redium's Play account, the one Receptioner is in, and uses its keys (Maxim, 24 Dec 2026): the upload key and
# its password as Receptioner's own build names them (key.properties, below), and the release account's file. Neither is ever
# copied into this project. The upload key only says to Google that a bundle comes from us: what families get is signed
# with a key Google makes for this app (Play App Signing).
# The version is Setup.Player's, and so is Google's own number, bundleVersionCode: one up for each bundle sent.
set -eu
cd "$(dirname "$0")/.."
engine="${UNITY_ANDROID:-/Applications/Unity/Hub/Editor/6000.3.28f1/PlaybackEngines/AndroidPlayer}"
java="$engine/OpenJDK/bin"; tools="$engine/SDK/build-tools/36.0.0"
signing="${CUBEWISE_SIGNING:-/opt/receptioner/receptioner_new_dashboard/android/key.properties}"
sender="${PLAY_JSON_KEY_FILE:-$HOME/receptioner-google-play-releaser.json}"
mode="${1:-build}"
case "$mode" in build|upload) ;; *) echo "upload, or nothing"; exit 1 ;; esac
[ -f "$signing" ] || { echo "no signing key named in $signing"; exit 1; }
named() { sed -n "s/^$1 *= *//p" "$signing" | tr -d '\r'; }
key="$(named storeFile)"; name="$(named keyAlias)"
if [ "$mode" = upload ]; then
  [ -f "$sender" ] || { echo "no release account at $sender"; exit 1; }
  # Unity writes these two again in every build
  left="$(git status --porcelain -- . ':!unity/Assets/Scenes/App.unity' ':!unity/ProjectSettings/ProjectSettings.asset')"
  [ -z "$left" ] || { echo "not committed yet:"; echo "$left"; exit 1; }
fi
CUBEWISE_KEYSTORE="$key"; CUBEWISE_KEY_NAME="$name"; CUBEWISE_KEY_WORD="$(named storePassword)"
export CUBEWISE_KEYSTORE CUBEWISE_KEY_NAME CUBEWISE_KEY_WORD
mkdir -p build/release
bundle=build/release/daisycube.aab; phone=build/release/daisycube.apk
rm -f "$bundle" "$phone"
# Unity writes the password into its own build folder, which isn't kept with the project; it doesn't stay there either
forget() { sed -i '' -E '/(storePassword|keyPassword) /d' unity/Library/Bee/Android/Prj/IL2CPP/Gradle/*/build.gradle 2>/dev/null || true; }
word="$(mktemp)"; trap 'rm -f "$word"; forget' EXIT
scripts/unity.sh BuildAndroidRelease
forget

# what a phone gets of it, in one file
bundletool="$(ls "$engine"/Tools/bundletool-all-*.jar)"
rm -f build/release/daisycube.apks
printf %s "$CUBEWISE_KEY_WORD" > "$word"
"$java/java" -jar "$bundletool" build-apks --bundle="$bundle" --output=build/release/daisycube.apks --mode=universal \
  --ks="$key" --ks-key-alias="$name" --ks-pass=file:"$word" --key-pass=file:"$word" > /dev/null
unzip -p build/release/daisycube.apks universal.apk > "$phone"
rm build/release/daisycube.apks

wrong=0
is() { if [ "$2" = "$3" ]; then echo "ok    $1: $2"; else echo "WRONG $1: $2, not $3"; wrong=1; fi; }
said="$("$tools/aapt2" dump badging "$phone")"
sheet="$("$tools/aapt2" dump xmltree --file AndroidManifest.xml "$phone")"
first() { echo "$said" | sed -n "$1" | head -1; }
setup() { sed -n "s/.*$1 = \"\{0,1\}\([0-9.]*\)\"\{0,1\};.*/\1/p" unity/Assets/Editor/Setup.cs; }
is "the app" "$(first "s/^package: name='\([^']*\)'.*/\1/p")" nz.co.redium.daisycube
is "version" "$(first "s/^package:.*versionName='\([^']*\)'.*/\1/p")" "$(setup bundleVersion)"
is "Google's number" "$(first "s/^package:.*versionCode='\([^']*\)'.*/\1/p")" "$(setup bundleVersionCode)"
is "made for Android" "$(first "s/^targetSdkVersion:'\([^']*\)'.*/\1/p")" 36
# the bundle's own signature against the upload key's: Play takes no other
print() { sed -n 's/.*SHA256: *//p' | head -1; }
is "signed with the upload key" "$("$java/keytool" -printcert -jarfile "$bundle" | print)" \
  "$("$java/keytool" -list -v -keystore "$key" -alias "$name" -storepass:env CUBEWISE_KEY_WORD | print)"
# buying, and one the phone itself gives the app for its own use
is "leave asked for" "$(echo "$said" | sed -n "s/^uses-permission: name='\([^']*\)'.*/\1/p" | sort | tr '\n' ' ')" \
  "com.android.vending.BILLING nz.co.redium.daisycube.DYNAMIC_RECEIVER_NOT_EXPORTED_PERMISSION "
is "sends Google a log" "$(echo "$sheet" | grep -c datatransport || true)" 0
is "open to a debugger" "$(echo "$said" | grep -c application-debuggable || true)" 0
is "says it's a game" "$(echo "$sheet" | grep -c appCategory || true)" 0
is "has rules for backups" "$(echo "$sheet" | grep -c dataExtractionRules)" 1
is "holds a tablet upright" "$(echo "$sheet" | grep 'screenOrientation' | grep -c '=1$' || true)" 0
is "tells the engine's debugger" "$(unzip -p "$phone" assets/bin/Data/boot.config | grep -c '^player-connection-debug=1' || true)" 0
# each language's own name under the icon
names="$(echo "$said" | sed -n "s/^application-label[^:]*:'\(.*\)'$/\1/p" | sort -u)"
missing="$(for file in unity/Assets/Resources/Text/*.txt; do
  own="$(sed -n 's/^app\.name = //p' "$file" | tr -d '\r')"; echo "$names" | grep -qxF "$own" || echo "$own"; done)"
is "names missing" "${missing:-none}" none
# newer phones read memory in pages of 16 KB, and Play wants every library made for it
unpacked="$(mktemp -d)"; unzip -qo "$phone" 'lib/*' -d "$unpacked"
readelf="$(ls "$engine"/NDK/toolchains/llvm/prebuilt/*/bin/llvm-readelf | head -1)"
small="$(find "$unpacked" -name '*.so' | while read -r library; do
  "$readelf" -lW "$library" | awk '$1 == "LOAD" { print $NF }' | while read -r align; do [ $((align)) -ge 16384 ] || basename "$library"; done; done | sort -u | tr '\n' ' ')"
rm -rf "$unpacked"
is "libraries made for small pages only" "${small:-none}" none
[ "$wrong" = 0 ] || exit 1
echo "$bundle, $(du -h "$bundle" | cut -f1 | tr -d ' ')"
[ "$mode" = upload ] || exit 0

# Play takes only a draft until the app's own page there is filled in: PLAY_RELEASE_STATUS=draft
fastlane supply --package_name nz.co.redium.daisycube --aab "$bundle" --track internal --json_key "$sender" \
  --release_status "${PLAY_RELEASE_STATUS:-completed}" --skip_upload_metadata true --skip_upload_changelogs true \
  --skip_upload_images true --skip_upload_screenshots true
echo "sent; it's in Play's console, under internal testing"
