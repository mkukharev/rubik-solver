#!/bin/sh
# Takes the shops' pictures of the app on a simulator (the build must be made: scripts/ios.sh), seven pages in each
# language, into store/shots/<language>/<name>-<n>.png:
#   scripts/shots.sh <simulator's id> tablet -            as the simulator's own screen
#   scripts/shots.sh <simulator's id> phone 1320x2868     as another screen's shape, cut out of the picture
# then any languages; with none, all of them. An iPad shows a phone's shape nearly as large as a phone does.
# store/make.py then puts each on a page with its caption, in the sizes the shops ask for.
set -eu
cd "$(dirname "$0")/.."
id=nz.co.redium.daisycube
sim="$1"; name="$2"; shape="$3"; shift 3
[ $# -gt 0 ] || set -- en de es fr it pt ru ja ko zh-Hans zh-Hant
xcrun simctl install "$sim" build/derived/Build/Products/Debug-iphonesimulator/*.app
folder="$(xcrun simctl get_app_container "$sim" $id data)/Documents"
mkdir -p "$folder"
today=$(python3 -c "import datetime; print((datetime.date.today() - datetime.date(2026, 1, 1)).days)")
shot() { # language, number, the page to show, lessons done, the card of lesson 3, more of what's kept
  xcrun simctl terminate "$sim" $id 2>/dev/null || true
  python3 -c "
import json
lessons = [{'done': lesson < $4, 'day': $today, 'card': $5 if lesson == 3 else 0} for lesson in range(11)]
print(json.dumps({'unlocked': True, 'quiet': True, 'lessons': lessons, **$6}))" > "$folder/progress.json"
  rm -f "$folder/auto" "$folder/tour" "$folder/shape" "$folder/family.json" "$folder"/progress.?.json
  echo "$3" > "$folder/show"
  [ "$shape" = - ] || echo "$shape" > "$folder/shape"
  xcrun simctl launch "$sim" $id -AppleLanguages "($1)" > /dev/null
  sleep 8
  mkdir -p "store/shots/$1"
  xcrun simctl io "$sim" screenshot "store/shots/$1/$name-$2.png" > /dev/null 2>&1
  [ "$shape" = - ] || python3 -c "
from PIL import Image
wide, tall = (float(side) for side in '$shape'.split('x'))
picture = Image.open('store/shots/$1/$name-$2.png'); fit = min(picture.width / wide, picture.height / tall)
left, top = (picture.width - wide * fit) / 2, (picture.height - tall * fit) / 2
picture.crop((round(left), round(top), round(left + wide * fit), round(top + tall * fit))).save('store/shots/$1/$name-$2.png')"
}
for language in "$@"; do
  shot "$language" 1 home 4 0 "{'theme': 1}"
  shot "$language" 2 "lesson 3 1" 3 4 "{'theme': 1}"
  shot "$language" 3 "lesson 3" 3 1 "{'theme': 1}"
  shot "$language" 4 real 4 0 "{'theme': 1, 'painted': '.' * 18 + 'ROGWGYB..' + '.' * 27}"
  shot "$language" 5 done 11 0 "{'theme': 1, 'solved': 5, 'solvedDay': $today, 'best': 148}"
  shot "$language" 6 "two home" 4 0 "{'theme': 1, 'courses': [{}, {'unlocked': True, 'lessons': [{'done': lesson < 4, 'day': $today} for lesson in range(7)]}]}"
  shot "$language" 7 look 4 0 "{'theme': 2, 'shapes': True}"
  echo "$language done"
done
xcrun simctl terminate "$sim" $id 2>/dev/null || true
rm -f "$folder/show" "$folder/shape"
