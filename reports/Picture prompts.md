# Picture prompts

One prompt per picture, for an image generator, for everything the app shows before its first page and on the two
shops' shelves. Written 21 Dec 2026. Until now every picture was drawn in code; these would be the first that aren't.

## How to use them

- **Make picture 1 first.** It is the cube itself, and every other picture is that same cube. Once one is accepted,
  attach it to every later prompt as the reference picture.
- **Attach `unity/Assets/Icon/Icon.png` to picture 1.** It is today's icon, drawn by the app's own code: the right
  cube, the right pattern, the right view. The prompt describes it in full, but a generator keeps closer to a picture.
- Each prompt stands alone: paste the whole block, nothing else. They are plain prose for a generator that follows long
  instructions; one that wants short prompts with flags will need them cut down.
- A generator comes near a colour, not onto it. The colours are given so it aims right; I correct them afterwards to
  the app's exact ones, and cut every size the phones want from the one large picture.
- **No picture has words in it.** The name is set in the app's own font (Nunito, extra bold) in code. Generators
  misspell. (It was still "Cubewise" then; it is Daisy Cube now, with a name of its own in each language.)

## Turn a picture down if

- the cube isn't 3 by 3 by 3 (count nine tiles a face), or a face has the wrong colours;
- the top isn't the daisy: yellow middle, four white tiles touching it, four yellow corners;
- any tile has a logo, a letter, a number or a mark, or the picture has any writing at all;
- there is a colour on the cube that isn't one of the six, or the white has gone grey or blue;
- there is a hand, a face, a character, a table edge, or a second cube.

## What needs no prompt

| Picture | Why |
| --- | --- |
| The name | Set in the app's font, in code |
| The plain colour behind the first moment (paper by day, deep blue by night) | A colour, set in code |
| The back layer of the Android icon | The icon's own aqua, top to bottom, drawn in code |
| Something moving while the app loads | Done with the app's springs, in code; a generator can't keep frames alike |
| Every size of every icon | Cut from the large pictures |
| The shops' screenshots | Taken from the app itself, later, with the listings |

## The pictures

| | Picture | Used for | Shape |
| --- | --- | --- | --- |
| 1 | The cube | The first moment on both phones, the loading page, the shops | Square, see-through behind |
| 2 | The icon | iPhone, iPad and the Play shop | Square |
| 3 | The icon at night | iPhone and iPad in dark mode | Square |
| 4 | The icon in one tint | iPhone and iPad with tinted icons | Square, greys only |
| 5 | The front of the Android icon | Android's home screen, in any outline a phone gives it | Square, see-through behind |
| 6 | The Android icon in one colour | Android's themed icons | Square, white on see-through |
| 7 | Behind the loading page, by day | The page the app shows while it loads | Square, cut to any screen |
| 8 | Behind the loading page, by night | The same, in dark mode | Square, cut to any screen |
| 9 | The Play shop's banner | The top of the Play listing (later, with the listing) | 1024 by 500 |

How the start goes together: the phone shows a plain colour with picture 1 in the middle (it can show nothing
cleverer, and it has to fit every screen). The app's loading page then has picture 7 or 8 behind and the very same
picture 1 at the very same place, with the name under it, so nothing jumps; then the home page arrives.

---

## 1. The cube

Used everywhere. Wanted: square, as large as the generator gives, nothing behind the cube.

```text
Make one picture of one toy: a 3 by 3 by 3 twisty puzzle cube, as a clean modern 3D product render for a children's
learning app. Square picture. Transparent background. If you cannot make a transparent background, make the background
one perfectly flat, even colour, #FBF8F1, with no gradient, no vignette, no floor line and no texture.

THE TOY. A generic, unbranded puzzle cube built of 27 small cubes, so each face shows nine square tiles in a 3 by 3
grid. The body is glossy near-black plastic, #14181C. Every small cube has softly rounded edges and corners, so a thin
dark seam shows between neighbouring pieces. On each outward face of each small cube sits one coloured tile: a rounded
square, corner radius about a quarter of its side, covering about 86% of that small face, so an even near-black border
shows all round every tile. Each tile is very slightly domed, like a soft plastic inlay, with a satin gloss and one
broad, soft highlight. Apart from that gentle highlight a tile is one flat, saturated colour from edge to edge. There
is no logo, letter, number, symbol, pattern, scratch, fingerprint or sticker peel on any tile or anywhere on the toy.

THE SIX COLOURS, exactly these and no others: yellow #FFD60A, orange #FF7A00, green #00A84F, white #F8F8F4 (a warm
off-white, never grey, never blue-white), red #D9122B, blue #1A6AE6.

WHAT IS ON EACH FACE. Three faces are visible: the top, the left and the right.
- Top face, a pattern called the daisy, which must be exact: the middle tile is yellow; the four tiles that share a
  side with the middle tile are white; the four corner tiles are yellow. Read row by row: yellow white yellow, white
  yellow white, yellow white yellow.
- Left face: all nine tiles green.
- Right face: all nine tiles orange.
Red and blue are on the hidden faces and are not seen.

THE VIEW. The camera is above the cube, looking down at it by about 36 degrees, and turned so that the cube's nearest
vertical edge runs down the picture just to the right of the middle. The left (green) face therefore looks a little
wider than the right (orange) face, and the top face is a diamond leaning slightly to the right. Use a long lens,
about a 23 degree field of view: parallel edges stay very nearly parallel, with only a hint of perspective. The cube
is upright and level, not tilted, not mid-turn: every layer is perfectly aligned.

THE LIGHT. A toy under studio lamps: one large soft lamp from the upper left, a weaker soft fill from the right. The
top face is brightest, the left face a touch deeper, the right face a touch deeper again. Colours stay true and
saturated on every face. No blown-out highlights, no coloured light, no rim glow, no haze, no lens blur, no depth of
field: the whole cube is sharp.

THE SHADOW. Under the cube, one soft, wide contact shadow, as if it stood on an unseen matt surface: colour #0E3A4A at
no more than 18% strength, fading to nothing, reaching a little to the lower right. On a transparent background the
shadow is part of the transparency. Nothing else is in the picture.

PLACING. The cube is centred. Cube and shadow together fit inside the middle 72% of the picture's width and height,
with clear empty space on all four sides.

STYLE. Friendly, tactile, exact: a well-made toy photographed for a good shop. Not a cartoon, no outlines, no
exaggerated shapes, no face, no arms; not gritty or photographic either.

DO NOT include: any text or lettering, any logo or brand, a hand, a person, a character, a table, a horizon, a second
cube, loose pieces, motion lines, sparkles, confetti, a frame or a border.
```

## 2. The icon

Used for the iPhone and iPad icon and the Play shop's icon. Attach picture 1. Wanted: square, filled to every edge.

```text
Make a square app icon for a children's app that teaches solving a puzzle cube. The attached picture is the cube: use
that same cube, with the same view, pattern, colours and light. Do not redesign it. The description below repeats it
so nothing is lost.

THE BACKGROUND fills the whole square, edge to edge and corner to corner, and is fully opaque: a smooth vertical
gradient from light aqua #7FE3D6 at the top to deep teal #0F8F96 at the bottom, as if lit from above. No texture, no
pattern, no vignette, no glow spots, no horizon, no floor.

Do NOT draw rounded corners, a border, a frame, a drop shadow around the icon, a glossy overlay or a badge. The phone
cuts the corners itself; the picture must be a plain full square.

THE CUBE. One generic, unbranded 3 by 3 by 3 twisty puzzle cube, built of 27 small cubes, nine tiles a face. Body:
glossy near-black plastic #14181C, softly rounded edges, thin dark seams between pieces. Tiles: rounded squares
(corner radius a quarter of the side) covering about 86% of each small face, slightly domed, satin gloss, one flat
saturated colour each with one soft highlight. No logo, letter, number or mark on any tile.

Colours, only these: yellow #FFD60A, orange #FF7A00, green #00A84F, white #F8F8F4 (warm off-white).
- Top face, the daisy, exact: middle tile yellow; the four tiles sharing a side with it white; the four corner tiles
  yellow (yellow white yellow / white yellow white / yellow white yellow).
- Left face: nine green tiles. Right face: nine orange tiles. No red or blue is visible.

View: camera above, looking down about 36 degrees, turned so the nearest vertical edge is just right of the middle,
so the green face looks a little wider than the orange one. Long lens, about 23 degrees: nearly no perspective. The
cube is upright, level and fully aligned, not mid-turn.

Light: one large soft lamp from the upper left, soft fill from the right; top brightest, left face a little deeper,
right face a little deeper again. True, saturated colours; no blown highlights; everything sharp.

PLACING. The cube floats, centred, with no shadow on the background and nothing under it. It fills about 78% of the
icon's width; its topmost corner is about 10% down from the top edge and its lowest corner about 6% up from the bottom
edge. Nothing of the cube touches or leaves the square, and nothing important lies in the outer 8% on any side.

It must read at the size of a fingernail: bold, simple, high contrast between the cube and the aqua behind it.

DO NOT include: text, letters, numbers, a logo, a hand, a character, sparkles, confetti, a second object, rounded
icon corners, transparency.
```

## 3. The icon at night

Used on an iPhone or iPad in dark mode. Attach picture 2 once it is accepted. Wanted: square, filled to every edge.

```text
Make the night version of the attached square app icon. Keep the cube exactly as it is in the attached icon: the same
size, the same place, the same view, the same pattern on every tile. Change only the background and the light, as
described here.

THE BACKGROUND fills the whole square edge to edge and is fully opaque: a smooth vertical gradient from deep navy
#0E1524 at the top to deep sea-green #0C2A33 at the bottom. No stars, no moon, no texture, no vignette, no glow spots.
Do not draw rounded corners, a border or a frame: a plain full square.

THE CUBE, repeated so nothing changes: a generic unbranded 3 by 3 by 3 twisty puzzle cube, nine tiles a face, glossy
near-black body #14181C with softly rounded edges, rounded-square tiles covering about 86% of each small face,
slightly domed, satin gloss. Top face, the daisy: middle tile yellow, the four tiles sharing a side with it white, the
four corner tiles yellow. Left face nine green tiles, right face nine orange tiles. No logo, letter or mark anywhere.
Camera above, looking down about 36 degrees, nearest vertical edge just right of the middle, long lens with nearly no
perspective. It fills about 78% of the icon's width and floats, centred, with nothing under it.

THE TILE COLOURS at night are the same hues, a little calmer so they don't glare on a dark screen, about 8% deeper
than by day: yellow near #EBC509, orange near #EB7000, green near #009B49, white near #E6E6E2 (still a warm off-white,
not grey).

THE LIGHT. Evening studio light: the same soft lamp from the upper left, weaker. Because the body is near-black and
the background is dark, give the body's outer edges a thin, soft rim of cool aqua light, #9BE4DC at low strength, so
the cube's outline and the seams between its pieces stay clearly readable against the background. The rim is thin
and even, a line of light on the plastic's rounded edges, never a glow or halo around the cube.

It must read at the size of a fingernail.

DO NOT include: text, letters, numbers, a logo, stars, a moon, sparkles, a glow halo, a hand, a character, a second
object, rounded icon corners, transparency.
```

## 4. The icon in one tint

Used when an iPhone's icons are tinted: the phone lays its own colour over a grey picture, lighter where the picture
is lighter. Attach picture 2. Wanted: square, greys only.

```text
Make a greyscale version of the attached square app icon, for a phone that tints icons with its own colour. The
picture must contain only black, white and neutral greys: no colour at all, not even a faint tint.

Keep the cube exactly as in the attached icon: the same size, place, view and pattern. It is a generic unbranded
3 by 3 by 3 twisty puzzle cube, nine rounded-square tiles a face, seen from above (camera looking down about 36
degrees, nearest vertical edge just right of the middle, long lens, nearly no perspective), filling about 78% of the
picture's width, centred.

THE BACKGROUND is flat pure black #000000, edge to edge, fully opaque. No gradient, no texture. Do not draw rounded
corners, a border or a frame.

THE BODY of the cube is pure black too, so it disappears into the background and only the 27 visible tiles show, as
separate rounded squares with even black gaps between them, still clearly arranged as the three faces of a cube.

THE TILES are flat, with only the faintest soft highlight, in these greys:
- Top face, the daisy, which must stay readable without colour: the four white tiles (the ones sharing a side with
  the middle tile) are pure white #FFFFFF; the middle tile and the four corner tiles (yellow in the colour icon) are
  light grey #BDBDBD.
- Left face (green in the colour icon): all nine tiles mid grey #7C7C7C.
- Right face (orange in the colour icon): all nine tiles a darker mid grey #5E5E5E.
The three faces must be plainly three different greys, and the white daisy petals plainly the lightest thing in the
picture.

No shadows, no reflections on the background, no glow.

DO NOT include: any colour, text, letters, numbers, a logo, a gradient background, sparkles, a second object, rounded
icon corners, transparency.
```

## 5. The front of the Android icon

Android cuts its icons to whatever outline the phone uses (a circle, a rounded square, a drop), and moves the front
over the back a little as it's touched. Attach picture 1. Wanted: square, see-through behind, a wide empty margin.

```text
Make the front layer of an Android adaptive app icon: only the cube, on a transparent background, with a wide empty
margin. The attached picture is the cube: use that same cube, the same view, pattern, colours and light.

Square picture, fully transparent everywhere except the cube. If you cannot make transparency, use one perfectly flat
background colour, #0F8F96, with no gradient and nothing else on it.

THE CUBE. One generic, unbranded 3 by 3 by 3 twisty puzzle cube, built of 27 small cubes, nine tiles a face. Body:
glossy near-black plastic #14181C, softly rounded edges, thin dark seams between pieces. Tiles: rounded squares
(corner radius a quarter of the side) covering about 86% of each small face, slightly domed, satin gloss, one flat
saturated colour each with one soft highlight. No logo, letter, number or mark on any tile.

Colours, only these: yellow #FFD60A, orange #FF7A00, green #00A84F, white #F8F8F4 (warm off-white).
- Top face, the daisy, exact: middle tile yellow; the four tiles sharing a side with it white; the four corner tiles
  yellow.
- Left face: nine green tiles. Right face: nine orange tiles. No red or blue is visible.

View: camera above, looking down about 36 degrees, nearest vertical edge just right of the middle, so the green face
looks a little wider than the orange one. Long lens, about 23 degrees: nearly no perspective. Upright, level, fully
aligned. Light: one large soft lamp from the upper left, soft fill from the right; true saturated colours; sharp.

PLACING, which matters most here. Imagine a circle centred in the picture whose diameter is 58% of the picture's
width. The whole cube, every corner of it, lies inside that circle. Everything outside the circle is empty and
transparent. The cube is centred on the picture's centre.

NO SHADOW of any kind: no contact shadow, no drop shadow, no glow. The edge of the cube against the transparency is
clean and smooth.

DO NOT include: a background shape, a circle, a rounded square, a frame, text, letters, numbers, a logo, a hand,
sparkles, a second object.
```

## 6. The Android icon in one colour

Android's themed icons take one flat shape and colour it from the wallpaper. Attach picture 5. Wanted: square, pure
white on see-through.

```text
Make a one-colour glyph of a puzzle cube for an Android themed icon. The attached picture shows the cube and where it
sits; draw the same cube, the same size, in the same place, from the same view, as a flat symbol.

Square picture. Transparent background. The only colour in the whole picture is pure white #FFFFFF, fully opaque
where it is drawn. No greys, no gradients, no soft edges beyond clean anti-aliasing, no shading, no highlights, no
shadows. If you cannot make transparency, draw the white shapes on flat pure black #000000.

WHAT IS DRAWN. Only the tiles of the cube's three visible faces: 27 separate rounded squares (corner radius a quarter
of the side), nine on the top face, nine on the left face, nine on the right face, each skewed to the plane of its
face, with even gaps between them about one seventh of a tile wide. The cube's body is not drawn: the gaps are simply
empty. The tiles alone must read at once as a 3 by 3 by 3 cube seen from above: the camera looks down about 36
degrees, the nearest vertical edge is just right of the middle, and there is nearly no perspective.

THE DAISY on the top face, shown without colour:
- the middle tile and the four tiles sharing a side with it are solid white, making a plus;
- the four corner tiles of the top face are drawn as outlines only: the same rounded square as a white line about one
  eighth of a tile thick, empty inside.
All nine tiles of the left face and all nine of the right face are solid white.

PLACING. Imagine a circle centred in the picture whose diameter is 58% of the picture's width. Every tile lies inside
that circle; everything outside it is empty.

It must stay clear at the size of a lentil: keep the shapes bold and the gaps open.

DO NOT include: any colour or grey, shading, a background shape, a circle or frame, text, letters, numbers, a logo.
```

## 7. Behind the loading page, by day

The cube and the name are laid over this in code, so the picture itself has no cube in it. It is cut to whatever
shape the screen is, from a tall phone to a tablet on its side, always about its centre. Wanted: square, large.

```text
Make a calm abstract background for the loading page of a modern children's learning app. Square picture. It has no
subject: no object, no cube, no toy, no character, no text. A cube and a name are added later on top, in the middle,
so the middle must stay quiet.

THE IDEA. Warm paper lit by three soft lamps. It should feel like the first page of a beautiful picture book: light,
airy, friendly, unhurried.

THE BASE. A smooth vertical blend from warm paper #FBF8F1 at the top to pale aqua #DCF1EE at the bottom. The change is
gradual over the whole height, with no line or band where one colour meets the other.

THE THREE POOLS OF LIGHT, each very large, very soft, with no visible edge, each fading into the base over a long
distance:
- pale aqua #9BE4DC, centred about 15% from the left and 20% down from the top, about half the picture wide;
- warm peach #FFD9A8, centred about 90% from the left and 72% down from the top, a little smaller;
- soft lilac #C9D2FF, centred about 85% from the left and 12% down from the top, smaller again.
Each is gentle: at its strongest a pool shifts the base colour only part of the way towards its own, never to a
saturated patch. Where two pools meet they blend cleanly, with no muddy grey or brown.

THE MIDDLE. Within the central 50% of the width and the central 50% of the height the picture is at its calmest and
lightest: an even, luminous paper tone with no visible shape, so that a colourful cube with a near-black body and
dark blue lettering (#11293B) placed there stand out clearly.

THE SURFACE. A barely visible fine paper grain over everything, like good uncoated paper seen at arm's length: felt
more than seen, with no fibres, specks, creases, stains or folds that the eye could pick out.

CUTTING. The picture will be cropped about its centre to very different shapes: a tall narrow phone (about 9 wide by
20 high), a nearly square unfolded phone, and a tablet on its side (4 wide by 3 high). Every such crop must look
complete and balanced on its own. So nothing depends on the corners, there is no vignette, no frame, and no detail
that would look cut off at an edge.

OVERALL. Very light and low in contrast: nothing in the picture is darker than a pale pastel. No pink or magenta
anywhere (the app keeps pink for one meaning). No hard edges, no geometric shapes, no bokeh circles, no lens flare,
no clouds, no sky, no horizon, no waves, no confetti, no sparkles, no pattern, no text, no logo.
```

## 8. Behind the loading page, by night

The same page in dark mode. Attach picture 7 once it is accepted. Wanted: square, large.

```text
Make the night version of the attached abstract background, for the loading page of a modern children's learning app
in dark mode. Keep the same composition: the same three large soft pools of light in the same places, the same quiet
middle. Change the colours and the mood to a calm evening. Square picture. No subject: no object, no cube, no toy, no
character, no text. A cube and a name are added later on top, in the middle.

THE BASE. A smooth vertical blend from deep navy #0E1524 at the top to deep sea-green #0C2A33 at the bottom, gradual
over the whole height, with no line or band.

THE THREE POOLS OF LIGHT, each very large, very soft, with no visible edge:
- aqua #9BE4DC, centred about 15% from the left and 20% down from the top, about half the picture wide;
- warm peach #FFD9A8, centred about 90% from the left and 72% down from the top, a little smaller;
- soft lilac #C9D2FF, centred about 85% from the left and 12% down from the top, smaller again.
At night each pool is only a faint tint of its colour in the dark, like lamplight on a dark wall: it lifts the base a
little towards its hue and never becomes a bright or pale patch. Nothing in the picture is lighter than a deep,
dusky mid-tone.

THE MIDDLE. Within the central 50% of the width and height the picture is at its calmest and most even, a deep quiet
blue-green, so that a colourful cube with a near-black body (given a thin aqua rim of light) and pale lettering
(#EEF4F6) placed there stand out clearly.

THE SURFACE. The same barely visible fine paper grain, felt more than seen.

CUTTING. The picture will be cropped about its centre to a tall narrow phone (about 9 by 20), a nearly square
unfolded phone and a tablet on its side (4 by 3). Every crop must look complete: no vignette, no frame, nothing that
depends on the corners.

OVERALL. Dark, soft and restful, never gloomy or cold. No stars, no moon, no night sky, no city lights. No pink or
magenta anywhere. No hard edges, no geometric shapes, no bokeh circles, no lens flare, no clouds, no horizon, no
sparkles, no pattern, no text, no logo.
```

## 9. The Play shop's banner

For the listing, later. The name is added in code on the left afterwards. Attach picture 1. Wanted: 1024 wide by
500 high (about 2 to 1), filled to every edge, nothing see-through.

```text
Make a wide banner picture, a little over twice as wide as it is high (1024 by 500), for the shop page of a
children's app that teaches solving a puzzle cube. The attached picture is the cube: use that same cube, the same
view, pattern, colours and light. The banner is fully opaque and filled to every edge, with no border and no rounded
corners.

THE BACKGROUND. Warm paper lit softly: a smooth blend from warm paper #FBF8F1 on the left to pale aqua #DCF1EE on the
right, with one very large, edgeless pool of pale aqua light (#9BE4DC, gentle) behind where the cube stands and a
fainter pool of warm peach (#FFD9A8) low on the far left. A barely visible fine paper grain. Very light, low in
contrast, no pattern, no shapes.

THE CUBE stands in the right-hand part of the banner: its centre about 72% from the left edge and 50% down. It is
about 78% of the banner's height tall. One generic, unbranded 3 by 3 by 3 twisty puzzle cube, built of 27 small cubes,
nine tiles a face. Body: glossy near-black plastic #14181C, softly rounded edges, thin dark seams between pieces.
Tiles: rounded squares (corner radius a quarter of the side) covering about 86% of each small face, slightly domed,
satin gloss, one flat saturated colour each with one soft highlight. No logo, letter, number or mark on any tile.

Colours, only these: yellow #FFD60A, orange #FF7A00, green #00A84F, white #F8F8F4 (warm off-white).
- Top face, the daisy, exact: middle tile yellow; the four tiles sharing a side with it white; the four corner tiles
  yellow.
- Left face: nine green tiles. Right face: nine orange tiles. No red or blue is visible.

View: camera above, looking down about 36 degrees, nearest vertical edge just right of the cube's middle, long lens
with nearly no perspective. Upright, level, fully aligned, not mid-turn. Light: one large soft lamp from the upper
left, soft fill from the right; true saturated colours; everything sharp, no depth of field.

Under the cube, one soft wide contact shadow on the paper: colour #0E3A4A at no more than 18% strength, fading to
nothing, reaching a little to the lower right.

THE LEFT HALF. From the left edge to 52% of the width the banner is empty, calm, light paper: a name is set there
afterwards in dark blue lettering, so nothing may sit there, not even a faint shape.

SAFE EDGES. Nothing important within 8% of the top and bottom edges or 5% of the left and right edges; the shadow may
fade into that margin but the cube may not enter it.

DO NOT include: any text, letters, numbers or logo, a hand, a child, a character, a table edge, a horizon, a second
cube, loose pieces, motion lines, sparkles, confetti, a frame, pink or magenta.
```

## How picture 1 was made (21 Dec 2026)

Not by pasting: the `codex` tool on this Mac makes pictures itself, so the rounds were run and measured from here.

- `codex exec ... -i <picture> "<request>" < /dev/null` makes one picture in about a minute. Without `< /dev/null` it
  waits for typing and never starts. Its pictures are 1254 across whatever is asked, so the cube was made to fill the
  frame: it is about 1000 across.
- It edits a picture far better than it follows a description: each round gave it the picture before and one thing to
  change. Asking twice and keeping the better one was worth the minute.
- It can't keep a shape exact on its own. What worked was naming the fault in its own picture ("the far orange column
  is wider than the other two") and measuring every answer (`art/measure.py`): the three columns of each side face
  must come out the same width.
- Its white is greyish, its cut-out leaves the cube a hair see-through, and its shadows are poor. `art/finish.py`
  mends all three: it lifts the white to the app's, makes the cube solid, and casts the shadow from the cube's own
  footprint.
- Kept in `art/cube`: `generated.png` (as it came), `cube.png` (finished, no shadow), `cube-shadow.png` (with the
  shadow, 1600 across) and `requests.txt` (the three requests, in order).

## The rest, made the same day

All of it is in `art`, and `python3 art/make.py` makes it again from the finished cube.

| | Picture | File | How |
| --- | --- | --- | --- |
| 2 | The icon | `art/icon/icon.png` | The finished cube on the app's aqua, put together in code |
| 3 | The icon at night | `art/icon/icon-night.png` | The same cube, a little calmer, a thin aqua line on its edge, in code |
| 4 | The icon in one tint | `art/icon/icon-tinted.png` | Each tile colour turned to its own grey, in code |
| 5 | The front of the Android icon | `art/android/front.png` (and `back.png`) | The cube inside the circle every outline keeps, in code |
| 6 | The Android icon in one colour | `art/android/one-colour.png` | The tiles alone; the top's four corners are rings, in code |
| 7 | Behind the loading page, by day | `art/loading/day.png` | The generator, prompt 7, the calmer of two |
| 8 | Behind the loading page, by night | `art/loading/night.png` | The generator, prompt 8, from picture 7, the calmer of two |
| 9 | The Play shop's banner | `art/shop/banner.png` | Picture 7 turned on its side and the cube, in code |

Prompts 2 to 6 and 9 were not sent to the generator after all. It bends a cube's shape a little each time it draws
one, and these six must show the very same cube; put together in code from picture 1 they do. Only the two
backgrounds, which have no shape to get wrong, were generated.

`art/icons-as-shown.jpg` shows each icon as a phone cuts it, and `art/loading/as-shown` the loading page on a phone,
an unfolded phone and a tablet, by day and by night.

In the app since the same day: the icon on both phones (an iPhone also has the night and tinted ones, Android the
front, back and one-colour ones), the iPhone's start screen, Android's start colour, and the loading page. The
banner waits for the listing. `art/loading/as-shown/start-on-the-simulator.jpg` is the start as the simulator showed
it, by day and by night: the cube stays on the same pixels from the start screen into the loading page.

## Still to settle

- These are the first pictures not drawn in code, and `AGENTS.md` now says so. Under what terms the generator's
  pictures may be sold in an app has not been read: it should be, before release, and noted in `third_party`.
- A puzzle cube in these six colours is a common toy, but the best-known maker has defended its look in court in more
  than one country. Before release someone who knows trade marks should look at the icon and the banner.
- Android's part (the icon's layers and the start colour) is checked in the package, not seen on a phone yet.
