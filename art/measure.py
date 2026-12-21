# Measures a cube picture: size, see-through, tile colours, and the width of each column of each side face.
import sys
from PIL import Image
im = Image.open(sys.argv[1]).convert("RGBA"); px = im.load(); w, h = im.size
a = im.split()[3]; hist = a.histogram(); total = w * h
print(sys.argv[1].split("/")[-1], im.size, "solid %.3f, half see-through %.4f" % (sum(hist[250:]) / total, sum(hist[8:250]) / total), "alpha in cube:", max(range(256), key=lambda i: hist[i] if i > 128 else 0))
kinds = {"green": lambda c: c[1] > 120 and c[0] < 100 and c[2] < 140, "orange": lambda c: c[0] > 215 and 60 < c[1] < 160 and c[2] < 80,
         "yellow": lambda c: c[0] > 225 and c[1] > 180 and c[2] < 90, "white": lambda c: min(c[:3]) > 205}
def runs(y, test):
    out = []; start = None
    for x in range(w + 1):
        ok = x < w and px[x, y][3] > 200 and test(px[x, y])
        if ok and start is None: start = x
        if not ok and start is not None:
            if x - start > w * 0.045: out.append((start, x - start))
            start = None
    return out
for kind in ("green", "orange"):
    best = {}
    for y in range(int(h * 0.3), int(h * 0.9), 3):
        found = runs(y, kinds[kind])
        if len(found) == 3:
            for i, (start, width) in enumerate(found): best[i] = max(best.get(i, 0), width)
    print(" ", kind, "columns, widest run of each:", [best.get(i) for i in range(3)])
for kind, test in kinds.items():
    r = g = b = n = 0
    for y in range(0, h, 4):
        for x in range(0, w, 4):
            c = px[x, y]
            if c[3] > 250 and test(c): r += c[0]; g += c[1]; b += c[2]; n += 1
    if n: print("  %-6s #%02X%02X%02X  (%d%% of picture)" % (kind, r // n, g // n, b // n, 100 * n * 16 // total))
ys = [y for y in range(0, h, 2) for x in range(0, w, 8) if px[x, y][3] > 128]; xs = [x for x in range(0, w, 2) for y in range(0, h, 8) if px[x, y][3] > 128]
print("  cube box x %d..%d y %d..%d" % (min(xs), max(xs), min(ys), max(ys)))
if len(sys.argv) > 2:
    out = Image.new("RGB", (2000, 1000)); small = im.resize((1000, 1000), Image.LANCZOS)
    for j, back in enumerate(((0xFB, 0xF8, 0xF1), (0x0E, 0x15, 0x24))):
        tile = Image.new("RGBA", (1000, 1000), back + (255,)); tile.alpha_composite(small); out.paste(tile.convert("RGB"), (j * 1000, 0))
    out.save(sys.argv[2], quality=92)
