"""Makes the app's fonts. Renamed, as a changed font should be.

Latin and Cyrillic are Nunito, whose one file holds every weight: the two the app uses are cut from it, a semibold for
what's read ("Medium") and an extra bold for titles and buttons.

Chinese, Japanese and Korean are Noto Sans, a file a language. Each has thousands of letters and weighs 10 to 18 MB, so
only the letters that language's text uses are kept, in a medium and a bold: run this again when a translation gains a
letter (the tests say so). The big files aren't kept with the project: one that's missing is fetched from Google's
fonts, as they were on the day written below.

Run: uv run --with fonttools python -I scripts/fonts.py"""
import sys
import urllib.request
from pathlib import Path
from fontTools.subset import Options, Subsetter
from fontTools.ttLib import TTFont
from fontTools.varLib import instancer

root = Path(__file__).resolve().parent.parent
source, folder, text = root / "third_party/fonts", root / "unity/Assets/Fonts", root / "unity/Assets/Resources/Text"
# google/fonts on 20 Dec 2026
fetched = "https://raw.githubusercontent.com/google/fonts/ba5b6e57f9ba58c967fbe54dafb5eaa12fcc77c9/ofl/notosans{0}/NotoSans{1}%5Bwght%5D.ttf"
eastern = {"zh-Hans": "SC", "zh-Hant": "TC", "ja": "JP", "ko": "KR"}


def renamed(font, family, name):
    for record in list(font["name"].names):
        if record.nameID in (1, 4, 16):
            record.string = f"{family} {name}"
        elif record.nameID in (3, 6):
            record.string = f"{family.replace(' ', '')}-{name}"
        elif record.nameID in (2, 17):
            record.string = "Regular"


def east(letter):
    """the same rule as Alphabet.EastAsian in the app"""
    return 0x1100 <= ord(letter) <= 0x11ff or ord(letter) >= 0x2e80


for name, weight in (("Medium", 600), ("ExtraBold", 800)):
    font = instancer.instantiateVariableFont(TTFont(source / "Nunito-Variable.ttf"), {"wght": weight})
    renamed(font, "Cubewise Sans", name)
    font.save(folder / f"CubewiseSans-{name}.ttf")
    print(name, weight, font["OS/2"].usWeightClass, len(font.getGlyphOrder()), "glyphs")
(folder / "OFL.txt").write_text((source / "OFL-Nunito.txt").read_text())

# what Nunito is to write and can't
own = set(TTFont(source / "Nunito-Variable.ttf").getBestCmap())
lacking = sorted({letter for file in text.glob("*.txt") for letter in file.read_text() if letter >= " " and not east(letter) and ord(letter) not in own})
if lacking:
    sys.exit("Nunito lacks: " + " ".join(f"{letter} U+{ord(letter):04X}" for letter in lacking))

kept = root / "unity/Assets/Resources/Fonts"
for language, region in eastern.items():
    whole = source / f"noto/NotoSans{region}-Variable.ttf"
    if not whole.exists():
        print("fetching", whole.name)
        whole.parent.mkdir(exist_ok=True)
        urllib.request.urlretrieve(fetched.format(region.lower(), region), whole)
    letters = sorted({ord(letter) for letter in (text / f"{language}.txt").read_text() if east(letter)})
    missing = [letter for letter in letters if letter not in TTFont(whole, lazy=True).getBestCmap()]
    if missing:
        sys.exit(f"Noto Sans {region} lacks: " + " ".join(f"{chr(letter)} U+{letter:04X}" for letter in missing))
    for name, weight in (("Medium", 500), ("Bold", 700)):
        font = TTFont(whole)
        # no other forms of a letter, no writing downwards: the app draws letters as they come, left to right
        options = Options(layout_features=[], name_IDs=[0, 1, 2, 3, 4, 5, 6, 13, 14, 16, 17], hinting=False, glyph_names=False, notdef_outline=True)
        options.drop_tables += ["vhea", "vmtx", "VORG", "VVAR", "BASE"]
        subsetter = Subsetter(options)
        subsetter.populate(unicodes=letters)
        subsetter.subset(font)
        font = instancer.instantiateVariableFont(font, {"wght": weight})
        for table in ("STAT", "GSUB", "GPOS", "GDEF"):
            if table in font:
                del font[table]
        renamed(font, f"Cubewise Sans {region}", name)
        made = kept / f"CubewiseSans-{language}-{name}.ttf"
        font.save(made)
        print(language, name, weight, len(letters), "letters", made.stat().st_size // 1024, "KB")
(kept / "OFL-NotoSans.txt").write_text((source / "noto/OFL-NotoSans.txt").read_text())
