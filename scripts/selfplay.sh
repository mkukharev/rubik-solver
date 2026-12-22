#!/bin/sh
# Installs the simulator build and lets it play lessons itself, from the first to the last given (0 to 10; all if none);
# fails if it gets stuck or anything goes wrong. "two" after the simulator's id plays the 2x2's lessons instead (0 to 6):
#   scripts/selfplay.sh <simulator's id> two 0 6 It turns the cube as a finger does, pressing and sliding where the app
# shows, and fails where that made no turn or the finger had no room ("finger"). A fourth word is another screen's
# shape to try it on, as a wide or unfolded phone's or a tablet's (1248x1972, 2448x1848, 1640x2360). All of them take
# over a minute, so split them between simulators:
#   scripts/selfplay.sh <simulator's id> 0 7 & scripts/selfplay.sh <another's> 8 10 & wait
set -eu
cd "$(dirname "$0")/.."
id=nz.co.redium.daisycube
simulator="$1"; shift
course=0; lessons=11
if [ "${1:-}" = two ]; then course=1; lessons=7; shift; fi
first="${1:-0}"; last="${2:-$((lessons - 1))}"
set -- "$simulator" "$first" "$last" "${3:-}"
xcrun simctl install "$1" build/derived/Build/Products/Debug-iphonesimulator/*.app
xcrun simctl terminate "$1" $id 2>/dev/null || true
folder="$(xcrun simctl get_app_container "$1" $id data)/Documents"
mkdir -p "$folder"
python3 -c "
import json
lessons = [{'done': lesson < $first, 'day': 100000} for lesson in range($lessons)]
courses = [{} for course in range(2)]
courses[$course] = {'unlocked': True, 'lessons': lessons}
print(json.dumps({'quiet': True, 'course': $course, 'courses': courses}))" > "$folder/progress.json"
touch "$folder/auto"; rm -f "$folder/auto.log" "$folder/family.json" "$folder/shape" "$folder"/progress.?.json
[ -n "${4:-}" ] && echo "$4" > "$folder/shape"
xcrun simctl launch "$1" $id > /dev/null
waited=0
until grep -q "lesson $last finished" "$folder/auto.log" 2>/dev/null || [ $waited -ge 90 ]; do sleep 1; waited=$((waited + 1)); done
rm -f "$folder/auto" "$folder/shape"
xcrun simctl terminate "$1" $id 2>/dev/null || true
grep -vE "^Log .* card |Shadowmap" "$folder/auto.log" | sed -E 's/^Log [0-9.]+ //' | sort | uniq -c | head -40 || true
grep -q "lesson $last finished" "$folder/auto.log" || { echo "stuck after:"; tail -3 "$folder/auto.log"; exit 1; }
! grep -qE "^(Exception|Error)|\[Cubewise\] finger" "$folder/auto.log"
