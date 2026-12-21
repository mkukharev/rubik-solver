# Makes every picture that is put together from the finished cube (art/cube/cube.png): the icon and its night and
# tinted forms, Android's two icon pictures and its one-colour icon, the loading page as it will look, and the Play
# shop's banner. The loading backgrounds (art/loading/day.png, night.png) come from the generator and are only laid
# under here.   python3 art/make.py
import pathlib
import numpy as np
from PIL import Image, ImageChops, ImageDraw, ImageFilter, ImageFont

here = pathlib.Path(__file__).parent
root = here.parent
cube = Image.open(here / "cube/cube.png").convert("RGBA")
with_shadow = Image.open(here / "cube/cube-shadow.png").convert("RGBA")

def colour(text): return tuple(int(text[i:i + 2], 16) for i in (0, 2, 4))
Paper, Aqua, Ink, NightTop, NightBack, NightInk, Rim = (colour(c) for c in ("fbf8f1", "dcf1ee", "11293b", "0e1524", "0c2a33", "eef4f6", "9be4dc"))

def blend(size, top, bottom):
    """A square that runs from one colour at the top to another at the bottom."""
    ramp = np.linspace(0, 1, size)[:, None, None]
    rows = np.array(top)[None, None, :] * (1 - ramp) + np.array(bottom)[None, None, :] * ramp
    return Image.fromarray(np.broadcast_to(rows, (size, size, 3)).round().astype(np.uint8), "RGB").convert("RGBA")

def fitted(picture, height):
    return picture.resize((round(picture.width * height / picture.height), height), Image.LANCZOS)

def centred(ground, picture, x=0.5, y=0.5):
    ground.alpha_composite(picture, (round(ground.width * x - picture.width / 2), round(ground.height * y - picture.height / 2)))
    return ground

def at_night(picture, rim=3.0):
    """The same cube for a dark ground: its colours a little calmer, and a thin line of aqua light on its outer edge."""
    data = np.asarray(picture).astype(np.float32)
    data[..., :3] *= 0.96
    alpha = picture.split()[3]
    inside = alpha.filter(ImageFilter.GaussianBlur(rim)).point(lambda v: 0 if v < 200 else int((v - 200) * 255 / 55))
    edge = np.asarray(ImageChops.subtract(alpha, inside)).astype(np.float32)[..., None] / 255 * 0.5
    data[..., :3] = data[..., :3] * (1 - edge) + np.array(Rim, np.float32) * edge
    return Image.fromarray(data.round().clip(0, 255).astype(np.uint8), "RGBA")

def sorted_out(picture):
    """Which tile colour each pixel belongs to, and how brightly: body 0, white 1, yellow 2, orange 3, green 4."""
    data = np.asarray(picture).astype(np.float32)
    red, green, blue, alpha = (data[..., i] for i in range(4))
    high, low = data[..., :3].max(-1), data[..., :3].min(-1)
    vivid = (high - low) / np.maximum(high, 1) > 0.35
    kind = np.zeros(high.shape, np.uint8)
    kind[~vivid & (high > 110)] = 1
    kind[vivid & (red > green * 1.12) & (green > 150)] = 2
    kind[vivid & (red > green * 1.12) & (green <= 150)] = 3
    kind[vivid & (green >= red * 1.12)] = 4
    kind[vivid & (kind == 0) & (red > 150)] = 2
    full = [1, 248, 251, 251, 166]
    bright = np.zeros(high.shape, np.float32)
    for index in range(1, 5): bright[kind == index] = high[kind == index] / full[index]
    bright[kind == 1] = np.clip((high[kind == 1] - 110) / (248 - 110), 0, 1)
    return kind, np.clip(bright, 0, 1.06), alpha / 255

def in_greys(picture, greys=(0, 255, 0xBD, 0x5E, 0x7C)):
    """Greys only, for a phone that lays its own tint over the icon: the body goes, the daisy stays readable."""
    kind, bright, alpha = sorted_out(picture)
    grey = np.array(greys, np.float32)[kind] * bright * alpha
    return Image.fromarray(grey.round().clip(0, 255).astype(np.uint8), "L")

def pieces(mask):
    """The separate patches of a yes-or-no picture, largest first: (size, middle x, middle y, the patch)."""
    seen = np.zeros(mask.shape, bool); found = []
    for start in zip(*np.nonzero(mask)):
        if seen[start]: continue
        stack = [start]; seen[start] = True; cells = []
        while stack:
            y, x = stack.pop(); cells.append((y, x))
            for ny, nx in ((y + 1, x), (y - 1, x), (y, x + 1), (y, x - 1)):
                if 0 <= ny < mask.shape[0] and 0 <= nx < mask.shape[1] and mask[ny, nx] and not seen[ny, nx]: seen[ny, nx] = True; stack.append((ny, nx))
        ys, xs = zip(*cells)
        found.append((len(cells), sum(xs) / len(xs), sum(ys) / len(ys), cells))
    return sorted(found, key=lambda piece: -piece[0])

def one_colour(picture):
    """Only the tiles, flat white on nothing; the four yellow corners of the top are rings, so the daisy shows as a plus."""
    kind, bright, alpha = sorted_out(picture)
    tiles = Image.fromarray(((kind > 0) & (bright > 0.55) & (alpha > 0.5)).astype(np.uint8) * 255, "L")
    def shrunk(mask, by): return mask.filter(ImageFilter.GaussianBlur(by)).point(lambda v: 255 if v > 228 else 0)
    tiles = shrunk(tiles, 5)
    small = np.asarray(tiles.resize((tiles.width // 4, tiles.height // 4), Image.NEAREST)) > 0
    yellow = np.asarray(Image.fromarray((kind == 2).astype(np.uint8) * 255).resize((tiles.width // 4, tiles.height // 4), Image.NEAREST)) > 0
    corners = [piece for piece in pieces(small & yellow) if piece[0] > 400][:5]
    middle_x = sum(piece[1] for piece in corners) / len(corners); middle_y = sum(piece[2] for piece in corners) / len(corners)
    corners.sort(key=lambda piece: (piece[1] - middle_x) ** 2 + (piece[2] - middle_y) ** 2)
    hollow = np.zeros(small.shape, np.uint8)
    for piece in corners[1:]:
        ys, xs = zip(*piece[3]); hollow[ys, xs] = 255
    hollow = Image.fromarray(hollow, "L").resize(tiles.size, Image.NEAREST).filter(ImageFilter.MaxFilter(9))
    hollow = ImageChops.multiply(hollow, tiles)
    hole = shrunk(hollow, 13)
    glyph = ImageChops.subtract(tiles, hole).filter(ImageFilter.GaussianBlur(1.2))
    white = Image.new("RGBA", tiles.size, (255, 255, 255, 0)); white.putalpha(glyph)
    return white, len(corners)

def words(text, size, weight=800):
    font = ImageFont.truetype(str(root / "third_party/fonts/Nunito-Variable.ttf"), size)
    try: font.set_variation_by_axes([weight])
    except Exception: pass
    return font

def save(picture, name, flat=False):
    path = here / name; path.parent.mkdir(parents=True, exist_ok=True)
    (picture.convert("RGB") if flat else picture).save(path)
    print(" ", name, picture.size)

# --- the icon: the cube floating on the app's aqua, as today's icon is
print("icons")
icon = centred(blend(1024, colour("7fe3d6"), colour("0f8f96")), fitted(cube, 800))
save(icon, "icon/icon.png", True)
night = centred(blend(1024, NightTop, NightBack), fitted(at_night(cube, 4.5), 800))
save(night, "icon/icon-night.png", True)
tinted = Image.new("L", (1024, 1024), 0)
grey = fitted(in_greys(cube).convert("RGBA"), 800).convert("L")
tinted.paste(grey, ((1024 - grey.width) // 2, (1024 - grey.height) // 2))
save(tinted.convert("RGB"), "icon/icon-tinted.png")

# --- Android: the cube alone inside the circle every outline keeps, the aqua behind, and the one-colour form
print("android")
keep = 0.53 * 1024 / 2                                    # every outline keeps the middle 66 of 108; well inside it, with air round the cube
reach = max(np.hypot(x - cube.width / 2, y - cube.height / 2) for x, y in ((0, cube.height * 0.24), (cube.width / 2, 0), (cube.width, cube.height * 0.24), (cube.width / 2, cube.height), (0, cube.height * 0.79), (cube.width, cube.height * 0.79)))
tall = round(cube.height * keep / reach)
save(centred(Image.new("RGBA", (1024, 1024), (0, 0, 0, 0)), fitted(cube, tall)), "android/front.png")
save(blend(1024, colour("7fe3d6"), colour("0f8f96")), "android/back.png", True)
glyph, rings = one_colour(cube)
save(centred(Image.new("RGBA", (1024, 1024), (0, 0, 0, 0)), fitted(glyph, tall)), "android/one-colour.png")
print("  yellow tiles found on top:", rings, "(five wanted: four become rings)")

def night_with_shadow():
    """The cube for a dark ground with a darker shadow under it, on the same square as the day one."""
    toy = Image.new("RGBA", with_shadow.size, (0, 0, 0, 0))
    toy.paste((0, 0, 0), mask=with_shadow.split()[3].point(lambda v: v * 2 if v < 100 else 0))
    toy.alpha_composite(at_night(cube), ((with_shadow.width - cube.width) // 2, (with_shadow.height - cube.height) // 2 - 30))
    return toy

# --- the loading page, as the app will put it together: background, the cube, the name
def loading(width, height, dark):
    ground = Image.open(here / ("loading/night.png" if dark else "loading/day.png")).convert("RGBA")
    side = max(width, height)
    page = ground.resize((side, side), Image.LANCZOS).crop(((side - width) // 2, (side - height) // 2, (side + width) // 2, (side + height) // 2))
    toy = night_with_shadow() if dark else with_shadow
    across = round(min(width * 0.86, height * 0.5))
    centred(page, toy.resize((across, across), Image.LANCZOS), 0.5, 0.44)
    font = words("Daisy Cube", round(across * 0.115))
    ImageDraw.Draw(page).text((width / 2, height * 0.44 + across * 0.44), "Daisy Cube", font=font, fill=NightInk if dark else Ink, anchor="mm")
    return page

def banner():
    ground = Image.open(here / "loading/day.png").convert("RGBA").rotate(90).resize((1024, 1024), Image.LANCZOS).crop((0, 262, 1024, 762))
    toy = fitted(with_shadow, round(390 * with_shadow.height / cube.height))
    return centred(ground, toy, 0.72, 0.51)

if (here / "loading/day.png").exists() and (here / "loading/night.png").exists():
    print("loading page and banner")
    for name, (width, height) in {"phone": (1179, 2556), "unfolded": (2448, 1848), "tablet": (2048, 1536)}.items():
        for dark in (False, True): save(loading(width, height, dark), f"loading/as-shown/{name}-{'night' if dark else 'day'}.jpg", True)
    plain = banner(); save(plain, "shop/banner.png", True)
    named = plain.copy()
    ImageDraw.Draw(named).text((72, 250), "Daisy Cube", font=words("Daisy Cube", 84), fill=Ink, anchor="lm")
    save(named, "shop/banner-with-the-name.jpg", True)

# --- one sheet to look at: each icon as a phone cuts it, large and at the size it is met
print("sheet")
def cut(picture, round_corners, size):
    picture = picture.convert("RGBA").resize((size, size), Image.LANCZOS)
    mask = Image.new("L", (size * 4, size * 4), 0)
    ImageDraw.Draw(mask).rounded_rectangle((0, 0, size * 4 - 1, size * 4 - 1), radius=round(size * 4 * round_corners), fill=255)
    picture.putalpha(ImageChops.multiply(picture.split()[3], mask.resize((size, size), Image.LANCZOS)))
    return picture

android = Image.open(here / "android/back.png").convert("RGBA"); android.alpha_composite(Image.open(here / "android/front.png"))
android = android.crop((171, 171, 853, 853))              # what an Android phone shows: the middle 72 of 108
themed = Image.new("RGBA", (1024, 1024), colour("d7e3ff") + (255,))
mark = Image.open(here / "android/one-colour.png"); ink = Image.new("RGBA", mark.size, colour("001a41") + (0,)); ink.putalpha(mark.split()[3])
themed.alpha_composite(ink); themed = themed.crop((171, 171, 853, 853))
tint = Image.merge("RGB", [tinted.point(lambda v, k=k: int(v * k / 255)) for k in colour("5ac8fa")])
shown = [("iPhone", icon, 0.225, Paper), ("iPhone, night", night, 0.225, (20, 20, 24)), ("iPhone, tinted", tint, 0.225, (20, 20, 24)),
         ("Android, round", android, 0.5, Paper), ("Android, squarish", android, 0.3, Paper), ("Android, themed", themed, 0.5, Paper)]
sheet = Image.new("RGB", (len(shown) * 300 + 20, 470), (236, 236, 232)); pen = ImageDraw.Draw(sheet); label = words("", 22, 600)
for index, (name, picture, corners, ground) in enumerate(shown):
    left = 20 + index * 300
    pen.rounded_rectangle((left, 20, left + 280, 450), radius=18, fill=ground)
    for size, top in ((216, 44), (60, 290)):
        small = cut(picture, corners, size); sheet.paste(small, (left + 140 - size // 2, top), small)
    pen.text((left + 140, 408), name, font=label, fill=NightInk if sum(ground) < 200 else Ink, anchor="mm")
save(sheet, "icons-as-shown.jpg")

# --- into the app: what the build and the loading page use. The names say where each goes (Setup.cs, App.cs).
print("into the app")
import shutil
unity = root / "unity/Assets"
(unity / "Icon").mkdir(exist_ok=True); (unity / "Resources/Art").mkdir(parents=True, exist_ok=True)
for source, name in (("icon/icon.png", "Icon"), ("icon/icon-night.png", "IconNight"), ("icon/icon-tinted.png", "IconTinted"),
                     ("android/front.png", "AndroidFront"), ("android/back.png", "AndroidBack"), ("android/one-colour.png", "AndroidOneColour")):
    shutil.copyfile(here / source, unity / "Icon" / (name + ".png"))
# Android's own start screen shows a picture inside a circle two thirds as wide: the icon's front fits, by day and night
centred(Image.new("RGBA", (1024, 1024), (0, 0, 0, 0)), fitted(at_night(cube), tall)).save(unity / "Icon/AndroidFrontNight.png")
Image.open(here / "android/one-colour.png").resize((432, 432), Image.LANCZOS).save(unity / "Icon/AndroidOneColour.png")
day_cube = with_shadow.resize((1024, 1024), Image.LANCZOS); night_cube = night_with_shadow().resize((1024, 1024), Image.LANCZOS)
for picture, name in ((day_cube, "Cube"), (night_cube, "CubeNight")):
    picture.save(unity / "Icon" / ("Launch" + name + ".png")); picture.save(unity / "Resources/Art" / (name + ".png"))
if (here / "loading/day.png").exists() and (here / "loading/night.png").exists():
    for name in ("day", "night"):
        Image.open(here / f"loading/{name}.png").convert("RGB").resize((640, 640), Image.LANCZOS).save(unity / "Resources/Art" / (name.capitalize() + ".png"))
print(" ", sorted(path.name for path in (unity / "Icon").glob("*.png")), sorted(path.name for path in (unity / "Resources/Art").glob("*.png")))
