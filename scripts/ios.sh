#!/bin/sh
# Builds the app for the iPhone simulator (Apple silicon) and prints where it is.
set -eu
cd "$(dirname "$0")/.."
scripts/unity.sh BuildSimulator
xcodebuild -project build/ios-simulator/Unity-iPhone.xcodeproj -scheme Unity-iPhone -configuration Debug -sdk iphonesimulator \
  -arch arm64 -derivedDataPath build/derived CODE_SIGNING_ALLOWED=NO -quiet build > unity/Logs/xcode.log 2>&1 ||
  { grep -E "error" unity/Logs/xcode.log | head -20; exit 1; }
app="$(find "$PWD/build/derived/Build/Products" -maxdepth 2 -name "*.app")"
# Signed for nobody, so that its files are sealed: a simulator shows a black screen in place of the start screen of an
# app whose files aren't.
codesign --force --deep --sign - --timestamp=none "$app" 2>> unity/Logs/xcode.log
echo "$app"
