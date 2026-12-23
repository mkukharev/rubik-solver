#!/bin/sh
# Builds the app as a family gets it, checks it, and with "upload" sends it to App Store Connect, where TestFlight has it
# some minutes later. Sending isn't submitting: nobody outside the team gets a build until someone says so there.
#   CUBEWISE_TEAM=<team id> scripts/release.sh             builds and checks; nothing leaves this Mac
#   CUBEWISE_TEAM=... CUBEWISE_KEY=<key id> CUBEWISE_ISSUER=<issuer id> scripts/release.sh upload
# The key is App Store Connect's (Users and Access, Integrations), its file in ~/.appstoreconnect/private_keys. It may
# send builds but not have Apple sign them, so the app is signed here: with the profile "Daisy Cube App Store" (made on
# the developer account on 23 Dec 2026; it ends with its certificate, on 12 Feb 2027) and Redium's distribution
# certificate, both on this Mac. A new one: developer.apple.com, Profiles, App Store, that name; then open the file.
# The version and the build number are Setup.Player's; count the number up there before each upload. What's sent is what's committed:
# "upload" stops if anything isn't.
set -eu
cd "$(dirname "$0")/.."
team="${CUBEWISE_TEAM:?the Apple developer team id}"
mode="${1:-build}"
case "$mode" in build|upload) ;; *) echo "upload, or nothing"; exit 1 ;; esac
if [ "$mode" = upload ]; then
  key="${CUBEWISE_KEY:?the App Store Connect key id}"; issuer="${CUBEWISE_ISSUER:?the issuer id}"
  file="$HOME/.appstoreconnect/private_keys/AuthKey_$key.p8"
  [ -f "$file" ] || { echo "no key at $file"; exit 1; }
  # Unity writes these two again in every build
  left="$(git status --porcelain -- . ':!unity/Assets/Scenes/App.unity' ':!unity/ProjectSettings/ProjectSettings.asset')"
  [ -z "$left" ] || { echo "not committed yet:"; echo "$left"; exit 1; }
  # the certificate the profile was made for: there may be two of the same name
  profile="Daisy Cube App Store"; certificate=""
  for one in "$HOME/Library/Developer/Xcode/UserData/Provisioning Profiles"/*.mobileprovision; do
    inside="$(security cms -D -i "$one" 2>/dev/null)" || continue
    [ "$(echo "$inside" | plutil -extract Name raw -o - -)" = "$profile" ] || continue
    certificate="$(echo "$inside" | plutil -extract DeveloperCertificates.0 raw -o - - | base64 -D | shasum | cut -d' ' -f1 | tr a-f A-F)"
  done
  security find-identity -v -p codesigning | grep -q "${certificate:-none}" || { echo "no profile \"$profile\" on this Mac, or not its certificate"; exit 1; }
fi

scripts/unity.sh BuildIphone
archive="$PWD/build/release/Daisy Cube.xcarchive"
rm -rf "$archive"
# signed for this team's own phones first; the shop's signature goes on when it's sent
xcodebuild -project build/ios/Unity-iPhone.xcodeproj -scheme Unity-iPhone -configuration Release -sdk iphoneos \
  -destination generic/platform=iOS -derivedDataPath build/derived-release -archivePath "$archive" \
  CODE_SIGN_STYLE=Automatic DEVELOPMENT_TEAM="$team" -quiet archive > unity/Logs/xcode-release.log 2>&1 ||
  { grep -E "error" unity/Logs/xcode-release.log | head -20; exit 1; }

app="$(find "$archive/Products/Applications" -maxdepth 1 -name "*.app")"
wrong=0
is() { if [ "$2" = "$3" ]; then echo "ok    $1: $2"; else echo "WRONG $1: $2, not $3"; wrong=1; fi; }
said() { plutil -extract "$1" raw "$app/Info.plist" 2>/dev/null || echo none; }
is "the app" "$(said CFBundleIdentifier)" nz.co.redium.daisycube
is "version" "$(said CFBundleShortVersionString)" "$(sed -n 's/.*bundleVersion = "\(.*\)";.*/\1/p' unity/Assets/Editor/Setup.cs)"
is "encryption to declare" "$(said ITSAppUsesNonExemptEncryption)" false
is "whole screen asked for" "$(said UIRequiresFullScreen)" none
is "ways a phone is held" "$(said UISupportedInterfaceOrientations)" 1
is "ways a tablet is held" "$(said UISupportedInterfaceOrientations~ipad)" 4
is "languages" "$(said CFBundleLocalizations)" "$(ls unity/Assets/Resources/Text/*.txt | wc -l | tr -d ' ')"
is "tells the engine's debugger" "$(grep -c '^player-connection-debug=1' "$app/Data/boot.config" || true)" 0
is "says what it touches (privacy manifest)" "$(find "$app" -name PrivacyInfo.xcprivacy | head -1 | wc -l | tr -d ' ')" 1
[ "$wrong" = 0 ] || exit 1
echo "$archive, $(du -sh "$app" | cut -f1 | tr -d ' ')"
[ "$mode" = upload ] || exit 0

cat > build/release/upload.plist <<PLIST
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0"><dict>
  <key>method</key><string>app-store-connect</string>
  <key>destination</key><string>upload</string>
  <key>teamID</key><string>$team</string>
  <key>signingStyle</key><string>manual</string>
  <key>signingCertificate</key><string>$certificate</string>
  <key>provisioningProfiles</key><dict><key>nz.co.redium.daisycube</key><string>$profile</string></dict>
</dict></plist>
PLIST
xcodebuild -exportArchive -archivePath "$archive" -exportOptionsPlist build/release/upload.plist -exportPath build/release/sent \
  -allowProvisioningUpdates -authenticationKeyPath "$file" -authenticationKeyID "$key" -authenticationKeyIssuerID "$issuer" \
  > unity/Logs/xcode-upload.log 2>&1 || { grep -iE "error" unity/Logs/xcode-upload.log | sort -u | head -20; exit 1; }
echo "sent; it's in App Store Connect, under TestFlight, once Apple has gone through it"
