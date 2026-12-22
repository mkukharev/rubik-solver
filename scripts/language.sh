#!/bin/sh
# Shows every page and plays every lesson in one language on a simulator (the build must be installed there), and prints
# each label whose words don't fit where they're put ("tight"), with anything that went wrong:
#   scripts/language.sh <simulator's id> de
# English prints a few too: those are labels that are meant to run over. A language is checked against them.
# "two" after the language does the same with the 2x2's lessons:
#   scripts/language.sh <simulator's id> de two
set -eu
cd "$(dirname "$0")/.."
id=nz.co.redium.daisycube
course=0; lessons=11
if [ "${3:-}" = two ]; then course=1; lessons=7; fi
folder="$(xcrun simctl get_app_container "$1" $id data)/Documents"
mkdir -p "$folder"
found="$(mktemp)"
run() { # the file that starts it, the first lesson, the last line to wait for
  xcrun simctl terminate "$1" $id 2>/dev/null || true
  python3 -c "
import json
lessons = [{'done': lesson < $3 or '$2' == 'tour' and lesson == $lessons - 1, 'day': 100000} for lesson in range($lessons)]
courses = [{} for course in range(2)]
courses[$course] = {'unlocked': '$2' == 'auto', 'lessons': lessons}
print(json.dumps({'quiet': True, 'course': $course, 'courses': courses}))" > "$folder/progress.json"
  rm -f "$folder/auto" "$folder/tour" "$folder/auto.log" "$folder/family.json" "$folder"/progress.?.json
  touch "$folder/$2"
  xcrun simctl launch "$1" $id -AppleLanguages "($5)" > /dev/null
  waited=0
  until grep -q "$4" "$folder/auto.log" 2>/dev/null || [ $waited -ge 180 ]; do sleep 1; waited=$((waited + 1)); done
  xcrun simctl terminate "$1" $id 2>/dev/null || true
  rm -f "$folder/$2"
  grep -q "$4" "$folder/auto.log" || { echo "stuck ($2 from $3) after:"; tail -3 "$folder/auto.log"; }
  grep -E "tight|^(Exception|Error)|\[Cubewise\] (font|finger)|no font|was not found" "$folder/auto.log" >> "$found" || true
}
run "$1" tour 4 "tour finished" "$2"
if [ $course = 1 ]; then
  run "$1" auto 0 "lesson 6 finished" "$2"
else
  run "$1" auto 0 "lesson 4 finished" "$2"
  run "$1" auto 5 "lesson 8 finished" "$2"
  run "$1" auto 9 "lesson 10 finished" "$2"
fi
sed -E 's/^Log [0-9.]+ \[Cubewise\] //' "$found" | sort -u
rm -f "$found"
