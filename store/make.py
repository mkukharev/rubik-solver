# Makes the shops' pictures. Each of the app's own pictures (store/shots/<language>/, taken by scripts/shots.sh) goes on
# a page with its caption (the "# captions" of store/text/<language>.txt), in the sizes the two shops ask for:
#   Apple: a 6.9 inch iPhone (1320 x 2868) and a 13 inch iPad (2064 x 2752)
#   Google: a phone (1080 x 1920, no taller than twice its width) and a tablet (1600 x 2560)
# and for Google the icon (512 square) and the banner at the top of the listing (1024 x 500), with the app's name in
# that language. Into store/pictures/<shop>/<the shop's name for the language>/.
#   python3 store/make.py             every language that has its text and its pictures
#   python3 store/make.py de ja       some
import pathlib, sys
from PIL import Image, ImageChops, ImageDraw, ImageFilter, ImageFont

here = pathlib.Path(__file__).parent
root = here.parent
sys.path.insert(0, str(here))
from check import apple, google, read

Ink, Faint, NightInk = (0x11, 0x29, 0x3B), (0x52, 0x69, 0x7A), (0xEE, 0xF4, 0xF6)
sizes = {("apple", "phone"): (1320, 2868), ("apple", "tablet"): (2064, 2752), ("google", "phone"): (1080, 1920), ("google", "tablet"): (1600, 2560)}
night = {6}                                               # the pictures taken in the app's night colours

def font(language, size, heavy=True):
    """The app's own font, or that language's Noto Sans, at a weight."""
    eastern = {"zh-Hans": "SC", "zh-Hant": "TC", "ja": "JP", "ko": "KR"}
    path = root / "third_party/fonts" / (f"noto/NotoSans{eastern[language]}-Variable.ttf" if language in eastern else "Nunito-Variable.ttf")
    made = ImageFont.truetype(str(path), size)
    try: made.set_variation_by_axes([800 if heavy else 600] if language not in eastern else [800 if heavy else 500])
    except Exception: pass
    return made

def broken(text, language, made, room):
    """The text on one line if it goes, else on two as even as can be: broken after a comma or a question mark where
    there is one, else between words, or, where a language has no spaces, anywhere a line wouldn't start with a mark.
    Japanese has no spaces and no way to tell its words apart here, so its captions mark with | where they may break."""
    if "|" in text:                                        # the text says itself where it may break
        whole = text.replace("|", "")
        if made.getlength(whole) <= room: return [whole]
        pairs = [[text[:index].replace("|", ""), text[index + 1:].replace("|", "")] for index, letter in enumerate(text) if letter == "|"]
        fitting = [pair for pair in pairs if max(made.getlength(line) for line in pair) <= room]
        return min(fitting, key=lambda pair: max(made.getlength(line) for line in pair)) if fitting else [whole, "", ""]
    if made.getlength(text) <= room: return [text]
    marks = "、，。？！：；,?!:;」』）"
    spaced = language not in ("zh-Hans", "zh-Hant", "ja")   # a word of such a language is never broken
    after_mark = [index + 1 for index, letter in enumerate(text[:-1]) if letter in "、，？！：?!:" and not (spaced and text[index + 1] != " ")]
    anywhere = [index for index, letter in enumerate(text) if index and (letter == " " if spaced else letter not in marks + "ーっゃゅょッャュョ々" and text[index - 1] not in "「『（")]
    def pair(index): return [text[:index].strip(), text[index:].strip()]
    def longest(index): return max(made.getlength(line) for line in pair(index))
    for places in (after_mark, anywhere):
        fitting = [index for index in places if longest(index) <= room]
        if fitting: return pair(min(fitting, key=longest))
    return [text, "", ""]                                  # too long for two lines at this size: the caller goes smaller

def written(page, text, language, box, colour, biggest, most_lines=2, heavy=True):
    """Writes the text as large as it goes into the box (left, top, right, bottom), in the middle of it, and says how
    large that was; with no page, only says."""
    left, top, right, bottom = box
    for size in range(biggest, 20, -2):
        made = font(language, size, heavy)
        lines = broken(text, language, made, right - left)
        tall = size * 1.22
        if len(lines) <= most_lines and len(lines) * tall <= bottom - top and all(made.getlength(line) <= right - left for line in lines): break
    if page is None: return size
    pen = ImageDraw.Draw(page)
    start = (top + bottom) / 2 - len(lines) * tall / 2 + tall / 2
    for index, line in enumerate(lines): pen.text(((left + right) / 2, start + index * tall), line, font=made, fill=colour, anchor="mm")
    return size

def behind(size, dark):
    """The loading page's own background, cut to the page about its middle."""
    wide, tall = size
    ground = Image.open(root / "art/loading" / ("night.png" if dark else "day.png")).convert("RGB")
    side = max(wide, tall)
    ground = ground.resize((side, side), Image.LANCZOS).filter(ImageFilter.GaussianBlur(side / 600))
    return ground.crop(((side - wide) // 2, (side - tall) // 2, (side + wide) // 2, (side + tall) // 2)).convert("RGBA")

def caption_box(size):
    wide, tall = size
    return round(wide * 0.08), round(tall * 0.045), round(wide * 0.92), round(tall * 0.19) - round(tall * 0.02)

def page(shot, caption, language, size, dark, letters):
    """One of the app's pictures on its page, under its caption; letters is how large the captions of the set are."""
    wide, tall = size
    made = behind(size, dark)
    top = round(tall * 0.19)                               # the caption's part
    written(made, caption, language, caption_box(size), NightInk if dark else Ink, letters)
    picture = Image.open(shot).convert("RGB")
    room = (wide * 0.84, tall - top - tall * 0.035)
    scale = min(room[0] / picture.width, room[1] / picture.height)
    picture = picture.resize((round(picture.width * scale), round(picture.height * scale)), Image.LANCZOS)
    corner = round(picture.width * 0.055)
    mask = Image.new("L", picture.size, 0)
    ImageDraw.Draw(mask).rounded_rectangle((0, 0, picture.width - 1, picture.height - 1), radius=corner, fill=255)
    x, y = (wide - picture.width) // 2, top
    shadow = Image.new("L", size, 0)
    shadow.paste(mask.point(lambda v: v * 70 // 255), (x + round(wide * 0.004), y + round(wide * 0.014)))
    shadow = shadow.filter(ImageFilter.GaussianBlur(wide * 0.022))
    made.paste((0x0E, 0x3A, 0x4A) if not dark else (0, 0, 0), mask=shadow)
    made.paste(picture, (x, y), mask)
    return made.convert("RGB")

def banner(language, parts):
    """The top of Google's listing: the cube on its paper, and the app's name in this language."""
    made = Image.open(root / "art/shop/banner.png").convert("RGBA")
    written(made, parts["name"], language, (56, 150, 500, 290), Ink, 96, 1)
    written(made, parts["subtitle"], language, (56, 292, 500, 372), Faint, 40, 1, False)
    return made.convert("RGB")

def make(language):
    parts = read(language); captions = parts["captions"].split("\n")
    for (shop, kind), size in sizes.items():
        folder = here / "pictures" / shop / (apple if shop == "apple" else google)[language]
        folder.mkdir(parents=True, exist_ok=True)
        # the six captions of a set are written the same size: that of the longest
        letters = min(written(None, caption, language, caption_box(size), Ink, round(size[0] * 0.085)) for caption in captions)
        for number, caption in enumerate(captions, 1):
            page(here / "shots" / language / f"{kind}-{number}.png", caption, language, size, number in night, letters).save(folder / f"{kind}-{number}.jpg", quality=92)
    folder = here / "pictures/google" / google[language]
    banner(language, parts).save(folder / "banner.png")
    # one sheet to look them over
    pages = [Image.open(here / "pictures/apple" / apple[language] / f"{kind}-{number}.jpg") for kind in ("phone", "tablet") for number in range(1, len(captions) + 1)]
    tall = 620; rows = [pages[:len(captions)], pages[len(captions):]]
    small = [[one.resize((round(one.width * tall / one.height), tall), Image.LANCZOS) for one in row] for row in rows]
    sheet = Image.new("RGB", (max(sum(one.width + 10 for one in row) for row in small) + 10, tall * 2 + 30), (236, 236, 232))
    for index, row in enumerate(small):
        x = 10
        for one in row: sheet.paste(one, (x, 10 + index * (tall + 10))); x += one.width + 10
    (here / "pictures/sheets").mkdir(parents=True, exist_ok=True)
    sheet.save(here / "pictures/sheets" / f"{language}.jpg", quality=88)

if __name__ == "__main__":
    (here / "pictures").mkdir(exist_ok=True)
    Image.open(root / "art/icon/icon.png").convert("RGB").resize((512, 512), Image.LANCZOS).save(here / "pictures/google-icon.png")
    for language in sys.argv[1:] or sorted(apple):
        if not (here / "text" / f"{language}.txt").exists() or not (here / "shots" / language / "tablet-6.png").exists(): print(language, "has no text or pictures yet"); continue
        make(language); print(language, "made")
