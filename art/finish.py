# Finishes a generated cube: a solid cube on a clean see-through ground, white tiles brought to the app's white, and
# the app's own soft shadow under it.  finish.py <generated.png> <folder>
import sys
from PIL import Image, ImageChops, ImageDraw, ImageFilter
source, folder = sys.argv[1], sys.argv[2]
im = Image.open(source).convert("RGBA"); w, h = im.size
r, g, b, a = im.split()
# 1. the cut-out: what is nearly solid becomes solid, faint strays go, the soft edge stays
a = a.point(lambda v: 0 if v < 12 else 255 if v >= 245 else int((v - 12) * 255 / 233))
# 2. white tiles: light and colourless pixels are lifted so that their average is the app's white, #F8F8F4
px = im.load(); total = [0, 0, 0]; count = 0
for y in range(0, h, 3):
    for x in range(0, w, 3):
        c = px[x, y]
        if c[3] > 250 and min(c[:3]) > 205 and max(c[:3]) - min(c[:3]) < 24: total = [t + v for t, v in zip(total, c)]; count += 1
mean = [t / count for t in total]; gain = [0xF8 / mean[0], 0xF8 / mean[1], 0xF4 / mean[2]]
print("white was #%02X%02X%02X, gains %.3f %.3f %.3f" % (*[int(m) for m in mean], *gain))
light = ImageChops.darker(ImageChops.darker(r, g), b).point(lambda v: 255 if v > 205 else 0 if v < 185 else int((v - 185) * 255 / 20))
spread = ImageChops.subtract(ImageChops.lighter(ImageChops.lighter(r, g), b), ImageChops.darker(ImageChops.darker(r, g), b)).point(lambda v: 255 if v < 24 else 0 if v > 40 else int((40 - v) * 255 / 16))
mask = ImageChops.multiply(light, spread)
lifted = Image.merge("RGB", [band.point(lambda v, k=k: min(255, int(v * k + 0.5))) for band, k in zip((r, g, b), gain)])
colour = Image.composite(lifted, Image.merge("RGB", (r, g, b)), mask)
cube = colour.copy(); cube.putalpha(a)
box = a.point(lambda v: 255 if v > 128 else 0).getbbox(); print("cube box", box)
cube.crop(box).save(folder + "/cube.png")
# 3. the shadow: the cube's footprint on the ground, found from its three lowest corners, blurred
solid = a.point(lambda v: 255 if v > 128 else 0).load()
def lowest(x): return max(y for y in range(h) if solid[x, y])
left, right = box[0], box[2] - 1
front = max(range(left, right), key=lowest)
L = (left + 14, lowest(left + 14)); R = (right - 14, lowest(right - 14)); F = (front, lowest(front)); B = (L[0] + R[0] - F[0], L[1] + R[1] - F[1])
print("footprint", L, F, R, B)
side = 1600; ox = (side - (box[0] + box[2])) // 2; oy = (side - (box[1] + box[3])) // 2 - 30
def cast(shift, blur, strength, grow=1.0):
    layer = Image.new("L", (side, side), 0)
    cx = (L[0] + R[0]) / 2; cy = (F[1] + B[1]) / 2
    points = [(cx + (x - cx) * grow + ox + shift[0], cy + (y - cy) * grow + oy + shift[1]) for x, y in (L, F, R, B)]
    ImageDraw.Draw(layer).polygon(points, fill=255)
    return layer.filter(ImageFilter.GaussianBlur(blur)).point(lambda v: int(v * strength))
shade = ImageChops.lighter(cast((26, 20), 46, 0.17, 1.06), cast((6, 8), 14, 0.20, 1.0))
shadow = Image.new("RGBA", (side, side), (0x0E, 0x3A, 0x4A, 0)); shadow.putalpha(shade)
whole = shadow.copy(); whole.alpha_composite(cube, (ox, oy))
whole.save(folder + "/cube-shadow.png")
print("with shadow:", whole.size, "box", whole.split()[3].point(lambda v: 255 if v > 3 else 0).getbbox())
out = Image.new("RGB", (2000, 1000)); small = whole.resize((1000, 1000), Image.LANCZOS)
for j, back in enumerate(((0xFB, 0xF8, 0xF1), (0x0E, 0x15, 0x24))):
    tile = Image.new("RGBA", (1000, 1000), back + (255,)); tile.alpha_composite(small); out.paste(tile.convert("RGB"), (j * 1000, 0))
out.save(folder + "/cube-on-day-and-night.jpg", quality=93)
