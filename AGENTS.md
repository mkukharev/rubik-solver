# Daisy Cube

A phone app (Unity) that teaches children of 7 to 10 to solve a Rubik's cube.

It is called Daisy Cube (Maxim, 21 Dec 2026), after the first thing a child makes on the cube, which is also on the
icon. Each language has a name of its own, not a translation (`app.name`: Blümchenwürfel, Cubo Florecita, Кубик-ромашка,
お花キューブ and so on), and the phone shows that name under the icon. The phones and shops know it as
`nz.co.redium.daisycube` (`Setup.Identifier`). It was "Cubewise" while it was being made, which others turned out to
use: that word is still in the code (the namespace, the `[Cubewise]` lines of the log, the fonts' names), where no
child sees it.

## What was decided (Maxim, 19 Dec 2026)

- **It's a teacher, not a solver.** A child who finishes it should solve a cube alone, without the app. A feature that
  solves for the child only belongs here if it teaches. The one exception is "Solve my cube"
  (Maxim, 22 Dec 2026): that is for making a cube whole again quickly, and gives the short way.
- Lessons on a 3D cube, plus help with the child's own cube, whose colours are tapped in. No camera for now.
- **iOS first**, then Android, from the one project.
- Free, with one purchase that opens the rest: lessons 1 to 3 are free; lessons 4 to 10 are paid, behind a parental
  gate. "Solve my cube", the help with the child's own cube, is free for everyone (Maxim, 21 Dec 2026). No ads,
  accounts, analytics or network use; progress stays on the device. The one way out of the app is the privacy policy,
  in the grown-ups' settings, which the phone's browser opens: Apple wants it to be found in the app too.
- **More than one cube** (Maxim, 21 Dec 2026): the 3x3 and the 2x2 now; a pyramid and a 4x4 may follow. Each is a course
  of its own (`Course`), as good as the 3x3's, with as many lessons as its method needs: never stretched or squeezed
  to ten. Each is bought on its own, and about a third of each is free (`Course.Free`: the 3x3's first three of ten,
  the 2x2's first two of six), its real cube's lesson besides. The child picks the cube on the home page; each keeps
  its own progress.
- The stack is mageholm's (the sibling project): Unity 6000.3.28f1, URP, uGUI and TextMeshPro built in code.

## How it teaches

Yellow stays on top throughout; eight stages (`Stage`), a handful of moves. The 2x2 is taught the way the 3x3's corners are,
with the same moves: one white corner down, the others beside it, the yellow corners into their places, then twisted
(`Teacher.Two.cs`). With no middles, the pieces already in say where a piece lives: a white corner goes beside the one
with its front colour, a yellow corner sits on the white corner with its two colours. Every stage's lesson
(`Lessons.Cards`) goes from watching to doing alone:

1. **Tell / Watch**: why this stage, and one piece done step by step, each step with its reason.
2. **Learn**: the move with arrows, then letters only, then by heart.
3. **Spot**: what to do when. A move known but not recognised is no use away from the app.
4. **Together**: the child turns, the coach says what's next.
5. **Alone**: three goes with no help. Help is always there, but a go with help doesn't count.

Every line that says what to do says why (Maxim, 21 Dec 2026): what the move is for, what it will do, how the child
can tell where a piece belongs. A child who only follows orders can't go on alone. And what a move does is shown, not
only said: a card about it makes the move on a cube where it's wanted, over and over, with the piece it's about lit
up (`Lessons.Moment`, `Lessons.Shown`; tested: what the card promises does happen). The coach says what it sees: a
corner that went in twisted and one that came back up get different lines (`Teacher`).

Finished lessons come back as warm-ups after 1, 3, 7, 16 and 35 days (`Progress.Due`).

A lesson finished before asks where to start (Maxim, 21 Dec 2026): from the start, the move, the questions, together,
alone or the mixed-up cube (`Lessons.Parts`), so its last go can be had again without everything before it. A lesson
not finished yet has no such choice: it goes on where it was left. Opened at its end and closed again, it isn't
practised, and its warm-up still comes when it was due (`Progress.Finish`).

The last lesson is the whole cube alone, five times over at least three days: only two a day count, and the last two have no
Undo (`Progress.WholeGoes`). Two in one sitting doesn't mean knowing it next week.

"Solve my cube" is for making a cube whole again quickly, not for showing what's learnt (Maxim, 22 Dec 2026): it's the
one place where the app solves and doesn't teach. It gives the short way (`Solver`): about nineteen turns for a 3x3,
twenty at most as far as it's been measured, eleven at most for a 2x2, a half turn counted as one; the way that's
taught takes well over a hundred. Each turn is shown with an arrow and no reason, a half turn as one turn made twice.
The app can't see a wrong turn on the child's own cube, and the short way has no stages to stop at: so "Looks
different" is always there, and at the end it asks whether the cube is solved. Only the squares that differ are
painted again, and a new short way goes on from there.

Once the lessons are done, a whole cube can be solved against the clock (`PlayPage.Timed`, from the certificate). The
clock starts with the first turn, and only a time made with no help can be the best (`Progress.Timed`).

Nobody is asked whether they have a cube (Maxim, 21 Dec 2026): the app is the same for every child, and what needs a
real cube is simply there for whoever has one. Everything is learnt without one. Every lesson that teaches a stage ends
with one more go from a cube mixed up all the way, which a lesson's own goes never are (`CardKind.Mixed`), and then says
to try it on a real cube too (`Lessons.Ending`). "My first real cube" (`Lessons.RealCube`) is for a cube in the hand:
holding it, turning it, looking round it and finding the way back with no Undo. It isn't one of the ten, comes straight
after the first on the home path (`Lessons.Path`), is always open, and is free. "Solve my cube" is on the home page and
open for everyone, paid or not.

## Where things are

- `unity/Assets/Scripts/Cube`: plain C#, no Unity. `Puzzle` (a cube's shape, by its size: where each sticker is and where
  a turn takes it), `CubeState`, `Course` (a cube's lessons), `Teacher` (solves the way it's taught), `Solver` (solves in few turns, for
  "Solve my cube" only), `Coach` (a hint
  from anywhere, whatever the child did), `Checker` (a painted cube that can't be), `Quiz`, `Lessons`, and `Progress`
  (a child's settings, and a `Learning` a course). What's the 2x2's own is in the `.Two.cs` files beside them; its
  lines of text are named with `two` after their first word (`lesson.two.3`, `Course.Key`).
- `unity/Assets/Scripts/App`: the Unity side. `CubeView` draws and is touched; `CubePage` is what every page with a cube
  shares; `LessonPage`, `RealPage`, `PlayPage`, `HomePage`, `GrownPage`, `LookPage`, `DonePage` (the certificate), `WhoPage`.
- `Shop` sells each course's lessons (`nz.co.redium.daisycube.three`, `.two`), straight from Apple's shop
  (`Plugins/iOS/Shop.swift`, StoreKit 2) and Google Play (`Plugins/Android/Shop.java`, Play Billing), with no
  package in between that could send anything elsewhere; the shop checks its own purchases on the phone. What the
  account bought opens again by itself at every start, and "I bought it before" asks the shop again. It can be many
  seconds before the shop's own sheet comes, so the page says it's being asked, with dots in place of the keys
  (`GrownPage.Offer`). Prices are asked for each time that page is shown, never while something is being bought. After the app was put on again
  a purchase was once not found and Apple's own restore failed (TestFlight, 23 Dec 2026), though buying it again gave it
  back for free, which is Apple's rule and Google's. So when the shop can't say, the page has one key, "Get it back",
  which buys, and says that the shop shows a price first (`GrownPage.Offer`). Apple is asked to restore once only: every
  asking can want the password again. Nothing waits for ever. In TestFlight the page also shows what Apple's program said. Run from Xcode,
  the app sells from `store/Daisy Cube.storekit` at made-up prices (tried: buying, cancelling, Ask to Buy, finding a
  purchase again with nothing saved). A development build whose shop sells nothing still opens a course for free.
- `Save` keeps progress, one file a child. `Family` is who plays on the device: up to six children, each a number and
  a colour of the cube, never a name. Another child is added in the grown-ups' settings; what was paid for opens that
  course's lessons for all of them. A save from before there were courses is read as the 3x3's.
- `unity/Assets/Resources/Text/en.txt`: every line the app says. Another language is another file beside it with the
  same names (tested), picked by the phone's language (`Words`); English lies underneath. Nothing the app says is in
  the code: months, the voice's language, how a setting is written and why the phone asks about photos are lines too.
  A colour's name can take another form inside a line (`{0:form}` and `colour.green.form`). A development build with
  a file called `long` in its documents folder says every line half as long again.
- There are ten more languages beside English: de, es, fr, it, pt (Brazil's), ru, ja, ko, zh-Hans and zh-Hant. All
  are drafts (20 Dec 2026) that no native speaker has read yet; a teacher of that age should, before one ships. Each
  has its own pet names for Righty and Lefty and its own words for the pieces, the same all through; what was chosen
  and which lines to look at first is in `reports/Translation notes.md`. The 2x2's own lines (the last part of
  each file) followed on 22 Dec 2026, with the same words. On 25 Dec 2026 a second Claude, told nothing of the first,
  compared every line with the English, and what held up was mended (the notes say what).
- The app's font writes Latin and Cyrillic letters. Chinese, Japanese and Korean each have a font of their own in the
  app (`Alphabet`, `Letters`): Noto Sans, cut to the letters that language's text uses, so a translation that gains a
  letter needs `scripts/fonts.py` run again (tested). The phone's own font isn't used: an iPhone's Chinese one can't
  be drawn by anything but Apple's programs. Greek, Arabic, Hebrew, Hindi and Thai can't be written at all yet.
- `unity/Assets/Editor/Setup.cs`: makes the scene, materials, fonts and icon, and builds. It also keeps the engine from
  starting the phone's motion sensors (`Setup.Still`), which nothing here reads: on a Mac they took nearly two cores.
  `Setup.Manners` is what an Android phone is told: Google's shop library brings a part that sends Google a log, and the leave
  to use the network; a family's build has neither. A child's progress stays out of Google's cloud backup, and goes along
  only straight from an old phone to a new one.
- `store`: what the App Store and Google Play ask for: the texts in every language (`store/text`), the privacy policy,
  the proposed answers to the shops' forms and what is still missing (`store/README.md`). The pictures are made, not
  kept.
- `art`: the pictures that aren't drawn in code: the icon, the first moment and the shops' banner. One cube made
  with a picture generator (`art/cube`, 21 Dec 2026), everything else put together from it by `art/make.py`, which
  also writes the app's copies (`Assets/Icon`, `Resources/Art`). How, and the prompts: `reports/Picture prompts.md`.
- The first moment: the phone's own start screen has the cube on the page's colour, by day or night as the phone is
  (an iPhone's is written by `Setup.Start`; Android's colour by `Setup.First`), and `App.Loading` then has the same
  cube at the same place for a second while the light and the name come up. `First.mm` keeps an iPhone's start screen
  up until the app has drawn once, or there is a black second in between. Self-play and the tour skip the loading page.

Everything drawn while the app is used is made in code (`Shapes`, `CubeMeshes`, the shaders in `Resources/Shaders`); only
the icon and the first moment are pictures (`art`). The sounds are files (`Resources/Sounds`), made since 26 Dec 2026 with
the Codex CLI's Sound tool: `art/sound/sounds.py` has the briefs, cuts and tunes the takes (`art/sound/kept`), and has
Codex's hearing model mark them against another set without knowing which is which. All of one family: a marimba on one
five-note scale (C D E G A), up for good, two low notes going gently down for "not that one", never a buzzer. The one
voice is the phone's own (`Speak`): the loudspeaker on a line reads it out, and "Read to me" reads every line. Nothing
is recorded and nothing is sent. An iPhone in Silent Mode plays the sounds and the voice too (Maxim, 26 Dec 2026, who had
taken the silence for a fault): `Aloud.mm`. The engine's own kind of sound is muted then, and it goes back to that after
every phone call, so it's set again each time. The settings' own switch still turns the sounds off. The iOS simulator
can't tell: the engine's build for it has no sound at all. The font is
Nunito, a semibold and an extra bold cut from its one file (`scripts/fonts.py`, from `third_party/fonts`, under the Open
Font License). Noto Sans is under the same licence; its four big files (`third_party/fonts/noto`, 50 MB) aren't kept
with the project, and the script fetches one that's missing.

## How it looks and feels

Why it's so is in `reports/Modern kids app design 2027.md`.

- `Ui` has the pieces: warm paper running into pale aqua behind, ink for words, white cards (`Sheet`) for what's read, keys
  with an edge they sink onto (`Button`) for what's done, rounds and bars of frosted glass (`Round`, a glass `Sheet`) only
  for getting about. One pink key a page.
- The cube is a toy under studio lamps (`Toy.shader`): its colours stay true, the shine and its shadow make it a thing.
- Things move on springs (`Motion`), and a finger feels what it did (`Feel`): a key, a side clicking home. A mistake is
  never felt. With the phone's "reduce motion" on, nothing travels or bounces.
- A page nobody touches is drawn 30 times a second, not 60 or 120: only slow things move on it, about a dot at a time.
  Whatever moves faster says so in every frame it does (`Motion.Quick`; anything on a spring does by itself), and a
  finger brings every frame back at once. Something new that moves fast and doesn't say so looks like a slideshow.
  Not on Android, where every frame is drawn: leaving some out made the app stand still for seconds on a 120 Hz phone
  (Maxim's Samsung, 24 Dec 2026), which an emulator at its usual 60 Hz never showed. Try Android at 120 Hz
  (`emulator -vsync-rate 120`, and `min_refresh_rate` 120 in the phone's system settings) and in a hand.
- A list is a `Scroller`, not the engine's own `ScrollRect`: under a finger they're the same, but a wheel or a trackpad
  (an iPad's, or a Mac's running the iPad's app) makes the engine's jump, and this one glide.
- A turn the child is to make with their own finger is shown by a finger: it presses where to press and slides the way to
  slide, and the line it leaves is the arrow (`CubeView.Arrow`, `Turn.Slide`). A finger doing the same nearby is enough.
  Where the turn is made on a real cube (`CubeView.Finger` off), an arrow goes round the side as before.
- The whole cube is turned by dragging on the ground beside it, or by pushing its middle row sideways (`Turn.Pushed`):
  that row never turns alone, and a child pushing it means the cube. How far a finger must go is measured against the
  cube's picture, never the screen (`CubeView.Span`), and the ground in front stays in the picture on any screen
  (`CubeView.Ground`): a wide phone, an unfolded one and a tablet are where this went wrong.
- Home is one path of lessons, with the next thing to do at the bottom, where a thumb is. A lesson that can't be had yet
  says which one comes first when it's tapped (`HomePage.First`): a key that does nothing looks broken.
- "Back" goes one step, to what was there before, never further (Maxim, 23 Dec 2026): from a page of the settings to the
  settings, from a finished lesson's part to the choice of parts, from solving to the painted cube. A page that shows one
  thing after another sets `Page.Up` as it goes. There's one way back on a page, the arrow at the top; the card or the
  turn before has a sign of its own (`Shapes.Before`), and taking a turn back another (the round arrow). Android's own
  "back" does what the arrow does, with one swipe (tried on an emulator, 24 Dec 2026).
- A key that does nothing just now is faint (`Pressable.Off`), and what can't be taken back is asked first.
- Paper is thrown for a go won alone (a handful) and a lesson finished (the page). Never pink.
- The certificate can be kept as a picture with the phone's photos (`Keep`): the app only ever adds there. The first
  time the phone asks, which is a grown-up's to answer, so that time the sum comes first (`App.Photos`).
- On Android the clock and the phone's own bar stay in sight (`Bars.java`), as on an iPhone: with them hidden, "back" took
  two swipes and a new phone began with a card of its own.
- A phone is held upright. A tablet turns every way, and its window can be pulled to any shape (`App.Fit`): the same page
  gets larger or smaller, and nothing a child was in the middle of is lost. In a window that isn't the whole screen the
  page begins below the window's own three buttons (`Feel.Buttons`), which would otherwise lie over "back".
- On the home path a lock is only on what a grown-up opens; a lesson not reached yet shows its number, faint.
- The grown-ups' settings have "Helping your child" (`guide.*` in the text): which cube to get, how to help, what a
  cube that can't be solved means.
- "My look" (`LookPage`, the palette on the home page) is the child's own: the cube black, white or with no stickers, a
  sign on each colour for a child who can't tell some of them apart, day or night (as the phone is, unless chosen), the
  colour behind, quick or gentle turns, every line read out, and a left hand for the finger that shows. Nothing there costs anything, so it needs no grown-up. `Ui.Dress` puts the
  colours on; a page takes its colours from `Ui` as it's built, never a colour of its own.

## Commands

- `scripts/test.sh [word]`: the tests of everything in `Scripts/Cube` and of the text; seconds, no Unity.
- `scripts/selfplay.sh <simulator's id> [two] [first last [shape]]`: installs the build and plays the lessons itself
  (the 2x2's with `two`);
  a change to how the cube is touched is run on a tall phone's shape, a wide one's (1248x1972) and a tablet's
  (2448x1848, 1640x2360).
- `scripts/ios.sh`: builds for the iPhone simulator, into `build/derived/Build/Products/Debug-iphonesimulator`. It seals
  the app's files with a signature for nobody: a simulator shows black in place of an unsealed app's start screen.
- `CUBEWISE_TEAM=<team id> scripts/iphone.sh <phone's id>`: puts a test build on a paired iPhone, over the air too,
  signed with what the Mac already has.
- `CUBEWISE_TEAM=<team id> scripts/release.sh`: builds the app as a family gets it and checks it; nothing leaves the
  Mac. With `upload` after it, and `CUBEWISE_KEY` and `CUBEWISE_ISSUER`, it goes to App Store Connect for TestFlight:
  only what's committed is sent, and only when Maxim has said so. Each upload with a change in it has a version of its own
  (Maxim, 23 Dec 2026), three numbers as is usual: the last for fixes, the middle one for something new, the first for a
  big change; and the next build number (both in `Setup.Player`). The App Store's draft has to have the same version.
- `scripts/android.sh`: builds the Android app as a family gets it (`build/release/daisycube.aab`, and an `.apk` of it to
  try) and checks it: what it asks leave for, above all. Nothing leaves the Mac. With `upload` after
  it, it goes to Play's internal testing: only what's committed, and only when Maxim has said so. It's signed and sent with
  Receptioner's keys: both are in Redium's one Play account (Maxim, 24 Dec 2026).
- `scripts/unity.sh All | BuildSimulator | BuildIphone | BuildAndroid | BuildAndroidRelease`: one Unity command.
- `scripts/shots.sh <simulator's id> phone 1320x2868` and `... tablet -`: takes the shops' pictures of the app, seven
  pages in each language, on an iPad simulator. `python3 store/check.py` checks the shops' texts against what they
  allow and writes them out for uploading; `python3 store/make.py` puts each picture on a page with its caption.
- `scripts/language.sh <simulator's id> de [two]`: shows every page and plays every lesson in that language (the
  2x2's with `two`), and prints the labels whose words don't fit ("tight"). English prints a few that are meant to
  run over: compare with those.

A development build that finds a file called `auto` in its documents folder plays every lesson itself, with the right
answers, and logs `[Cubewise]` lines: a quick check that nothing gets stuck. It turns the cube as a finger does, pressing
and sliding where the app shows (`CubeView.Touch`), and logs a `finger` line where that made no turn or a fingertip had
no room. With a file called `tour` instead it shows every other page for a moment. A file called `show` holding a page's name
(`home`, `look`, `real`, `done`, `lesson 3`, and after that how many pink keys to press by itself) opens straight at it. A file called `shape` holding a
screen's size (`1248x1972`) shows the app as that screen would. It is not the phone: what the simulator can't show
(a real finger, a real screen) is only known once it's been in a hand.

## Rules

- **Pictures, sounds and voices are made with the Codex CLI** (Maxim, 26 Dec 2026), whenever the app needs them, and are
  **as realistic as possible**: a picture with real materials and light, a sound like a recording of a real object, a
  voice like a person speaking. Pictures: its image generation (`reports/Picture prompts.md`). Sounds:
  `art/sound/sounds.py`. A voice: the same Sound tool; none is made yet, the phone's own reads the lines.
- Names are whole words, as in mageholm.
- A rule of the cube or of teaching goes in `Scripts/Cube` with a test. Randomness and the day are passed in.
- Lines are short, say one thing, and never tell a child off. "One thing" is meant strictly (Maxim, 21 Dec 2026): a line that is
  correct but takes working out ("this one's other two match the two middles beside it") is wrong. Name the thing, name
  its colours, and say the next thing on the next card; a card lights exactly what its line names (`Lessons.Lit`).
- Pink always and only means "do this".
- The app never says "Rubik's": it's someone's trade mark. It says "the cube" (tested).
- A child never sees a price or a sum unasked: something shut leads to "ask a grown-up" first.
