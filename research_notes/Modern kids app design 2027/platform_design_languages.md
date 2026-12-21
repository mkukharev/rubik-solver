# Platform design languages for 2027: Apple Liquid Glass and Google Material 3 Expressive

Research date: 20 December 2026. How sources were read, so the writer can weigh them:

- **Apple HIG and "Adopting Liquid Glass"**: read in full from Apple's own page data on 20 Dec 2026 (the pages are script-rendered, so the text came from Apple's JSON for the same URLs). Change-log dates are quoted where they show how current a page is.
- **Material 3 numbers**: m3.material.io is script-rendered and could not be read. Token values below come from Google's own Compose Material 3 source code (androidx-main branch, read 20 Dec 2026), which is generated from the same tokens. Treat them as official values, but not as the wording of the m3.material.io guidance.
- **"Official"** means Apple or Google said it. **"Opinion"** means press, reviewers or critics. Each finding is marked where it is not obvious.
- Items marked **(snippet only)** come from a search-result summary; the page itself was not opened.

## 1. What defines Liquid Glass, what Apple revised after launch, and how it was received

### Takeaway
Liquid Glass is a translucent, refracting material reserved for a floating layer of controls and navigation above the content; Apple's own rules say to keep it out of the content layer and use it sparingly. Apple walked back transparency twice (a Clear/Tinted switch in iOS 26.1, then a more tinted default plus a continuous slider in iOS 27), which confirms that the main criticism, legibility, was real.

### Cited Findings

**Official definition and traits**
- Apple's launch description (9 June 2025): "This translucent material reflects and refracts its surroundings"; it "uses real-time rendering and dynamically reacts to movement with specular highlights"; it "intelligently adapts between light and dark environments". — [Apple Newsroom](https://www.apple.com/newsroom/2025/06/apple-introduces-a-delightful-and-elegant-new-software-design/)
- Controls, toolbars and navigation "fit perfectly concentric with the rounded corners of modern hardware and app windows"; "Controls are crafted out of Liquid Glass and act as a distinct functional layer that sits above apps"; in iOS 26 "tab bars shrink to bring focus to the content" on scroll. — [Apple Newsroom](https://www.apple.com/newsroom/2025/06/apple-introduces-a-delightful-and-elegant-new-software-design/)
- HIG: Liquid Glass "forms a distinct functional layer for controls and navigation elements — like tab bars and sidebars — that floats above the content layer". — [HIG Materials](https://developer.apple.com/design/human-interface-guidelines/materials)
- HIG: "Don't use Liquid Glass in the content layer." Use standard materials for content-layer elements such as app backgrounds. The one exception is a control with a transient interactive part (slider, toggle), which takes on the glass look while being touched. — [HIG Materials](https://developer.apple.com/design/human-interface-guidelines/materials)
- HIG: "Use Liquid Glass effects sparingly… overusing this material in multiple custom controls can provide a subpar user experience by distracting from that content. Limit these effects to the most important functional elements in your app." — [HIG Materials](https://developer.apple.com/design/human-interface-guidelines/materials)
- Two variants. **Regular** "blurs and adjusts the luminosity of background content to maintain legibility"; use it when there is a lot of text (alerts, sidebars, popovers). **Clear** is "highly translucent" and only for components over visually rich media. Over bright content, clear glass should get "a dark dimming layer of 35% opacity". — [HIG Materials](https://developer.apple.com/design/human-interface-guidelines/materials)
- Colour: "By default, Liquid Glass has no inherent color, and instead takes on colors from the content directly behind it." Small elements (toolbars, tab bars) flip between light and dark with the content underneath, with monochrome symbols and text; larger elements such as sidebars are more opaque. — [HIG Color](https://developer.apple.com/design/human-interface-guidelines/color)
- Colour rule: "Apply color sparingly to the Liquid Glass material… To emphasize primary actions, apply color to the background rather than to symbols or text… Refrain from adding color to the background of multiple controls." If the content is colourful, prefer a monochrome tab bar and toolbar. — [HIG Color](https://developer.apple.com/design/human-interface-guidelines/color)
- Prominent buttons: "Keep the number of prominent buttons to one or two per view." — [HIG Buttons](https://developer.apple.com/design/human-interface-guidelines/buttons)

**Component behaviour (official)**
- iOS tab bar: "A tab bar floats above content at the bottom of the screen. Its items rest on a Liquid Glass background that allows content beneath to peek through." It can minimise on scroll and re-expand on the opposite scroll; a search tab sits apart at the trailing end. — [HIG Tab bars](https://developer.apple.com/design/human-interface-guidelines/tab-bars) (updated 8 June 2026)
- Tab bars are for navigation, not actions; keep labels; don't hide or disable tabs; prefer filled icons. — [HIG Tab bars](https://developer.apple.com/design/human-interface-guidelines/tab-bars)
- Sheets: "an increased corner radius, and half sheets are inset from the edge of the display to allow content to peek through from beneath them. When a half sheet expands to full height, it transitions to a more opaque appearance." — [Adopting Liquid Glass](https://developer.apple.com/documentation/technologyoverviews/adopting-liquid-glass)
- Action sheets now originate from the control that triggered them, not from the bottom edge. — [Adopting Liquid Glass](https://developer.apple.com/documentation/technologyoverviews/adopting-liquid-glass)
- Controls: slider and toggle knobs turn to glass during interaction; "buttons fluidly morph into menus and popovers"; "many controls adopt rounder forms"; there is a new extra-large control size. — [Adopting Liquid Glass](https://developer.apple.com/documentation/technologyoverviews/adopting-liquid-glass)
- Lists, tables and forms "have a larger row height and padding. Sections have an increased corner radius"; section headers are title-case, no longer all capitals. — [Adopting Liquid Glass](https://developer.apple.com/documentation/technologyoverviews/adopting-liquid-glass)
- Scroll edge effects "replace hard dividers with subtle blur"; soft is the default on iOS; use one per view and only under floating controls. HIG: "Instead of applying a solid or semi-opaque background color beneath controls, use a scroll edge effect". — [WWDC25 session 356](https://developer.apple.com/videos/play/wwdc2025/356/); [HIG Layout](https://developer.apple.com/design/human-interface-guidelines/layout)
- Toolbars: group items by function, at most about three groups; don't mix text and icons in one shared background; a primary action such as Done "stays separate and appears tinted". — [WWDC25 session 356](https://developer.apple.com/videos/play/wwdc2025/356/); [HIG Toolbars](https://developer.apple.com/design/human-interface-guidelines/toolbars)
- Typography in the new design is "now bolder and left-aligned to improve readability in key moments like alerts and onboarding". — [WWDC25 session 356](https://developer.apple.com/videos/play/wwdc2025/356/)
- "Avoid overcrowding or layering Liquid Glass elements on top of each other." — [Adopting Liquid Glass](https://developer.apple.com/documentation/technologyoverviews/adopting-liquid-glass)

**What Apple revised**
- iOS 26.1 (autumn 2025) added Settings > Display & Brightness > Liquid Glass with "Clear" or "Tinted"; Tinted "increases opacity and adds more contrast". (snippet only) — [9to5Mac](https://9to5mac.com/2025/10/21/ios-26-1s-new-liquid-glass-setting-is-a-win-for-apple-and-users-alike/); [TidBITS](https://tidbits.com/2025/10/21/ios-26-1-to-add-optional-opacity-to-liquid-glass/)
- Opinion: Six Colors judged the Clear/Tinted difference slight, and noted it combines with Reduce Transparency and Increase Contrast in a matrix. (snippet only) — [Six Colors](https://sixcolors.com/post/2025/11/soaping-up-liquid-glass-less-transparency-more-contrast/)
- iOS 27 (announced WWDC, June 2026): a slider from "ultra clear to fully tinted"; Apple "adjusted Liquid Glass so it more effectively diffuses complex content"; elements get a darkened edge and brighter specular highlights; a uniform toolbar treatment when content scrolls under floating bars; the material adapts to Reduce Transparency and Increase Contrast. Apps already using Liquid Glass get these without recompiling. — [MacRumors, 10 June 2026](https://macrumors.com/2026/06/10/how-liquid-glass-is-changing-in-ios-27)
- iOS 27 detail from a full review: the slider is at Settings > Appearance > Liquid Glass, with three named stops (More Clear, Default, More Tinted) and any point between; the new Default is more tinted than iOS 26's Clear; search moved back inside the tab bar in Apple's own apps (the separate floating style is still supported). — [MacStories iOS 27 review](https://www.macstories.net/stories/ios-and-ipados-27-review/2/)
- Apple said at the WWDC 2026 keynote that it took user and developer feedback into account when refining Liquid Glass. (snippet only) — [Tom's Guide](https://www.tomsguide.com/phones/iphones/ios-27-has-a-bunch-of-changes-including-a-refined-liquid-glass-design-but-how-much-has-changed-from-ios-26)
- Before WWDC 2026, Bloomberg's Mark Gurman reported no major Liquid Glass changes in iOS 27; the result was refinement, not a new direction. (snippet only) — [MacRumors, 15 March 2026](https://macrumors.com/2026/03/15/ios-27-macos-27-no-major-liquid-glass-changes/)
- Apple's adoption guide still documents the `UIDesignRequiresCompatibility` key for keeping the pre-glass look. — [Adopting Liquid Glass](https://developer.apple.com/documentation/technologyoverviews/adopting-liquid-glass). Unverified: a forum user (not Apple staff, July 2026) says Xcode 27 ignores the key, forcing the new look. — [Apple Developer Forums](https://developer.apple.com/forums/thread/839061)

**Reception and criticism (opinion)**
- Nielsen Norman Group, Raluca Budiu, 10 Oct 2025, "Liquid Glass Is Cracked, and Usability Suffers in iOS 26". Verdict: "Overall, Apple is prioritizing spectacle over usability." — [NN/g](https://www.nngroup.com/articles/liquid-glass/)
- NN/g's specific complaints: translucent controls over busy backgrounds are hard to see ("Text on top of text creates an illegible mess"); decorative motion ("Motion for motion's sake is not usability"); smaller, more crowded tap targets; controls that appear, vanish or resize by context; a back button without a label; search moved from top to bottom. — [NN/g](https://www.nngroup.com/articles/liquid-glass/)
- MacStories (iOS 27 review) is positive: "The new Liquid Glass looks great", but warns that the clearest setting has "severe legibility issues in apps that scroll content under tab bars or floating toolbars". — [MacStories](https://www.macstories.net/stories/ios-and-ipados-27-review/2/)

### Inferences
- The stable core of Liquid Glass after two rounds of revision is: content first; a small number of floating, rounded, grouped controls above it; one tinted primary action; everything else monochrome. Transparency itself is the part Apple keeps turning down, so an app that copies heavy see-through panels is copying the least durable and most criticised trait.
- Because users can now set glass anywhere from clear to fully tinted, a "frosted, mostly opaque" custom panel sits inside the range of looks iOS 27 users actually see. A custom app does not need refraction to look current.
- NN/g's list is a checklist of what not to import: text over busy content, motion with no meaning, shrinking targets, controls that move.

### Gaps
- The full Apple WWDC 2026 design sessions were not read; iOS 27 details rest on MacRumors and MacStories, which agree with each other.
- Whether Xcode 27 really removes the compatibility opt-out is unconfirmed (one forum user's "AFAIK").
- No usability study with numbers was found for Liquid Glass; NN/g's piece is expert review, not measured data.
- iOS 27 point releases after June 2026 were not checked.

## 2. What the Human Interface Guidelines say now (radii, type, colour, materials, targets, safe areas, haptics, motion)

### Takeaway
The HIG gives hard numbers for text (17 pt default, 11 pt minimum), targets (44 x 44 pt), spacing between controls (about 12 pt or 24 pt) and contrast (4.5:1), and it addresses games and Unity directly. It gives no fixed corner-radius numbers: radii are relative (capsule, or parent radius minus padding).

### Cited Findings

**Corner radii and concentricity (official)**
- Three shape types: "fixed shapes have a constant corner radius"; "Capsules use a radius that's half the height of the container"; "concentric shapes calculate their radius by subtracting padding from the parent's". — [WWDC25 session 356](https://developer.apple.com/videos/play/wwdc2025/356/)
- "Keep an eye out for corners that feel too pinched — or flared." A component that may stand alone should "use a concentric shape with a fallback radius". — [WWDC25 session 356](https://developer.apple.com/videos/play/wwdc2025/356/)
- On phones: "use a capsule with extra margin to create space near the screen edge"; "Capsules bring focus and clarity to touch-friendly layouts". — [WWDC25 session 356](https://developer.apple.com/videos/play/wwdc2025/356/)
- "The shape of the hardware informs the curvature, size, and shape of nested interface elements, including controls, sheets, popovers, windows". — [Adopting Liquid Glass](https://developer.apple.com/documentation/technologyoverviews/adopting-liquid-glass)

**Typography (official)**
- iOS default text size 17 pt, minimum 11 pt, "for both custom and system fonts". — [HIG Typography](https://developer.apple.com/design/human-interface-guidelines/typography)
- iOS Dynamic Type at the default "Large" setting (size/leading in pt, regular weight unless noted): Large Title 34/41, Title 1 28/34, Title 2 22/28, Title 3 20/25, Headline 17/22 semibold, Body 17/22, Callout 16/21, Subhead 15/20, Footnote 13/18, Caption 1 12/16, Caption 2 11/13. Emphasised weights: bold for the three largest, semibold for the rest. Large Title runs from 31 pt (xSmall) to 60 pt (largest accessibility size). — [HIG Typography](https://developer.apple.com/design/human-interface-guidelines/typography) (updated 16 Dec 2025)
- "In general, avoid light font weights… prefer Regular, Medium, Semibold, or Bold". With a thin custom font, "aim for larger than the recommended sizes". — [HIG Typography](https://developer.apple.com/design/human-interface-guidelines/typography)
- System fonts: SF Pro on iOS; rounded variants exist "to coordinate text with the appearance of soft or rounded UI elements". "Don't embed system fonts in your app or game." — [HIG Typography](https://developer.apple.com/design/human-interface-guidelines/typography)
- Custom fonts must implement Dynamic Type and Bold Text behaviour. "In a Unity-based game, you can use Apple's Unity plug-ins to support Dynamic Type. If the plug-in isn't appropriate for your game, be sure to let players adjust text size in other ways." — [HIG Typography](https://developer.apple.com/design/human-interface-guidelines/typography)
- "Ideally, give people the option to enlarge text by at least 200 percent." — [HIG Accessibility](https://developer.apple.com/design/human-interface-guidelines/accessibility)

**Colour and Dark Mode (official)**
- Contrast minimums used by Accessibility Inspector (WCAG AA): text up to 17 pt 4.5:1; 18 pt and up 3:1; bold text 3:1. — [HIG Accessibility](https://developer.apple.com/design/human-interface-guidelines/accessibility)
- Dark Mode: "make sure the contrast ratio between colors is no lower than 4.5:1. For custom foreground and background colors, strive for a contrast ratio of 7:1, especially in small text." — [HIG Dark Mode](https://developer.apple.com/design/human-interface-guidelines/dark-mode)
- People "generally expect all apps and games to respect their preference" for Dark Mode; "Avoid offering an app-specific appearance setting"; a dark-only interface is for "rare cases" such as immersive media. Dark palettes are not simple inversions: "dimmer background colors and brighter foreground colors". — [HIG Dark Mode](https://developer.apple.com/design/human-interface-guidelines/dark-mode)
- Custom colours need light and dark variants plus an increased-contrast option for each. "Avoid using the same color to mean different things." "Convey information with more than color alone." — [HIG Color](https://developer.apple.com/design/human-interface-guidelines/color); [HIG Accessibility](https://developer.apple.com/design/human-interface-guidelines/accessibility)

**Materials (official)**
- iOS keeps four standard materials for the content layer: ultra-thin, thin, regular (default), thick. Thicker gives better contrast for text; thinner keeps more context. Use vibrant label/fill colours on top. — [HIG Materials](https://developer.apple.com/design/human-interface-guidelines/materials)

**Touch targets and spacing (official)**
- "A button needs a hit region of at least 44x44 pt." — [HIG Buttons](https://developer.apple.com/design/human-interface-guidelines/buttons)
- Games table: iOS default button size 44x44 pt, minimum 28x28 pt; "buttons in iOS must be at least 44x44 pt to accommodate touch interaction". — [HIG Designing for games](https://developer.apple.com/design/human-interface-guidelines/designing-for-games)
- "It works well to add about 12 points of padding around elements that include a bezel. For elements without a bezel, about 24 points of padding works well around the element's visible edges." — [HIG Accessibility](https://developer.apple.com/design/human-interface-guidelines/accessibility)
- "Use style — not size — to visually distinguish the preferred choice among multiple options." — [HIG Buttons](https://developer.apple.com/design/human-interface-guidelines/buttons)

**Safe areas and layout (official)**
- "Respecting the safe area is essential to make sure system UI and hardware features like the Dynamic Island don't obstruct content and controls." Full-screen backgrounds should extend under bars to the screen edge. — [HIG Layout](https://developer.apple.com/design/human-interface-guidelines/layout) (updated 9 Sept 2026)
- Games: in-game menus must work at 16:10, 19.5:9 and 4:3; "Avoid fixed layouts as much as possible". If background art doesn't fit, scale it to fill; don't change its aspect ratio. — [HIG Designing for games](https://developer.apple.com/design/human-interface-guidelines/designing-for-games); [HIG Layout](https://developer.apple.com/design/human-interface-guidelines/layout)

**Haptics (official)**
- Three system families on iPhone: notification (outcome of a task), impact (a physical metaphor, e.g. a view snapping into place), selection (a value changing). Use each for its documented meaning. — [HIG Playing haptics](https://developer.apple.com/design/human-interface-guidelines/playing-haptics)
- "Match the intensity and sharpness of a haptic with the intensity and sharpness of the animation it accompanies." "Avoid overusing haptics." "Make haptics optional." Custom haptics are built from transient and continuous events with sharpness and intensity. — [HIG Playing haptics](https://developer.apple.com/design/human-interface-guidelines/playing-haptics)
- Pair audio cues (success chime, error sound) with matching haptics. — [HIG Accessibility](https://developer.apple.com/design/human-interface-guidelines/accessibility)

**Motion and Reduce Motion (official)**
- "Don't add motion for the sake of adding motion." "Aim for brevity and precision in feedback animations." "Let people cancel motion… don't make people wait for an animation to complete." Never make motion the only carrier of important information. — [HIG Motion](https://developer.apple.com/design/human-interface-guidelines/motion)
- Games: "a consistent frame rate of 30 to 60 fps". — [HIG Motion](https://developer.apple.com/design/human-interface-guidelines/motion)
- With Reduce Motion on, an app or game must reduce "automatic and repetitive animations, including zooming, scaling, and peripheral motion". Listed practices: "Tightening animation springs to reduce bounce effects"; "Tracking animations directly with people's gestures"; "Avoiding animating depth changes in z-axis layers"; "Replacing transitions in x-, y-, and z-axes with fades"; "Avoiding animating into and out of blurs". — [HIG Accessibility](https://developer.apple.com/design/human-interface-guidelines/accessibility)

### Inferences
- A 7-to-10-year-old's app should sit well above the minimums: the HIG's 44 pt and 17 pt are defaults for adults. Nothing in the HIG gives child-specific sizes.
- Since radii are relative, a custom UI gets "concentric" for free by one rule: inner radius = outer radius minus the padding between them, with capsules for standalone buttons.
- The Dark Mode guidance applies to games too ("apps and games"), so a light-only custom app is a visible departure from the platform; supporting the system setting is the expected behaviour.

### Gaps
- Apple publishes no numeric corner radii for cards, buttons or sheets in the HIG; any number seen in articles is measured or conventional, not official.
- Apple publishes no "8 pt grid"; that is designer convention. The only spacing numbers found in the HIG are the 12 pt and 24 pt padding figures above.
- The HIG Dark Mode page was last changed in August 2024 and the Haptics page in May 2024 (older than the 2025 to 2026 window, but still Apple's current text).

## 3. What Material 3 Expressive specifies, the research behind it, and what changed in 2026

### Takeaway
Material 3 Expressive (announced May 2025) is Material 3 plus spring-driven motion, a larger and rounder shape scale with morphing, heavier "emphasized" type, and much bigger key buttons, backed by Google's claim of 46 studies and 18,000+ participants. In 2026 it went stable for app developers (Compose Material 3 1.5.0, 2 Dec 2026) and Android 17 added more system blur, though blur is still not part of the app-level spec as far as could be confirmed.

### Cited Findings

**Google's research (official, Google's own claims)**
- "46 separate research studies", "more than 18,000 participants", hundreds of designs, over three years. — [Google Design](https://design.google/library/expressive-material-design-google-research)
- Eye tracking: participants spotted key UI elements "up to four times faster" across 10 apps; an enlarged, repositioned Send button was found four times faster; tap times for key actions fell by seconds in several designs. — [Google Design](https://design.google/library/expressive-material-design-google-research)
- Adults 45+ matched younger users' fixation times with expressive designs. — [Google Design](https://design.google/library/expressive-material-design-google-research)
- Preference: expressive designs preferred in all age groups, peaking at up to 87% among 18 to 24-year-olds. Rated +32% on "subculture", +34% on "modernity", +30% on "rebelliousness". — [Google Design](https://design.google/library/expressive-material-design-google-research)
- Named tactics: colour, shape, size, motion, containment. — [Google Design](https://design.google/library/expressive-material-design-google-research)
- Google's own caveats: it is not for every context (a banking screen may not suit it); a playlist redesigned with scattered album art scored "modern" but lost usability; removing text labels from actions reduced usability; a strong minority preferred calmer designs; clarity comes first. — [Google Design](https://design.google/library/expressive-material-design-google-research)

**Motion physics (official token values, from Compose source)**
- Springs replace duration-and-easing curves. Two kinds: **spatial** (position, size, shape; may overshoot) and **effects** (colour, opacity; never overshoot, damping 1.0). Three speeds each: fast, default, slow. Two schemes: expressive and standard.
- Expressive scheme, spatial: fast damping 0.6 / stiffness 800; default 0.8 / 380; slow 0.8 / 200. — [ExpressiveMotionTokens.kt](https://github.com/androidx/androidx/blob/androidx-main/compose/material3/material3/src/commonMain/kotlin/androidx/compose/material3/tokens/ExpressiveMotionTokens.kt)
- Standard scheme, spatial: fast 0.9 / 1400; default 0.9 / 700; slow 0.9 / 300. — [StandardMotionTokens.kt](https://github.com/androidx/androidx/blob/androidx-main/compose/material3/material3/src/commonMain/kotlin/androidx/compose/material3/tokens/StandardMotionTokens.kt)
- Effects springs in both schemes: damping 1.0; stiffness fast 3800, default 1600, slow 800. — [ExpressiveMotionTokens.kt](https://github.com/androidx/androidx/blob/androidx-main/compose/material3/material3/src/commonMain/kotlin/androidx/compose/material3/tokens/ExpressiveMotionTokens.kt)
- Conflict resolved: a community token repo labels 700 / 0.9 as the "expressive" default. Google's source shows 700 / 0.9 is the **standard** scheme; expressive default is 380 / 0.8. — [community repo](https://github.com/beyondbday69/material3-design-tokens); contradicted by [ExpressiveMotionTokens.kt](https://github.com/androidx/androidx/blob/androidx-main/compose/material3/material3/src/commonMain/kotlin/androidx/compose/material3/tokens/ExpressiveMotionTokens.kt)

**Shape (official)**
- Corner scale in dp: none 0, extra-small 4, small 8, medium 12, large 16, large-increased 20, extra-large 28, extra-large-increased 32, extra-extra-large 48, full (circle/pill). The 20, 32 and 48 steps are the Expressive additions. — [ShapeTokens.kt](https://github.com/androidx/androidx/blob/androidx-main/compose/material3/material3/src/commonMain/kotlin/androidx/compose/material3/tokens/ShapeTokens.kt)
- "A new set of 35 shapes to add decorative visual elements, with built-in shape morph motion." (snippet only) — [Google codelab](https://codelabs.developers.google.com/codelabs/mdc-102-objc); usage for avatars, image groups and decorative details per [9to5Google](https://9to5google.com/2025/05/13/android-16-material-3-expressive-redesign/) (snippet only)
- Buttons change shape on press: the pressed corner is one step tighter than the resting square corner (see table below). — [ButtonMediumTokens.kt](https://github.com/androidx/androidx/blob/androidx-main/compose/material3/material3/src/commonMain/kotlin/androidx/compose/material3/tokens/ButtonMediumTokens.kt)

**Buttons and targets (official)**
- Five button sizes; XS, M, L and XL exist only in Expressive, Small is the default. — [m3.material.io Buttons specs](https://m3.material.io/components/buttons/specs) (snippet only)

| Size | Height | Icon | Square-style corner | Pressed corner |
|---|---|---|---|---|
| XS | 32 dp | 20 dp | 12 dp | 8 dp |
| S (default) | 40 dp | 20 dp | 12 dp | 8 dp |
| M | 56 dp | 24 dp | 16 dp | 12 dp |
| L | 96 dp | 32 dp | 28 dp | 16 dp |
| XL | 136 dp | 40 dp | 28 dp | 16 dp |

  — [ButtonXSmallTokens.kt and siblings](https://github.com/androidx/androidx/tree/androidx-main/compose/material3/material3/src/commonMain/kotlin/androidx/compose/material3/tokens)
- Android touch targets: "a width and height of at least 48dp", "separated by 8dp of space or more". — [Google Android Accessibility Help](https://support.google.com/accessibility/android/answer/7101858?hl=en)
- Navigation bar height 64 dp (tall variant 80 dp), icons 24 dp; standard floating action button 56 x 56 dp with a 24 dp icon. — [NavigationBarTokens.kt](https://github.com/androidx/androidx/blob/androidx-main/compose/material3/material3/src/commonMain/kotlin/androidx/compose/material3/tokens/NavigationBarTokens.kt); [FabBaselineTokens.kt](https://github.com/androidx/androidx/blob/androidx-main/compose/material3/material3/src/commonMain/kotlin/androidx/compose/material3/tokens/FabBaselineTokens.kt)
- Elevation levels 0 to 4: 0, 1, 3, 6, 8 dp. — [ElevationTokens.kt](https://github.com/androidx/androidx/blob/androidx-main/compose/material3/material3/src/commonMain/kotlin/androidx/compose/material3/tokens/ElevationTokens.kt)

**Typography (official)**
- Type scale, size/line height in sp: Display Large 57/64, Display Small 36/44, Headline Large 32/40, Headline Medium 28/36, Headline Small 24/32, Title Large 22/28, Title Medium 16/24, Title Small 14/20, Body Large 16/24, Body Medium 14/20, Body Small 12/16, Label Large 14/20, Label Medium 12/16, Label Small 11/16. — [TypeScaleTokens.kt](https://github.com/androidx/androidx/blob/androidx-main/compose/material3/material3/src/commonMain/kotlin/androidx/compose/material3/tokens/TypeScaleTokens.kt)
- Expressive adds an "Emphasized" twin of every style: same size, one weight step heavier. Display, Headline, Title Large and Body go Regular to Medium; Title Medium/Small and all Labels go Medium to Bold. — [TypeScaleTokens.kt](https://github.com/androidx/androidx/blob/androidx-main/compose/material3/material3/src/commonMain/kotlin/androidx/compose/material3/tokens/TypeScaleTokens.kt)
- Default variable typeface token: Roboto Flex. — [TypefaceTokens.kt](https://github.com/androidx/androidx/blob/androidx-main/compose/material3/material3/src/commonMain/kotlin/androidx/compose/material3/tokens/TypefaceTokens.kt)

**What changed in 2026**
- Compose Material 3 1.5.0 listed as stable, 2 December 2026. (snippet only) — [Android Developers release notes](https://developer.android.com/jetpack/androidx/releases/compose-material3)
- Press report: with 1.5.0 the Expressive components (floating toolbars, split buttons, button groups, wavy progress indicators, shape-changing toggle buttons and chips) and expressive colour, shape and motion are stable; Material 2 is no longer maintained. (snippet only, secondary) — [Android Headlines, Dec 2026](https://www.androidheadlines.com/2026/12/compose-material-3-expressive-stable-material-2-deprecated.html)
- Android 17 stable "arrived on June 16, 2026, alongside the June 2026 Pixel Drop"; Material 3 Expressive first reached Pixels with Android 16 QPR1 and includes "background blur effects for depth and focus"; a "Reduce blur effects" toggle (from Android 16 QPR2) carries over. — [Android Authority, 30 Oct 2026](https://www.androidauthority.com/android-17-features-3561251/)
- Leak, January 2026: Android 17 system UI on Pixel replaces solid backgrounds with translucent blur tinted by Dynamic Color (volume bar, power menu); described as subtler than Liquid Glass. "Blur is not currently part of Material 3 Expressive for apps." Unconfirmed by Google at the time. — [9to5Google, 25 Jan 2026](https://9to5google.com/2026/01/25/android-17-blur/)

### Inferences
- The two platforms converged on the same broad shape language (pills, large radii, floating bars, springy feedback) from opposite directions: Apple leads with material, Google with colour, shape and size. A custom app with rounded shapes, one obvious big primary button and spring feedback reads as current on both.
- Expressive's default spatial spring (damping 0.8) gives a small, visible overshoot; the fast one (0.6) is clearly bouncy. For a children's app these map naturally onto "button press" and "reward" feedback, with the standard scheme (0.9, almost no bounce) as the Reduce Motion fallback, which matches Apple's "tighten springs" advice.
- Google's biggest measured win is size and placement of the primary action, not decoration. The 56 dp "Medium" button is the smallest Expressive size that clears the 48 dp target without invisible padding.
- Google's own caveats (keep labels, keep familiar layouts) line up with NN/g's criticism of Liquid Glass. Both say: expressive styling is safe on the primary action and risky on structure.

### Gaps
- m3.material.io guidance text (when to use which spring, shape-morph rules, colour-role changes) could not be read; only token values were verified.
- Colour: no verified 2025 to 2026 source was obtained on colour roles or dynamic colour changes in Expressive. One unverified community note says the expressive light scheme moves four container roles to tone 30. Treat colour as not researched.
- Elevation level 5 and the dp value of the button padding tokens (Space200 and so on) were not captured.
- No official Google statement was found on whether Android 17 brings blur into the app-level Material spec; the "frosted glass across the system" claim (TechCabal) was seen only as a snippet.
- The research page has no author or date on it (links are tagged I/O 2025). None of the cited research covers children.

## 4. Echoing these languages in a custom-drawn (Unity) UI without faking them badly

### Takeaway
Apple does not ask games to imitate Liquid Glass; its rules for games are about legibility, target size, safe areas, system settings and haptics, and its rule for custom glass is "sparingly". No official Apple or Google guidance on reproducing the materials in a game engine was found, so the approach below is inference from the official rules, not a documented recipe.

### Cited Findings
- Official: "It's important that your own visual design language and interface elements harmonize with Liquid Glass. Think of it like playing in the same music key — your interface elements should complement the system's rhythm and tone, not clash with it." — [WWDC25 session 356](https://developer.apple.com/videos/play/wwdc2025/356/)
- Official: custom glass should be limited "to the most important functional elements in your app", and never used in the content layer. — [HIG Materials](https://developer.apple.com/design/human-interface-guidelines/materials)
- Official: "Translucency and fluid morphing animations… can adapt to people's needs… Ensure you test your app's custom elements, colors, and animations with different configurations of these settings" (preferred glass look, Reduce Transparency, Reduce Motion). — [Adopting Liquid Glass](https://developer.apple.com/documentation/technologyoverviews/adopting-liquid-glass)
- Official, games: text at least 11 pt (default 17 pt), buttons 44 x 44 pt, respect safe areas and device corners, adapt menus to all aspect ratios, use the player's accessibility settings for defaults, "teach through play", support haptics. — [HIG Designing for games](https://developer.apple.com/design/human-interface-guidelines/designing-for-games)
- Official: Apple ships Unity plug-ins (Apple.Accessibility) so a Unity game can follow Dynamic Type and other accessibility settings. — [HIG Typography](https://developer.apple.com/design/human-interface-guidelines/typography); [HIG Layout](https://developer.apple.com/design/human-interface-guidelines/layout)
- Official: avoid "animating into and out of blurs" under Reduce Motion. — [HIG Accessibility](https://developer.apple.com/design/human-interface-guidelines/accessibility)
- Official (Google): expressive design must not break established patterns or remove labels; "no amount of emotion can compensate for a lack of clarity". — [Google Design](https://design.google/library/expressive-material-design-google-research)
- Market fact: several third-party Unity packages imitate Liquid Glass (refraction, blur, specular rims) for uGUI on URP, for example a "Liquid Glass for Unity" listing and Asset Store shaders. None is from Apple or Unity. (snippet only) — [Fab listing](https://www.fab.com/listings/9c989537-d263-4637-8d6b-96ffd91ab755); [Unity Asset Store](https://assetstore.unity.com/packages/tools/gui/liquid-glass-blur-ui-shader-mobile-desktop-335088)
- Opinion: critics' main objection is translucent controls over busy content. — [NN/g](https://www.nngroup.com/articles/liquid-glass/)

### Inferences
These are the researcher's reading of the official rules, offered as a starting point for the designer.
- **Copy the structure, not the optics.** What makes an app feel at home in 2027 is the layer model: full-bleed content, with a few floating, inset, rounded control groups above it (a floating bottom bar inset from the screen edges, floating circular or capsule buttons at the top corners). This costs nothing to draw.
- **Frosted, not clear.** If panels are translucent, use a blurred, fairly opaque fill with a thin light edge and a soft shadow, the look of iOS 27's Default-to-Tinted range and Apple's "regular" variant. Real refraction and moving specular highlights done approximately tend to look like an imitation; a calm frosted panel does not.
- **Where glass has nothing to show, skip it.** Glass only reads as glass over varied content. Over a flat background, an opaque surface with tonal contrast (Material's approach) is the honest choice and is fully on-language for Android.
- **Keep glass off the lesson content.** Cards, text blocks and the cube stage are the content layer; Apple's own rule keeps them opaque.
- **One coloured primary action per screen**, everything else neutral. This matches Apple's "one or two prominent buttons" and Google's "make the key action big and obvious".
- **Concentric capsules.** Capsule buttons; containers with large radii; inner radius = outer radius minus padding; the bottom bar's curve should echo the device's corner.
- **Springs with a calm fallback.** Press and reward feedback on springs (see section 3 values); with Reduce Motion on, switch to near-critically-damped springs and fades, and drop blur animations.
- **Honour the system settings a native app would**: Dark Mode, text size, Reduce Motion, Reduce Transparency (make panels opaque), Increase Contrast. This is the part of "feeling native" that users with those settings notice first.
- **Haptics from the system families** (selection for scrubbing or turning, light impact for a snap into place, success notification for a finished stage), matched in strength to the animation.

### Gaps
- No Apple or Google document on reproducing Liquid Glass or Material surfaces in a non-native renderer was found. "Accepted ways" is therefore inference plus the general rules above.
- No designer case study of a Unity or game-engine app judged "native-feeling" on iOS 26/27 was found in this pass.
- Performance cost of real-time blur in Unity URP on phones was not researched.
- Neither design language says anything specific about children's apps.

## 5. Typical concrete values (radii, text, spacing, button heights, elevation)

### Takeaway
Official numbers exist for text, targets, button heights and Material's radius and elevation scales; Apple's radii are relative, so iOS-side radius figures are convention. The safe common ground is: 44 pt / 48 dp minimum targets, about 56 for primary buttons, 16 to 17 body text, radii in the 12 to 32 range with pills for buttons, and soft low elevation.

### Cited Findings

| Item | Apple (pt) | Material 3 Expressive (dp/sp) | Source |
|---|---|---|---|
| Minimum touch target | 44 x 44 | 48 x 48 | [HIG Buttons](https://developer.apple.com/design/human-interface-guidelines/buttons); [Android Accessibility Help](https://support.google.com/accessibility/android/answer/7101858?hl=en) |
| Space between targets | about 12 around bezelled, about 24 around unbezelled | 8 or more | [HIG Accessibility](https://developer.apple.com/design/human-interface-guidelines/accessibility); [Android Accessibility Help](https://support.google.com/accessibility/android/answer/7101858?hl=en) |
| Body text | 17 (default) | 16 (Body Large) | [HIG Typography](https://developer.apple.com/design/human-interface-guidelines/typography); [TypeScaleTokens.kt](https://github.com/androidx/androidx/blob/androidx-main/compose/material3/material3/src/commonMain/kotlin/androidx/compose/material3/tokens/TypeScaleTokens.kt) |
| Smallest text | 11 (minimum; Caption 2) | 11 (Label Small) | same |
| Screen title | 34 (Large Title), 28 (Title 1) | 32 (Headline Large), 28 (Headline Medium) | same |
| Button heights | 44 hit region minimum; no height scale published | 32 / 40 / 56 / 96 / 136 | [HIG Buttons](https://developer.apple.com/design/human-interface-guidelines/buttons); [Button tokens](https://github.com/androidx/androidx/tree/androidx-main/compose/material3/material3/src/commonMain/kotlin/androidx/compose/material3/tokens) |
| Corner radii | relative: capsule = half height; concentric = parent minus padding | 4, 8, 12, 16, 20, 28, 32, 48, full | [WWDC25 session 356](https://developer.apple.com/videos/play/wwdc2025/356/); [ShapeTokens.kt](https://github.com/androidx/androidx/blob/androidx-main/compose/material3/material3/src/commonMain/kotlin/androidx/compose/material3/tokens/ShapeTokens.kt) |
| Bottom bar | floating, inset, glass; height not published | 64 (80 tall), 24 icons | [HIG Tab bars](https://developer.apple.com/design/human-interface-guidelines/tab-bars); [NavigationBarTokens.kt](https://github.com/androidx/androidx/blob/androidx-main/compose/material3/material3/src/commonMain/kotlin/androidx/compose/material3/tokens/NavigationBarTokens.kt) |
| Elevation / shadow | not numeric; depth from material, dimming and scroll edge blur | levels 0, 1, 3, 6, 8 | [HIG Materials](https://developer.apple.com/design/human-interface-guidelines/materials); [ElevationTokens.kt](https://github.com/androidx/androidx/blob/androidx-main/compose/material3/material3/src/commonMain/kotlin/androidx/compose/material3/tokens/ElevationTokens.kt) |
| Text contrast | 4.5:1 minimum, aim for 7:1 on custom colours | not researched | [HIG Dark Mode](https://developer.apple.com/design/human-interface-guidelines/dark-mode) |
| Dimming under clear glass | 35% dark layer over bright content | n/a | [HIG Materials](https://developer.apple.com/design/human-interface-guidelines/materials) |
| Text enlargement | at least 200% | not researched | [HIG Accessibility](https://developer.apple.com/design/human-interface-guidelines/accessibility) |

- Convention, not official: one third-party iOS design-system page lists radii of 10 for buttons and inputs and 20 to 24 for cards, sheets and modals. (snippet only; one team's convention) — [forkco design notes](https://forkco.github.io/dna/pages/layout.html)
- Official trend statements: iOS 26 sheets and list sections have "an increased corner radius"; lists have "larger row height and padding"; controls are rounder with a new extra-large size. — [Adopting Liquid Glass](https://developer.apple.com/documentation/technologyoverviews/adopting-liquid-glass)

### Inferences
- A single cross-platform set that respects both: targets at least 48, primary buttons 56 or taller as capsules, cards 20 to 28 radius, sheets and large panels 28 to 32, small chips 12 to 16, body text 17, titles 28 to 34, spacing in multiples of 4 and 8 with 16 to 24 screen margins. For 7-to-10-year-olds, go up from these, not down.
- Shadows in both 2026 languages are soft and low (Material tops out at single-digit dp; Apple separates layers with blur, dimming and an edge highlight more than with drop shadow). Hard, dark, offset shadows and bevels are what date a UI.
- Material's press-state shape change (corner tightens one step) is a cheap, recognisably 2026 detail to reproduce in a custom renderer.

### Gaps
- The "8 pt grid" could not be tied to an official 2025 to 2026 source on either platform; it remains a convention (Material's 8 dp target spacing is the nearest official figure found).
- Apple's actual rendered radii for iOS 26/27 sheets, cards and the floating tab bar, and the tab bar's height and edge inset, are not published in the sources read; they would have to be measured from Apple's design templates.
- Shadow blur and opacity values typical of 2026 apps were not found in any citable source.
