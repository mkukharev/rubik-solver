# Accessibility, child-safety compliance, parental gates and paywall design for a children's educational app (state of play, 20 December 2026)

Scope reminder: free app with one non-consumable unlock; ages 7–10; no ads, accounts, analytics or network use; Unity 6000.3; iOS first, Android later; developer in New Zealand; worldwide English-speaking release. Labels used below: **[LAW]** binding law, **[STORE]** store rule that blocks approval, **[STD]** voluntary standard, **[REC]** recommendation. Every date is the date of the rule or page version cited. Nothing here is legal advice.

---

## 1. Colour-blindness and the six cube colours

### Takeaway
Red-green deficiency (about 1 boy in 12 to 1 in 20) collapses the cube's orange/green and red/green pairs, and tritan deficiency collapses orange/red and yellow/white; no six-colour palette that still reads as "a Rubik's cube" fixes this by hue alone, so the cube needs a second channel (symbol, pattern or letter on each sticker, and colour names in text) that is available without hunting through settings. Apple's own test for its "Differentiate Without Color Alone" label is "can you use the app in Grayscale?", and the app's current palette fails that test for red/blue, orange/green and yellow/white.

### Cited Findings

**Prevalence**
- A review puts colour vision deficiency at 8% of males and 0.4% of females of European Caucasian descent (population estimate, not a school count) — [PMC6698162](https://pmc.ncbi.nlm.nih.gov/articles/PMC6698162)
- A study of 4,005 California preschoolers (ages 3–6) found about 1 in 20 Caucasian boys colour blind, the highest of four ethnic groups, and 0–0.5% of girls in every group — [American Academy of Ophthalmology](https://aao.org/newsroom/news-releases/detail/caucasian-boys-show-highest-prevalence-of-color-bl)
- Among 1,305 Black schoolchildren in Durban, 4.2% of boys and 0.6% of girls were affected, so rates vary by population — [BMC Research Notes via DOAJ](https://doaj.org/article/97543f6827394fdc8f56a5c5e5264136)
- Deuteranomaly (weak green) is the single most common form, roughly half of all red-green cases, about 5% of males — [Science Insights](https://scienceinsights.org/how-common-is-red-green-color-blindness/)
- Game Accessibility Guidelines quote "around 8-10% of males" with red/green difficulty — [Game Accessibility Guidelines](https://gameaccessibilityguidelines.com/ensure-no-essential-information-is-conveyed-by-a-colour-alone/)

**Which cube colours get confused (community and design sources)**
- A speedcube retailer's guide says orange and green are the most commonly confused pair for colour-blind solvers, sometimes with red; they "look a little grey" when contrast is low. Its main recommendation is a cube with a darker green — [SpeedCube.us](https://www.speedcube.us/blogs/speedcubing_news_and_advice/best-cubes-for-colorblind-solvers)
- Commenters on the same page report yellow/white, yellow/orange, orange/red and green/yellow confusion; one prefers stickered cubes because stickerless plastic makes green and yellow look alike; one draws a Sharpie X on white stickers (a non-colour cue); one mentally remaps white→black, orange→purple, red→pink — [SpeedCube.us](https://www.speedcube.us/blogs/speedcubing_news_and_advice/best-cubes-for-colorblind-solvers)
- Designer Kyo Takano's "Color Universal Rubik's Cube" (2022): green and orange are "barely distinguishable" to red-green colour-blind people (deutan and protan), and orange and yellow are close in hue even for normal vision; he searched the HCL perceptual colour space for six tones and checked them with deficiency simulations — [Designboom](https://www.designboom.com/design/kyo-takano-color-universal-rubiks-cube-06-03-2022/)
- Takano notes the standard scheme "has continued to this day, only as a mere convention" — [Designboom](https://www.designboom.com/design/kyo-takano-color-universal-rubiks-cube-06-03-2022/)

**What competition rules and manufacturers do**
- WCA Regulations (version dated 1 April 2026), 3d2: colours must be solid, one uniform colour per face, and "Each color must be clearly distinct from the other colors" — [WCA Regulations](https://www.worldcubeassociation.org/regulations/)
- WCA 3d1b: colour-blind competitors "who cannot distinguish between the necessary number of colors" may use coloured parts with additional uniform colours or patterns, with Delegate approval; 3d1a: blind competitors may use textured puzzles with a different texture per face — [WCA Regulations](https://www.worldcubeassociation.org/regulations/)
- Colour-blind sticker sets (Cubesmith designs) existed by 2009 and their competition legality was debated on the WCA forum — [WCA forum archive](https://www.worldcubeassociation.org:443/archive/forum_topics/568)
- ColorADD is a symbol code that represents colours with small shapes, made for colour-deficient people — [Chromaphobe](https://chromaphobe.com/?p=732)
- Tactile cubes solvable by touch exist (reported by Smithsonian; details not opened) — [Smithsonian Magazine](https://www.smithsonianmag.com/smart-news/these-rubiks-cubes-can-be-solved-with-touch-alone-24701991/)

**Colour-blind-safe palettes**
- Okabe–Ito (2008; popularised by Bang Wong in Nature Methods 2011): orange #E69F00, sky blue #56B4E9, bluish green #009E73, yellow #F0E442, blue #0072B2, vermillion #D55E00, reddish purple #CC79A7, black #000000 — [ConceptViz reference](https://conceptviz.app/blog/okabe-ito-palette-hex-codes-complete-reference); orange, sky blue and black confirmed at [NYU Siegal lab](https://siegal.bio.nyu.edu/color-palette/)
- Deuteranopia is the usual design target for palette work because it is the most common — [Martin Krzywinski](https://mk.bcgsc.ca/colorblind/)

**What games do, and what the guidelines say**
- Game Accessibility Guidelines: "Wherever you can, use colour as a back-up for another means of communicating the information" (text, symbol, pattern or shape), either on by default or via a setting — [Game Accessibility Guidelines](https://gameaccessibilityguidelines.com/ensure-no-essential-information-is-conveyed-by-a-colour-alone/)
- The same guideline calls full-screen colour filters "a blunt instrument", says to design against a simulator at full (100%) severity, and says "Orange Vs blue works for the three most common three types" — [Game Accessibility Guidelines](https://gameaccessibilityguidelines.com/ensure-no-essential-information-is-conveyed-by-a-colour-alone/)
- Named best-practice examples: Two Dots and Hue colour-blind modes, Puzzle Retreat (symbol integrated with colour by default), Splatoon colour lock, FTL colour-blind mode — [Game Accessibility Guidelines](https://gameaccessibilityguidelines.com/ensure-no-essential-information-is-conveyed-by-a-colour-alone/)
- A colour-mixing puzzle game adds a pattern layer in colour-blind mode (a grid of squares on blue strokes, dots on yellow) instead of recolouring (attribution from a search summary; story page not opened) — [App Store story](https://apps.apple.com/gb/story/id1510045637)
- A puzzle designer found that pairing shapes with colours on the player pieces alone is not enough; the symbols must also appear on every obstacle that refers to that colour (attribution from a search summary) — [Game Developer](https://gamedeveloper.com/design/hand-drawn-colour-blind-friendliness-she-remembered-caterpillars)
- Apple HIG (Accessibility): "Convey information with more than color alone"; "Offer visual indicators, like distinct shapes or icons, in addition to color"; "Consider allowing people to customize color schemes such as chart colors or game characters" — [Apple HIG Accessibility](https://developer.apple.com/design/human-interface-guidelines/accessibility)
- Apple's label criteria for "Differentiate Without Color Alone": "Ideally, your app should be designed by default to convey information using more than color alone. Using a setting to invoke this experience should be a last resort or stop-gap solution"; test with the Grayscale colour filter: "If you can't use your own app in grayscale, rethink your app's design" — [Apple, evaluation criteria](https://developer.apple.com/help/app-store-connect/manage-app-accessibility/differentiate-without-color-alone-evaluation-criteria)
- Same page: "a game may distinguish teams using symbols, in addition to representing them with colors"; "Differences like a red square or green circle are perceivable by all sighted users" — [Apple, evaluation criteria](https://developer.apple.com/help/app-store-connect/manage-app-accessibility/differentiate-without-color-alone-evaluation-criteria)

### Inferences

**My own simulation of the app's palette (not a cited source).** Method: the six sticker colours from `unity/Assets/Scripts/App/CubeView.cs` (yellow #ffd60a, orange #ff7a00, green #00a84f, white #f8f8f4, red #d9122b, blue #1460d8) and the UI colours from `Ui.cs`, passed through the Machado–Oliveira–Fernandes (2009) dichromacy matrices at full severity in linear RGB, then compared with CIEDE2000 (ΔE00). Matrices typed from memory of the published values; treat numbers as indicative and re-check in a simulator such as Colour Oracle.

| View | Closest sticker pairs (ΔE00; normal-vision minimum is 28) |
|---|---|
| Normal | orange/red 28.0, yellow/white 29.1, yellow/orange 31.6 |
| Deuteranopia | **green/red 9.0**, yellow/orange 13.0, orange/green 15.7, orange/red 17.3 |
| Protanopia | **orange/green 6.6**, yellow/green 18.9, yellow/orange 20.0 |
| Tritanopia | **orange/red 14.3**, green/blue 19.6, yellow/white 20.0 |

- This matches the community reports: orange/green and red/green for red-green deficiency, orange/red and yellow/white for the rest.
- **Grayscale (Apple's test) fails.** Luminance contrast between stickers: red/blue 1.10:1, orange/green 1.20:1, yellow/white 1.33:1, green/red 1.65:1. Three pairs are effectively the same grey.
- **Pink ("do this", #ea1f78) is not safe as a colour-only signal.** Simulated deuteranopia turns it olive-grey (#8E8973), ΔE00 9.8 from the green sticker; tritanopia turns it red (#FF004B), ΔE00 8.2 from orange and 9.6 from red. The project rule "pink always and only means do this" therefore needs a shape or motion partner (arrow, outline, pulse, hand) every time it is used on or near the cube.
- **Good green (#0a8f4d) is the green sticker** to everyone (ΔE00 8.5) and close to the red sticker for deuteranopes (10.0); **Gold (#f5b400) is the yellow sticker** (10.1 normal, 5.9 deutan). A tick or star shape must carry "right" and "reward", not the colour.
- Swapping to Okabe–Ito hues does not rescue a six-colour cube: mapped naively (red→vermillion, orange→orange, green→bluish green), simulated deuteranopia gives yellow/orange 11.6 and red/orange 12.5, and tritanopia gives blue/green 12.4. A cube needs three warm colours plus white, and those are exactly what dichromats lose. Palette tuning helps at the margin; a second channel is what solves it.
- Tuning that keeps the cube recognisable: separate the confusable pairs by **lightness** (darker green and red, lighter and yellower orange, a warmer or cooler white against a saturated yellow), as the cubing community does with "darker green". Target: every confusable pair differs clearly in grey value.
- Because the app's goal is a child solving a real cube without the app, symbols on stickers are best treated as an aid the child or parent can switch on (offered once, early, in plain words such as "Some colours look the same to me"), while the **default** already avoids colour-only meaning everywhere else: colour names in text where a colour is referred to, labelled swatches in "My real cube", shape-coded hints. That would still satisfy Apple's wording, which allows a setting where colour is inherent to the content.
- Symbols must appear everywhere a colour is referred to (stickers, the colour-picker, instructions such as "find the red and blue edge", diagrams), following the Caterpillars lesson.
- Roughly one boy per class of 30 is affected (8% of ~15 boys), so this is a mainstream case for a 7–10 audience, and many children that age have not been diagnosed.

### Gaps
- Takano's six hex values were not found; Designboom does not publish them.
- No peer-reviewed study of cube-colour confusion under specific deficiencies was found; the evidence is community reports plus my simulation.
- I could not open Rubik's own "Sensory" cube page (404), so nothing about it is cited.
- No source found for how existing cube apps (solvers, timers) implement colour-blind modes.
- Prevalence figures for New Zealand children specifically were not searched.

---

## 2. WCAG 2.2, WCAG 3, EN 301 549 and the European Accessibility Act

### Takeaway
WCAG 2.2 AA remains the working standard (WCAG 3 is still a draft); the criteria that bite on this app are 1.4.1 (colour), 1.4.3/1.4.11 (4.5:1 text, 3:1 graphics), 2.5.7/2.5.1 (a no-drag way to turn the cube), 2.5.8 (24 px floor; platforms say 44 pt/48 dp, and child research says far larger) and 1.4.4 (200% text). The European Accessibility Act very probably does not legally bind this app, so WCAG here is a quality bar and the basis for Apple's accessibility labels, not a legal duty.

### Cited Findings

**Status of the standards**
- WCAG 2.2 is a W3C Recommendation; the current published version is dated 12 December 2024 — [W3C WCAG 2.2](https://www.w3.org/TR/WCAG22/)
- WCAG 3.0 is an incomplete Working Draft (a March 2026 draft was published for review; W3C pages also reference a September 2026 draft); W3C says it is "intended to develop into a W3C Standard in a few years" and WCAG 2 will not be deprecated for several years after that — [W3C WAI news, March 2026](https://www.w3.org/WAI/news/2026-03-03/wcag3); [WCAG 3 Introduction](https://www.w3.org/WAI/WCAG3)
- EN 301 549 v4.1.1 was adopted on 24 August 2026 and published by ETSI on 2 September 2026; it moves from WCAG 2.1 AA to WCAG 2.2 AA and adds an annex mapping to the EAA — [Deque](https://www.deque.com/blog/en-301-549-v4-1-1-is-final-what-changed-what-it-means-and-what-you-should-do/); [NDA Ireland](https://nda.ie/news/en301549-published)
- Whether v4.1.1 has been cited in the Official Journal (which is what gives presumption of conformity) is unclear: Deque's compliance page still names v3.2.1 as the operative baseline — [Deque EN 301 549 page](https://www.deque.com/en-301-549-compliance/); the Commission's page lists only v2.1.2 and v3.2.1 as harmonised — [European Commission](https://digital-strategy.ec.europa.eu/en/policies/web-accessibility-directive-standards-and-harmonisation)

**Criteria relevant to this app (WCAG 2.2, quoted from the Recommendation)**
- 1.4.1 Use of Color (A): "Color is not used as the only visual means of conveying information, indicating an action, prompting a response…" — [WCAG 2.2](https://www.w3.org/TR/WCAG22/)
- 1.4.3 Contrast (Minimum) (AA): text at least 4.5:1; large-scale text at least 3:1 — [WCAG 2.2](https://www.w3.org/TR/WCAG22/)
- 1.4.11 Non-text Contrast (AA): UI components and graphical objects at least 3:1 against adjacent colours — [WCAG 2.2](https://www.w3.org/TR/WCAG22/)
- 1.4.4 Resize Text (AA): text resizable up to 200% without assistive technology — [WCAG 2.2](https://www.w3.org/TR/WCAG22/)
- 1.3.4 Orientation (AA): content does not restrict its view to a single orientation unless essential — [WCAG 2.2](https://www.w3.org/TR/WCAG22/)
- 2.2.2 Pause, Stop, Hide (A): moving content that starts automatically and lasts more than five seconds needs a way to pause, stop or hide it — [WCAG 2.2](https://www.w3.org/TR/WCAG22/)
- 2.3.1 Three Flashes (A): nothing flashes more than three times in one second — [WCAG 2.2](https://www.w3.org/TR/WCAG22/)
- 2.3.3 Animation from Interactions (AAA): "Motion animation triggered by interaction can be disabled, unless the animation is essential" — [WCAG 2.2](https://www.w3.org/TR/WCAG22/)
- 2.5.1 Pointer Gestures (A): anything using multipoint or path-based gestures can also be operated with a single pointer without a path-based gesture — [WCAG 2.2](https://www.w3.org/TR/WCAG22/)
- 2.5.7 Dragging Movements (AA): functions that use dragging can be done with a single pointer without dragging, unless dragging is essential (text from the standard; not re-fetched this session) — [Understanding 2.5.7](https://www.w3.org/WAI/WCAG22/Understanding/dragging-movements.html)
- 2.5.8 Target Size (Minimum) (AA): "The size of the target for pointer inputs is at least 24 by 24 CSS pixels", with exceptions for spacing, equivalent control, inline, user-agent control and essential; 2.5.5 (Enhanced) uses 44 by 44 CSS pixels — [Understanding 2.5.8](https://www.w3.org/WAI/WCAG22/Understanding/target-size-minimum.html)

**Platform numbers that go beyond WCAG**
- Apple HIG: default control size 44×44 pt on iOS/iPadOS (28×28 pt absolute minimum); about 12 pt padding around bezelled elements, about 24 pt around elements without a bezel — [Apple HIG Accessibility](https://developer.apple.com/design/human-interface-guidelines/accessibility)
- Apple HIG text: iOS default 17 pt, minimum 11 pt; contrast 4.5:1 up to 17 pt, 3:1 at 18 pt and for bold text — [Apple HIG Accessibility](https://developer.apple.com/design/human-interface-guidelines/accessibility)
- Android: "Consider making touch targets at least 48x48dp, separated by 8dp of space or more"; 48 dp is about 9 mm physical — [Android Accessibility Help](https://support.google.com/accessibility/android/answer/7101858?hl=en)
- Children: NN/g testing with ages 3–12 recommends targets of at least 2 cm × 2 cm for young children, four times the 1 cm × 1 cm adult recommendation; two 7-year-olds could not hit a 5 mm close button and were bounced to the app store — [NN/g, 2018](https://www.nngroup.com/articles/children-ux-physical-development/)
- NN/g motor table: fine motor skills "limited" at 6–8 and "well developed" at 9–12; tap, swipe and drag work on touchscreens from age 3, but precise dragging fails, so "offer both tap and drag options for the same action" — [NN/g, 2018](https://www.nngroup.com/articles/children-ux-physical-development/)

**European Accessibility Act (Directive (EU) 2019/882)**
- The Act's requirements have applied since 28 June 2025 — [Greenberg Traurig, July 2025](https://www.gtlaw.com/en/insights/2025/7/european-accessibility-act-compliance-what-businesses-in-the-eu-market-need-to-know)
- The Commission's list of covered products and services: computers and operating systems, ATMs and ticketing machines, smartphones, digital TV equipment, telephony, audiovisual media access, passenger transport services, banking, e-books and e-commerce. Games, educational software and general apps are not named — [European Commission](https://commission.europa.eu/strategy-and-policy/policies/justice-and-fundamental-rights/disability/european-accessibility-act-eaa_en)
- E-commerce services are services provided at a distance through websites and mobile apps, at a consumer's request, with a view to concluding a consumer contract — [Taylor Wessing](https://www.taylorwessing.com/en/interface/2025/accessibility/key-eu-accessibility-act-exemptions-and-the-challenges-they-pose)
- Microenterprises providing services are exempt from the EAA's requirements (fewer than 10 people and turnover or balance sheet not above €2 million); the exemption does not cover products — [CCPC Ireland](https://www.ccpc.ie/business/enforcement/accessibility/european-accessibility-act-guidelines-for-microenterprises/)
- The exemptions are hard to interpret and national guidance varies — [Taylor Wessing](https://www.taylorwessing.com/en/interface/2025/accessibility/key-eu-accessibility-act-exemptions-and-the-challenges-they-pose)

### Inferences
- **EAA: probably not applicable, on two independent grounds.** A lesson app is not one of the listed services, and a solo or very small developer is a microenterprise for the one category that could arguably apply (the in-app purchase as "e-commerce"). Treat WCAG 2.2 AA as a self-imposed bar. [REC]
- **Contrast check of the current palette (my calculation, WCAG formula).** Passing: Ink #143642 on Back #d3eeec 10.5:1; Ink on white 12.8:1. Below 4.5:1, so acceptable only as large or bold text: Faint #5d7f88 on Back 3.5:1 and on white 4.3:1; white on Pink 4.2:1; white on Good 4.2:1; Pink text on Back 3.5:1. Failing 3:1 as a graphic: Gold on white 1.8:1 and on Back 1.5:1.
- **Sticker edges (1.4.11).** Against the cube plastic #1b2124: blue 2.9:1 (under 3:1), red 3.2:1 (marginal), others 5:1 or better. Against the page background #d3eeec: white 1.15:1 and yellow 1.16:1, so any sticker or swatch drawn flat on the background (the "My real cube" picker, 2D diagrams) needs a dark outline.
- **Turning the cube.** If a face is turned by dragging, 2.5.7 and NN/g both point to the same fix: a tap alternative (tap a face then an arrow, or on-screen turn buttons). This also serves 6–8-year-olds' limited fine motor control.
- **Target size for 7–10.** 24 px is the legal-style floor, 44 pt/48 dp the platform norm, and child research supports much more. On an iPhone, 1 cm is about 64 pt and 2 cm about 128 pt (my conversion at 163 pt per inch). A sensible rule for this age band: primary actions 64 pt or more, nothing tappable under 48 pt, and generous dead space around anything that leaves the lesson (close, parents' area).
- **Orientation (1.3.4).** A portrait-only phone app is common and arguably "essential" for a designed layout, but on iPad a locked orientation is a visible accessibility gap for mounted devices.
- **Motion.** 2.3.3 is AAA, but the cube's turn animation is "essential" (it teaches the move); decorative motion (confetti, bounces, parallax, idle spins) is what should switch off.

### Gaps
- I did not confirm the status of W3C's "Guidance on Applying WCAG 2.2 to Mobile Applications (WCAG2Mobile)" note; the search returned nothing on it.
- OJEU citation of EN 301 549 v4.1.1 is unconfirmed as of today.
- The Directive text itself (Article 2 scope, Article 4(5) microenterprise wording) was not opened; scope statements rely on the Commission summary, CCPC and law-firm notes.
- No check was made of accessibility law in New Zealand, Australia, the UK, Canada or the US (ADA) as applied to a private consumer app; none of the sources suggested a binding requirement, but that is absence of evidence only.

---

## 3. Platform accessibility expectations, Apple's Accessibility Nutrition Labels, and what Unity gives you

### Takeaway
Apple's Accessibility Nutrition Labels are still voluntary with no mandatory date announced, but Apple says they will become required for submissions, and each label can only be claimed if every "common task" (which explicitly includes first launch, purchase and settings) works with that feature. Unity 6.3 gives screen-reader plumbing and three system settings (font scale, bold text, closed captions) and nothing else: Reduce Motion, Increase Contrast, Reduce Transparency and Differentiate Without Colour have to be read through native code, and the screen-reader tree has to be built by hand.

### Cited Findings

**Accessibility Nutrition Labels (Apple)**
- "In order to give you time to prepare and evaluate your apps, providing these labels will be voluntary to start… over time, you'll be required to share accessibility support details to submit new apps and app updates to the App Store." No date is given. Labels show on OS 26 and later — [Apple, overview](https://developer.apple.com/help/app-store-connect/manage-app-accessibility/overview-of-accessibility-nutrition-labels)
- Declarable features: VoiceOver, Voice Control, Larger Text ("to 200% or more"), Dark Interface, Differentiate Without Color Alone, Sufficient Contrast, Reduced Motion, Captions, Audio Descriptions — [Apple, overview](https://developer.apple.com/help/app-store-connect/manage-app-accessibility/overview-of-accessibility-nutrition-labels)
- The bar: "users must be able to complete all of the common tasks of your app using that feature." Common tasks are "the primary functionality… plus functionality that's fundamental to using an app in general: first launch experience, login, purchase, and settings" — [Apple, overview](https://developer.apple.com/help/app-store-connect/manage-app-accessibility/overview-of-accessibility-nutrition-labels)
- Larger Text: claimable "if users can enlarge text to at least 200% or the maximum font size for the system", "either by using an Apple-provided feature like Dynamic Type, or by using your own in-app font size control"; Apple recommends detecting the system setting; Zoom does not count; avoid overlap and unreadable truncation — [Apple, Larger Text criteria](https://developer.apple.com/help/app-store-connect/manage-app-accessibility/larger-text-evaluation-criteria)
- Sufficient Contrast: common-task UI "meets general contrast guidelines by default — usually 4.5 to 1 for most text elements"; 3:1 for non-text; custom frameworks that fall short must "provide users with a choice of multiple color schemes that meet contrast minimums"; check dark mode too; test with Bold Text, Increase Contrast and Reduce Transparency on — [Apple, Sufficient Contrast criteria](https://developer.apple.com/help/app-store-connect/manage-app-accessibility/sufficient-contrast-evaluation-criteria)
- Reduced Motion: problem motion is "spinning or scaling, and other techniques used to simulate three-dimensional effects or depth", parallax, animated blur, multi-axis or multi-speed motion, vortex effects, auto-advancing carousels. Decorative animation: stop it. Meaningful animation: "don't remove the animation entirely. Instead, consider providing a new animation that avoids motion… such as a dissolve, highlight fade, or color shift" — [Apple, Reduced Motion criteria](https://developer.apple.com/help/app-store-connect/manage-app-accessibility/reduced-motion-evaluation-criteria)
- "You're not required to adopt Apple frameworks to indicate support for Reduced Motion, but we recommend detecting when a user has the Apple system setting enabled"; an in-app setting is acceptable if it does the same job — [Apple, Reduced Motion criteria](https://developer.apple.com/help/app-store-connect/manage-app-accessibility/reduced-motion-evaluation-criteria)
- Differentiate Without Color Alone: see section 1 — [Apple, criteria](https://developer.apple.com/help/app-store-connect/manage-app-accessibility/differentiate-without-color-alone-evaluation-criteria)
- Every label must be re-evaluated on each update — [Apple, Larger Text criteria](https://developer.apple.com/help/app-store-connect/manage-app-accessibility/larger-text-evaluation-criteria)

**Apple HIG behaviours**
- Reduce Motion: reduce "automatic and repetitive animations, including zooming, scaling, and peripheral motion"; tighten springs to cut bounce; replace x/y/z transitions with fades; avoid animating depth and blurs — [Apple HIG Accessibility](https://developer.apple.com/design/human-interface-guidelines/accessibility)
- Text: "give people the option to enlarge text by at least 200 percent", through custom UI or Dynamic Type — [Apple HIG Accessibility](https://developer.apple.com/design/human-interface-guidelines/accessibility)
- Contrast: if the default falls short, "ensure it at least provides a higher contrast color scheme when the system setting Increase Contrast is turned on" — [Apple HIG Accessibility](https://developer.apple.com/design/human-interface-guidelines/accessibility)
- Gestures: "use the simplest gesture possible"; core functions reachable through more than one kind of interaction; pair sound with visual cues and haptics; "consider adding the ability to customize the difficulty level" in games; minimise timed elements — [Apple HIG Accessibility](https://developer.apple.com/design/human-interface-guidelines/accessibility)

**Unity (project is on 6000.3 LTS)**
- `AccessibilitySettings` in 6000.3 exposes exactly three static properties, `fontScale`, `isBoldTextEnabled`, `isClosedCaptioningEnabled`, and three events, `fontScaleChanged`, `boldTextStatusChanged`, `closedCaptioningStatusChanged`; Android and iOS only. No reduce-motion, contrast or transparency members — [Unity 6000.3 Script Reference](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/accessibility/accessibilitysettings)
- The newer manual (6000.6) still lists only native font scaling, bold text and closed captions — [Unity Manual, Accessibility module](https://docs.unity.com/en-us/engine/6000.6/manual/accessibility/module-intro)
- Screen readers supported: TalkBack (Android), VoiceOver (iOS, macOS), Narrator (Windows); desktop support arrived in 6.3 — [Unity Manual](https://docs.unity.com/en-us/engine/6000.6/manual/accessibility/module-intro); [Unity Discussions](https://discussions.unity.com/t/native-desktop-screen-reader-support-now-available-in-unity-6-3/1681788)
- "It does not derive the accessibility hierarchy from your scene or UI automatically. You must create and update the accessibility hierarchy"; "It has no awareness of the scene or UI hierarchy" — [Unity Manual](https://docs.unity.com/en-us/engine/6000.6/manual/accessibility/module-intro)
- Pieces: `AssistiveSupport` (entry point, `activeHierarchy`, `isScreenReaderEnabled`), `AccessibilityHierarchy`, `AccessibilityNode` (label, value, role, state; `invoked`, `incremented`, `decremented` events); roles include Button, Slider, Toggle, TextField, Dropdown; works "alongside any UI system, including Unity UI" and for "any GameObjects in a 2D or 3D world"; Accessibility Hierarchy Viewer under Window > Accessibility — [Unity Manual](https://docs.unity.com/en-us/engine/6000.6/manual/accessibility/module-intro); [AssistiveSupport reference](https://docs.unity3d.com/ScriptReference/Accessibility.AssistiveSupport.html)
- Unity publishes a sample (LetterSpell, `github.com/Unity-Technologies/a11y-public-sample`) — [Unity Manual](https://docs.unity.com/en-us/engine/6000.6/manual/accessibility/module-intro)

**Google Play**
- Teacher Approved (some pages now say "Expert approved") reviewers rate age appropriateness, quality of experience, enrichment and delight, including whether children in the target group can operate buttons, menus, navigation and gestures without help, and how ads, in-app purchases and cross-promotion affect the experience; only Families-compliant apps are eligible and they are queued automatically — [Google Play Console](https://play.google.com/console/about/programs/teacherapproved/); [Play Console Help](https://support.google.com/googleplay/android-developer/answer/10075896)

### Inferences
- **Labels that are realistically claimable at launch**, in order of effort: Sufficient Contrast (fix the few sub-4.5:1 pairs in section 2), Reduced Motion (one native call plus a switch that removes decorative motion and shortens cube turns to a cross-fade or a short, single-axis turn), Differentiate Without Color Alone (section 1), Larger Text (200% layout work in uGUI built in code: every text box must wrap and every card must grow). VoiceOver is the expensive one for a 3D cube and is unlikely to be honest for the lessons; do not claim it.
- **Dark Interface** is optional; a kids' app can decline it. If the redesign adds a dark theme, contrast must hold in both.
- **Reading the missing settings in Unity.** A small native plugin is needed: on iOS `UIAccessibility.isReduceMotionEnabled`, `isReduceTransparencyEnabled`, `isDarkerSystemColorsEnabled` (Increase Contrast), `shouldDifferentiateWithoutColor`; on Android the animator duration scale (0 when "Remove animations" is on) and high-contrast text. These API names are from my own knowledge, not from a page fetched in this session; verify before use.
- **Dynamic Type in a code-built uGUI app.** Multiply the type scale by `AccessibilitySettings.fontScale` and re-lay-out on `fontScaleChanged`. Apple accepts an in-app text-size control as an alternative, but system detection is what it recommends. Lesson lines are already short, which is what makes 200% feasible.
- Because the labels cover "first launch" and "purchase", the parental gate and the purchase screen must themselves meet contrast, text-size and colour rules, and a gate must not be colour- or precision-only.
- Apple's direction of travel (voluntary now, required later) means a 2027 app that launches without labels will look bare next to competitors; plan to declare at least three.

### Gaps
- No date for mandatory Accessibility Nutrition Labels exists in Apple's help page as fetched today; I found no later announcement, but did not search Apple's news feed exhaustively.
- The Android-side equivalents of the labels (Play has no direct counterpart that I found) were not researched.
- Unity minimum OS versions for the module are inconsistent across doc versions (Android 7.1 vs 8.0); not resolved.
- Whether Unity 6000.4 or later added reduce-motion or contrast settings: the 6000.6 manual says no, but the 6000.4+ script reference was not opened.

---

## 4. Apple Kids Category, Google Play Families, and parental gates

### Takeaway
On Apple, a Kids Category app must keep every purchase opportunity and every link out of the app "in a designated area behind a parental gate", must not send personal or device data to third parties, should carry no third-party analytics or ads, and must have a privacy policy; Apple defines a gate only as an "adult-level task" and shows maths and question examples without specifying a design. Google's Families policy has no parental-gate rule at all; it regulates data, SDKs, ads and "aggressive commercial tactics". No rigorous evidence exists on which gate design best resists 7–10-year-olds, and for readers who know their times tables most gates are a speed bump: the real barriers are the store's own purchase authentication and Ask to Buy.

### Cited Findings

**Apple [STORE]** (guidelines page fetched 20 Dec 2026; page shows no revision date; a November 2025 PDF edition exists)
- 1.3: Kids Category apps "must not include links out of the app, purchasing opportunities, or other distractions to kids unless reserved for a designated area behind a parental gate" — [App Review Guidelines](https://developer.apple.com/app-store/review/guidelines/)
- 1.3: "once customers expect your app to follow the Kids Category requirements, it will need to continue to meet these guidelines in subsequent updates, even if you decide to deselect the category" — [App Review Guidelines](https://developer.apple.com/app-store/review/guidelines/)
- 1.3: "Kids Category apps may not send personally identifiable information or device information to third parties. Apps in the Kids Category should not include third-party analytics or third-party advertising" — [App Review Guidelines](https://developer.apple.com/app-store/review/guidelines/)
- 5.1.4: apps in the Kids Category "must include a privacy policy and must comply with all applicable children's privacy statutes"; "the parental gate requirement… is generally not the same as securing parental consent to collect personal data" — [App Review Guidelines](https://developer.apple.com/app-store/review/guidelines/)
- 2.3.8: "For Kids" and "For Children" in metadata are reserved for the Kids Category; apps outside it may not imply that children are the main audience in name, subtitle, icon, screenshots or description — [App Review Guidelines](https://developer.apple.com/app-store/review/guidelines/)
- 3.1.1: "you should make sure you have a restore mechanism for any restorable in-app purchases" — [App Review Guidelines](https://developer.apple.com/app-store/review/guidelines/)
- Parental gates are "adult-level tasks that must be completed in order to continue", aimed at "buying Apple In-App Purchases without permission, or following link outs to content outside of your app or game (such as external websites, social networks, or other apps)" — [Apple, Kids page](https://developer.apple.com/kids/)
- Apple's three example images: a generic gate task, one "that requires math", one "that requires answering a question"; for pre-literate children, "consider using a voiceover prompt to help kids know that they need to involve their parent" — [Apple, Kids page](https://developer.apple.com/kids/)
- Kids Category age bands: 5 and under, 6–8, or 9–11; one is selected in App Store Connect — [Apple, Kids page](https://developer.apple.com/kids/)
- "Kids apps should not transmit personally identifiable information or device information to third parties — even in sections intended for adults — unless the parent explicitly consents" — [Apple, Kids page](https://developer.apple.com/kids/)
- Ask to Buy lets a child send a purchase request to a parent or guardian, who approves or declines — [Apple, Kids page](https://developer.apple.com/kids/)
- Developers report repeated 1.3 rejections even with gates in place and ask Apple which screen was flagged (anecdotal) — [Apple Developer Forums](https://developer.apple.com/forums/thread/813791)
- A third-party compliance guide says reviewers check that links, purchase flows and settings "sit behind a gate an average child cannot pass" (not an Apple statement) — [Rejection Decoder](https://rejectiondecoder.com/guideline/1-3/)

**Google Play Families policy [STORE]** (help page fetched 20 Dec 2026, footer ©2026, no revision date shown)
- Target age groups must be declared before publishing; misreporting "may result in removal or suspension" — [Play Console Help, Families](https://support.google.com/googleplay/android-developer/answer/9893335?hl=en)
- "Apps must have a privacy policy that accurately reflects data collection and handling practices" — [Play Console Help, Families](https://support.google.com/googleplay/android-developer/answer/9893335?hl=en)
- Child-only apps must not transmit AAID, SIM serial, build serial, BSSID, MAC, SSID, IMEI or IMSI; should not request the AD_ID permission (API 33+); must not request location; may include only SDKs approved for child-directed services — [Play Console Help, Families](https://support.google.com/googleplay/android-developer/answer/9893335?hl=en)
- Monetisation rules cover "offers for in-app purchases"; prohibited: "shocking or emotionally manipulative tactics to drive ad views or purchases" and failing to distinguish virtual coins from real money; Google "reserves the right to reject, remove or suspend apps for overly aggressive commercial tactics" — [Play Console Help, Families](https://support.google.com/googleplay/android-developer/answer/9893335?hl=en)
- The policy text contains no parental-gate requirement; "adult action" (PIN, password, ID check) is defined for social features only — [Play Console Help, Families](https://support.google.com/googleplay/android-developer/answer/9893335?hl=en)
- Apps must not link to sites whose content violates Play policies — [Play Console Help, Families](https://support.google.com/googleplay/android-developer/answer/9893335?hl=en)
- Google's subscriptions policy bans "deceptive or manipulative purchase experiences (including in-app purchases or subscriptions)" (from a search summary of Google's policy pages; exact page and date not confirmed) — [Play policy updates](https://support.google.com/googleplay/android-developer/answer/17134731?hl=en)

**Gate designs: what exists and how good the evidence is**
- A practitioner comparison (one developer's judgement, no studies cited) scores six patterns for child-resistance out of 5: drag-and-drop 4, typed text challenge 4, maths 3, pattern matching 3, shape/colour recognition 3, hold-to-confirm 2; it recommends a text challenge for high-risk purchases "if the adult can read and type comfortably" and maths for settings — [Parental Gate Lab](https://labs.recica.dev/parental-gate-lab)
- Same source: expose the prompt as real text, not an image; never colour-only or precision-only without a fallback; no CAPTCHA-style distortion; quick retry; "A gate that blocks adults with accessibility needs is not a good gate" — [Parental Gate Lab](https://labs.recica.dev/parental-gate-lab)
- An open-source gate's author argues that ordinary multiple-choice maths gates fall to a child tapping answers at random, and adds a dexterity element (anecdotal, self-promotional) — [HTKUltimateParentalGate](https://github.com/carabina/htkultimateparentalgate)
- One 2026 kids' app chose a birth-year gate at first launch and a "parental gate model" over passwords, citing Khan Academy Kids, YouTube Kids and Lingokids as the pattern (a single developer's pull request, not research) — [KidZone PR](https://github.com/KomiljonTurayev/KidZone/pull/7)
- Children between 7 and 11 "learn how to use logic to make inferences and reason about the world"; 9–12-year-olds are described as veteran technology users — [NN/g kids cognition](https://www.nngroup.com/articles/kids-cognition/); [UserTesting](https://www.usertesting.com/blog/ux-for-kids)

### Inferences
- **Where the gate must sit in this app:** in front of the purchase screen, the restore button, any web link (privacy policy, support, "rate this app"), and any share sheet. A locked lesson card that a child can see and tap is fine only if the tap leads to the gate, not to a price or a buy button. The cleanest reading of "designated area" is one parents' area that holds the purchase, restore, privacy policy and settings, entered through one gate.
- **This audience defeats classic gates.** A 7–10-year-old reads fluently and many know single-digit multiplication, so "3 × 4", "tap the word seven", and "hold for three seconds" are all passable by the target user. Options that raise the bar without annoying adults: a two-digit sum or product typed on a number pad with no multiple choice (random tapping cannot pass), freshly generated each time; or typed digits from written-out words ("type four, nine, two") as the fallback for adults who dislike arithmetic. Birth-year entry is weak for readers (any plausible year passes) and collects something that looks like personal data. All of this is reasoning from the sources above, not tested evidence.
- **Honest framing:** the gate's job is to make sure a child does not reach a price by accident and to signal "this part is for grown-ups"; it is not a lock. The actual protection against an unapproved purchase is the App Store sheet (Face ID or password) and Ask to Buy. Design the gate to be calm, quick and never a telling-off, consistent with the project's tone rule.
- **Gate accessibility:** real text (so it scales to 200% and is readable by VoiceOver), targets of 48 pt or more, not timed, no colour-only cue, pink only if the gate is the thing to do.
- **Google:** since Play does not demand a gate, keeping the same gate on Android is a trust and Teacher Approved matter, not a policy one.
- **"No network use" makes most of 1.3 and Families trivially true,** but both stores still require a privacy policy, and a policy needs a URL: the link to it inside the app must be behind the gate on iOS.

### Gaps
- Apple publishes no specification for gates (randomisation, difficulty, format). Older developer lore that questions must be randomised could not be confirmed on any current Apple page.
- No empirical study of gate bypass rates by age was found (one NSF repository hit returned an error page).
- The tail of Apple's guidelines page (after 5.2.5) and any 2026 change log were not read; I could not confirm whether the guidelines were revised during 2026.
- Whether Unity's player itself sends anything on launch (hardware statistics, engine analytics) was not checked; the "no network use" claim and Apple's "device information to third parties" rule both depend on that being switched off in Player Settings and verified with a network capture.
- Google Play Families page was truncated in fetch; dated change entries were not seen.

---

## 5. Age-assurance laws and APIs, COPPA 2025, UK Children's Code, EU DSA

### Takeaway
For an app that collects nothing and has no server, the privacy regimes (COPPA, UK Children's Code, DSA Article 28) are essentially not triggered, but the new US state app-store laws are, because they attach to any app with users in those states: Texas has been enforceable since 4 June 2026, California and Alabama start on 1 January 2027, Utah on 6 May 2027 and Louisiana on 1 July 2027. The stores carry the heavy lifting (age checks, parental consent for downloads and purchases, blocking launch on revocation); the developer's duties are accurate age ratings for the app and its in-app purchase, and, on a plain reading of the California and Texas texts, requesting and honouring the store's age signal, which needs a legal check for a kids-only app.

### Cited Findings

**US state app-store laws [LAW]**
- Texas SB 2420: enforceable since 4 June 2026, when the Fifth Circuit stayed a district-court injunction; the Supreme Court declined to vacate the stay on 6 July 2026; the appeal on the merits is pending — [Security Boulevard, Dec 2026](https://securityboulevard.com/2026/12/app-store-age-laws-what-changes-on-january-1-2027/)
- Timeline of Apple's response: 4 Nov 2025 APIs announced for a 1 Jan 2026 start; 23 Dec 2025 injunction, Apple paused; 3 June 2026 Apple announced activation; 4 June 2026 in effect for new Apple Accounts in Texas — [PPC Land](https://ppc.land/apple-activates-texas-sb-2420-age-rules-for-app-store-after-injunction-lifted/)
- Texas bill duties on developers: assign an age rating to the app and to each in-app purchase and give the store the rating and the content that led to it; create and implement a system to verify each user's age category and, for minors, whether parental consent was obtained (using the store's data); use that data only for age-related restrictions, legal compliance and safety; a developer relying in good faith on the store's information is not liable — [Texas Legislature bill analysis](https://capitol.texas.gov/tlodocs/89R/analysis/html/SB02420S.htm)
- Age categories: child (under 13), young teenager (13–15), older teenager (16–17), adult — [Texas Legislature bill analysis](https://capitol.texas.gov/tlodocs/89R/analysis/html/SB02420S.htm)
- Reported penalty exposure: up to $10,000 per violation, with developers directly responsible (press report) — [Tech Times, June 2026](https://www.techtimes.com/articles/318041/20260609/texas-app-store-age-verification-active-sb-2420-ends-anonymous-access-developers-face-10k-penalty.htm)
- Utah HB 498 (signed 18 March 2026) moved store and developer duties to 6 May 2027, when a private right of action for harmed minors or parents also begins; Louisiana Act 185 (HB 977, signed 15 May 2026) replaces the 2025 act and applies from 1 July 2027 — [Security Boulevard](https://securityboulevard.com/2026/12/app-store-age-laws-what-changes-on-january-1-2027/); [Privacy World, Nov 2026 (search summary; page returned 403)](https://www.privacyworld.blog/2026/11/app-store-age-verification-laws-your-questions-answered-updated/)
- California AB 1043 (Digital Age Assurance Act), effective 1 January 2027: operating-system providers must give developers a real-time age-range signal; developers must request the signal when the app is downloaded and launched and treat it as "the primary indicator" of age; apps downloaded before 1 Jan 2027 must request a signal before 1 July 2027; no parental-consent step — [Security Boulevard](https://securityboulevard.com/2026/12/app-store-age-laws-what-changes-on-january-1-2027/)
- Alabama HB 161 (Act 2026-59), effective 1 January 2027: stores verify age categories and obtain parental consent for minors' downloads and purchases; developers request age category or consent data at download, purchase or first launch and again after a significant change; CCIA sued on 28 Oct 2026 and sought a preliminary injunction — [Security Boulevard](https://securityboulevard.com/2026/12/app-store-age-laws-what-changes-on-january-1-2027/)
- The rules apply to "any app with users in those states" (article's wording; it does not discuss offline or no-data apps) — [Security Boulevard](https://securityboulevard.com/2026/12/app-store-age-laws-what-changes-on-january-1-2027/)

**Apple's tools and statements**
- The Declared Age Range API is available worldwide and people decide whether to share; "In those regions [where legally required], you must check the age of the people using your app"; "developers are responsible for their own age restrictions"; "there are no changes to the App Review process" — [Apple, age assurance Q&A](https://developer.apple.com/support/age-assurance/)
- "When a parent or guardian revokes consent for their child to access an app, Apple will prevent the app from launching" — [Apple, age assurance Q&A](https://developer.apple.com/support/age-assurance/)
- Significant updates: "You determine what constitutes a significant app update based on applicable laws"; until the parent consents, "the child must be prevented from accessing the significant update" — [Apple, age assurance Q&A](https://developer.apple.com/support/age-assurance/)
- Full feature set requires building against the iOS 26.2 SDK (Xcode 26.2) or later; iOS 26.5 changed the returned assurance-method values to a single `confirmed` — [Apple, age assurance Q&A](https://developer.apple.com/support/age-assurance/)
- Declared Age Range returns a range, never a birthdate; parents choose Always, Ask First or Never; in regulated regions it also returns an age category, the assurance method and whether consent is needed for a significant change — [Apple, Kids page](https://developer.apple.com/kids/)
- Apple's Texas notice lists four developer items: Declared Age Range API (needs the `com.apple.developer.declared-age-range` entitlement), Significant Change API in PermissionKit, the StoreKit age-rating property, and `RESCIND_CONSENT` App Store Server Notifications; Apple: "You are solely responsible for ensuring compliance with associated laws or regulations that may apply to your app" — [PPC Land](https://ppc.land/apple-activates-texas-sb-2420-age-rules-for-app-store-after-injunction-lifted/)
- In Texas Apple requires parental consent for under-18s to download apps, make in-app purchases and access significant changes; Texas treats an age-rating change as significant — [PPC Land](https://ppc.land/apple-activates-texas-sb-2420-age-rules-for-app-store-after-injunction-lifted/)
- Age ratings: updated questionnaire answers were required by 31 January 2026 or updates are blocked; new content descriptors (for example shared location) apply from 16 November 2026 — [Apple, upcoming requirement](https://developer.apple.com/support/upcoming-requirements/requirement-20260131a); [Apple news](https://developer.apple.com/news/?id=yxkh08us)
- One secondary source says new age-rating declarations for every app are due 12 January 2027 (not confirmed on any Apple page) — [Security Boulevard](https://securityboulevard.com/2026/12/app-store-age-laws-what-changes-on-january-1-2027/)

**Google's tools**
- Play Age Signals API is still labelled beta (terms last modified October 2025); data may be used only "to provide age-appropriate content and experiences in compliance with laws" and not for "advertising, marketing, user profiling, or analytics"; the client library collects no data — [Android Developers](https://developer.android.com/google/play/age-signals/overview)
- Default ranges 0–12, 13–15, 16–17, 18+; Google says the API returns age ranges "on a mandatory basis" for California from January 2027; revocations are not pushed (a CSV in Play Console, kept 90 days) and Google "will not revoke app access or disable the app based on significant change approvals" — [Security Boulevard](https://securityboulevard.com/2026/12/app-store-age-laws-what-changes-on-january-1-2027/)

**COPPA [LAW, US]**
- Amended rule published 22 April 2025, effective 23 June 2025, compliance deadline 22 April 2026 (now passed) — [Federal Register](https://www.federalregister.gov/documents/2025/04/22/2025-05904/childrens-online-privacy-protection-rule); [Hunton](https://www.hunton.com/privacy-and-cybersecurity-law-blog/coppa-rule-amendment-compliance-deadline-approaches)
- Changes: biometric identifiers and mobile numbers added to definitions; separate verifiable parental consent for disclosure to third parties for targeted advertising; written security and retention procedures — [Latham & Watkins](https://www.lw.com/en/insights/2025/05/ftc-publishes-updates-to-coppa-rule); [Hunton](https://www.hunton.com/privacy-and-cybersecurity-law-blog/ftc-publishes-final-coppa-rule-amendments)
- FTC consumer guidance: if a service does not collect a child's personal information, COPPA is not a factor; note the rule's definition of "collection" includes prompting or encouraging a child to submit information — [FTC consumer guidance](https://consumer.ftc.gov/articles/protecting-your-childs-privacy-online); [Winston & Strawn on the FAQ](https://www.winston.com/en/blogs-and-podcasts/privacy-law-corner/ftc-updates-coppa-faqs-to-address-new-rules)

**UK Children's Code (ICO) [LAW-backed code]**
- The Code covers information society services likely to be accessed by children in the UK; the ICO's scoping flowchart asks whether the online service processes personal data and, if not, the Code does not apply — [ICO, Annex A flowchart](https://ico.org.uk/for-organisations/guide-to-data-protection/ico-codes-of-practice/age-appropriate-design-a-code-of-practice-for-online-services/annex-a-services-covered-by-the-code-flowchart)
- Standard 13: do not use nudge techniques that lead children to give unnecessary personal data or weaken privacy protections; pro-wellbeing nudges such as encouraging breaks and offering pause-and-save points are suggested — [ICO, nudge techniques](https://ico.org.uk/for-organisations/uk-gdpr-guidance-and-resources/childrens-information/childrens-code-guidance-and-resources/age-appropriate-design-a-code-of-practice-for-online-services/13-nudge-techniques/)

**EU [LAW and guidance]**
- Commission guidelines on protection of minors under DSA Article 28, published 14 July 2025 (page updated 22 April 2026): apply to online platforms accessible to minors, except micro and small enterprises; voluntary but the Commission's benchmark; aim at "Ensuring that children's lack of commercial literacy is not exploited", avoiding manipulative commercial practices, certain virtual currencies and loot boxes; streaks, autoplay and push notifications off by default for minors — [European Commission](https://digital-strategy.ec.europa.eu/en/library/commission-publishes-guidelines-protection-minors)
- A Digital Fairness Act is being prepared and may cover minors' issues outside the DSA — [CMS](https://cms.law/en/fra/news-information/protecting-minors-in-the-digital-space)
- DSA trader status [STORE/LAW]: since 17 February 2025 Apple removes apps from EU storefronts until the developer's trader status is provided and verified; 2026 forum posts describe verification stuck "In Review" for weeks (anecdotal) — [Apple news](https://developer.apple.com/news/?id=einwn76m); [Apple Developer Forums](https://developer.apple.com/forums/thread/826151)

### Inferences
- **What this app must actually do, by tier.**
  - [STORE] Answer Apple's age-rating questionnaire accurately (it will come out 4+), keep it current, pick the Kids age band (6–8 or 9–11; the audience straddles them, so the choice is a positioning decision), publish a privacy policy, declare trader status for the EU (a NZ sole developer selling an in-app purchase is a trader; contact details become public on the EU product page).
  - [LAW, US states] Rate the in-app purchase as well as the app (Texas). Decide with counsel whether to call the Declared Age Range API / Play Age Signals API. The California text as reported obliges every developer to "request a signal" at download and launch from 1 January 2027; for an app whose every user is treated as a child and which does nothing age-dependent, the signal changes nothing, but the duty to request it appears to exist regardless. The call is an on-device system API, so it should not break "no network use" (my assumption; verify), and the app should discard the result.
  - [LAW] No server means no `RESCIND_CONSENT` handling; Apple blocks launch at system level when a parent revokes, which covers the offline case. On Android, Google does not block, and revocations arrive only as a Play Console CSV, which an app with no accounts cannot act on; flag for counsel.
  - "Significant change": for Texas an age-rating change is one. Adding lessons or changing the price is the developer's call; keep the rating stable at 4+ and the question rarely arises.
- **Parents in regulated states already see a consent prompt from Apple for the download and again for the purchase.** With the app's own gate and Face ID on top, that is three or four steps before an unlock. The purchase screen should say what will happen next ("Apple will ask you to confirm") to keep it from feeling broken.
- **COPPA, Children's Code, GDPR, DSA Art. 28:** not triggered while the app truly collects nothing, has no accounts and is not a platform. The risk is accidental: an SDK, engine telemetry, a crash reporter, a "name your cube" field synced anywhere, or a support email form. A free-text name stored only on the device is not collection by the operator, but avoid prompting children for personal details at all.
- **The Commission's and ICO's substantive points are still the right design brief** even where not binding: no streak pressure by default, no exploitation of weak commercial literacy, offer natural stopping points. The app's spaced warm-ups (1, 3, 7, 16, 35 days) should be presented as invitations, not streaks that can be lost.
- **New Zealand:** no NZ-specific kids' app rule surfaced; the NZ Privacy Act would matter only if personal information were collected.

### Gaps
- I did not read any statute text; state-law details come from one December 2026 trade article, a Texas bill analysis and press coverage, and the Privacy World summary could not be opened (403). Dates should be re-verified in January 2027 because litigation is active (Texas merits appeal, Alabama injunction motion).
- Whether Kids Category apps, or apps collecting no data, have any exemption under the state acts: not addressed by any source found.
- Whether Apple requires (as an App Review matter) Declared Age Range adoption in any app: Apple's Q&A says App Review is unchanged; the "must" is legal, by region.
- The 12 January 2027 Apple age-rating deadline appears in one secondary source only.
- Australia, Brazil, Singapore and Canada age-assurance developments were not researched; Brazil is mentioned by Apple as upcoming.
- 5Rights Foundation material was not retrieved.
- UK Online Safety Act applicability was not researched (the app has no user-to-user or search function, which suggests it is out of scope).

---

## 6. Paywall and purchase-screen practice for a single one-time unlock

### Takeaway
The respected kids' studios converge on one principle whatever their business model: the child never meets a price, a countdown or a sad character; the purchase lives in a parent space, states one price and what it unlocks, and leaves the child's free experience whole. One-time unlocks are rare among the big names in 2026 (subscriptions dominate), which makes "one purchase, yours forever, Family Sharing included" a differentiator, but there is no published conversion benchmark for one-time unlocks in kids' apps.

### Cited Findings

**Store and legal requirements**
- [STORE] Purchase opportunities only behind a parental gate in a designated area — [App Review Guidelines 1.3](https://developer.apple.com/app-store/review/guidelines/)
- [STORE] A restore mechanism for restorable purchases — [App Review Guidelines 3.1.1](https://developer.apple.com/app-store/review/guidelines/)
- [STORE] Family Sharing is available for non-consumables and auto-renewable subscriptions; "once you turn on Family Sharing for an In-App Purchases in App Store Connect, you can't turn it off"; shared with up to five other family members — [App Store Connect Help](https://www.developer.apple.com/help/app-store-connect/configure-in-app-purchase-settings/turn-on-family-sharing-for-in-app-purchases)
- If Family Sharing is enabled after someone has already bought, family members receive a restored transaction and "use your app's restore functionality" to get access — [Apple StoreKit documentation](https://developer.apple.com/documentation/storekit/supporting-family-sharing-in-your-app)
- StoreKit 2 can restore non-consumables proactively, without a button or password — [WWDC22 session 110404](https://developer.apple.com/videos/play/wwdc2022/110404/)
- Developers report a recurring iOS 26.x regression where family-shared non-consumables drop out of `currentEntitlements` after a restore (unverified forum reports from a search summary; thread not opened, attribution uncertain) — [Apple Developer Forums](https://developer.apple.com/forums/thread/823454)
- Ask to Buy: a child's purchase becomes a request to the parent, who approves or declines later — [Apple, Kids page](https://developer.apple.com/kids/). (That StoreKit 2 reports this as a pending purchase result came up only in an unattributed forum snippet; see Gaps.)
- [STORE] Google Families: no "shocking or emotionally manipulative tactics to drive… purchases"; tell existing users via "What's New" if in-app purchases are added — [Play Console Help, Families](https://support.google.com/googleplay/android-developer/answer/9893335?hl=en)
- [LAW] FTC v. Epic Games: $245 million in refunds for dark patterns that led to unintended purchases, plus $275 million under COPPA; Epic must obtain affirmative consent for all charges; the FTC earlier pursued Amazon, Apple and Google over children's unauthorised in-app purchases — [Orrick](https://www.orrick.com/en/Insights/2023/02/6-Top-Takeaways-from-FTCs-Landmark-Epic-Games-Settlements); [Kelley Drye](https://www.kelleydrye.com/viewpoints/blogs/ad-law-access/two-epic-cases-from-the-ftc-spotlight-on-coppa-unfairness-teens-dark-patterns-in-app-purchases-cancellations-and-more)
- [LAW] FTC v. HoYoverse (Genshin Impact), January 2025: $20 million; the complaint said children and teens "don't fully understand the amount they're spending" because of virtual currency; the FTC's advice: "avoid the temptation to use digital design tricks to enhance sales" — [FTC business blog](https://ftc.gov/business-guidance/blog/2025/01/level-tips-businesses-ftcs-settlement-genshin-impact-developer-hoyoverse)
- FTC staff report "Bringing Dark Patterns to Light" (September 2022) covers dark patterns in children's apps — [FTC](https://www.ftc.gov/system/files/ftc_gov/pdf/P214800%20Dark%20Patterns%20Report%209.14.2022%20-%20FINAL.pdf)

**What respected studios do and say**
- Pok Pok places the paywall at the start of the journey, for the parent, with a free trial so the child can try everything; co-founder Félix Boudreau says the team is "against that 100%" on sneaky mechanics and argues freemium paywalls suit young children badly because they cannot read or understand them — [RevenueCat blog, Feb 2023](https://www.revenuecat.com/blog/growth/whats-the-best-way-to-monetize-kids-apps)
- Sago Mini's Brennan Clark: "Subscriptions have unlocked a bit of additional trust in that there is no sneaky stuff"; Sago built a parent-facing companion that shows what the child made, to remind parents of the value — [RevenueCat blog](https://www.revenuecat.com/blog/growth/whats-the-best-way-to-monetize-kids-apps)
- The same article calls gating progress behind ads or purchases manipulative and says to keep the model "hands-off" and easy for parents to understand (note: RevenueCat sells subscription tooling) — [RevenueCat blog](https://www.revenuecat.com/blog/growth/whats-the-best-way-to-monetize-kids-apps)
- Budge Studios found that giving away its most popular character for free raised conversion instead of lowering it — [Android Developers Blog, 2017](https://android-developers.googleblog.com/2017/04/app-onboarding-for-kids-how-budge.html)
- 2026 pricing snapshots: DragonBox apps sit inside a Kahoot! Kids subscription ($5.99/month or $36/year) while the App Store also lists a $19.99 one-time purchase; Lingokids Plus $14.99/month or $71.99–$89.99/year; Duolingo ABC free (prices checked 18 Dec 2026) — [Peabody Kids price directory](https://peabody.kids/resources/software/prices)
- Sago Mini and Toca Boca moved from single purchases to the Piknik bundle subscription in 2023; Toca Boca World sells packs at $0.99–$4.99 — [Wikipedia, Sago Mini](https://en.wikipedia.org/wiki/Sago_Mini) (search summary)
- Pok Pok is subscription-first with a lifetime option reported at $89.99; Toca Builders is cited as a clean $3.99 one-time purchase (both from a search summary of 2026 roundups; individual pages not opened) — [Best Educational Apps for Kids, 2026](https://besteducationalappsforkids.com/kids-learning-app-data-2026/); [Kids AI Tools](https://www.kidsaitools.com/en/articles/building-games-kids-no-in-app-purchases)

**Market data (RevenueCat State of Subscription Apps 2026; covers subscription apps on its platform, all categories unless stated)**
- Monetisation mix: 63.5% subscriptions only, 23.2% subscriptions plus a lifetime purchase, 10.7% plus consumables, 2.5% all three; "one in four apps offers a lifetime plan" — [RevenueCat SOSA 2026](https://www.revenuecat.com/state-of-subscription-apps-2026/)
- Lifetime-dominant apps earn less per install: D14 revenue per install $0.19 and D60 $0.24, against $0.36 and $0.46 for yearly-dominant apps — [RevenueCat SOSA 2026](https://www.revenuecat.com/state-of-subscription-apps-2026/)
- Download-to-paid by day 35: hard paywall median 10.7%, freemium median 2.1% (top quartile above 4.5%); year-one retention nearly identical — [RevenueCat SOSA 2026](https://www.revenuecat.com/state-of-subscription-apps-2026/)
- Freemium converts late: 23% of freemium conversions happen six or more weeks after download — [RevenueCat SOSA 2026](https://www.revenuecat.com/state-of-subscription-apps-2026/)
- Education buyers deliberate: only 28.5% of Education conversions happen on day 0, the lowest of any category — [RevenueCat SOSA 2026](https://www.revenuecat.com/state-of-subscription-apps-2026/)
- Some users say they want the era of one-time purchases back (sentiment reported with the 2026 study) — [heise](https://heise.de/-11310636)

### Inferences
- **Placement.** The child's path ends at lesson 3 with a celebration and a calm hand-over ("Lessons 4 to 10 are waiting. Ask a grown-up to open them."), with no price, no lock rattling, no timer and no character who is sad. The parent path starts at the gate and lands on one screen. The same screen is reachable from the parents' area at any time, so a parent can buy before the child reaches lesson 3.
- **What the parent screen shows.** One sentence of promise in the app's own terms (a child who finishes can solve a cube alone); what is free and what the purchase adds (lessons 4–10 and "My real cube"); the localised price from StoreKit with the words "one-time purchase" and "no subscription"; "No ads. Nothing leaves this device."; Family Sharing stated in words if enabled; a Restore purchase control of equal dignity; a link to the privacy policy. One buy button. No anchoring, strike-through prices, countdowns or pre-ticked extras.
- **What the child has done is the best sales argument** and fits the Sago precedent: show the parent the three lessons completed and what the child can now do on a real cube.
- **States to design, not just the happy path:** Ask to Buy pending ("We've asked your grown-up. Lessons open as soon as they say yes."), purchase restored on a second device, purchase by a family member, cancelled, failed, and the store's extra parental-consent prompt in regulated US states. Because the app makes no network calls of its own, entitlement comes from StoreKit on the device; a purchase approved while the app is closed must be picked up at next launch.
- **Family Sharing:** switch it on from day one (it cannot be switched off, and switching it on later forces families through Restore). Siblings sharing one purchase is a strong trust point for a no-accounts app.
- **Expect late conversion.** Education buyers and freemium apps both convert late, and this app's free part is three full lessons, so judge the paywall over weeks. With no analytics, the only signal will be App Store Connect's sales and units.
- **Revenue honesty:** RevenueCat's numbers say a lifetime-led model earns roughly half as much per install as an annual-led one. The one-time unlock is a product-values choice (already decided on 19 December 2026), and the data does not contradict it for a finite ten-lesson course; it just means price needs thought. The DragonBox $19.99 and Toca $3.99 points bracket what parents see for one-time kids' purchases.
- **Android:** the same screen works; Google's rules add only the ban on manipulative tactics, which this design already respects.

### Gaps
- No conversion data for one-time unlocks in kids' apps was found; RevenueCat's education page and full PDF were not opened, and its sample is subscription apps.
- Apple's HIG page on in-app purchase would not render, so Apple's design advice for purchase screens (naming, default sheets, Family Sharing wording) is uncited here.
- Khan Academy Kids, Endless Alphabet, Thinkrolls and current Toca Boca purchase flows were not inspected; claims about Pok Pok's and Toca Builders' prices come from roundup summaries, not the studios' own pages.
- 5Rights and ICO guidance specific to purchase design was not retrieved; the ICO's Standard 13 concerns data nudges, not spending.
- StoreKit's documented behaviour for Ask to Buy (pending state, later delivery) is cited only from Apple's overview page and a forum post, not the API reference; Unity IAP's handling of deferred purchases was not researched.

---

## 7. Onboarding for a kids' app

### Takeaway
There is almost no published, current research on kids' app onboarding; the usable evidence says to get the child into a doable first activity immediately, teach by showing and doing with visual cues, make every first-loop step achievable by the youngest user, and keep parent business (purchase, settings, policy) out of the child's first run. No source supports a specific "under N seconds" figure.

### Cited Findings
- Kids' onboarding has two audiences, parents and children — [Android Developers Blog, Budge Studios, 2017](https://android-developers.googleblog.com/2017/04/app-onboarding-for-kids-how-budge.html)
- Budge found a steep first-session drop-off at one activity that was too hard for the youngest players (it needed the microphone); reworking the opening loop "almost tripled" completion, with 74% of first-time users going on to further activities — [Android Developers Blog](https://android-developers.googleblog.com/2017/04/app-onboarding-for-kids-how-budge.html)
- Audio prompts alone did not get children to start; adding visual cues fixed it — [Android Developers Blog](https://android-developers.googleblog.com/2017/04/app-onboarding-for-kids-how-budge.html)
- Budge play-tested with families at alpha, beta and first-playable; hand size and coordination problems appeared that data alone did not show — [Android Developers Blog](https://android-developers.googleblog.com/2017/04/app-onboarding-for-kids-how-budge.html)
- NN/g: 7–9-year-olds did well with "clear instructions with images"; under-9s manage tap, swipe and drag but fail at precise dragging and small targets; under 8, keep coordination demands low — [NN/g, 2018](https://www.nngroup.com/articles/children-ux-physical-development/)
- NN/g recommends designing for three bands, 3–5, 6–8 and 9–12; its full report (4th edition) has 156 guidelines — [NN/g, 2018](https://www.nngroup.com/articles/children-ux-physical-development/)
- In testing with 6–8-year-olds, "submit" and "username" confused children; "start" and "nickname" worked — [UserTesting](https://www.usertesting.com/blog/ux-for-kids)
- Pok Pok puts the parent decision first (paywall with trial at the start) so the child's experience has no paywall inside it — [RevenueCat blog](https://www.revenuecat.com/blog/growth/whats-the-best-way-to-monetize-kids-apps)
- One 2026 app's first launch runs parent-first: language, gate, optional parent sign-in, child's name and age, then "hand the phone to your child", citing Khan Academy Kids, YouTube Kids and Lingokids as the model (single developer's note) — [KidZone PR](https://github.com/KomiljonTurayev/KidZone/pull/7)
- Apple counts the "first launch experience" among the common tasks every claimed accessibility label must cover — [Apple, overview](https://developer.apple.com/help/app-store-connect/manage-app-accessibility/overview-of-accessibility-nutrition-labels)
- Google's Teacher Approved review checks that children in the target age group can operate the interface without help — [Play Console Help](https://support.google.com/googleplay/android-developer/answer/10075896)

### Inferences
- **Child first, with nothing to set up.** Parent-first flows exist because those apps need an account, a subscription or a profile. This app needs none of them, so the strongest opening is the cube itself and one thing to do with it. The parent's moment comes later, at the gate.
- **Zero-screen onboarding is realistic:** no sign-up, no permissions (the app requests none), no age question (the Kids band and the stores' age signals cover it), no notification prompt. The first lesson's "Tell / Watch" step is the onboarding.
- **First doable action within the first screen.** The Budge lesson is that the first loop must be something the youngest user (a 7-year-old with limited fine motor control) completes: one tap or one generous swipe that turns a face, with an obvious visual cue. Under the project's colour rule that cue is pink, which per section 1 must also be a shape or motion.
- **One optional accessibility moment** early and in child language ("Do some colours look the same to you?") could switch on sticker symbols; otherwise honour system settings silently (text size, Reduce Motion).
- **A short "for grown-ups" note** reachable from the first screen (behind the gate only where it leads to a purchase or link) can state the promise: teaches, does not solve; three lessons free; one purchase; no ads; nothing leaves the device. Parents in 2026 look for exactly these lines.
- "Get to the fun in under N seconds" should be treated as a design goal to set and test with real 7–10-year-olds, not as a sourced benchmark.

### Gaps
- No 2025–2026 research on kids' onboarding length, screen counts or time-to-first-action was found; the best source is from 2017 and concerns under-fives.
- NN/g's paid report "UX Design for Children (Ages 3–12)" probably contains the relevant guidelines (instructions, tutorials, reading) but was not accessible.
- No source found on whether children 7–10 skip or read tutorials in apps; the common claim that children do not read instructions is unsourced here.
- Nothing found on notification or reminder practice for kids' apps relevant to the spaced warm-ups; the app sends none today.
