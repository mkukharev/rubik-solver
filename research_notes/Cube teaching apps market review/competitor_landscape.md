# Competitive landscape: mobile apps that teach or solve the Rubik's cube (as of 20 December 2026)

**How these notes were made (read first).** All store data was pulled on 20 Dec 2026 from the US storefronts.
- iOS figures (rating, rating count, release date, last update, genre, age rating) come from Apple's public iTunes Search/Lookup API (27 search terms, 355 apps returned, 158 cube-related) and, for about 25 apps, from the App Store listing page itself (in-app purchases, privacy label, What's New).
- Android figures (installs band, rating, review count, "Updated on", ads flag, IAP range, content rating, data-safety summary) were parsed by script from the raw HTML of 224 Google Play listing pages found through 22 Play searches. "IAP range" is Play's "$x - $y per item" string and is given only where it sat in the app's own data block.
- Nothing was installed or used. Everything about how an app teaches is the developer's own store description unless a review is quoted. Treat it as a claim.
- App Store pages often show dates without a year; where the year is missing it is 2026 unless stated.
- "Stale" below means no update for 12 months or more.

## 1. Which apps exist?

### Takeaway
The category is two very different things: a handful of old, huge "scan it and I'll solve it" apps (Cube Solver by LOLAGRE at 100M+ Android installs, ASolver, CubeX, 21Moves) and, new in the second half of 2026, a flood of tiny "a teacher, not a solver" apps with almost no ratings (Cubi, 1Cube, Wurfel, several apps called Cube Coach / Cube Buddy / Cube Mentor / Cube Tutor). The official Rubik's teaching app is gone from the US App Store, and J Perm and CubeSkills have no apps of their own that I could find.

### Cited Findings

**A. Mass-market solvers (solve first; "learn" is a side tab)**
- Cube Solver / Cube Solver 3D (LOLAGRE; Android package still `com.jeffprod.cubesolver`): Android 100M+ installs, 4.8 from 1.72M reviews, updated Dec 16 2026; iOS 4.81 from 276,902 ratings, v5.2.0 updated Dec 14 2026 — [Play](https://play.google.com/store/apps/details?id=com.jeffprod.cubesolver&hl=en_US&gl=US); [App Store](https://apps.apple.com/us/app/id1673039373)
- ASolver>I'll solve your puzzle (B-Nice Soft): Android 10M+, 4.5 from 1.56M reviews, last updated Oct 1 2025 (stale); iOS 4.68 from 280,890 ratings, last update 10/05/2025 (stale) — [Play](https://play.google.com/store/apps/details?id=ru.bnice.asolver&hl=en_US&gl=US); [App Store](https://apps.apple.com/us/app/id1505663005)
- CubeX - Solver, Timer, 3D Cube (now listed under "Pipi Chick Studio"; Android only): 10M+, 4.6 from 366K reviews, updated Oct 30 2026 — [Play](https://play.google.com/store/apps/details?id=diozz.cubex&hl=en_US&gl=US)
- 21Moves | Cube Puzzle Solver (Opitas Inc.): iOS 4.72 from 60,634 ratings, last update 01/14/2025 (stale, 23 months) — [App Store](https://apps.apple.com/us/app/id1533263247)
- SolveX Cube - Solve any Cube (iOS seller Dai Nguyen; Android developer DotFinger Games): iOS 4.21 from 55,400 ratings, updated Dec 18 2026; Android 10K+, 3.9 from 77 reviews — [App Store](https://apps.apple.com/us/app/id1604603007); [Play](https://play.google.com/store/apps/details?id=com.cube.solver&hl=en_US&gl=US)
- Rubix Cube Solver (Felipe Braunger Valio; iOS, on the store since 2014): 4.45 from 52,921 ratings, last update 10/24/2025 (stale, 14 months) — [App Store](https://apps.apple.com/us/app/id784085951)
- Magic Cube Puzzle 3D (Qurai Software FZCO): Android 10M+, 4.6 from 256K reviews, updated Aug 25 2026; iOS 4.66 from 45,322 ratings — [Play](https://play.google.com/store/apps/details?id=com.maximko.cuber&hl=en_US&gl=US); [App Store](https://apps.apple.com/us/app/id911550133)
- Cube Cipher - Cube Solver (DOSA Apps): Android 10M+, 4.4 from 118K reviews, updated Jun 22 2026 — [Play](https://play.google.com/store/apps/details?id=com.aseemsalim.cubecipher&hl=en_US&gl=US)
- Cubik's - Solver, Simulator (Manoj Bhatt, described as free and open source): Android 10M+, 4.3 from 17.2K reviews, updated Jul 28 2026 — [Play](https://play.google.com/store/apps/details?id=com.manojbhatt.cubiks&hl=en_US&gl=US)
- Cube Solver - Magic Cube 3D / CubeSolver AI (Delta Software): Android 10M+, 4.3 from 86.6K reviews; iOS 4.45 from 7,643 ratings and an age rating of 17+ — [Play](https://play.google.com/store/apps/details?id=cn.com.delta.cube.solver&hl=en_US&gl=US); [App Store](https://apps.apple.com/us/app/id6446157329)
- Magic Cube: Cube Puzzle Solver (Leszek Koltunski): Android 5M+, 4.5 from 18.5K reviews, updated Nov 14 2026, no ads flag — [Play](https://play.google.com/store/apps/details?id=org.distorted.magic&hl=en_US&gl=US)
- Other Android solvers at 5M+: Easy Cube - 3D Cube Solver (4.3, 13.5K reviews), Cube Solver Scanner: 3x3 Cube (Pipi Chick Studio, 4.4, 15.7K), Rubik's Cube Solver (JedyApps, 4.0, 7.54K), Cube Solver - Magicube (Kofiro, 3.0, 452) — [Easy Cube](https://play.google.com/store/apps/details?id=ai.cubesolver3d.scanner.cubetimer.magic.cube.game&hl=en_US&gl=US); [Pipi Chick](https://play.google.com/store/apps/details?id=com.rubicksmaster.cubesolver.cubegame&hl=en_US&gl=US); [JedyApps](https://play.google.com/store/apps/details?id=com.rubikscube.cubesolver.speedcube&hl=en_US&gl=US); [Kofiro](https://play.google.com/store/apps/details?id=com.Kofiro.Magicube.rubiks.cube.solver&hl=en_US&gl=US)
- Cube Solver: MyCubeSolver (Spywire Technologies): Android 1M+, 4.9 from 22.6K reviews, updated Dec 11 2026 — [Play](https://play.google.com/store/apps/details?id=com.rubiks.cube.solver.app&hl=en_US&gl=US)
- Cube Solver - Scan & Solve (Patrick Battisti Forsthofer / Optional Chaining Technologies): iOS 4.61 from 6,412 ratings, v2.12.7 about Dec 15 2026 — [App Store](https://apps.apple.com/us/app/id6446096806)
- Smaller iOS solvers with real rating counts: RGB Cube Solver & Timer (4.63, 26,609 ratings, 9+), Solviks (4.7, 6,286), CubeSolver AR (4.63, 5,679, last update 2022-11-01, stale) — [iTunes Search API, US](https://itunes.apple.com/search?term=cube+solver&entity=software&country=us&limit=50)

**B. Solver-plus-tutorial hybrids with traction**
- Rubik's Cube Solver & Tutorial (Itiel Maimon): iOS 4.56 from 3,381 ratings, v4.0.11 Dec 10 2026, Education; Android 1M+, 4.4 from 24.8K reviews, updated Dec 9 2026 — [App Store](https://apps.apple.com/us/app/id1462586503); [Play](https://play.google.com/store/apps/details?id=appinventor.ai_itiel_maimon.Rubiks_cube&hl=en_US&gl=US)
- Rubik Cube Solver and Guide (EzHub on Android; "Rubix Cube Solver and Guide" by Vu Duong on iOS): Android 500K+, 4.8 from 14.5K reviews, updated Dec 1 2026; iOS 4.68 from 715 ratings — [Play](https://play.google.com/store/apps/details?id=com.ezhub.rubikcube&hl=en_US&gl=US); [iTunes Search API, US](https://itunes.apple.com/search?term=rubik+cube+tutorial&entity=software&country=us&limit=50)
- Cube Solver: Scan, Learn, Play (Uthus): Android 1M+, 4.1 from 3.36K reviews, content rating Teen — [Play](https://play.google.com/store/apps/details?id=com.uthus.cubesolver&hl=en_US&gl=US)
- Rubik's Cube Solver & Learn (mohamed elshahat): Android 500K+, 4.1 from 1.54K reviews — [Play](https://play.google.com/store/apps/details?id=com.mental.game&hl=en_US&gl=US)
- Puzzle School - 3D Cube Tutor (GiiKER): iOS 4.72 from 633 ratings, last update 2025-03-24 (stale) — [iTunes Search API, US](https://itunes.apple.com/search?term=cube+tutor&entity=software&country=us&limit=50)
- CubeCollege: How to Solve Cube (Opitas Inc., maker of 21Moves): iOS 2.88 from 24 ratings, last update 2024-10-16 (stale) — [iTunes Search API, US](https://itunes.apple.com/search?term=how+to+solve+rubiks+cube&entity=software&country=us&limit=50)

**C. New "teacher, not a solver" apps (nearly all released in 2026, almost no ratings)**
- Cubi – Learn to Solve the Cube (iOS seller Wiktor Baron; Android developer BreadLabs): iOS released 2026-11-06, v1.1.0 on Dec 19 2026, no ratings yet; Android released Nov 13 2026, 10+ installs — [App Store](https://apps.apple.com/us/app/id6828014930); [Play](https://play.google.com/store/apps/details?id=app.trycubi&hl=en_US&gl=US)
- 1Cube: AI Cube Solver & Coach (0101 Inc): iOS released 2026-11-28, no ratings; Android 50+ installs, released Nov 26 2026 — [App Store](https://apps.apple.com/us/app/id6839483248); [Play](https://play.google.com/store/apps/details?id=com.zerooneo.onecube&hl=en_US&gl=US)
- Wurfel – Cube Solver (iOS seller Florian Preusner; Android developer Lab80): iOS 4.7 from 7 ratings, v1.9.1 Dec 19 2026; Android 5K+, 4.9 — [App Store](https://apps.apple.com/us/app/id6767935139); [Play](https://play.google.com/store/apps/details?id=app.wurfel.mobile&hl=en_US&gl=US)
- Cube Buddy - Learn & Solve (fly sky pty ltd): iOS, 1.0 from 1 rating, v1.1 Jun 1 2026 — [App Store](https://apps.apple.com/us/app/id6772130065)
- Cube Buddy: Solve & Speedcube (Raphael Koebraam): iOS, released 2026-12-03, no ratings, requires iOS 26 — [App Store](https://apps.apple.com/us/app/id6826172419)
- Kipton's Cube Solver (CermakTech): iOS 3.8 from 6 ratings, v1.1.0 mid-Dec 2026 — [App Store](https://apps.apple.com/us/app/id6792980437)
- Cube Coach: Rubik's Trainer (DreamBuilders on Android; Kenneth Billones on iOS): Android 10K+, 4.9, released Jul 5 2026; iOS 4.0 from 6 ratings — [Play](https://play.google.com/store/apps/details?id=com.cubecoach.app&hl=en_US&gl=US); [iTunes Search API, US](https://itunes.apple.com/search?term=cube+coach&entity=software&country=us&limit=50)
- Cube Coach: Learn to Solve 3x3 (Android, "Small Change Big Difference", 100+ installs) and Cube Mentor: 3x3 Solver (iOS, Vishnu Vidyadharan, no ratings) carry near-identical descriptions — [Play](https://play.google.com/store/apps/details?id=dev.vishnuv.cube_coach&hl=en_US&gl=US); [iTunes Search API, US](https://itunes.apple.com/search?term=cube+coach&entity=software&country=us&limit=50)
- Cube Coach: Puzzle Cube Solver (AZ Tech Hub): Android 100+, released Nov 15 2026 — [Play](https://play.google.com/store/apps/details?id=com.az.games&hl=en_US&gl=US)
- Scrmbld: Cube Timer & Solver (TechLabs Studio): Android 1K+ — [Play](https://play.google.com/store/apps/details?id=com.scrmbld.app&hl=en_US&gl=US)
- Cubiq: Rubik's Cube Guide (Crown Banana Studio, 1K+) and a different Cubiq: Solve a 3×3 Cube (KoynApps, 10+) — [Play](https://play.google.com/store/apps/details?id=com.cubiq.app&hl=en_US&gl=US); [Play](https://play.google.com/store/apps/details?id=com.l3on1kl.cubemaster&hl=en_US&gl=US)
- Other iOS newcomers with 0–3 ratings: Solve The Cube: Learn & Race, Madame Silly's Cube Helper, Cube Tutor (Satiya Prasath), CubeEasy: Learn to Solve Fast, Cube — Learn & Solve, CubeCoach (James Pelton), Cube Tutor Solver — [iTunes Search API, US](https://itunes.apple.com/search?term=learn+rubik+cube&entity=software&country=us&limit=50); [Cube Tutor Solver](https://apps.apple.com/us/app/id6775710813)
- Scale of the flood: of the 158 cube-related iOS apps in my sample, 65 use teaching words (teach, lesson, tutorial, learn to solve, beginner method); 37 of those were released in 2026 and 32 of the 37 have 11 or fewer ratings — [iTunes Search API, US](https://itunes.apple.com/search?term=rubik+cube+lessons&entity=software&country=us&limit=50)

**D. Smart-cube companion apps (need a Bluetooth cube)**
- GoCube (Particula): iOS 4.6 from 2,380 ratings, v3.3 Nov 29 2026; Android 100K+, 4.5 from 3.55K reviews, updated Nov 26 2026 — [App Store](https://apps.apple.com/us/app/gocube/id1451476777); [Play](https://play.google.com/store/apps/details?id=com.particula.gocube&hl=en_US&gl=US)
- Rubik's Connected (also Particula; the only official-brand cube app I found live): iOS 4.3 from 1.2K ratings, last update v2.1 on 09/25/2024 (stale, 27 months); Android 100K+, 4.2 from 1.32K reviews, updated Nov 10 2025 (stale) — [App Store](https://apps.apple.com/us/app/rubiks-connected/id1523657401); [Play](https://play.google.com/store/apps/details?id=com.particula.rubiksconnected&hl=en_US&gl=US)
- CubeStation NEW (GAN; seller Celestigem Tech): iOS 2.9 from 339 ratings, v6.8 Sep 21 2026; Android 100K+, 2.6 from 3.87K reviews, updated Dec 9 2026 — [App Store](https://apps.apple.com/us/app/id6473158674); [Play](https://play.google.com/store/apps/details?id=com.gan.cubestation&hl=en_US&gl=US)
- WCU CUBE (smart-cube hub with "AI-guided tutorials"): Android 10K+, updated Dec 11 2025; iOS 2.07 from 27 ratings — [Play](https://play.google.com/store/apps/details?id=com.yi.googlecube&hl=en_US&gl=US); [iTunes Search API, US](https://itunes.apple.com/search?term=smart+cube&entity=software&country=us&limit=50)
- SUPERCUBE by GiiKER: iOS 4.66 from 830 ratings, last update 2023-10-17 (stale) — [iTunes Lookup API](https://itunes.apple.com/lookup?id=1317695009&country=us)
- Third-party smart-cube trainers: acubemy (Android 10K+, 4.9), Cuber Lounge (100+), xcross.gg (100+), CubeHub (iOS 3.8 from 11) — [acubemy](https://play.google.com/store/apps/details?id=com.acubemy.acubemy&hl=en_US&gl=US); [Cuber Lounge](https://play.google.com/store/apps/details?id=com.cuberlounge.app&hl=en_US&gl=US); [xcross.gg](https://play.google.com/store/apps/details?id=gg.xcross&hl=en_US&gl=US); [CubeHub](https://itunes.apple.com/lookup?id=6740728870&country=us)

**E. Timers and algorithm trainers for people who already solve**
- Twisty Timer (Ari Neto): Android 1M+, 4.8 from 10.2K reviews, last updated Jun 23 2023 (stale, 3.5 years) — [Play](https://play.google.com/store/apps/details?id=com.aricneto.twistytimer&hl=en_US&gl=US)
- CuberPal (DPTECH LLC): iOS 4.7 from 50 ratings, v4.3.0 Dec 19 2026; Android 5K+, 4.5 — [App Store](https://apps.apple.com/us/app/id6758110729); [Play](https://play.google.com/store/apps/details?id=com.cuberpal.android&hl=en_US&gl=US)
- Last Cube X (Android 100K+, 4.8; iOS 4.81 from 213), The Cube App (iOS 3.88 from 155, last update 2025-09-19), CubeTime (iOS 4.66 from 325, last update 2024-03-29, stale) — [Last Cube X Play](https://play.google.com/store/apps/details?id=com.lastcube.client.android&hl=en_US&gl=US); [iTunes Search API, US](https://itunes.apple.com/search?term=cube+timer&entity=software&country=us&limit=50)
- A CuberPal-published roundup describes The Cube App, CubeTime, Last Cube X and csTimer as tools that do not teach a first solve — [CuberPal guide, updated 2026-11-09](https://www.cuberpal.com/guides/best-rubiks-cube-app-for-beginners)

**F. Official and creator brands**
- Spin Master's "Rubik's Official Cube" (voice-guided lessons, AR, virtual cube, free, no ads) last shipped v1.0.18 in June 2023 and is listed as no longer available on the French App Store (from search snippets of these third-party pages) — [iPhoneAddict](https://iphoneaddict.fr/apps/jeux/rubiks-official-cube.html); [RAWG](https://rawg.io/games/rubiks-official-cube)
- The US iTunes Lookup API returns no record for Rubik's Official Cube (id 1504482335), Rubik's Cube Tutor (id 6464602538) or the old GAN CubeStation (id 1524781423) on 20 Dec 2026; the App Store pages for the latter two return 404 — [iTunes Lookup API](https://itunes.apple.com/lookup?id=1504482335,6464602538,1524781423&country=us)
- A US Google Play search for "rubik's official cube" returns no Spin Master cube app other than a watch face (Rubik's Cube Watch Face, 10K+) — [Play search](https://play.google.com/store/search?q=rubik%27s+official+cube&c=apps&hl=en_US&gl=US); [Watch face](https://play.google.com/store/apps/details?id=com.rubiks.watchface&hl=en_US&gl=US)
- Rubik's own free teaching resource is a written web guide (layer-by-layer), not an app — [CuberPal guide](https://www.cuberpal.com/guides/best-rubiks-cube-app-for-beginners)
- A search for official J Perm or CubeSkills mobile apps returned none; the only J Perm mention was a user review inside a third-party app's listing — [The Cube App listing](https://apps.apple.com/us/app/the-cube-app/id1247162314)
- Spark Cubing (Spark Edtech Pte) sells live online coaches teaching a "7-step beginner method"; iOS, no ratings, not updated since 2025-04-02 — [iTunes Lookup API](https://itunes.apple.com/lookup?id=6743437080&country=us)

### Inferences
- "AZ Rubik's Cube Solver" no longer appears under that name in US Play search. DotFinger Games (its developer as I remember it) now lists "SolveX Cube - Solve any Cube" with only 10K+ installs, and the 55K-rating iOS app of the same name has the old URL slug `rubiks-cube-solver-timer`. I infer it was renamed and its Android listing replaced; I could not confirm.
- CubeX appears to have changed hands: APKMirror still files it under "divins-mathew" while Play shows "Pipi Chick Studio", which also publishes a second 5M+ solver.
- The 2026 wave of near-identical small apps (seven stages, "teaches you, not solves for you", camera scan, 0 ratings) looks like low-cost, quickly built entries. None has traction yet, so the "teacher" position is contested in words but unowned in practice.
- No large incumbent is a teacher. Every app above 1M Android installs or 5K iOS ratings is a solver first.

### Gaps
- "Nexus" and "Cubing Time" from the brief: nothing by those names surfaced in any store search.
- QiYi's own companion app did not surface under any search term; only third-party apps that support QiYi cubes did.
- UK, NZ and AU storefronts were not checked separately; all numbers are US.
- Whether Rubik's Official Cube is still on Google Play in other regions is unknown.

## 2. Store facts for each app: platforms, traction, freshness, price, ads, accounts, offline, data, age rating

### Takeaway
The norm is free with ads plus either a cheap lifetime unlock ($2.99–$5.99) or, increasingly, weekly/annual subscriptions up to $49.99 a year and $99.99 lifetime. Advertising-linked tracking is standard among the big solvers. A clean "no ads, no account, no data, one purchase" offer exists only among the tiny newcomers (Wurfel, 1Cube, both Cube Buddy apps). Nearly everything is rated 4+ / Everyone; none of the listings I read shows a Kids-category age band.

### Cited Findings

**iOS (US App Store)**

| App | Rating (count) | Last update | Price model (listed IAPs) | Ads | Privacy label | Source |
|---|---|---|---|---|---|---|
| Cube Solver 3D (LOLAGRE) | 4.8 (277K) | v5.2.0, mid-Dec 2026 | Free; monthly $2.99, annual $12.99 (removes ads) | Yes ("Contains: Advertising") | Usage data used to track you; third-party advertising | [App Store](https://apps.apple.com/us/app/id1673039373) |
| ASolver | 4.7 (281K) | 10/05/2025, stale | Free; "10 puzzles" $0.99, "Puzzles unlimited" $1.49 and $6.99 | Yes (reviews describe ads to unlock solves) | Location used to track you; third-party advertising incl. precise location | [App Store](https://apps.apple.com/us/app/id1505663005) |
| 21Moves | 4.7 (61K) | 01/14/2025, stale | Free; ten "Unlimited Access" price points from $1.99 to $74.99 | Not flagged | Photos/videos and usage, not linked (analytics) | [App Store](https://apps.apple.com/us/app/id1533263247) |
| Rubix Cube Solver (Valio) | 4.4 (53K) | 10/24/2025, stale | Free 3x3 solver; unlocks $1.99–$9.99, yearly sub $3.99 | Not flagged | Usage and diagnostics, not linked (analytics) | [App Store](https://apps.apple.com/us/app/id784085951) |
| Cube Solver - Scan & Solve | 4.6 (6.4K) | v2.12.7, mid-Dec 2026 | Free; weekly $9.99, annual $11.99–$19.99, lifetime $24.99, pay-as-you-go $2.99/$3.99 | Yes | Linked to you: purchases, location, photos, device ID, advertising data | [App Store](https://apps.apple.com/us/app/id6446096806) |
| Rubik's Cube Solver & Tutorial (Maimon) | 4.6 (3.4K) | v4.0.11, Dec 10 2026 | Free; "Premium, Lifetime" $4.99 | Yes | Used to track you: location, identifiers, usage, diagnostics | [App Store](https://apps.apple.com/us/app/id1462586503) |
| GoCube | 4.6 (2.4K) | v3.3, Nov 29 2026 | Free, no IAP; needs the GoCube hardware | No | Linked: email, name, photos, user ID, usage | [App Store](https://apps.apple.com/us/app/gocube/id1451476777) |
| Rubik's Connected | 4.3 (1.2K) | v2.1, 09/25/2024, stale | Free, no IAP listed; needs the Rubik's Connected cube | No | Linked: email, name, photos, user ID, usage | [App Store](https://apps.apple.com/us/app/rubiks-connected/id1523657401) |
| CubeStation NEW (GAN) | 2.9 (339) | v6.8, Sep 21 2026 | Free; "Crystal" currency packs $0.29–$49.99; built for smart cubes | No | Linked: email, name, phone number, user content, device ID | [App Store](https://apps.apple.com/us/app/id6473158674) |
| CuberPal | 4.7 (50) | v4.3.0, Dec 19 2026 | Free timer; Premium weekly $3.49, monthly $9.99, annual $49.99 (offers $14.99/$24.99), lifetime $49.99 | No | Linked: purchase history, email, photos/videos, user ID | [App Store](https://apps.apple.com/us/app/id6758110729) |
| Cubi | none yet | v1.1.0, Dec 19 2026 | Stage 1 free; Cubi Pro Yearly listed at $9.99, $24.99 and $49.99; Lifetime $99.99; 3-day trial on yearly | No (description) | Not linked: purchase history, coarse location, usage, "other" (analytics) | [App Store](https://apps.apple.com/us/app/id6828014930) |
| 1Cube | none yet | v1.0.0, Nov 29 2026 | Free, no IAP listed | No (description) | Data Not Collected | [App Store](https://apps.apple.com/us/app/id6839483248) |
| Wurfel | 4.7 (7) | v1.9.1, Dec 19 2026 | Two free real-cube solves, then one purchase "Unlock every solve" $2.99; no subscription | No | Not linked: device ID, crash data | [App Store](https://apps.apple.com/us/app/id6767935139) |
| Cube Buddy - Learn & Solve | 1.0 (1) | v1.1, Jun 1 2026 | 2x2 and lessons free; "Unlock 3x3 Solver" $2.99 | No (description) | Data Not Collected | [App Store](https://apps.apple.com/us/app/id6772130065) |
| Cube Buddy: Solve & Speedcube | none yet | v1.0.0, Dec 3 2026 | Beginner method, scanner, solver, timer free; Premium (F2L/OLL/PLL) $1.99/month or $19.99/year | No (description) | Data Not Collected | [App Store](https://apps.apple.com/us/app/id6826172419) |
| Kipton's Cube Solver | 3.8 (6) | v1.1.0, mid-Dec 2026 | Free, no IAP | No (description) | Linked: email, name, other user content (conflicts with the description's "no accounts, no tracking") | [App Store](https://apps.apple.com/us/app/id6792980437) |
| Cube Tutor Solver | none | v1.0, 2026-06-09 | Free, no IAP | not stated | Data Not Collected | [App Store](https://apps.apple.com/us/app/id6775710813) |

- Age ratings: of the 158 cube-related iOS apps sampled, 144 are rated 4+, 4 are 9+, 6 are 12+ and 4 are 17+ — [iTunes Search API, US](https://itunes.apple.com/search?term=rubiks+cube&entity=software&country=us&limit=50)
- Categories: 53 are in Games, 47 in Education, 37 in Utilities — [iTunes Search API, US](https://itunes.apple.com/search?term=rubik+cube+solver&entity=software&country=us&limit=50)
- Only two of the 158 charge upfront (Magic Cube Algorithms $4.99; CubeCoach: Voice Cube Timer $1.99); every other one is free to download — [iTunes Search API, US](https://itunes.apple.com/search?term=cube+coach&entity=software&country=us&limit=50)
- Itiel Maimon's app states "No account required"; it supports 35 languages — [App Store](https://apps.apple.com/us/app/id1462586503)
- CubeStation requires login; reviewers report pop-ups in Chinese — [App Store](https://apps.apple.com/us/app/id6473158674)
- Size extremes: Rubik's Connected 507.7 MB, CubeStation NEW 494.3 MB, GoCube 415.9 MB against 1Cube 4.3 MB and Cube Buddy - Learn & Solve 1.2 MB — [Rubik's Connected](https://apps.apple.com/us/app/rubiks-connected/id1523657401); [CubeStation](https://apps.apple.com/us/app/id6473158674); [GoCube](https://apps.apple.com/us/app/gocube/id1451476777); [1Cube](https://apps.apple.com/us/app/id6839483248); [Cube Buddy](https://apps.apple.com/us/app/id6772130065)

**Android (US Google Play)** — all content-rated Everyone unless noted

| App (developer) | Installs | Rating (reviews) | Updated | Ads | IAP range | Data safety as declared | Source |
|---|---|---|---|---|---|---|---|
| Cube Solver (LOLAGRE) | 100M+ | 4.8 (1.72M) | Dec 16 2026 | Yes | $5.99 | Shares and collects data | [Play](https://play.google.com/store/apps/details?id=com.jeffprod.cubesolver&hl=en_US&gl=US) |
| ASolver (B-Nice Soft) | 10M+ | 4.5 (1.56M) | Oct 1 2025, stale | Yes | $0.99–$4.49 | Collects; none shared | [Play](https://play.google.com/store/apps/details?id=ru.bnice.asolver&hl=en_US&gl=US) |
| CubeX (Pipi Chick Studio) | 10M+ | 4.6 (366K) | Oct 30 2026 | Yes | $0.99–$99.99 | Shares data | [Play](https://play.google.com/store/apps/details?id=diozz.cubex&hl=en_US&gl=US) |
| Magic Cube Puzzle 3D (Qurai) | 10M+ | 4.6 (256K) | Aug 25 2026 | Yes | $0.99 | Shares and collects | [Play](https://play.google.com/store/apps/details?id=com.maximko.cuber&hl=en_US&gl=US) |
| Cube Cipher (DOSA Apps) | 10M+ | 4.4 (118K) | Jun 22 2026 | Yes | $0.49–$99.99 | Shares and collects | [Play](https://play.google.com/store/apps/details?id=com.aseemsalim.cubecipher&hl=en_US&gl=US) |
| Cube Solver - Magic Cube 3D (Delta) | 10M+ | 4.3 (86.6K) | Aug 9 2026 | Yes | $1.99–$29.99 | Shares; not encrypted | [Play](https://play.google.com/store/apps/details?id=cn.com.delta.cube.solver&hl=en_US&gl=US) |
| Cubik's (Manoj Bhatt) | 10M+ | 4.3 (17.2K) | Jul 28 2026 | Yes | none flagged | No data collected or shared; Play Families Policy | [Play](https://play.google.com/store/apps/details?id=com.manojbhatt.cubiks&hl=en_US&gl=US) |
| Magic Cube (Koltunski) | 5M+ | 4.5 (18.5K) | Nov 14 2026 | No | none flagged | No data collected or shared | [Play](https://play.google.com/store/apps/details?id=org.distorted.magic&hl=en_US&gl=US) |
| Easy Cube - 3D Cube Solver | 5M+ | 4.3 (13.5K) | Dec 15 2026 | Yes | $9.99–$29.99 | None declared | [Play](https://play.google.com/store/apps/details?id=ai.cubesolver3d.scanner.cubetimer.magic.cube.game&hl=en_US&gl=US) |
| Rubik's Cube Solver & Tutorial (Maimon) | 1M+ | 4.4 (24.8K) | Dec 9 2026 | Yes | $2.99–$12.99 | Shares and collects | [Play](https://play.google.com/store/apps/details?id=appinventor.ai_itiel_maimon.Rubiks_cube&hl=en_US&gl=US) |
| MyCubeSolver (Spywire) | 1M+ | 4.9 (22.6K) | Dec 11 2026 | No flag | $0.99–$39.99 | Shares and collects | [Play](https://play.google.com/store/apps/details?id=com.rubiks.cube.solver.app&hl=en_US&gl=US) |
| Twisty Timer (Ari Neto) | 1M+ | 4.8 (10.2K) | Jun 23 2023, stale | No | $1.00–$9.99 | No data collected or shared | [Play](https://play.google.com/store/apps/details?id=com.aricneto.twistytimer&hl=en_US&gl=US) |
| Cube Solver: Scan, Learn, Play (Uthus) | 1M+ | 4.1 (3.36K) | Dec 4 2026 | Yes | $2.99–$13.99 | None declared; rated Teen | [Play](https://play.google.com/store/apps/details?id=com.uthus.cubesolver&hl=en_US&gl=US) |
| Rubik Cube Solver and Guide (EzHub) | 500K+ | 4.8 (14.5K) | Dec 1 2026 | Yes | $1.99–$9.99 | Shares data | [Play](https://play.google.com/store/apps/details?id=com.ezhub.rubikcube&hl=en_US&gl=US) |
| GoCube (Particula) | 100K+ | 4.5 (3.55K) | Nov 26 2026 | No | none | None declared | [Play](https://play.google.com/store/apps/details?id=com.particula.gocube&hl=en_US&gl=US) |
| Rubik's Connected (Particula) | 100K+ | 4.2 (1.32K) | Nov 10 2025, stale | No | none | None declared | [Play](https://play.google.com/store/apps/details?id=com.particula.rubiksconnected&hl=en_US&gl=US) |
| CubeStation (GAN) | 100K+ | 2.6 (3.87K) | Dec 9 2026 | No | $0.29–$199.99 | None declared | [Play](https://play.google.com/store/apps/details?id=com.gan.cubestation&hl=en_US&gl=US) |
| Cube Coach: Rubik's Trainer (DreamBuilders) | 10K+ | 4.9 | Dec 12 2026 | Yes | $0.99–$49.99 | None declared | [Play](https://play.google.com/store/apps/details?id=com.cubecoach.app&hl=en_US&gl=US) |
| Wurfel (Lab80) | 5K+ | 4.9 | Dec 19 2026 | No | $1.39–$4.49 | Collects; none shared; Play Families Policy | [Play](https://play.google.com/store/apps/details?id=app.wurfel.mobile&hl=en_US&gl=US) |
| CuberPal (DPTECH) | 5K+ | 4.5 | Dec 18 2026 | No | $3.49–$49.99 | Collects; none shared | [Play](https://play.google.com/store/apps/details?id=com.cuberpal.android&hl=en_US&gl=US) |
| Scrmbld (TechLabs Studio) | 1K+ | – | Nov 7 2026 | Yes | none ("no paywalls") | Shares and collects | [Play](https://play.google.com/store/apps/details?id=com.scrmbld.app&hl=en_US&gl=US) |
| Cubiq: Rubik's Cube Guide | 1K+ | – | Oct 10 2026 | Yes | none | None declared; Play Families Policy | [Play](https://play.google.com/store/apps/details?id=com.cubiq.app&hl=en_US&gl=US) |
| Cube Coach: Learn to Solve 3x3 | 100+ | 4.0 | Nov 17 2026 | Yes | $4.99 | Shares and collects | [Play](https://play.google.com/store/apps/details?id=dev.vishnuv.cube_coach&hl=en_US&gl=US) |
| Cube Coach: Puzzle Cube Solver (AZ Tech Hub) | 100+ | – | Dec 14 2026 | Yes | none | Shares and collects; Play Families Policy | [Play](https://play.google.com/store/apps/details?id=com.az.games&hl=en_US&gl=US) |
| 1Cube (0101) | 50+ | – | Dec 5 2026 | No | none | No data collected or shared; Play Families Policy | [Play](https://play.google.com/store/apps/details?id=com.zerooneo.onecube&hl=en_US&gl=US) |
| Cubi (BreadLabs) | 10+ | – | Dec 19 2026 | No | $9.99–$99.99 | Collects; none shared | [Play](https://play.google.com/store/apps/details?id=app.trycubi&hl=en_US&gl=US) |

- Offline claims: EzHub ("100% offline" solver), MyCubeSolver ("works completely offline"), Wurfel ("fully offline, even with no signal"), 1Cube ("everything happens on your phone"), Cube Buddy - Learn & Solve ("fully offline"), Madame Silly's ("works offline") — [EzHub](https://play.google.com/store/apps/details?id=com.ezhub.rubikcube&hl=en_US&gl=US); [MyCubeSolver](https://play.google.com/store/apps/details?id=com.rubiks.cube.solver.app&hl=en_US&gl=US); [Wurfel](https://play.google.com/store/apps/details?id=app.wurfel.mobile&hl=en_US&gl=US); [1Cube](https://play.google.com/store/apps/details?id=com.zerooneo.onecube&hl=en_US&gl=US); [Cube Buddy](https://apps.apple.com/us/app/id6772130065); [iTunes Search API, US](https://itunes.apple.com/search?term=learn+to+solve+cube+kids&entity=software&country=us&limit=50)
- A user of Cube Solver - Scan & Solve writes that it "may ask for help when the battery is low or Wi-Fi is weak", i.e. it is not fully offline — [App Store](https://apps.apple.com/us/app/id6446096806)
- "No account" is stated by Cubi, 1Cube, Wurfel, Scrmbld, Cuber Lounge, Kipton's, Maimon's app and AZ Tech Hub's Cube Coach; DreamBuilders' Cube Coach needs none but offers Google/Apple sign-in to sync — [Cubi](https://play.google.com/store/apps/details?id=app.trycubi&hl=en_US&gl=US); [1Cube](https://play.google.com/store/apps/details?id=com.zerooneo.onecube&hl=en_US&gl=US); [Wurfel](https://play.google.com/store/apps/details?id=app.wurfel.mobile&hl=en_US&gl=US); [Scrmbld](https://play.google.com/store/apps/details?id=com.scrmbld.app&hl=en_US&gl=US); [Cuber Lounge](https://play.google.com/store/apps/details?id=com.cuberlounge.app&hl=en_US&gl=US); [DreamBuilders](https://play.google.com/store/apps/details?id=com.cubecoach.app&hl=en_US&gl=US)

### Inferences
- A one-time purchase with no ads sits in a nearly empty price corner: the solvers charge $2.99–$5.99 to remove ads or unlock solves, while the course-style apps (Cubi, CuberPal) price like subscriptions ($24.99–$49.99 a year, $49.99–$99.99 lifetime). A one-time price anywhere between would look cheap next to Cubi and dear next to Wurfel.
- Cubi's own declarations do not quite match its pitch: it says progress stays on the device and there is no account, yet its privacy label lists coarse location and usage analytics. An app that truly collects nothing can say so and be believed, as only 1Cube and the two Cube Buddy apps currently do on iOS.
- Among apps with real traction, "no ads + no tracking" is found only in hardware-bound apps (GoCube) and hobbyist projects (Magic Cube by Koltunski, Twisty Timer).

### Gaps
- Whether any app is in the App Store Kids category or has Google's "Teacher Approved" badge: no listing I read showed an age band or the badge, but the App Store web page and API do not expose the Kids category reliably, so this is unverified.
- Exact Android prices per product (Play shows only a range) and which Cubi yearly price is the standard one.
- Download estimates for iOS (Apple publishes none); chart ranks were not shown on any page.
- Offline behaviour and account prompts were not tested by installing.

## 3. Does each app teach or only solve, and how?

### Takeaway
The big apps solve: you enter or scan the colours and copy a 20-to-27-move machine solution that teaches nothing transferable. Where teaching exists it is almost always "watch the animation for each of 7 stages, then copy it". Checking the learner's moves, quizzes on recognising cases, practice with no hints, and spaced review of the beginner method are each rare; no app I found claims all of them, and only 1Cube mentions help that fades.

### Cited Findings

**Solve-only or solve-first**
- Cube Solver (LOLAGRE): "Just describe your puzzle — the app does the rest"; about 27 moves for a 3x3; twelve puzzle types; a "step-by-step lessons" section and patterns are secondary. Colours are entered by hand; a reviewer asked for a camera and the developer replied it was planned (camera exists only for the mirror cube) — [Play](https://play.google.com/store/apps/details?id=com.jeffprod.cubesolver&hl=en_US&gl=US); [App Store](https://apps.apple.com/us/app/id1673039373)
- ASolver: photographs the puzzle, solves 16 puzzle types, and can detect and fix a wrongly reassembled puzzle; no lessons described — [Play](https://play.google.com/store/apps/details?id=ru.bnice.asolver&hl=en_US&gl=US)
- CubeX: camera or manual entry; a "Fridrich Solver" (CFOP steps) and an "Advanced Solver" using Kociemba's two-phase algorithm for the shortest solution — [Play](https://play.google.com/store/apps/details?id=diozz.cubex&hl=en_US&gl=US)
- Cubik's: fill colours on a 3D model; Kociemba solution averaging 21 moves or a CFOP solution averaging 70 moves played step by step; timer; no lessons — [Play](https://play.google.com/store/apps/details?id=com.manojbhatt.cubiks&hl=en_US&gl=US)
- 21Moves: camera scan or manual template; "solve in under 21 moves"; detects missing or misplaced pieces — [App Store](https://apps.apple.com/us/app/id1533263247)
- Magic Cube Puzzle 3D: a virtual puzzle game (2x2 to 20x20) with a built-in solver for hints, achievements and leaderboards — [Play](https://play.google.com/store/apps/details?id=com.maximko.cuber&hl=en_US&gl=US)
- Magic Cube (Koltunski): 150+ virtual puzzles, 17 solvers by tapping stickers, and "video tutorials in 8+ languages" — [Play](https://play.google.com/store/apps/details?id=org.distorted.magic&hl=en_US&gl=US)
- Rubix Cube Solver (Valio): manual colour entry only; "lessons on the algorithms", some of which cost money according to a reviewer — [App Store](https://apps.apple.com/us/app/id784085951)
- Cube Solver - Scan & Solve: camera or manual; 2x2 to 17x17; a "beginner-friendly guide" and courses whose finished lessons are now remembered (v2.12.7) — [App Store](https://apps.apple.com/us/app/id6446096806)

**Hybrids that add a tutorial**
- Rubik's Cube Solver & Tutorial (Maimon): beginner method in 7 animated 3D stages, notation guide, virtual-cube practice mode, camera scan or painted colours, timer; a mascot coach "Cubey", levels, badges, daily challenges, streaks; v4.0.11 added an Algorithm Trainer and a "Teach me" tutorial. Its FAQ says it is suitable for kids. Nothing in the description says the lessons check the learner's moves — [Play](https://play.google.com/store/apps/details?id=appinventor.ai_itiel_maimon.Rubiks_cube&hl=en_US&gl=US); [App Store](https://apps.apple.com/us/app/id1462586503)
- EzHub's Rubik Cube Solver and Guide: "Beginner method in 7 steps: no notation or long algorithms needed", CFOP, finger tricks shown by 3D hands, a coach that shows the next move on a virtual cube, scan or paint — [Play](https://play.google.com/store/apps/details?id=com.ezhub.rubikcube&hl=en_US&gl=US)
- Puzzle School (GiiKER): beginner lessons where the learner picks the on-screen state that matches the real cube; solver in 30 steps by entering colours — [iTunes Search API, US](https://itunes.apple.com/search?term=cube+tutor&entity=software&country=us&limit=50)

**Smart-cube apps**
- GoCube and Rubik's Connected: interactive beginner tutorials in "small fun mini-steps" with videos, tips and real-time feedback from the physical cube; both require the Bluetooth cube — [GoCube](https://apps.apple.com/us/app/gocube/id1451476777); [Rubik's Connected](https://apps.apple.com/us/app/rubiks-connected/id1523657401)
- A GoCube reviewer (01/19/2025) wants more explanation of why the algorithms work; a Rubik's Connected reviewer (02/17/2025) says the training videos are too fast and cannot be scrubbed — [GoCube](https://apps.apple.com/us/app/gocube/id1451476777); [Rubik's Connected](https://apps.apple.com/us/app/rubiks-connected/id1523657401)
- A parent reviewing Rubik's Connected noted that children may struggle with the 30-plus minutes of concentration the tutorial needs (from the search snippet; article not read in full) — [EFTM review, April 2021](https://eftm.com/2021/04/review-rubiks-connected-cube-learn-to-solve-the-unsolveable-207644)
- CubeStation (GAN): video academy plus an "AI Tutorial" that guides a solve step by step; a reviewer calls it "much stronger as a training platform than a learning platform" — [App Store](https://apps.apple.com/us/app/id6473158674)

**Apps that position themselves as teachers**
- Cubi: classic beginner method in 47 lessons of about 2 minutes across 8 stages (Meet the cube, white cross, white corners, middle layer, yellow cross, yellow edges, yellow corners, the last twist); the learner turns a live 3D cube and every move is checked, a wrong move is turned back and the right one shown; Hint and "Show me"; an onboarding quiz builds a personal plan with a daily goal and target date; streaks, XP, chests, achievements; a real cube is optional ("tell Cubi when you've done it"); no colour entry or solver described — [App Store](https://apps.apple.com/us/app/id6828014930); [Play](https://play.google.com/store/apps/details?id=app.trycubi&hl=en_US&gl=US)
- 1Cube: the camera reads the cube and watches each turn; re-plans after a wrong turn or a whole-cube turn; "Teach me how" covers the beginner method in 7 stages "with named tricks to remember"; "help fades as each child gets better"; manual colour entry on "big, easy grids" where each colour has a letter; needs a physical cube — [Play](https://play.google.com/store/apps/details?id=com.zerooneo.onecube&hl=en_US&gl=US)
- Wurfel: scan or paint; "Learn to solve" on the real cube, piece by piece, in three steps (Find the highlighted piece, Watch it move, Do the same turns), with a check after each chapter and a rescan to recover; moves named in plain words ("Right clockwise"); own-cube colour calibration, high-contrast and colour-blind palettes; "written so a child can follow"; on-screen practice if no cube — [Play](https://play.google.com/store/apps/details?id=app.wurfel.mobile&hl=en_US&gl=US)
- Cube Buddy: Solve & Speedcube: seven stages on an interactive cube with the moved pieces lit up; "ask the built-in coach why a move works"; a notation trainer that quizzes (see a move, pick the turn, or perform it); scanner or painted net; the solver walks out of any scramble "with the same explanations as the lessons" — [App Store](https://apps.apple.com/us/app/id6826172419)
- Cube Buddy - Learn & Solve: "Show Me" plays the solution slowly with explanations; "I will Try" highlights the face to turn with an arrow and encouragement; "Solve My Cube" scans colours — [App Store](https://apps.apple.com/us/app/id6772130065)
- Kipton's Cube Solver: enter colours, then each move is drawn on a 3D model with "a short explanation of why"; "Learn It" mode explains the method stage by stage; nine puzzles — [iTunes Search API, US](https://itunes.apple.com/search?term=rubik+cube+lessons&entity=software&country=us&limit=50)
- Cube Mentor / Cube Coach: Learn to Solve 3x3: scans (or typed colours), detects which of seven stages the cube is at and teaches from there with 3D arrows; "A teacher, not an answer key" — [Play](https://play.google.com/store/apps/details?id=dev.vishnuv.cube_coach&hl=en_US&gl=US)
- Cube Coach (AZ Tech Hub): 7 short lessons with plain words ("turn the right side up") and how to hold the cube; real-time camera mode that checks every turn; "flashcards bring back the cases you miss until you know them" — [Play](https://play.google.com/store/apps/details?id=com.az.games&hl=en_US&gl=US)
- Cube Coach: Rubik's Trainer (DreamBuilders): beginner video lessons, layer-by-layer or CFOP guidance, "Grade Me" stage-by-stage review of a solve, name-that-case quiz and "smart practice repeats the algorithms you miss" for 189 speedcubing algorithms, live battles, social feed — [Play](https://play.google.com/store/apps/details?id=com.cubecoach.app&hl=en_US&gl=US)
- Scrmbld: 8 steps starting from a "white flower"; "every case is taught, practised and tested on a 3D cube"; each step ends on the learner's real cube with a pocket sheet of the four last-layer algorithms — [Play](https://play.google.com/store/apps/details?id=com.scrmbld.app&hl=en_US&gl=US)
- CubeEasy: seven steps on one screen, starting with a daisy; watch the formula and follow on your own cube; entirely free with no ads — [iTunes Search API, US](https://itunes.apple.com/search?term=learn+rubik+cube&entity=software&country=us&limit=50)
- Cubiq (Crown Banana): claims to explain "why each step works", with common mistakes and trivia — [Play](https://play.google.com/store/apps/details?id=com.cubiq.app&hl=en_US&gl=US)
- CuberPal: guided beginner lessons then a CFOP path; spaced-repetition practice, but for speedcubing algorithm sets (F2L, OLL, PLL, COLL, ZBLL); video analysis of recorded solves — [CuberPal guide](https://www.cuberpal.com/guides/best-rubiks-cube-app-for-beginners); [App Store](https://apps.apple.com/us/app/id6758110729)
- Cuber Lounge: guided solves where each right move plays the next note of a song — [Play](https://play.google.com/store/apps/details?id=com.cuberlounge.app&hl=en_US&gl=US)

**Method, input and cube**
- Every teaching app above whose description names its method teaches the layer-by-layer beginner method, usually in 7 or 8 stages; those that list their stages begin with the white cross, and only Scrmbld ("white flower") and CubeEasy ("make a daisy") mention the daisy — [Scrmbld](https://play.google.com/store/apps/details?id=com.scrmbld.app&hl=en_US&gl=US); [Cubi](https://play.google.com/store/apps/details?id=app.trycubi&hl=en_US&gl=US); [AZ Cube Coach](https://play.google.com/store/apps/details?id=com.az.games&hl=en_US&gl=US)
- Camera scanning is the headline of most solvers and several say it replaces manual entry ("No more tapping in 54 stickers by hand") — [Maimon, Play](https://play.google.com/store/apps/details?id=appinventor.ai_itiel_maimon.Rubiks_cube&hl=en_US&gl=US)
- Scanning draws complaints: colour errors on big cubes and shadows read as wrong colours (Cube Solver - Scan & Solve, 12/14/2025); "the camera option is what made it a 1 star" (ASolver, 07/10/2023) — [Scan & Solve](https://apps.apple.com/us/app/id6446096806); [ASolver](https://apps.apple.com/us/app/id1505663005)
- Manual entry draws complaints too: "You have to select each different color for each cube which at first is kinda hard" (Rubix Cube Solver, 03/24/2024) — [App Store](https://apps.apple.com/us/app/id784085951)

### Inferences
- A lesson that runs "why → worked example → learn the move in three fading forms → recognition quiz → coached practice → three unaided goes" has no equivalent in any description I read. The closest are Cubi (move-by-move checking, bite-size lessons), Scrmbld ("taught, practised and tested") and 1Cube (fading help).
- No app describes a mastery gate that requires solving without hints before moving on, and none describes scheduled review of beginner stages days later. Spaced repetition exists only for speedcubers' algorithm sets (CuberPal, DreamBuilders' Cube Coach) and for missed flashcards (AZ Cube Coach).
- "Works without a cube" and "helps with my real cube using the same steps as the lessons" are rarely combined. Cubi is screen-first with no solver; Wurfel, 1Cube and Cube Mentor are real-cube-first. Cube Buddy: Solve & Speedcube and Maimon's app do both.
- Solver apps hand a real cube a machine solution unrelated to anything taught. Only a few newcomers say their real-cube help follows the taught stages (Cube Buddy: Solve & Speedcube, Cube Mentor, Kipton's, 1Cube, Wurfel).
- Because camera scanning is expected, an app with manual entry only must make entry easy and catch mistakes kindly; reviews show that both scanning and tapping are sore points, so neither is a solved problem.

### Gaps
- None of this was verified in the apps. Whether Cubi's lessons include recognition questions, whether Maimon's "Teach me" checks moves, and how any app behaves after repeated mistakes are unknown.
- I found no independent review (Common Sense Media, educational app review sites) of any cube-teaching app; searches returned none.
- Lesson structure for Solve The Cube: Learn & Race, Cube Tutor and CubeCoach (Pelton) is known only from one-paragraph descriptions.

## 4. Which apps target children under 12, and how?

### Takeaway
No app with meaningful traction is built for children. The only ones that speak to children directly are brand-new and unrated: 1Cube (voice coaching "made for kids", per-child progress), Cube Buddy - Learn & Solve ("kid-safe", cartoon visuals), Wurfel ("written so a child can follow") and Madame Silly's Cube Helper. None of them mentions a parental gate, and Cubi, the closest in shape to a children's course, says it is "made for everyone".

### Cited Findings
- 1Cube: "Kind, short voice coaching made for kids. No scolding, no rushing"; "progress is saved for each child"; simple wording such as "Turn the top to the left"; no account, no ads, no uploads; Play Families Policy badge; free — [Play](https://play.google.com/store/apps/details?id=com.zerooneo.onecube&hl=en_US&gl=US); [App Store](https://apps.apple.com/us/app/id6839483248)
- 1Cube's App Store page shows no "Made for Kids" label or age band; it is rated 4+ in Education — [App Store](https://apps.apple.com/us/app/id6839483248)
- Cube Buddy - Learn & Solve: "the friendly, kid-safe way to learn the magic cube", bright cartoon visuals, encouraging messages, progress stars, no ads, no sign-in, offline; 1 rating of 1 star; not updated since Jun 1 2026 — [App Store](https://apps.apple.com/us/app/id6772130065)
- Wurfel: "The steps are written so a child can follow them"; Play Families Policy badge; no account, ads, subscription or tracking — [Play](https://play.google.com/store/apps/details?id=app.wurfel.mobile&hl=en_US&gl=US)
- Madame Silly's Cube Helper: "kid-friendly interface with emoji", "parents looking for educational screen time", mnemonics, free with no ads or purchases; 1 rating; static 8-step tutorial with swipe navigation — [iTunes Search API, US](https://itunes.apple.com/search?term=learn+to+solve+cube+kids&entity=software&country=us&limit=50)
- Kipton's Cube Solver: "from a curious kid solving their first cube"; includes a Floppy Cube "perfect for little hands" — [iTunes Search API, US](https://itunes.apple.com/search?term=rubik+cube+lessons&entity=software&country=us&limit=50)
- Cubi: mascot (a chameleon), cartoon cube style, streaks and treasure chests, but "MADE FOR EVERYONE … never touched a cube, gave up years ago or want to get into speedcubing"; onboarding asks why you want to learn and how much time you have — [Play](https://play.google.com/store/apps/details?id=app.trycubi&hl=en_US&gl=US)
- Maimon's app answers "Is it suitable for kids and complete beginners? Yes" in its FAQ while declaring data used to track the user and showing ads — [Play](https://play.google.com/store/apps/details?id=appinventor.ai_itiel_maimon.Rubiks_cube&hl=en_US&gl=US); [App Store](https://apps.apple.com/us/app/id1462586503)
- AZ Tech Hub's Cube Coach carries the Families Policy badge and says full-screen ads are shown only "for players 13 and over" — [Play](https://play.google.com/store/apps/details?id=com.az.games&hl=en_US&gl=US)
- Other apps with the Play Families Policy badge: Cubik's, Cubiq (both), Kubo Virtual Speedcube, Cubist, Kruxmind, Magic Cube Simulator — [Cubik's](https://play.google.com/store/apps/details?id=com.manojbhatt.cubiks&hl=en_US&gl=US); [Cubiq](https://play.google.com/store/apps/details?id=com.cubiq.app&hl=en_US&gl=US); [Kubo](https://play.google.com/store/apps/details?id=com.kubo.virtualcube&hl=en_US&gl=US)
- A hands-on GoCube review that involved an 11-year-old reported that the app made learning fun, gave instant feedback on wrong moves and laid lessons out on a videogame-style map (from the search snippet; article not read in full) — [E&T hands-on review, June 2020](https://eandt.theiet.org/2020/06/10/hands-review-gocube-smart-rubiks-cube)
- A grandparent's review of Rubix Cube Solver says a granddaughter solved a cube with it though entering colours was hard at first — [App Store](https://apps.apple.com/us/app/id784085951)
- Schools: Rubik's "You Can Do the Rubik's Cube" programme lends classroom cube kits with printed curriculum, templates and certificates; I found no app attached to it — [WeAreTeachers](https://www.weareteachers.com/contest/rubiks-cube-giveaway/); [DonorsChoose project](https://www.donorschoose.org/project/you-can-do-the-cube/9354256)
- A 2026 EDULEARN conference paper concludes the cube can be an effective, low-cost teaching tool for STEM competencies — [IATED digital library](https://library.iated.org/view/RYBAK2026RUB)

### Inferences
- A parental gate in front of purchases is not mentioned in any listing, including the child-facing ones. Stating it would be a visible difference for parents.
- The child-facing newcomers lean on the camera and a physical cube (1Cube, Wurfel) or are thin (Cube Buddy by fly sky at 1.2 MB, Madame Silly's static steps). A full course for 7-to-10-year-olds that works on screen with no cube is not on offer.
- 1Cube is the one to watch for this audience: free, private, child-worded, with voice. Its weaknesses on paper are that it needs a cube and a camera, is three weeks old and has no ratings.
- The official brand has vacated the space: the only live Rubik's-branded cube app requires a smart cube and has not been updated on iOS since September 2024.

### Gaps
- No evidence on how children actually fare with any of these apps; there are almost no reviews of the child-facing ones.
- Could not confirm Kids-category placement or age bands for any app.
- Did not find school- or club-oriented cube apps (class accounts, teacher dashboards); none surfaced in store searches.

## 5. What do store pages emphasise, and which keywords do they target?

### Takeaway
Titles and subtitles are stuffed with "solver", "scan", "3D", "timer" and cube sizes; the dominant promise is instant relief ("Stuck on a cube? Get the 3D solution in seconds"). The newer teaching apps all use one counter-line, "doesn't just solve it — teaches YOU to solve it", attack YouTube videos and notation charts, and borrow Duolingo's vocabulary (streaks, XP, daily goals, a mascot).

### Cited Findings
- Subtitles of the leaders: Cube Solver 3D "2x2, 3x3, 4x4, 5x5, Pyraminx"; ASolver "Rubiks cube solver with camera"; 21Moves "How to Solve a 3x3 Magic App"; Cube Solver - Scan & Solve "Camera, 3D Guide, 2x2 to 17x17"; Maimon "Scan, 3D Guide, Timer & 3x3"; Rubix Cube Solver "Solve your Speedcube 3D Puzzle" — [Cube Solver 3D](https://apps.apple.com/us/app/id1673039373); [ASolver](https://apps.apple.com/us/app/id1505663005); [21Moves](https://apps.apple.com/us/app/id1533263247); [Scan & Solve](https://apps.apple.com/us/app/id6446096806); [Maimon](https://apps.apple.com/us/app/id1462586503); [Valio](https://apps.apple.com/us/app/id784085951)
- Subtitles of the teachers: Cubi "Beginner 3x3 puzzle lessons"; 1Cube "Learn to solve 2x2 to 5x5"; Wurfel "Learn to solve 2x2, 3x3, 4x4"; Cube Buddy "Rubik's Step-by-step 3x3" and "3x3 cube tutor and timer"; Kipton's "Solve any cube, step by step"; CuberPal "AI Trainer for CFOP, OLL & PLL" — [Cubi](https://apps.apple.com/us/app/id6828014930); [1Cube](https://apps.apple.com/us/app/id6839483248); [Wurfel](https://apps.apple.com/us/app/id6767935139); [Cube Buddy](https://apps.apple.com/us/app/id6772130065); [Cube Buddy S&S](https://apps.apple.com/us/app/id6826172419); [Kipton's](https://apps.apple.com/us/app/id6792980437); [CuberPal](https://apps.apple.com/us/app/id6758110729)
- Headline claims of solvers: move counts ("14 moves or less", "~27 moves", "22 moves or less", "under 21 moves", "18 Moves"), number of puzzles, "8 million cubes solved", scan speed — [LOLAGRE](https://play.google.com/store/apps/details?id=com.jeffprod.cubesolver&hl=en_US&gl=US); [Valio](https://apps.apple.com/us/app/id784085951); [21Moves](https://apps.apple.com/us/app/id1533263247); [Uthus](https://play.google.com/store/apps/details?id=com.uthus.cubesolver&hl=en_US&gl=US)
- The shared teacher line: "doesn't just solve it — it teaches YOU to solve it" (DreamBuilders), "Most cube apps solve the puzzle for you. Cube Coach teaches you" (Small Change Big Difference), "a cube solver and a teacher in one" (Wurfel), "built to teach, not just to answer" (Kipton's) — [DreamBuilders](https://play.google.com/store/apps/details?id=com.cubecoach.app&hl=en_US&gl=US); [Small Change](https://play.google.com/store/apps/details?id=dev.vishnuv.cube_coach&hl=en_US&gl=US); [Wurfel](https://play.google.com/store/apps/details?id=app.wurfel.mobile&hl=en_US&gl=US); [Kipton's](https://itunes.apple.com/search?term=rubik+cube+lessons&entity=software&country=us&limit=50)
- The shared enemy: "No memorizing 50-page PDFs. No pausing and rewinding YouTube videos" (Maimon); "No videos to pause and no confusing notation charts" (Cubi); "no scrubbing back through a video, no guessing what 'R U R' U'' is supposed to mean" (Cube Mentor) — [Maimon](https://play.google.com/store/apps/details?id=appinventor.ai_itiel_maimon.Rubiks_cube&hl=en_US&gl=US); [Cubi](https://play.google.com/store/apps/details?id=app.trycubi&hl=en_US&gl=US); [Cube Mentor](https://play.google.com/store/apps/details?id=dev.vishnuv.cube_coach&hl=en_US&gl=US)
- Gamification as a selling point: Cubi (daily goals, streaks, XP, treasure chests, weekly chart), Maimon (levels, badges, daily challenges, shareable achievement cards), DreamBuilders (XP, ranks from "White Cross Rookie" to "Speedcubing Legend"), Scrmbld (quests, trophies) — [Cubi](https://play.google.com/store/apps/details?id=app.trycubi&hl=en_US&gl=US); [Maimon](https://play.google.com/store/apps/details?id=appinventor.ai_itiel_maimon.Rubiks_cube&hl=en_US&gl=US); [DreamBuilders](https://play.google.com/store/apps/details?id=com.cubecoach.app&hl=en_US&gl=US); [Scrmbld](https://play.google.com/store/apps/details?id=com.scrmbld.app&hl=en_US&gl=US)
- One user called Maimon's app reminiscent of Duolingo for Rubik's cubes (from a search snippet of a third-party listing page) — [mwm.ai listing](https://mwm.ai/apps/rubik-s-cube-solver-tutorial/1462586503)
- Keyword practice: descriptions repeat misspellings and synonyms on purpose, e.g. "also spelled rubix cube or rubiks cube, and sometimes called the Magic Cube" (Maimon) and "cube, magic-cube, robix cube" (Uthus); several apps borrow rivals' names as keywords ("cube cipher", "cubex fastest cube solver", "rgb cube solver") — [Maimon](https://play.google.com/store/apps/details?id=appinventor.ai_itiel_maimon.Rubiks_cube&hl=en_US&gl=US); [Uthus](https://play.google.com/store/apps/details?id=com.uthus.cubesolver&hl=en_US&gl=US); [JedyApps](https://play.google.com/store/apps/details?id=com.rubikscube.cubesolver.speedcube&hl=en_US&gl=US); [CubeX](https://play.google.com/store/apps/details?id=diozz.cubex&hl=en_US&gl=US); [Easy Cube](https://play.google.com/store/apps/details?id=ai.cubesolver3d.scanner.cubetimer.magic.cube.game&hl=en_US&gl=US)
- Trademark handling: many avoid "Rubik's" in the title ("Magic Cube", "Cube Solver", "puzzle cube") and add a disclaimer that RUBIK'S is a trademark of Spin Master Toys UK Limited; others use "Rubik's" or "Rubix" in the title anyway — [Scan & Solve](https://apps.apple.com/us/app/id6446096806); [DreamBuilders](https://play.google.com/store/apps/details?id=com.cubecoach.app&hl=en_US&gl=US); [SOLCUB blog](https://www.solcub.com/2026/12/best-rubiks-cube-solver-apps-with.html)
- Privacy as a headline appears only among newcomers: "No account, no ads, and no pictures or video are uploaded" (1Cube); "No account, no ads, no subscription, no tracking" (Wurfel); "no account, no ads, no analytics" (Cube Buddy: Solve & Speedcube) — [1Cube](https://play.google.com/store/apps/details?id=com.zerooneo.onecube&hl=en_US&gl=US); [Wurfel](https://play.google.com/store/apps/details?id=app.wurfel.mobile&hl=en_US&gl=US); [Cube Buddy S&S](https://apps.apple.com/us/app/id6826172419)
- Developer-run "best apps" articles are part of the marketing: CuberPal and SOLCUB each publish 2026 roundups that rank their own app first — [CuberPal guide](https://www.cuberpal.com/guides/best-rubiks-cube-app-for-beginners); [SOLCUB blog, Dec 4 2026](https://www.solcub.com/2026/12/best-rubiks-cube-solver-apps-with.html)
- Localisation breadth is common: Scan & Solve lists 47 languages, Maimon 35, Cube Solver 3D 14, Cubi 12 — [Scan & Solve](https://apps.apple.com/us/app/id6446096806); [Maimon](https://apps.apple.com/us/app/id1462586503); [Cube Solver 3D](https://apps.apple.com/us/app/id1673039373); [Cubi](https://play.google.com/store/apps/details?id=app.trycubi&hl=en_US&gl=US)

### Inferences
- Likely search terms to compete on, read off the titles: "rubik's cube solver", "cube solver", "how to solve a rubik's cube", "learn to solve", "3x3", "cube tutorial", "cube coach", "magic cube", "rubix". "For kids" is almost unused in titles and subtitles.
- "Teaches you, not solves for you" is no longer a distinctive line; at least six apps use it. What none of them says is "your child will solve it alone, without this app" or anything about a parent's concerns (no ads, purchases behind a gate, nothing collected) as the lead message.
- English-only at launch is a handicap against 12-to-47-language rivals in non-English stores, but not in the US, UK, AU and NZ stores this review covers.

### Gaps
- Screenshots were not viewable through the tools used, so what the first screenshots show is unknown; this section rests on titles, subtitles and descriptions only.
- No keyword-volume or ranking data (AppFigures, Sensor Tower) was accessible; AppBrain returned 403.
- Search-result position for "rubik's cube for kids" and similar on the App Store was not measured.

## 6. Where are the clear gaps?

### Takeaway
What almost nobody offers is the combination: a real course for young children that teaches understanding and recognition, makes the child do it unaided, brings stages back days later, works with no cube, then helps with the child's own cube using the same steps, with no ads, no data, and one gated purchase. Individual pieces now exist in scattered week-old apps, so the edge is the whole and its execution, not any single feature.

### Cited Findings
- Incumbents with reach do not teach to independence: the top apps by installs describe themselves as solvers that output machine solutions of roughly 20–27 moves — [LOLAGRE](https://play.google.com/store/apps/details?id=com.jeffprod.cubesolver&hl=en_US&gl=US); [CubeX](https://play.google.com/store/apps/details?id=diozz.cubex&hl=en_US&gl=US); [ASolver](https://play.google.com/store/apps/details?id=ru.bnice.asolver&hl=en_US&gl=US)
- The teaching apps have no audience yet: Cubi has 10+ Android installs and no iOS ratings, 1Cube 50+ installs, Wurfel 7 iOS ratings, and 32 of 37 teaching-worded iOS apps released in 2026 have 11 or fewer ratings — [Cubi](https://play.google.com/store/apps/details?id=app.trycubi&hl=en_US&gl=US); [1Cube](https://play.google.com/store/apps/details?id=com.zerooneo.onecube&hl=en_US&gl=US); [Wurfel](https://apps.apple.com/us/app/id6767935139); [iTunes Search API, US](https://itunes.apple.com/search?term=rubik+cube+lessons&entity=software&country=us&limit=50)
- The official brand's free, ad-free teaching app with voice guidance is no longer returned for the US store — [iTunes Lookup API](https://itunes.apple.com/lookup?id=1504482335&country=us); [RAWG](https://rawg.io/games/rubiks-official-cube)
- Users ask for the "why": a GoCube reviewer (01/19/2025) wants more explanation of why the algorithms work — [GoCube App Store](https://apps.apple.com/us/app/gocube/id1451476777)
- Pace is a complaint: Rubik's Connected's videos are "too fast" with no scrubbing, and a parent says children struggle with the 30-plus minutes of concentration (search snippet) — [Rubik's Connected App Store](https://apps.apple.com/us/app/rubiks-connected/id1523657401); [EFTM](https://eftm.com/2021/04/review-rubiks-connected-cube-learn-to-solve-the-unsolveable-207644)
- Ads and paywalls are complaints in the leaders: "Way to many freakin adds", described as inappropriate (Cube Solver 3D, 03/11/2025); "forcing people to pay for stuff it's just outrageous" (21Moves, 05/26/2024); long ads before solving (ASolver, 07/10/2023) — [Cube Solver 3D](https://apps.apple.com/us/app/id1673039373); [21Moves](https://apps.apple.com/us/app/id1533263247); [ASolver](https://apps.apple.com/us/app/id1505663005)
- Aggressive pricing exists at the top: a weekly subscription of $9.99 (Scan & Solve), "Unlimited Access" up to $74.99 (21Moves), virtual-currency packs to $199.99 (CubeStation on Android) — [Scan & Solve](https://apps.apple.com/us/app/id6446096806); [21Moves](https://apps.apple.com/us/app/id1533263247); [CubeStation Play](https://play.google.com/store/apps/details?id=com.gan.cubestation&hl=en_US&gl=US)
- Spaced repetition is offered only for speedcubing algorithms, not for a beginner's stages — [CuberPal App Store](https://apps.apple.com/us/app/id6758110729); [DreamBuilders](https://play.google.com/store/apps/details?id=com.cubecoach.app&hl=en_US&gl=US)
- Features rivals have that the new app lacks: voice (1Cube's voice coaching; Rubik's Official Cube's voice guidance; spoken moves in Cube — Learn & Solve and Cube Tutor), camera scan (nearly all), 2x2 as an easier first puzzle (Cube Buddy by fly sky, Wurfel, Kipton's), colour-blind palettes and own-cube colour calibration (Wurfel, AZ Cube Coach), per-child profiles (1Cube), timers (most), many languages — [1Cube](https://play.google.com/store/apps/details?id=com.zerooneo.onecube&hl=en_US&gl=US); [iPhoneAddict](https://iphoneaddict.fr/apps/jeux/rubiks-official-cube.html); [Wurfel](https://play.google.com/store/apps/details?id=app.wurfel.mobile&hl=en_US&gl=US); [AZ Cube Coach](https://play.google.com/store/apps/details?id=com.az.games&hl=en_US&gl=US); [Cube Buddy](https://apps.apple.com/us/app/id6772130065); [iTunes Search API, US](https://itunes.apple.com/search?term=learn+rubik+cube&entity=software&country=us&limit=50)

### Inferences
Gaps that look real (no app, or almost none, claims them):
- **A course designed for 7-to-10-year-olds.** Child-facing apps are either camera coaches (1Cube, Wurfel) or thin. None combines short lessons, child wording, and a full path.
- **Teaching recognition ("what do I do when").** Quizzes exist for notation (Cube Buddy: S&S) and speedcubing cases (DreamBuilders); Scrmbld says cases are "tested". A "spot what to do" step in every beginner lesson is otherwise absent.
- **Unaided practice as the pass mark.** No description says a go with help does not count, or requires several clean solo attempts.
- **Review days later.** No beginner app schedules warm-ups of finished stages.
- **An explicit end state of not needing the app.** Several say "learn to solve it yourself"; none frames graduation (solving the whole cube alone, twice) as the finish line.
- **Yellow on top with a daisy start.** Nearly every rival starts at the white cross; only Scrmbld and CubeEasy use the daisy.
- **The parent offer.** No ads, no account, no analytics, offline, one purchase behind a parental gate: no competitor states the whole set, and none mentions a parental gate at all. The nearest are Wurfel ($2.99 one-time, no ads, but collects device ID) and 1Cube (free, nothing collected).
- **Same steps in lessons and on the real cube, with no camera.** Present only in a few unrated newcomers, most of them camera-led.

Things to weigh against the new app:
- **Cubi is the nearest rival in shape** (8 stages with almost the same names, on-screen cube, checked moves, mascot, no account, no ads), launched six weeks earlier on both stores in 12 languages. Its openings: a subscription or a $99.99 lifetime price, only stage 1 free, no real-cube help, analytics including coarse location, an all-ages pitch, and no stated recognition practice, unaided test or review.
- **1Cube is the nearest rival in audience** (children, kind voice, private, free). It needs a cube and a camera.
- **No voice narration** is the most visible omission for 7-year-olds who read slowly; two child-facing rivals speak.
- **No camera** runs against the category's main expectation; the listing will need to present colour tapping as simple and forgiving.
- **The flood itself is a risk:** dozens of look-alike apps appeared in six months, so store search is crowded with similar words, and more will come. Ratings and a clear children's position will matter more than any feature claim.

### Gaps
- Whether the claimed gaps hold inside the apps (as opposed to their descriptions) needs hands-on testing of at least Cubi, 1Cube, Wurfel, Maimon's app and Cube Buddy: Solve & Speedcube.
- What parents of 7-to-10-year-olds search for, and whether they would pay once for a cube course, was outside this scope and has no data here.
- Trend direction for the incumbents (growing or declining) could not be measured without paid app-intelligence data.
