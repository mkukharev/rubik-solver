# Mobile app visual design trends 2026–2027 and the signals that make an app look dated

Research date: 20 December 2026. Evidence tags used below: **[Primary]** = platform owner, award body, peer-reviewed paper or the company's own blog; **[Multi]** = same claim in several independent sources; **[Blog]** = one trend blog or vendor (treat as opinion); **[Snippet]** = seen only in a search-result summary, page not opened or not readable (weakest). Anything dated before mid-2025 is flagged **(older)**. "2027 trends" items are forecasts.

---

## 1. Which mobile UI trends are consensus for 2026–2027, and which are fading?

### Takeaway
The only things that are truly consensus are the two platform languages (Apple's Liquid Glass, Google's Material 3 Expressive) and what they share: a floating translucent navigation layer over full-bleed content, bigger and bolder key actions, large concentric rounded shapes, springy motion, and bottom-anchored controls. Stylistic labels (claymorphism, neubrutalism, skeuomorphism, Y2K) are niche flavours, not defaults; claymorphism specifically has "settled into a niche" that includes kids' and education apps. 2027 forecasts are almost entirely about AI agents and generative UI and say very little about visual style.

### Cited Findings

**Platform languages (strongest evidence)**
- [Primary] Apple's Liquid Glass (announced 9 June 2025): a translucent material that reflects and refracts what is behind it, takes its colour from nearby content, adapts between light and dark, and shows specular highlights on movement. It is used for controls, tab bars and sidebars, which form "a separate functional layer above apps". Controls, toolbars and navigation were redrawn to be concentric with the rounded corners of the hardware. Tab bars shrink on scroll and expand on scroll back. — [Apple Newsroom](https://www.apple.com/newsroom/2025/06/apple-introduces-a-delightful-and-elegant-new-software-design/)
- [Primary] Liquid Glass is being rewarded: in the 2026 Apple Design Awards, Moonlitt (Interaction winner) is cited for "best-in-class Liquid Glass integration", and Tide Guide (Visuals and Graphics winner) for full-screen charts with custom animations, Liquid Glass integration, an aquatic theme and a palette that matches the sky. — [Apple Newsroom, 2 June 2026](https://www.apple.com/newsroom/2026/06/apple-reveals-winners-of-the-2026-apple-design-awards/)
- [Snippet] Practitioner guidance: glass is for the navigation layer, never for content itself (lists, tables, media); glass looks flat unless artwork extends behind the bars; a glass element's corner radius should be derived from its container (concentric) or from the display corners. — [STRV](https://www.strv.com/blog/how-to-apply-liquid-glass-to-your-app), [LiquidGlassReference on GitHub](https://github.com/conorluddy/LiquidGlassReference)
- [Primary] Google's Material 3 Expressive is backed by 46 studies with 18,000+ participants over about three years. Expressive variants were preferred in every age group (up to 87% among 18–24s); participants found key UI elements up to 4x faster; adults 45+ matched younger users' fixation times. Its levers are **colour, shape, size, motion and containment**. Perceived "modernity" rose 34%. — [Google Design](https://design.google/library/expressive-material-design-google-research)
- [Primary] Cautions from the same research: a strong minority preferred calmer versions; removing text labels from actions hurt usability; an unstructured, image-led redesign was rated modern but was not recognised for what it was. — [Google Design](https://design.google/library/expressive-material-design-google-research)
- [Multi] M3 Expressive adds a physics-based spring motion system, a library of 35 new shapes with shape morphing, variable-font axes for dynamic weight and width, and deeper tonal palettes. — [Android Developers](https://developer.android.com/design/ui/wear/guides/get-started/benefits), [Dezeen, 28 May 2025](https://dezeen.com/2025/05/28/google-ushers-in-age-of-expressive-interfaces-with-material-design-update/)

**Trend reports (weaker, but they agree on the following)**
- [Blog] Muzli (6 April 2026) lists: adaptive interfaces, gesture navigation with haptics, dark-first design (at least four surface levels; tonal surfaces instead of drop shadows), thumb-zone layouts, "Glassmorphism 2.0" used with restraint (toasts, media controls, sheets, modal backdrops; not forms or tables), and depth as a functional signal (2–3 shadow levels with one consistent light direction). — [Muzli](https://muz.li/blog/whats-changing-in-mobile-app-design-ui-patterns-that-matter-in-2026/)
- [Blog] daisyUI's "18 UI design trends for 2026" groups them as "interfaces feel physical again" (glass, spatial UI, claymorphism, chrome), "type and structure carry the identity" (editorial, type-first oversized words, neubrutalism), "personality beats generic polish" (hand-drawn, scrapbook/sticker, Y2K, biophilic) and "skeuomorphism finds new materials". It describes claymorphism as "soft volume that gives onboarding, education, and friendly consumer products a tactile feel". — [daisyUI trends](https://trends.daisyui.com/ui-design-trends-2026/)
- [Snippet] Several agency lists for 2026 repeat: AI personalisation, Liquid Glass vs Material 3 Expressive, bottom navigation, micro-interactions, dark mode, and "flat design remains the base layer, combined with subtle depth from glass or soft shadows". — [DesignRush](https://www.designrush.com/agency/mobile-app-design-development/trends/mobile-app-design-trends), [Design Studio UI/UX](https://www.designstudiouiux.com/blog/mobile-app-ui-ux-design-trends/), [UX Pilot](https://uxpilot.ai/blogs/mobile-app-design-trends)
- [Blog] Claymorphism status, June 2026: "no longer the hot new thing, but it has settled into a comfortable niche" — onboarding, kids' apps, friendly fintech, 3D landing pages; not a general-purpose system. — [Setproduct, 25 June 2026](https://www.setproduct.com/blog/claymorphism-design-guide)
- [Blog] Vendor usage data: claymorphism rose from 0.03% (Jan 2026) to 0.08% (May 2026) of one design tool's generations, on a tiny base (70 projects), mostly requested for kids' products and edtech. — [Superdesign](https://www.superdesign.dev/styles/claymorphism)

**2027 forecasts**
- [Blog, survey n=100, Nov 2026] Designers' picks for 2027: AI agents 74%, AI as design collaborator 60%, designing directly in code 47%, generative UI 36%. Micro-interactions and motion fell from 23% to 8%; spatial computing from 8% to 1%. The survey has no questions on glass, type, colour or 3D. — [Lyssna, 30 Nov 2026](https://www.lyssna.com/blog/ux-design-trends/)
- [Blog] Other 2027 pieces likewise focus on agent patterns (activity logs, approval steps, "pause agent"). — [Fueler](https://fueler.io/blog/top-uiux-design-trends-to-watch)

**Described as fading**
- [Blog] First-wave glassmorphism (2021: overused, heavy), floating action buttons ("losing ground" to bottom-bar actions), dark mode as a mere settings toggle. — [Muzli](https://muz.li/blog/whats-changing-in-mobile-app-design-ui-patterns-that-matter-in-2026/)
- [Blog] Uniform minimalist sans-serif branding of the past decade, and overwrought 3D type treatments. — [Creative Bloq, 28 Dec 2025](https://www.creativebloq.com/design/fonts-typography/breaking-rules-and-bringing-joy-top-typography-trends-for-2026)
- [Blog] "Maximalist drop shadows and 3D type effects, which peaked in 2023"; generic geometric sans ("Poppins fatigue is real"); the pure neo-grotesk look now "reads as default". — [Made Good Designs, 21 May 2026](https://madegooddesigns.com/font-trends-2026/)
- [Blog, survey] Spatial/mixed reality as a design priority: 1% for 2027. — [Lyssna](https://www.lyssna.com/blog/ux-design-trends/)

### Inferences
- A "2027-looking" app is not defined by one named style. The safe core, supported by both platform owners, is: content edge to edge; a small number of floating, rounded, translucent or softly elevated controls; one unmistakable primary action made large and coloured; shapes that nest concentrically; spring motion on everything that is touched.
- For a children's learning app the best-supported flavour on top of that core is "soft tactile" (clay-like volume, chunky pressable buttons), because both trend sources that mention a category for it name education/kids, and because M3 Expressive's research shows bigger, more contained, more colourful key actions are found faster by everyone.
- Glass is an iOS system-chrome signal. In a Unity-drawn app it cannot be had for free, and doing it badly (cheap blur, low contrast) is riskier than not doing it. A soft, opaque, tactile language is a legitimate current alternative; Duolingo's February 2026 refresh did not go glass (see section 4).
- AI personalisation, generative UI and agents dominate the 2027 forecasts but are irrelevant to an offline app with no accounts or network; nothing in the visual forecasts depends on them.
- Motion's fall in the Lyssna ranking is a statement about what designers think is *new*, not that motion is optional: Google's research and the Apple awards still treat motion as core, and Duolingo bought a motion studio in August 2026 ([press release](https://duolingo.gcs-web.com/news-releases/news-release-details/duolingo-invests-world-class-motion-design-acquisition-animade)).

**Synthesis checklist, "do these to look 2027" (each line traces to a finding above or in later sections):**
1. Full-bleed background on every screen; only controls respect the safe area.
2. One floating, rounded bottom bar or bottom-anchored primary button; nothing important in the top 40% that must be tapped often.
3. One primary action per screen, large, in the single action colour, inside a clear container.
4. Radii large and related: inner radius = outer radius minus padding (concentric); nothing interactive under about 16.
5. Depth from 2–3 consistent levels: soft two-layer shadows tinted with the surface hue, or a solid bottom lip on pressables.
6. Tinted off-white (or deep ink) backgrounds; no pure #FFFFFF page, no pure #000000 text.
7. Rounded sans with real weight (500 body, 700–800 headings and buttons); few type styles; tight, heavy headlines.
8. Filled or thick-stroke rounded icons, drawn as one family; text labels kept.
9. Spring motion on press, on state change and between screens; nothing appears or disappears instantly.
10. Custom illustration or character built from a few geometric shapes, in the same palette as the UI.

### Gaps
- Could not open the UX Collective "State of UX 2026" / "most popular experience design trends of 2026" (HTTP 403), nor Figma, Adobe, Canva, Behance, Dribbble, Envato or It's Nice That annual reports; their findings are not represented here.
- No Monotype Type Trends report labelled 2026 was found by search; only the 2025 "Re:Vision" edition surfaced.
- No credible forecast specifically about *visual* style in 2027 was found; the 2027 pieces are about AI workflow.
- Neo-brutalism, grain/noise and mesh/aurora gradients appear in lists but I found no evidence (awards, platform guidance) that they suit or are used in children's learning apps.

---

## 2. Typography: what reads as current, what reads as dated, and the best open-licensed fonts for a children's learning app

### Takeaway
Current type is warm, rounded and heavy with a small number of styles; cold neutral grotesks and generic geometrics now read as "default". For children the legibility evidence favours generous spacing, unambiguous letterforms and single-storey a/g, but no study shows one font is best; the strongest peer-reviewed study says personal variation matters more than font choice.

### Cited Findings

**What reads as current**
- [Blog] "Bouba grotesks": soft, rounded, friendly takes on the neo-grotesk, with gently rounded terminals, generous counters and low contrast; "where Inter, Geist and SF Pro feel clinical, these feel warm". Examples: General Sans, Hanken Grotesk, Mona Sans. — [Made Good Designs](https://madegooddesigns.com/font-trends-2026/)
- [Blog] "Soft geometric sans with personality" (free options named): Hanken Grotesk, Space Grotesk, Outfit, Albert Sans, Inter, Plus Jakarta Sans, Manrope. Variable display experiments: Fraunces (SOFT and WONK axes), Recursive (CASUAL axis). Bricolage Grotesque is named with a display companion. — [Made Good Designs](https://madegooddesigns.com/font-trends-2026/)
- [Snippet] Other 2026 font-trend pieces agree on rounded, chunky, hand-drawn-feeling shapes, variable fonts as standard, and "personality over sterility". — [Vistaprint](https://www.vistaprint.com/hub/font-trends), [Wannathis](https://wannathis.one/blog/top-typography-trends-2026-for-designers)
- [Primary] M3 Expressive uses variable-font axes for dynamic weight and width on a simpler type scale. — [Android Developers](https://developer.android.com/design/ui/wear/guides/get-started/benefits)
- [Primary] Duolingo's February 2026 refresh: "a type system with a minimal number of styles", titles consistently positioned and left-aligned, header sizes tiered by each tab's purpose. — [Duolingo Blog, 4 Feb 2026](https://blog.duolingo.com/core-tabs-redesign)
- [Primary, older] Duolingo's Feather Bold (2019, Johnson Banks with Fontsmith) is a custom face drawn from the owl's feathers, eyes and wings. — [Creative Bloq, 17 Sep 2019](https://www.creativebloq.com/news/feather-bold)
- [Blog, third-party reconstructions, they disagree in detail] Duolingo-style specs: button label about 16px at weight 800 ("700 feels weak"), slight positive tracking 0.02–0.04em; Feather and DIN Next Rounded are proprietary; **Nunito Bold** is named as the closest free substitute for Feather, Quicksand or DIN-like rounded faces for body. — [open-design.ai](https://open-design.ai/systems/duolingo/), [shadcn.io](https://www.shadcn.io/design/duolingo), [webdesignhot](https://www.webdesignhot.com/design.md/duolingo/)
- [Blog] Soft/clay UI type recipe: rounded sans (Quicksand, Nunito, Outfit, Fredoka); weights 500 body, 600 labels, 700 headings; h1 28–32, h2 22, body 16 minimum, caption 13; line height 1.4 body, 1.2 headings. Listed pitfall: "sharp grotesks such as Inter or Helvetica". — [Setproduct](https://www.setproduct.com/blog/claymorphism-design-guide)
- [Blog] General scale advice: modular ratio 1.25 or 1.333; weight for emphasis; body line height 1.5, tighter for headings. — [Sean Weldon, 1 May 2026](https://www.sean-weldon.com/blog/2026-05-01-why-your-app-design-looks-outdated-and-how-to-fix-it)

**What reads as dated**
- [Blog] "Heavy Roboto everywhere, no variable fonts, uniform 16px body text with no hierarchy." — [Sean Weldon](https://www.sean-weldon.com/blog/2026-05-01-why-your-app-design-looks-outdated-and-how-to-fix-it)
- [Blog] Pure neo-grotesk look-alikes read as default; generic geometric sans without distinguishing details (Poppins); drop-shadowed and 3D type effects. — [Made Good Designs](https://madegooddesigns.com/font-trends-2026/)
- [Blog] The uniform minimalist sans branding of the last decade is fading. — [Creative Bloq](https://www.creativebloq.com/design/fonts-typography/breaking-rules-and-bringing-joy-top-typography-trends-for-2026)

**Legibility evidence for children**
- [Primary, peer-reviewed] Sheppard et al. 2023, "One Font Doesn't Fit All", 94 children K–8 (mean age 9.25), six spacing/width variations of Roboto Flex. Each child's personal-best variation gave markedly higher comprehension than their worst (passages: about 86.9% vs 65.6%; about 157 vs 130 words per minute). No variation was best for the group. Wide spacing helped younger children's accuracy on single words, but wide spacing and the "extreme" variation gave the slowest passage reading overall. Caveats: small sample, online, individual analyses exploratory, funded by a non-profit two authors co-founded. — [Education Sciences 13(9):864](https://www.mdpi.com/2227-7102/13/9/864)
- [Primary but not independent] Lexend: created by educational therapist Bonnie Shaver-Troup; variable font with nine weights; wider-spaced families said to help younger and struggling readers. The Google page reports no sample sizes or effect sizes and carries a disclaimer; the creator is also the promoter. — [Google Design](https://design.google/library/lexend-readability)
- [Snippet] The Lexend study behind the claims had second/third-graders read aloud for one minute in Times New Roman and four Lexend variants, at 16pt; secondary sources say Lexend scored higher in words correct per minute but give no figures. — [Design Observer (older, 2020)](https://designobserver.com/the-role-of-letterforms-in-reading-instruction/)
- [Primary] Andika (SIL) was designed "especially for literacy use, taking into account the needs of beginning readers", with single-storey a and g "that look more like handwriting", and capital I, lowercase l and numeral 1 that cannot be confused. SIL Open Font License. — [SIL design notes via CTAN](https://ctan.csail.mit.edu/fonts/andika/doc/design.pdf)
- [Multi] Atkinson Hyperlegible Next (Braille Institute, February 2025): seven weights instead of two, a variable version (weight axis), 150+ languages instead of 27; designed for low vision by exaggerating differences between similar characters. One review notes its wide I, l and i can look bulky at display sizes. No child-reading trials were found. — [Ophthalmology Management](https://www.ophthalmologymanagement.com/news/2025/applied-design-and-braille-institute-partner-to-launch-typeface-for-making-reading-easier), [Pimp my Type](https://pimpmytype.com/font/atkinson-hyperlegible-next/)
- [Snippet] Rules of thumb in design articles: about 14pt for younger children and 12pt for older (print-derived, not traced to a study); one team found in usability tests that copy for children "needed to be much bigger than we had initially guessed". — [UX Collective](https://uxdesign.cc/children-first-802bd12fe28c), [Lullabot](https://lullabot.com/articles/ux-kids-personal-journey)
- [Blog] A whimsical rounded face can be overdone: restraint is advised so clay/rounded UI does not read as unserious. — [LogRocket](https://blog.logrocket.com/ux-design/what-is-claymorphism-web-design/)

### Inferences
- Shortlist for a 7–10 learning app, by role (licences to be confirmed, see Gaps):
  - **Closest to the category leader's look:** Nunito (rounded terminals, wide weight range to 900/1000, variable). Named in two independent places as the free stand-in for Duolingo's face and as a clay-UI default.
  - **Most "designed for reading":** Lexend (variable weight; roomy spacing; clean geometric forms). Evidence is promising but promoter-led.
  - **Most "designed for beginning readers":** Andika (single-storey a/g, I/l/1 disambiguation). Strong rationale, but it looks plain and schoolbook-like and has few weights; better for running text than for brand.
  - **Display/personality options:** Fredoka (very round, playful, variable weight and width), Baloo 2, Bricolage Grotesque, Outfit. Use for headings and numerals only.
  - **Neutral-warm alternates:** Figtree, Plus Jakarta Sans. Friendly but less childlike; nearer the "bouba grotesk" trend.
- A workable pairing is one family only (e.g. Nunito 600 body / 800–900 headings and buttons), or a round display face for titles over Lexend or Nunito for sentences. The Duolingo refresh's "minimal number of styles" argues for 4–5 styles total.
- Sizes in points on a phone, inferred from the sources above (not from one authoritative table): body 17–20, never under 16; captions 13–15 and used rarely; screen titles 28–34 at weight 800+; button labels 17–20 at weight 700–800. Children of 7–10 are still learning to read, so err large.
- Letter-spacing: heavy large headings slightly negative (about -1% to -2%); body at default or slightly open; avoid the wide-tracked all-caps label style (a 2014–2018 marker, and harder for early readers because capitals remove word shape). Duolingo's uppercase buttons are a legacy brand trait, not a reason to copy it for 7-year-olds.
- A humanist sans with calligraphic modulation and old-style flavour (the project's present Alegreya Sans) is neither rounded, heavy nor geometric, so it sits outside every "current" cluster found; it reads bookish rather than app-like. I found no source that names it as dated, so this is inference from the clusters, not a cited verdict.
- The iOS 7-era signal (thin/ultralight weights, small grey text) is the opposite of everything now recommended (500+ body, 700–800 emphasis).

### Gaps
- Apple's HIG typography page did not render, so the standard iOS numbers (17pt default body, 11pt minimum, avoid Ultralight/Thin/Light, SF Pro Rounded) are not verified from the primary source in this session.
- Licences were confirmed here only for Andika (OFL) and original Atkinson Hyperlegible (OFL). Nunito, Fredoka, Baloo 2, Lexend, Figtree, Plus Jakarta Sans, Bricolage Grotesque and Outfit are distributed on Google Fonts and I believe all are OFL, but each licence file should be checked before bundling. Atkinson Hyperlegible Next's licence was not explicitly confirmed.
- No independent, peer-reviewed study was found comparing Lexend, Andika, Nunito or Atkinson for typical readers aged 7–10, and none showing that single-storey a/g improves reading on screens.
- No NN/g numeric guidance on text size for children was found (their child research covers touch and interaction).
- The Medium "Typography in digital products for kids" article and the "Font trends 2027" piece returned HTTP 403.

---

## 3. Colour: palette construction, accents, gradients, dark mode, colour of the year

### Takeaway
Current palettes are a tinted neutral base (warm off-white or deep ink, never pure white/black/grey), one clear action colour, and soft hue-matched surfaces; perceptual (OKLCH) construction and P3 saturation are the technical side of the same shift. Pantone's 2027 colour is Aqua Splash, a vivid blue-green that explicitly ends the run of quiet neutrals.

### Cited Findings
- [Multi] Pantone Color of the Year 2027: **Aqua Splash, PANTONE 14-4812**, announced 1 December 2026, a breezy blue-green; framed as a swing away from 2026's neutral **Cloud Dancer (PANTONE 11-4201)** toward something dynamic. Creative Boom's headline: "colour is officially back". — [Dezeen](https://www.dezeen.com/?p=2390397), [Fast Company](https://fastcompany.com/91648674/pantone-2027-color-of-the-year-aqua-splash), [Creative Boom](https://www.creativeboom.com/news/pantones-colour-of-the-year-for-2027/); 2026 colour via [Monotype press release](https://www.monotype.com/company/press-release/monotype-reinforces-leadership-intersection-type-culture-and-brand-2025)
- [Blog, low reliability on exact values] Elevated/warm neutrals are replacing "harsh, bright-white interfaces": base backgrounds like #FAFAF8, #FAF9F6, #F0EEE9 with charcoal text #18181B or #27272A instead of pure black; a calm base with one intentional accent; neon only as a micro-accent. — [Updivision](https://updivision.com/blog/post/ui-color-trends-to-watch-in-2026), [color-tools blog](https://color-tools-et1.pages.dev/blog/web-design-color-trends-2026.html)
- [Blog] Soft/clay palette example: page #F7F5FB (tinted, "not pure #FFFFFF"); surfaces lavender #B8A6FF, sky #9EC9F0, mint #7DD4A8, peach #FFB59E, pink #F5B8D0, lemon #F5D77A; primary action coral #FF7A6B with white label; text #2E2A3F strong, #6B6580 muted. Pitfalls: multiple saturated calls to action on one screen; low-contrast pastel text; pure white page. — [Setproduct](https://www.setproduct.com/blog/claymorphism-design-guide)
- [Blog] White text on a pastel such as #C4B5FD is 1.85:1, far under the 4.5:1 minimum; use dark text on pastels. Dark mode must be re-derived from the dark surface, not inverted ("dirty-looking clay"). — [Superdesign](https://www.superdesign.dev/styles/claymorphism)
- [Blog, third-party] Duolingo values commonly listed: green #58CC02, border grey #E5E5E5, hover border #AFAFAF, streak orange #FF9600, gem purple-pink #CE82FF, navy #042C60 for headings. — [open-design.ai](https://open-design.ai/systems/duolingo/), [shadcn.io](https://www.shadcn.io/design/duolingo)
- [Primary] Duolingo's 2026 exploration included a "Soft" direction (subtle gradients in headers, light background hues, muted progress bars) and a "Punchy" one (solid vivid headers); the shipped quest screen is captioned with a light-grey background and flatter cards with fewer bright borders. — [Duolingo Blog](https://blog.duolingo.com/core-tabs-redesign)
- [Blog, technical; 2023–2025 material] OKLCH: lightness is perceptual, so equal L looks equally light across hues (HSL does not), making tints, shades and contrast predictable; it can address P3 colours that hex/HSL cannot. Syntax `oklch(L C H)`, L 0–1, C in practice below 0.37, H 0–360. Example: `oklch(0.8 0.12 100)` yellow and `oklch(0.8 0.12 225)` blue have the same perceived lightness. Backgrounds with L of 87% or more contrast well with black text. Contrast still needs checking (APCA recommended). — [Evil Martians](https://evilmartians.com/chronicles/oklch-in-css-why-quit-rgb-hsl)
- [Snippet] Tailwind CSS v4 moved its default palette to OKLCH with P3-vivid colours; Apple has shipped P3 displays since 2015. — [UX Collective, "OKLCH explained for designers"](https://uxdesign.cc/oklch-explained-for-designers-dc6af4433611), [Bjango](https://bjango.com/articles/designsystemcolourspace/)
- [Blog] Semantic colour names ("action-primary", not "blue-500"); the dated sign is "a flat blue primary with no tint variation and no dark mode consideration". — [Sean Weldon](https://www.sean-weldon.com/blog/2026-05-01-why-your-app-design-looks-outdated-and-how-to-fix-it)
- [Blog] Dark-first design uses at least four surface levels and tonal surfaces instead of drop shadows; default to light for reading-heavy apps and some audiences. — [Muzli](https://muz.li/blog/whats-changing-in-mobile-app-design-ui-patterns-that-matter-in-2026/)
- [Primary] M3 Expressive deepens tonal palettes; colour is one of the five levers used to make the key action findable. — [Google Design](https://design.google/library/expressive-material-design-google-research)
- [Blog, older (2024)] Overused, complex gradients age an app and hurt text readability. — [Goji Labs](https://gojilabs.com/blog/these-ux-trends-are-aging-your-custom-app/)

### Inferences
- Construction recipe consistent with the sources: (1) pick one hue for "do this" and keep it exclusive (the project's rule that pink always and only means "do this" is exactly the "one intentional accent" pattern, and the clay pitfall list warns against several saturated calls to action); (2) build neutrals with a little chroma of a related hue (OKLCH chroma about 0.01–0.02) rather than pure grey; (3) light page at about L 0.97–0.98, never #FFFFFF; text at about L 0.25–0.3 with the same tint, never #000000; (4) for each supporting colour derive a light surface tint, a mid tone and a dark "lip/shadow" tone by moving only L (and slightly C) at fixed hue.
- Illustrative OKLCH starting points (my derivations, to be tuned by eye): page `oklch(0.975 0.012 90)` warm cream or `oklch(0.975 0.012 300)` lilac-white; ink `oklch(0.27 0.03 285)`; action pink `oklch(0.68 0.22 0)` with lip `oklch(0.56 0.2 0)`; success green `oklch(0.75 0.2 140)`; aqua accent in the direction of Pantone's 2027 pick `oklch(0.82 0.11 200)`.
- A Rubik's cube already brings six saturated colours (white, yellow, red, orange, blue, green). The UI therefore needs to be calmer than a typical kids' app: tinted neutral surfaces, one action hue distinct from all six sticker colours, and gradients restricted to backgrounds. Pink/magenta is one of the few hues not on a cube, which supports the existing rule.
- Gradients that read current are large, soft and low-contrast (two or three near hues, background only, sometimes with faint grain to stop banding); gradients that read dated are glossy button fills and hard two-stop rainbow blends.
- Dark mode is expected by adults; for 7–10-year-olds on a parent's phone it is a secondary concern, but if offered it should be a designed deep-ink theme (tinted, not #000) rather than an inversion.
- Unity specifics: wide-gamut P3 output and linear colour space are project settings; OKLCH can simply be a tool for computing the palette offline and baking sRGB values.

### Gaps
- WGSN/Coloro colour of the year 2026 and 2027 were not retrieved; not verified in this session.
- I found no 2026 survey measuring how widely OKLCH or P3 are adopted in product design; the case is technical, not statistical.
- "Dopamine colours" appear as a phrase in trend lists, but I found no credible source defining it for app UI or showing it in award winners.
- Official Duolingo hex values were not confirmed from Duolingo itself (design.duolingo.com now redirects to a blog hub without brand guidelines).

---

## 4. Depth and shape: shadows, radii, borders, cards, and "3D pressable" vs flat vs glass

### Takeaway
Large, nested, continuous-curve radii and soft, layered, hue-tinted depth are current; single grey drop shadows, 1px boxes around everything and small radii are not. For a kids' learning app the chunky pressable button with a solid bottom lip remains the category-defining affordance, while cards and containers are getting flatter and fewer.

### Cited Findings
- [Blog, third-party] The Duolingo button: a thick (about 4px) solid bottom edge on every interactive element so it looks like a 3D block waiting to be pressed; button radius about 12px, cards 16–20px, pills fully round; 2–3px solid light-grey borders on secondary surfaces. — [open-design.ai](https://open-design.ai/systems/duolingo/), [oppadu](https://www.oppadu.com/tools/design-systems-site/brand/duolingo.html), [shadcn.io](https://www.shadcn.io/design/duolingo)
- [Primary] Duolingo, February 2026: whitespace now separates components "instead of boxing them in"; cards are "flatter, with fewer borders"; the old screen had "segmented cards with bright borders"; decorative header artwork was removed because it "took up space without communicating anything useful". — [Duolingo Blog](https://blog.duolingo.com/core-tabs-redesign)
- [Blog] Clay recipe: card radius 24–32 (default 28), buttons 16–20 (18), inputs 16, pills 999; "keep interactive elements at 16px or more". Three-part shadow on one element: outer drop `8px 8px 24px` in the surface's own darkened hue at about 35%, inner shade bottom-right, inner highlight top-left in white at about 55%. Pressed: shadow offsets halve and scale to 0.97. Pitfalls: grey shadows, radius under 16, omitting the top-left highlight, stacking clay surfaces three deep. — [Setproduct](https://www.setproduct.com/blog/claymorphism-design-guide)
- [Blog] Alternative clay numbers: cards 32, buttons 24, inputs 20; radius roughly 25% of element height; reserve the full three-shadow stack for interactive elements and give containers the outer shadow only ("affordance collapse" otherwise); animate only transform and opacity. — [Superdesign](https://www.superdesign.dev/styles/claymorphism)
- [Blog] Dated: "thick 1px borders around every element" ("boxitis") and the single flat `0 2px 4px rgba(0,0,0,0.1)` shadow. Current: a tight darker shadow layered with a larger softer one; shadow used for hierarchy and interaction state. — [Sean Weldon](https://www.sean-weldon.com/blog/2026-05-01-why-your-app-design-looks-outdated-and-how-to-fix-it)
- [Primary] Apple: controls sit concentric with hardware corners. — [Apple Newsroom](https://www.apple.com/newsroom/2025/06/apple-introduces-a-delightful-and-elegant-new-software-design/)
- [Blog, vendor] Squircle (superellipse / "continuous corner") vs plain rounded rectangle: a circular arc meets a straight edge with an abrupt curvature change; a continuous corner eases in. The difference becomes visible at medium-to-large radii (about 16–24 and up). Apple's app icon uses a continuous corner. — [squircle-js blog](https://squircle.js.org/blog/squircle-vs-rounded-rectangle), [squircle-js on Apple](https://squircle.js.org/blog/squircles-in-apple-design)
- [Primary] Google: "larger buttons and high-contrast containment" improved usability for people with varying motor and visual ability; tap targets were set above existing standards. — [Google Design](https://design.google/library/expressive-material-design-google-research)
- [Primary, older (2015)] NN/g: fully flat UI weakens signifiers and causes click uncertainty; "flat 2.0" restores subtle shadows, highlights and layers that carry meaning. — [NN/g](https://www.nngroup.com/articles/flat-design/)
- [Blog] Depth as function: 2–3 elevation levels, one consistent light direction. — [Muzli](https://muz.li/blog/whats-changing-in-mobile-app-design-ui-patterns-that-matter-in-2026/)

### Inferences
- Which reads as current in a kids' learning app: **pressable-with-lip for actions, flat-and-roomy for containers, glass (if at all) only for floating navigation.** The lip button is ten years old as an idea but has not dated because it is an affordance, not a decoration, and it is the visual shorthand of the category leader; what has changed around it is fewer borders, flatter cards, softer backgrounds and better motion.
- Practical numbers for a phone canvas of about 390pt width: primary button height 56–64, radius 18–22 (or full pill), lip 4–6 in a darker shade of the same hue (L minus about 0.12), press = translate down by the lip height plus a quick spring back; cards radius 24–32; screen-edge margins 20–24; inner radius = outer radius minus padding.
- Children's targets should be bigger than the adult 44pt: NN/g's 2cm guidance is roughly 75–80pt on an iPhone, which suits the main cube controls and primary buttons.
- Borders: where one is needed, a 2pt tinted border (as in Duolingo's secondary surfaces) reads as deliberate; a 1px grey hairline around every box reads as an old web form.
- Shadows in a game engine: a blurred, tinted sprite under the element (or an SDF rounded-rect shader with soft falloff) at 20–35% of the surface's darkened hue, offset down only. A hard black offset shadow or the uGUI `Shadow`/`Outline` component look is a strong 2015 tell.
- Corner shape in Unity must be generated (SDF or mesh); if radii are 20+ it is worth generating the continuous-corner curve rather than circular arcs, and corners must be anti-aliased at every resolution (nine-sliced low-resolution corner sprites show as fuzzy or stepped corners on 3x screens).

### Gaps
- No official Duolingo specification of radii, lip height or shadow was found; all numbers are third-party reconstructions that disagree slightly (button radius 12 vs token-only).
- No independent perceptual study of squircle vs circular corners was found; the claim is from a library vendor (though Apple's use is well known).
- No usability study comparing lip buttons, flat buttons and glass buttons for children was found.

---

## 5. Concrete, checkable signs of a dated app

### Takeaway
"Looks ten years old" is the flat-design-era package (2013–2017): thin type, hairline icons, grey-on-white, one saturated primary, hard or no shadows, boxes and dividers, top-heavy navigation and static screens. Most tells are individually small, so a checklist works better than a style label.

### Cited Findings
- [Primary, older (2015)] Flat design took over about 2012–2013 (Windows 8 Metro 2011, Apple flattened 2013, Material 2014) and by 2015 was already criticised for weak signifiers; decorative "long shadows" were a fad of that moment. — [NN/g](https://www.nngroup.com/articles/flat-design/)
- [Blog] Eleven tells with fixes: heavy Roboto and uniform body size with no hierarchy; 1px borders on everything; a single harsh flat shadow; one flat blue primary with no tints and no dark mode; cramped uniform padding (fix: 4-based scale, 4–8 within groups, 16–24 between components, 32–48 between sections); touch targets under 44; default component-library styling ("shipping another company's design system"); decorative or missing motion and frozen loading; only the happy path designed (blank "No data" screens); token responsiveness; no design tokens. — [Sean Weldon, 1 May 2026](https://www.sean-weldon.com/blog/2026-05-01-why-your-app-design-looks-outdated-and-how-to-fix-it)
- [Blog] Floating action buttons and top-of-screen actions are losing to bottom-anchored ones; first-wave heavy glass (2021) is dated; "the top 40% of the screen is a reach dead zone". — [Muzli](https://muz.li/blog/whats-changing-in-mobile-app-design-ui-patterns-that-matter-in-2026/)
- [Primary] Old Duolingo screens were judged by Duolingo itself to have inconsistent header sizes, type without hierarchy, inconsistent spacing, forced decorative artwork, and "segmented cards with bright borders". — [Duolingo Blog](https://blog.duolingo.com/core-tabs-redesign)
- [Blog] Type tells: neo-grotesk default look, Poppins-style generic geometrics, drop-shadowed/3D lettering. — [Made Good Designs](https://madegooddesigns.com/font-trends-2026/)
- [Blog] Soft-UI tells of doing it wrong: grey shadows, radius under 16 on interactive elements, pure white page, low-contrast pastel text. — [Setproduct](https://www.setproduct.com/blog/claymorphism-design-guide)
- [Blog, older (2024)] Ageing factors: literal skeuomorphism, clutter, overused gradients, text-heavy screens, layouts that do not adapt to screen size, outdated icons. — [Goji Labs](https://gojilabs.com/blog/these-ux-trends-are-aging-your-custom-app/)
- [Snippet] Agency lists repeat: small or hard-to-read fonts, clashing or dated colours, icons that do not match current standards, ignoring new platform conventions, reviews calling the app "old". — [Glance](https://thisisglance.com/learning-centre/how-do-i-know-when-my-app-needs-a-major-update), [ArcTouch](https://arctouch.com/blog/app-reboot)
- [Blog] Icon-trend pieces report "flat-icon fatigue", a move to depth, motion and personality, and list **thick** line icons as a 2026 trend. — [Produkto, 26 May 2026](https://produkto.io/blog/icon-design-trends), [Iconly](https://iconly.ai/blog/icon-trends-2026/)
- [Primary] Unity's own documentation: do not place UI outside the safe-area rectangle. — [Unity uGUI Safe Area](https://docs.unity3d.com/Packages/com.unity.ugui@2.6/manual/script-SafeArea.html)

### Inferences

**Checklist of dated tells (synthesis; items marked * are my practitioner inference without a direct source this session):**

Type
1. Body text under 16pt; captions carrying important information.
2. Thin or light weights (iOS 7 look) *; nothing heavier than 600 anywhere.
3. One size and weight for almost everything; no clear title.
4. All-caps, wide-tracked small labels as section headers *.
5. A typeface that is either the engine/OS default or a bookish humanist face with no rounded warmth *.
6. Text with an outline or hard drop shadow to make it readable over a background.

Colour
7. Pure white page with pure black or mid-grey (#999-ish) text; neutral greys with no tint.
8. One harsh, fully saturated primary (typically "Material blue") with no tints or shades.
9. Several saturated colours competing as actions on one screen.
10. Glossy two-stop gradient fills on buttons; rainbow gradients.
11. No considered dark appearance (or a simple inversion).

Depth and shape
12. Square corners or small radii (2–6) on buttons and cards.
13. Mixed radii with no relationship; inner corners not concentric with outer.
14. 1px grey borders and divider lines around and between everything.
15. A single hard or grey drop shadow; long shadows; shadow offset sideways.
16. Either totally flat tappable things (cannot tell what is a button) or heavy literal skeuomorphism (wood, leather, bevel-and-emboss).

Icons and pictures
17. Hairline (1–1.5px) outline icons *; icons from mixed sets with different stroke weights and corner styles.
18. Icon-only actions with no labels (also hurts usability per Google's research).
19. Stock or clip-art illustration unrelated to the UI palette; emoji used as the app's artwork *.
20. Jagged, blurry or stretched bitmaps on 3x screens.

Layout
21. Content letterboxed or pillarboxed on tall phones; solid bars at top or bottom; UI under the Dynamic Island or home indicator.
22. Hamburger menu or top-left back button as the main way around; primary action at the top right *.
23. Floating action button covering content.
24. Cramped, uniform padding; elements touching screen edges; no 20–24 side margin.
25. Targets under 44pt (for children, under about 60–75pt).
26. Centred everything with a decorative header image that says nothing.

Motion and states
27. Screens cut instantly; buttons have no pressed state; nothing springs.
28. Linear, uniform-duration tweens *; decorative animation that delays the user.
29. Frozen UI while loading; blank empty states; no celebration or feedback on success.
30. No haptics on key moments on iPhone *.

### Gaps
- Android Authority's "5 examples of dated app design" and The Next Web's "7 signs your design style is dated" surfaced in search but are old and were not opened.
- No direct, citable 2025–2026 source was found stating that hairline icons, thin fonts, hamburger menus or all-caps tracked labels are dated; those items rest on the general direction of the cited sources plus practitioner knowledge, and are marked *.
- A figure that "48% of users cite outdated design as a reason to uninstall" appeared in search results attributed to an unverifiable 2022 study; not used.

---

## 6. Apps drawn in a game engine: the tells that say "this is a Unity app", and how good ones avoid them

### Takeaway
The Unity tells are mostly defaults left on: no anti-aliasing, hard low-resolution shadows, flat ambient light, blurry or bitmap text, stretched or fuzzy UI sprites, UI that ignores the safe area or letterboxes, and instant state changes. I found little published writing specifically on making a Unity *app* look native-quality; the cited material is technical, and the rest is inference.

### Cited Findings
- [Blog, older (2019)] A stock URP project "looks decent" only after: MSAA turned on (the author uses 8x; anti-aliasing is off by default), shadow resolution raised from 2048 to 4096, soft shadows enabled, and lighting baked/generated rather than left at scene defaults. — [Johan Helsing](https://johanhelsing.github.io/2019/09/10/making-universal-render-pipeline-look-decent.html)
- [Snippet] Developers report default UI rendering "looks absolutely terrible even with no settings changed". — [Unity Discussions](https://discussions.unity.com/t/why-does-this-look-so-terrible/344622)
- [Snippet] MSAA does not fix alpha-edged UI sprites; add a border of transparent pixels around rounded or semi-transparent sprites. — [Meta developer blog](https://developers.meta.com/horizon/blog/common-rendering-mistakes-how-to-find-them-and-how-to-fix-them/)
- [Snippet] Temporal AA softens everything by design and makes UI text blur or shimmer; post-process AA choices change UI sharpness. — [Unity Issue Tracker](https://issuetracker.unity3d.com/issues/the-in-game-ui-text-is-blurry-and-shimmering-when-using-anti-aliasing)
- [Blog, 2026] Five reasons Unity mobile UI breaks: safe area applied to the whole canvas (backgrounds then get cropped; split into a full-screen layer and a safe-area layer); testing one aspect ratio; localisation overflow; rigid fixed-height popups; trusting the Editor (which does not reproduce notches, navigation bars, DPI scaling, touch comfort or font rendering). — [DEV Community, hanostudio](https://dev.to/hanostudio/5-reasons-your-unity-mobile-ui-breaks-across-devices-5a94)
- [Primary] Unity: keep UI inside `Screen.safeArea`. A logged issue notes the reported safe area can slightly overlap the Dynamic Island in portrait and is marked "As Designed". — [Unity uGUI Safe Area](https://docs.unity3d.com/Packages/com.unity.ugui@2.6/manual/script-SafeArea.html), [Unity Issue Tracker](https://issuetracker.unity3d.com/issues/ios-screen-dot-safearea-isnt-right-for-devices-with-dynamic-island-when-in-portrait-orientation)
- [Primary] Award-level reference for an engine-drawn kids' title: Sago Mini Jinja's Garden won the 2026 Apple Design Award for Interaction for "effortless swipe-to-move" controls that let children explore instead of reading instructions. — [Apple Newsroom](https://www.apple.com/newsroom/2026/06/apple-reveals-winners-of-the-2026-apple-design-awards/)
- [Snippet] The same game reportedly has no text at all and was tested on about 100 four-year-olds. — [gori.me (Japanese)](https://gori.me/apps/ipad-app-news/167337)

### Inferences
(Practitioner knowledge, not sourced in this session unless noted.)

Tells, and the fix for each:
1. **Jagged edges** on 3D and on UI shapes. Fix: MSAA 4x on the pipeline asset; SDF or mesh-generated UI shapes with anti-aliased edges; avoid TAA for a UI-heavy app.
2. **Default lighting look**: one hard directional light, grey-blue ambient, default skybox reflections, plasticky Lit material. Fix: authored lighting (soft key from above-front, coloured fill, gentle rim), ambient colour chosen from the palette, a custom gradient or matcap-style reflection, slightly rounded (bevelled) cube edges so highlights catch, a soft contact shadow or blob shadow under the cube.
3. **Washed-out or crushed colour**: gamma colour space, no tone mapping, UI colours shifting. Fix: linear colour space, neutral tone mapping (or none) so sticker colours match the palette, verify UI colours on a device.
4. **Soft or stepped text**. Fix: TextMeshPro SDF with a large enough atlas and padding; no legacy `Text`; no outline/underlay hacks for readability; proper kerning and a font with the needed weights as real weights rather than SDF dilation.
5. **The default uGUI sprite and components**: the stock rounded "UISprite" with small corners, `Background`/`Knob` sprites, grey default button tint, default `Slider`, `Toggle`, `Scrollbar`, `Dropdown`. Fix: every control custom; colour-tint transitions replaced by scale/translate/spring.
6. **Fuzzy or stretched corners** from nine-sliced small sprites, with radii that change between elements. Fix: procedural rounded rectangles at device resolution; one radius scale.
7. **Hard, black, offset shadows** from uGUI `Shadow`/`Outline`. Fix: soft tinted blurred shadow sprites or SDF shadows; or the solid "lip".
8. **Letterboxing or a fixed 16:9 layout** on 19.5:9 and taller screens; content under the Dynamic Island; buttons on the home indicator. Fix: full-bleed background layer plus safe-area layer, anchors and layout that stretch, extra bottom padding above the home indicator, test on a small phone, a tall phone and a tablet.
9. **Game-engine behaviour where an app is expected**: Unity splash screen, a visible loading hitch, no haptics, frame pacing at 30fps or uncapped battery drain, non-native scrolling physics (wrong deceleration, no rubber-band), no response to Dynamic Type or reduce-motion. Fix: custom launch screen matching the first frame, 60/120fps with on-demand rendering when idle, iOS-like scroll inertia and overscroll, haptics through a small native plugin, respect system text-size and reduce-motion settings where feasible.
10. **Instant cuts**: panels toggled on and off with `SetActive`. Fix: every show/hide and screen change goes through a spring or eased transition; pressed states on everything.
11. **Programmer-art feel**: primitive shapes with uniform line weights, no consistent light direction in 2D art, and UI colours unrelated to the 3D scene. Fix: one shape language and one light direction for 2D and 3D; shared palette.

- The best engine-drawn kids' apps (Sago Mini, Toca Boca-style titles) avoid the tells by treating the whole screen as an illustrated scene with almost no conventional "UI chrome"; for a lesson app the equivalent is to make the 3D cube the hero on a designed background and keep controls few, large and bottom-anchored.

### Gaps
- No authoritative 2025–2026 article was found on "making a Unity app not look like Unity"; the list above is largely unsourced practitioner inference and should be treated as a hypothesis list to check on device.
- TextMeshPro SDF settings, procedural rounded-corner techniques and iOS-like scroll physics in Unity were not researched to source level.
- Which shipping, well-regarded children's learning apps are built in Unity (and how they handle the above) was not verified.

---

## 7. Iconography and illustration

### Takeaway
The direction is away from thin, flat, anonymous icons toward thicker, rounder, filled or dimensional ones with personality, and toward owned characters built from simple geometry; the evidence here is mostly vendor blogs, with Duolingo and the Apple award winners as the shipped proof.

### Cited Findings
- [Blog, vendor] 2026 icon trends: 3D icons signalling "premium, modern"; movement "beyond flat, static visuals to embrace depth, motion and personality"; "flat-icon fatigue" alongside the admission that flat icons are not going away; variable icons (multi-axis weight/fill/grade) going mainstream; soft 3D and hand-drawn styles. — [Many Pixels](https://www.manypixels.co/blog/post/the-key-trends-in-icon-design-in-2022), [SVG Owl](https://svgowl.com/blog/icon-design-trends), [Iconly](https://iconly.ai/blog/icon-trends-2026/)
- [Blog] Thick line icons are listed as their own 2026 trend, suited to buttons, loading states and confirmations. — [Produkto, 26 May 2026](https://produkto.io/blog/icon-design-trends)
- [Primary] Apple's 2025 icon system builds icons from layered glass with light, dark, tinted and clear variants (Icon Composer). — [Apple Newsroom](https://www.apple.com/newsroom/2025/06/apple-introduces-a-delightful-and-elegant-new-software-design/)
- [Primary, older (2020)] Duolingo's character system: Duo is "very geometric", "basically just a body with wings"; human characters share his traits (simple build, big endearing eyes, a unique body shape each, detached feet) so the cast feels like one world; it took about a year and a half of iteration. — [Duolingo Blog](https://blog.duolingo.com/building-character/)
- [Primary] Duolingo bought motion studio Animade (13 Aug 2026): "Motion design has become a core part of how we help learners understand, enjoy, and return to Duolingo every day" (Mig Reyes, Head of Design). — [Duolingo press release](https://duolingo.gcs-web.com/news-releases/news-release-details/duolingo-invests-world-class-motion-design-acquisition-animade)
- [Primary] Duolingo removed decorative header artwork in 2026 because it communicated nothing; illustration is kept where it carries meaning. — [Duolingo Blog](https://blog.duolingo.com/core-tabs-redesign)
- [Primary] 2026 Apple Design Award winners in "Delight and Fun" lean on character and cartoon style: "Is This Seat Taken?" is described as cartoon-style with playful, quirky scenarios; "grug" is an affirmation app with a distinct voice. — [Apple Newsroom](https://www.apple.com/newsroom/2026/06/apple-reveals-winners-of-the-2026-apple-design-awards/)
- [Primary] Google's research: removing text labels from actions reduced usability. — [Google Design](https://design.google/library/expressive-material-design-google-research)
- [Blog] daisyUI lists hand-drawn UI and scrapbook/sticker UI under "personality beats generic polish". — [daisyUI trends](https://trends.daisyui.com/ui-design-trends-2026/)
- [Primary] Google Play's Best of 2026 "Best for Kids and Families" (US) went to Superfonik: Kids Learn to Read; the 2025 family pick was ABCmouse 2. — [Google Play blog](https://blog.google/products-and-platforms/platforms/google-play/best-of-play-awards-2026), [2025 list](https://blog.google/products-and-platforms/platforms/google-play/best-apps-games-2025/)

### Inferences
- Icon spec that fits the evidence: filled or thick-stroke (about 2.5–3pt at 24pt size) with rounded caps and joins, corner rounding matching the UI radii, optically 24–28pt in 44pt+ targets, optionally duotone (a main tone plus a lighter tone of the same hue). Always paired with a word for 7–10-year-olds.
- For code-drawn art (as in this project) the Duolingo construction rule is the right model: every picture from circles, rounded rectangles and a few curves, no outlines, flat fills with one soft shade and one highlight, a single light direction. That is achievable procedurally and reads as intentional rather than as programmer art.
- A mascot or "coach" character is the single most recognisable modern-kids-app element and the hardest to do well; a very simple geometric character with expressive eyes and three or four animated states (idle, cheer, think, point) is the minimum that reads as current. The cube itself can carry personality (squash-and-stretch, a blink, a bounce) at lower cost.
- "Emoji-like 3D renders" and inflated 3D icons are fashionable in marketing and onboarding, but nothing found shows them inside the core loop of award-winning learning apps; in a Unity app a few real-time soft-lit 3D objects (the cube, stars, trophies) can provide that look natively.

### Gaps
- No independent (non-vendor) 2026 source on icon style was found; nothing explicitly on duotone icons, and nothing explicitly calling thin-line icons dated.
- The visual styles of Superfonik, Sago Mini Jinja's Garden and the 2026 App Store Award winners were not described in the sources read; screenshots were not examined.
- No current official Duolingo illustration guideline (shape language, no-outline rule) was retrieved; the 2020 post covers characters only.

---

## 8. Layout: bottom-anchored actions, floating bars, sheets, large titles, thumb zones

### Takeaway
On tall phones the action lives at the bottom: floating tab bars, bottom sheets and a single large bottom-anchored primary button, with left-aligned tiered titles at the top and whitespace rather than boxes in between. Children need larger targets and simpler gestures than the adult defaults.

### Cited Findings
- [Blog, citing Steven Hoober's late-2025 research] About 75% of phone interactions use one thumb; the top 40% of the screen is a "reach dead zone", the bottom third is comfortable. Put primary actions low; use bottom sheets (Apple Maps search, Spotify filters). Floating action buttons are losing ground to bottom-bar actions. — [Muzli](https://muz.li/blog/whats-changing-in-mobile-app-design-ui-patterns-that-matter-in-2026/)
- [Primary] Google: moving the primary action to a large, coloured button low on the screen (just above the keyboard) instead of a small top-toolbar button made it 4x faster to find; floating toolbars were part of the tested component set. — [Google Design](https://design.google/library/expressive-material-design-google-research)
- [Primary] iOS 26: the tab bar floats above content, shrinks on scroll and re-expands; controls are a separate layer that gives way to content. — [Apple Newsroom](https://www.apple.com/newsroom/2025/06/apple-introduces-a-delightful-and-elegant-new-software-design/)
- [Snippet] A bottom accessory (like Music's mini-player) can sit above the tab bar; search can live in the tab bar. — [STRV](https://www.strv.com/blog/how-to-apply-liquid-glass-to-your-app)
- [Primary] Duolingo 2026: headers tiered by importance, titles consistently placed and left-aligned, whitespace instead of containers. — [Duolingo Blog](https://blog.duolingo.com/core-tabs-redesign)
- [Primary, older (2018)] NN/g on children: touch targets at least 2cm x 2cm for young children (four times the adult area guideline); a 5mm close button was missed by 7-year-olds; avoid precise dragging and offer tapping as an alternative; from about 9 more advanced interactions are possible, and by about 11 motor ability matches adults. — [NN/g](https://www.nngroup.com/articles/children-ux-physical-development/)
- [Primary] Guitar Wiz (2026 Apple Design Award, Inclusivity) supports Dynamic Type, Increased Contrast and Differentiate Without Color. — [Apple Newsroom](https://www.apple.com/newsroom/2026/06/apple-reveals-winners-of-the-2026-apple-design-awards/)
- [Blog] Spacing scale: 4-based; 4–8 within a group, 16–24 between components, 32–48 between sections; targets 44 minimum. — [Sean Weldon](https://www.sean-weldon.com/blog/2026-05-01-why-your-app-design-looks-outdated-and-how-to-fix-it)
- [Blog] Unity: full-bleed layer plus safe-area layer; scrollable popup bodies with fixed title and buttons; test tall, small, notched and tablet. — [DEV Community](https://dev.to/hanostudio/5-reasons-your-unity-mobile-ui-breaks-across-devices-5a94)
- [Blog] Every gesture needs a visible alternative; pair gestures with haptics. — [Muzli](https://muz.li/blog/whats-changing-in-mobile-app-design-ui-patterns-that-matter-in-2026/)

### Inferences
- A lesson screen that matches the evidence: full-bleed soft background; a slim top strip with a round close/back button at top-left and a chunky rounded progress bar (inside the safe area, away from the Dynamic Island); the cube as the hero in the upper-middle; the coach's one short line directly under or beside it in large type; and one full-width pressable primary button pinned above the home indicator, with secondary help as a smaller bottom-left control. Feedback arrives as a bottom sheet that slides up over the button area (the pattern the category leader uses for right/wrong feedback).
- A home screen: large left-aligned title, a vertical path or stack of large rounded lesson tiles with generous spacing, and (only if there are 3+ destinations) a floating rounded bar at the bottom; otherwise no tab bar at all and a single bottom primary "Continue" button.
- Since differentiating cube colours is central to the app, "Differentiate Without Color" style support (a shape or letter on each sticker) is both an inclusivity signal that award juries name and a teaching aid.
- For 7–10-year-olds holding an adult's phone, two-handed use is common, so thumb-zone logic matters slightly less than target size; still, bottom placement keeps hands from covering the cube.

### Gaps
- Hoober's 2025 research was cited via Muzli and not read directly.
- Apple's HIG pages on layout, tab bars and sheets were not retrievable in this session (pages render client-side), so exact iOS 26 metrics (bar heights, margins, sheet detents) are not included.
- No research was found on one-handed vs two-handed phone use by children of 7–10.
