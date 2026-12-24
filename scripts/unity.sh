#!/bin/sh
# Runs one of the Unity project's editor commands headless: scripts/unity.sh All (set up only), BuildSimulator, BuildIphone,
# BuildIphoneTest, BuildAndroid or BuildAndroidRelease. The full log is unity/Logs/<command>.log; its [Cubewise] lines are printed. UNITY_PATH overrides where
# Unity is.
set -eu
cd "$(dirname "$0")/.."
unity="${UNITY_PATH:-/Applications/Unity/Hub/Editor/6000.3.28f1/Unity.app/Contents/MacOS/Unity}"
case "$1" in *Android*) target=Android ;; *) target=iOS ;; esac
mkdir -p unity/Logs
log="unity/Logs/$1.log"
status=0
"$unity" -batchmode -quit -projectPath unity -buildTarget "$target" -executeMethod "Cubewise.EditorTools.Setup.$1" -logFile "$log" || status=$?
grep '\[Cubewise\]' "$log" | sort -u || true
if [ "$status" -ne 0 ]; then
  echo "Unity failed ($status):"
  grep -E "error CS|Exception|rror:" "$log" | sort -u | head -30 || tail -40 "$log"
  exit "$status"
fi
