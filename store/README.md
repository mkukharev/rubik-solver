# The shops' files

What the App Store and Google Play ask for, ready to be put in. Written 21 Dec 2026; nothing here needed a picture
generator. On 22 and 23 Dec 2026 the App Store's draft (version 1.0 then, 1.0.5 since 25 Dec) was filled in with the texts and pictures in all
eleven languages, and both purchases with their names. Apple's 1.0.3 was submitted (Maxim, 24 Dec 2026)
and taken out of review again on 25 Dec for 1.0.5, which went in with both purchases the same day and comes out by itself once approved. Google
has the bundle in internal testing, and the texts and pictures in all eleven languages (24 Dec 2026); nothing is public. Both
purchases are there too, switched on, at US$2.99 and NZ$4.99.

## What is here

| | Where | Made by |
| --- | --- | --- |
| The texts, one file a language | `text/<language>.txt` | by hand (English), then translated: drafts, unread by a native speaker |
| The same texts as the upload tools want them (fastlane's layout) | `apple/<locale>/*.txt`, `google/<locale>/*.txt` | `python3 store/check.py`, which also checks every length |
| The app's own pictures, seven in each language, as a phone and as a tablet | `shots/<language>/` | `scripts/shots.sh` on a simulator |
| The shops' pictures: each of those on a page with its caption | `pictures/apple/<locale>/`, `pictures/google/<locale>/` | `python3 store/make.py` |
| What iOS 27 shows of the app: the header of its page (3840 x 1646, one for every language) and, in each language, the picture in the search results (3840 x 2560) | `pictures/apple/header.png`, `pictures/apple/<locale>/search.jpg` | `store/make.py`, from `art` and the second of the app's own pictures |
| Google's icon (512) and, in each language, its banner (1024 x 500) | `pictures/google-icon.png`, `pictures/google/<locale>/banner.png` | `store/make.py`, from `art` |
| A sheet of each language's pictures, to look them over | `pictures/sheets/<language>.jpg` | `store/make.py` |
| The privacy policy | `privacy.md` | by hand; it needs an address on the web |

The pictures (`shots`, `pictures`: 180 MB) are not kept with the project: they are made again by the commands below.
A caption may mark with `|` where it may break into two lines (Japanese does, having no spaces).

A text changed: `python3 store/check.py`, then `python3 store/make.py` if a caption or the name changed. The app
changed: `scripts/ios.sh`, `scripts/shots.sh <simulator> phone 1320x2868`, `scripts/shots.sh <simulator> tablet -`
(on an iPad simulator; it shows a phone's shape nearly as large as a phone does), then `store/make.py`.

## Which text goes where

| In `text/<language>.txt` | App Store | Google Play | Most letters |
| --- | --- | --- | --- |
| `name` | Name | | 30 |
| `subtitle` | Subtitle | | 30 |
| `title` | | App name | 30 |
| `promo` | Promotional text | | 170 |
| `short` | | Short description | 80 |
| `keywords` | Keywords | | 100 |
| `description` | Description | Full description | 4000 |
| `notes` | What's New | Release notes | |
| `captions` | on the pictures | on the pictures | |
| `three`, `two` | each cube's purchase: its display name | | 30 |
| `three about`, `two about` | and its description | | 45 |

`name` is the app's own name in that language (`app.name` in the app's text); the check fails if they differ.

## The pictures

Seven, in this order, the same in every language:

1. The home page: the path of lessons.
2. A lesson asking the child to do as the finger does.
3. A card that explains: how a corner's colours say where it lives.
4. "Solve my cube": a real cube's colours being tapped in.
5. The certificate.
6. The 2×2's home page, with the switch between the two cubes.
7. "My look", in the night colours.

Besides these, Apple has had a header and a search picture since iOS 27 ("creative assets"; optional, one of each a
language, an image or a film). A phone or tablet may cut off all but the middle, so `store/make.py` keeps the cube and
the words inside the part Apple calls safe (`header_safe`, `search_safe`). No price, no award, no web address on them.
With a search picture, the search shows it in place of the first three pictures. Both are in
the draft in every language since 24 Dec 2026.

| Shop | Size | Why this size |
| --- | --- | --- |
| Apple, iPhone | 1320 x 2868 | the 6.9 inch size; Apple makes the smaller ones from it |
| Apple, iPad | 2064 x 2752 | the 13 inch size; needed because the app runs on an iPad |
| Google, phone | 1080 x 1920 | Google takes nothing taller than twice its width |
| Google, tablet | 1600 x 2560 | for both the 7 and the 10 inch places |

The pictures show the app as it is: no page was drawn or made up, and the captions say only what the app does.

## Proposed answers: App Store

To be checked against the form as it is on the day; these follow from what the app does.

- **Category**: Education. Second: Games, Puzzle.
- **Made for Kids**: yes, if you want the Kids category. Age band: 6 to 8 or 9 to 11 (the app is for 7 to 10; one has
  to be chosen, and it can't be changed after release). Being in the Kids category forbids third-party ads and
  analytics (there are none) and needs a parental gate before a purchase (there is one) and a privacy policy.
- **Age rating**: every question "None" or "No" (no violence, no chat, no web access, no gambling, no user content,
  no contests). That gives the lowest rating.
- **App privacy ("nutrition label")**: "Data Not Collected".
- **Uses encryption**: only the phone's own, in talking to Apple's shop, which is exempt. The build says so itself
  (`ITSAppUsesNonExemptEncryption`), so it isn't asked at each upload.
- **Advertising identifier**: not used.
- **Sign-in for review**: none needed. Notes for the reviewer: the grown-ups' page is behind a sum; each cube's
  lessons are opened by its own in-app purchase, chosen with the cube on the home page; "Keep a picture" on the
  certificate is the only thing that asks a permission (to add to Photos), and it's behind the same sum.
- **In-app purchases**: two, both non-consumable, one a cube, with these product IDs (the app asks for exactly these,
  `Shop.Id`): `nz.co.redium.daisycube.three`, "All the 3×3 lessons" (lessons 4 to 10), and
  `nz.co.redium.daisycube.two`, "All the 2×2 lessons" (lessons 3 to 6). Family Sharing on: one purchase for the
  family's children, as on the device. Each needs its own name, description and price in each language, and a picture
  of the page that sells it (the grown-ups' page, `unlock.title` and `unlock.two.title`). The first ones have to be
  submitted together with a version of the app. "I bought it before" is the restore Apple asks for.

## Proposed answers: Google Play

- **Category**: Education. Tags: puzzle, kids.
- **Target audience**: ages 6 to 8 and 9 to 12. That puts the app under the Families policy: no ads (there are none),
  a privacy policy, and content fit for children.
- **Ads**: no.
- **Content rating questionnaire**: every question "No", but "Yes" if it asks whether digital things can be bought. Expect
  "Everyone" / PEGI 3.
- **Data safety**: no data collected, no data shared. (A purchase is handled by Google, not by the app; the app has no leave
  to use the network, and is left out of Google's cloud backup.)
- **In-app products**: the same two, with the same IDs, as one-time products. Play lets them be made only once a
  bundle that uses billing has been uploaded (to internal testing is enough).
- **App access**: all of it is reachable with no sign-in; the 3×3's lessons 4 to 10 and the 2×2's 3 to 6 need a
  purchase each.
- **Government, financial, health, news**: none of these.

## Not ready, and what only you can do

- **The purchases are built, but nothing has been bought from the real shops yet.** The app asks Apple's shop (`Shop.swift`, StoreKit 2)
  and Google Play (`Shop.java`, Play Billing) itself, with no package in between that could send anything elsewhere.
  Run from Xcode, it sells from `Daisy Cube.storekit` at made-up prices, which is how buying was tried. Apple's shop has
  both products ready to submit, and already gives the app their real prices (23 Dec 2026, on a simulator). To buy one
  there it needs a Sandbox tester on the iPhone, and Google's shop a license tester. A test build
  whose shop has nothing to sell still opens a course for free, "(test)" on the key; a release build never does.
- **Apple has eight builds**, five sent on 23 Dec 2026, 1.0.5 (6) on 25 Dec, and two on 26 Dec: 1.0.6 (7), the recorded
  sounds, and 1.0.7 (8), heard in Silent Mode too. All with `scripts/release.sh upload` and all in TestFlight, where Maxim is
  the one tester: 1.0 (1), 1.0 (2), 1.0.1 (3), 1.0.2 (4), 1.0.3 (5), 1.0.5 (6), 1.0.6 (7) and 1.0.7 (8); 1.0.4 was
  Android's alone. The draft in App Store Connect is version 1.0.5 with build 6. Both shops' pages have had the
  wording mended on 25 Dec since that day, and were compared with these files: texts and pictures the same in all eleven
  languages. The pictures were taken from a development build (they show nothing that a release build wouldn't).
- **Android's bundle is made by `scripts/android.sh`** (25 Dec 2026: 1.0.5, Google's number 3), and tried on an Android 15
  phone in the emulator. 1.0.3 (number 1) was on Maxim's Samsung from internal testing, 24 Dec 2026: buying worked, but
  the app stood still for seconds at a time. Frames were left out on a page nobody touches, and at 120 Hz Android left out
  hundreds (`Motion.Rest`); the emulator, at 60 Hz, had hardly shown it. In 1.0.4 every frame is drawn on Android: in the
  emulator at 120 Hz the longest wait went from 5.4 seconds to a fiftieth of one. On the Samsung it's smooth (Maxim, 24 Dec 2026). It's signed with
  Receptioner's upload key: Daisy Cube goes into the same Play account, Redium's (Maxim, 24 Dec 2026). The release account
  (`~/receptioner-google-play-releaser.json`) may release to the testing tracks and change the store page. Numbers 1 and 2 were
  sent on 24 Dec 2026 and 3 (the translations mended) on 25 Dec, so the next bundle needs `bundleVersionCode` 4 (`Setup.Player`).
- **Restoring fails in TestFlight** (Maxim's iPhone, 1.0.2): after the password, Apple's `AppStore.sync` says `noAccount`,
  though the same account then buys and is told "already been bought, restored for free". Why isn't known. Others have
  found purchases missing in the released shop too, so "Get it back" (1.0.3) matters there as well.
- **What TestFlight shows differently** (seen on Maxim's iPhone, 23 Dec 2026): the app's key said $2.99, the US price,
  and Apple's sheet $4.99, New Zealand's for the same purchase. Others report the same of TestFlight and say the
  released app isn't so; Apple hasn't said. Look at the price on the key once the app is out. Apple's sheet also
  had an empty square for the icon: version 1.0 had no build put to it then, which others found to be why. It has one
  since build 2, and the square was still empty in 1.0.2: so that wasn't why, or not all of it.
- **The Android app asks for no internet access.** Google's own shop library brings that leave along, to send Google a log of
  how the library did; both are taken out of the release build (`Setup.Manners`), and `scripts/android.sh` fails if they come
  back, say with a newer library. The test build still asks: Unity's debugger wants it.
- **The app's pages are live** (looked at on 22 Dec 2026), in English only. Privacy: https://redium.co.nz/daisycube/privacy/ (`privacy.md`, the same
  words). Support: https://redium.co.nz/daisycube/support/. About the app: https://redium.co.nz/daisycube/. Terms:
  https://redium.co.nz/daisycube/terms/, a draft nobody has reviewed: until it is, Apple's standard licence is the
  one to use. The support email for both shops is support@redium.co.nz; check the mailbox exists. The policy names
  the company and the country only, no postal address: if a shop asks for one, that's a choice to make then.
- **A native speaker should read each language's text** before it goes up: these are the first words a parent in
  that country sees. The translators' doubts are in `reports/Translation notes.md`.
- **Trade marks**: the name was searched for in both shops, not in the trade mark registers. The icon and banner show
  a cube in the classic six colours: someone who knows trade marks should see them.
- **The developer accounts**, the tax and banking forms, and pressing "submit" are yours.

## By hand, in order

Google's steps one by one, to tick off: `Google Play steps.md`.

1. Decide the two prices, and Apple's Kids age band (6 to 8 or 9 to 11; it can't be changed after release).
2. Apple: the developer membership in Redium Limited's name (needs a D-U-N-S number). Business: accept the Paid Apps
   Agreement, add the bank account, fill in the tax form (W-8BEN-E: a New Zealand corporation, no US staff or
   assets). Until this is done, purchases can't be tried even in Sandbox.
3. Apple: register the bundle ID `nz.co.redium.daisycube`; make the app (Daisy Cube, English first); make the two
   non-consumable purchases above with Family Sharing on, each with its price, texts in every language, a picture of
   the page that sells it and a note for the reviewer; make a Sandbox tester and sign in with it on the test iPhone.
4. Apple: the forms (privacy "Data Not Collected", age rating, Education and Kids, free, the countries); upload a
   build; TestFlight; submit the version with both purchases.
5. Google: Redium's account is there already, with Receptioner in it (Maxim, 24 Dec 2026); a payments profile with bank and
   tax if it has none, the app `nz.co.redium.daisycube` with Play App Signing, the release account allowed to release it, the first bundle (`build/release/daisycube.aab`) in internal testing, then the two products with the same IDs and
   prices, and license testers. The texts are in `store/google/<locale>` (the title, the short and the full description,
   what's new), the pictures in `store/pictures/google/<locale>`, the icon in `store/pictures/google-icon.png`.
6. Google: the forms (Data safety: nothing collected or shared; Target audience: children, so the Families policy;
   content rating; no ads).
7. Both: redium.co.nz live with the app's pages, support@redium.co.nz open, the terms read; a native speaker for each
   language; a trade mark check of the name and the icon.
