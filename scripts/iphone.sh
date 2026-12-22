#!/bin/sh
# Puts a test build on an iPhone that's paired with this Mac, over the cable or the air, and starts it:
#   CUBEWISE_TEAM=<the Apple developer team's id> scripts/iphone.sh <the phone's id, from: xcrun devicectl list devices>
# It's a development build, where "Unlock (test)" opens the paid lessons. It's signed with what this Mac already has
# (a development certificate and the team's profile for any app): nothing is asked of the Apple account, so where
# there's no such profile yet, sign once from Xcode. The phone has to be unlocked, with Developer Mode on.
set -eu
cd "$(dirname "$0")/.."
team="${CUBEWISE_TEAM:?the Apple developer team id}"
scripts/unity.sh BuildIphoneTest
xcodebuild -project build/ios-test/Unity-iPhone.xcodeproj -scheme Unity-iPhone -configuration Debug -sdk iphoneos \
  -destination generic/platform=iOS -derivedDataPath build/derived-iphone CODE_SIGN_STYLE=Automatic DEVELOPMENT_TEAM="$team" \
  -quiet build > unity/Logs/xcode-iphone.log 2>&1 || { grep -E "error" unity/Logs/xcode-iphone.log | head -20; exit 1; }
app="$(find "$PWD/build/derived-iphone/Build/Products" -maxdepth 2 -name "*.app" | head -1)"
xcrun devicectl device install app --device "$1" "$app"
xcrun devicectl device process launch --device "$1" nz.co.redium.daisycube
