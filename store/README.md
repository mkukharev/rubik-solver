# The shops' files

What the App Store and Google Play ask for, ready to be put in. Written 21 Dec 2026. Nothing has been sent to either
shop; nothing here needed a picture generator.

## What is here

| | Where | Made by |
| --- | --- | --- |
| The texts, one file a language | `text/<language>.txt` | by hand (English), then translated: drafts, unread by a native speaker |
| The same texts as the upload tools want them (fastlane's layout) | `apple/<locale>/*.txt`, `google/<locale>/*.txt` | `python3 store/check.py`, which also checks every length |
| The app's own pictures, seven in each language, as a phone and as a tablet | `shots/<language>/` | `scripts/shots.sh` on a simulator |
| The shops' pictures: each of those on a page with its caption | `pictures/apple/<locale>/`, `pictures/google/<locale>/` | `python3 store/make.py` |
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
- **Uses encryption**: no (the app makes no network connection).
- **Advertising identifier**: not used.
- **Sign-in for review**: none needed. Notes for the reviewer: the grown-ups' page is behind a sum; each cube's
  lessons are opened by its own in-app purchase, chosen with the cube on the home page; "Keep a picture" on the
  certificate is the only thing that asks a permission (to add to Photos).
- **In-app purchases**: two, both non-consumable, one a cube: "All the 3×3 lessons" (lessons 4 to 10) and "All the
  2×2 lessons" (lessons 3 to 6). Each needs its own name, description and price in each language, and a picture of
  the page that sells it (the grown-ups' page, `unlock.title` and `unlock.two.title`).

## Proposed answers: Google Play

- **Category**: Education. Tags: puzzle, kids.
- **Target audience**: ages 6 to 8 and 9 to 12. That puts the app under the Families policy: no ads (there are none),
  a privacy policy, and content fit for children.
- **Ads**: no.
- **Content rating questionnaire**: every question "No". Expect "Everyone" / PEGI 3.
- **Data safety**: no data collected, no data shared. (A purchase is handled by Google, not by the app.)
- **App access**: all of it is reachable with no sign-in; the 3×3's lessons 4 to 10 and the 2×2's 3 to 6 need a
  purchase each.
- **Government, financial, health, news**: none of these.

## Not ready, and what only you can do

- **The purchases aren't built.** The texts say one purchase a cube opens the rest of its lessons; today a test
  build opens them for free and a release build can't sell them. Each needs a product in App Store Connect and in
  Play Console, and the app needs Unity's purchasing package.
- **No release build exists.** The pictures were taken from a development build (they show nothing that a release
  build wouldn't). Android has no signing key or bundle yet.
- **The Android test build asks for internet access.** Unity adds that to development builds for its own debugger.
  A release build must be checked to have no such permission, or "works with no internet" and "collects nothing"
  will be doubted by Google's own scan.
- **The app's pages aren't live yet.** Redium's new site has them at fixed addresses (22 Dec 2026), but it isn't
  deployed: open each before submitting. Privacy: https://redium.co.nz/daisycube/privacy/ (`privacy.md`, the same
  words). Support: https://redium.co.nz/daisycube/support/. About the app: https://redium.co.nz/daisycube/. Terms:
  https://redium.co.nz/daisycube/terms/, a draft nobody has reviewed: until it is, Apple's standard licence is the
  one to use. The support email for both shops is support@redium.co.nz; check the mailbox exists. The policy names
  the company and the country only, no postal address: if a shop asks for one, that's a choice to make then.
- **A native speaker should read each language's text** before it goes up: these are the first words a parent in
  that country sees. The translators' doubts are in `reports/Translation notes.md`.
- **Trade marks**: the name was searched for in both shops, not in the trade mark registers. The icon and banner show
  a cube in the classic six colours: someone who knows trade marks should see them.
- **The developer accounts**, the tax and banking forms, and pressing "submit" are yours.
