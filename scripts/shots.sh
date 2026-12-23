#!/bin/sh
# Takes the shops' pictures of the app on a simulator (the build must be made: scripts/ios.sh), seven pages in each
# language, into store/shots/<language>/<name>-<n>.png:
#   scripts/shots.sh <simulator's id> tablet -            as the simulator's own screen
#   scripts/shots.sh <simulator's id> phone 1320x2868     as another screen's shape, cut out of the picture
# then any languages; with none, all of them. PICTURES="2 5" before it takes only those of the seven. An iPad shows a
# phone's shape nearly as large as a phone does.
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
# The finger that shows a turn comes and goes: a picture is kept once it has the whole finger (white, a good part of the
# front's right-hand column) and a good part of its arrow (pink). An arrow with no finger has a thin white edge only.
finger='
import sys
from PIL import Image
def seen(path):
    picture = Image.open(path).convert("RGB"); picture = picture.resize((picture.width // 4, picture.height // 4))
    near = lambda pixel, colour, by: all(abs(one - other) <= by for one, other in zip(pixel, colour))
    dots = [(x, y, picture.getpixel((x, y))) for y in range(picture.height // 4, picture.height * 4 // 5) for x in range(picture.width)]
    green = [(x, y) for x, y, pixel in dots if near(pixel, (8, 150, 72), 34)]
    if not green: return 0, 0
    left, right = min(x for x, y in green), max(x for x, y in green)
    top, bottom = min(y for x, y in green), max(y for x, y in green)
    column = [pixel for x, y, pixel in dots if right - (right - left) / 3 <= x <= right and top <= y <= bottom]
    return sum(near(pixel, (224, 23, 111), 40) for pixel in column) / len(column), sum(min(pixel) > 235 for pixel in column) / len(column)
pink, white = seen(sys.argv[1])
print(f"{pink:.3f} {white:.3f}")
sys.exit(0 if pink > 0.045 and white > 0.1 else 1)'
shot() { # language, number, the page to show, lessons done, the card of lesson 3, more of what's kept
  case " ${PICTURES:-1 2 3 4 5 6 7} " in *" $2 "*) ;; *) return 0 ;; esac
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
  if [ "$2" = 2 ]; then
    take=1
    until python3 -c "$finger" "store/shots/$1/$name-2.png" > /dev/null; do
      take=$((take + 1))
      [ $take -le 40 ] || { echo "$1 $name: no finger in picture 2"; exit 1; }
      xcrun simctl io "$sim" screenshot "store/shots/$1/$name-2.png" > /dev/null 2>&1
    done
  fi
  [ "$shape" = - ] || python3 -c "
from PIL import Image
wide, tall = (float(side) for side in '$shape'.split('x'))
picture = Image.open('store/shots/$1/$name-$2.png'); fit = min(picture.width / wide, picture.height / tall)
left, top = (picture.width - wide * fit) / 2, (picture.height - tall * fit) / 2
picture.crop((round(left), round(top), round(left + wide * fit), round(top + tall * fit))).save('store/shots/$1/$name-$2.png')"
}
for language in "$@"; do
  shot "$language" 1 home 4 0 "{'theme': 1}"
  shot "$language" 2 "lesson 3 1" 3 6 "{'theme': 1}"
  shot "$language" 3 "lesson 3" 3 1 "{'theme': 1}"
  shot "$language" 4 real 4 0 "{'theme': 1, 'painted': '.' * 18 + 'ROGWGYB..' + '.' * 27}"
  shot "$language" 5 done 11 0 "{'theme': 1, 'solved': 5, 'solvedDay': $today, 'best': 148}"
  shot "$language" 6 "two home" 4 0 "{'theme': 1, 'courses': [{}, {'unlocked': True, 'lessons': [{'done': lesson < 4, 'day': $today} for lesson in range(7)]}]}"
  shot "$language" 7 look 4 0 "{'theme': 2, 'shapes': True}"
  echo "$language done"
done
xcrun simctl terminate "$sim" $id 2>/dev/null || true
rm -f "$folder/show" "$folder/shape"
