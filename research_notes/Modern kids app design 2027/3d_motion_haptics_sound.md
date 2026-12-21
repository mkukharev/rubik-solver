# 3D rendering style, motion, haptics and sound for a premium, tactile cube app (Unity 6 URP, phones) — state of the art, Dec 2026

Notes on method and reliability (read first):

- Researched 20 Dec 2026. Primary sources fetched directly: Apple newsroom (ADA 2026), Apple HIG "Playing haptics", Android haptics docs, Unity 6000.3 docs (URP asset, performance, SSAO, tonemapping, targetFrameRate), AndroidX Compose Material 3 source (spring tokens), WWDC23 "Animate with springs" notes, Catlike Coding, GitHub (apple/unityplugins, RichHaptic), App Store (GoCube).
- Items marked **(snippet)** come from a search-result summary of the page, not a full read of it. Treat them as lower confidence.
- I could not look at screenshots or video of any app. Every statement about how an app *looks* is from text (Apple's write-ups, reviews, store listings), not my own visual inspection. This is the weakest part of these notes.
- Concrete parameter values under "Inferences" are engineering recommendations of mine, derived from the cited facts plus general practice. They are starting points to tune on a device, not sourced numbers.
- Older sources are flagged: WWDC23 (2023), Apple "Behind the Design: Duolingo" (2023), Catlike Coding rounded cube (Unity 5 era), "Juice it or lose it" (2012), Material 2 sound guidance and Microsoft Windows sound guidance (both old but still the standard written references).

## 1. What 3D visual style do polished, award-winning mobile apps and puzzle games use now?

### Takeaway
The 2025–2026 Apple Design Award lists reward a *cohesive, limited-palette, hand-authored* look with rich custom animation and playful touch responses far more than technical realism; the only "realism" winner is a console port. I found little primary-source detail on the specific rendering recipe (soft studio light, bevels, clay materials), so that recipe is given below as inference rather than as cited fact.

### Cited Findings
- 2026 Apple Design Award winners (announced 2 June 2026), 12 winners from 36 finalists. Delight and Fun: grug (app), **Is This Seat Taken?** by Poti Poti Studio (game). Inclusivity: Guitar Wiz, Pine Hearts. Innovation: NBA (Vision Pro), Blue Prince. Interaction: Moonlitt: Moon Phase Tracker, **Sago Mini Jinja's Garden** (Apple Arcade). Social Impact: Primary: News in Depth, Consume Me. Visuals and Graphics: **Tide Guide: Charts & Tables** (app), Cyberpunk 2077: Ultimate Edition (game) — [Apple Newsroom, June 2026](https://www.apple.com/newsroom/2026/06/apple-reveals-winners-of-the-2026-apple-design-awards/)
- Apple's praise for the Visuals and Graphics app winner is about motion and palette, not polygons: Tide Guide's "full-screen charts are filled with custom animations", with Liquid Glass integration and a sky-matching palette — [Apple Newsroom, June 2026](https://www.apple.com/newsroom/2026/06/apple-reveals-winners-of-the-2026-apple-design-awards/)
- Two 2026 winners are explicitly praised for Liquid Glass: Moonlitt for "best-in-class Liquid Glass integration", and Tide Guide — [Apple Newsroom, June 2026](https://www.apple.com/newsroom/2026/06/apple-reveals-winners-of-the-2026-apple-design-awards/)
- The 2026 Interaction game winner is a young children's game: Sago Mini Jinja's Garden has "effortless swipe-to-move controls", and children can plant, harvest and cook without needing instructions — [Apple Newsroom, June 2026](https://www.apple.com/newsroom/2026/06/apple-reveals-winners-of-the-2026-apple-design-awards/)
- 2026 Visuals and Graphics finalists: Caradise, (Not Boring) Camera, Arknights: Endfield, SILT. Delight and Fun finalists: Blippo+, Metaballs, BALL x PIT, PowerWash Simulator — [Apple Newsroom, June 2026](https://www.apple.com/newsroom/2026/06/apple-reveals-winners-of-the-2026-apple-design-awards/)
- Is This Seat Taken?: Apple calls it "a tricky puzzler dressed up as a Saturday morning cartoon"; "Tapping objects in each scene produces playful and unexpected responses"; the interface "hides its own Easter eggs"; no timers. The developer says the art barely changed from the first prototype; they limited the palette and made facial expressions "more recognizable" — [Apple Developer, ADA Q&A](https://developer.apple.com/news/?id=z12xq8fa)
- Is This Seat Taken? is described by its developers as deliberately clean and simple so emotions read clearly; reviewers call it minimalist, gentle and inviting **(snippet)** — [Thinky Games interview](https://thinkygames.com/features/make-sure-everyones-happy-in-the-new-demo-for-is-this-seat-taken-an-interview-with-the-developers/)
- 2025 Apple Design Award winners: Delight and Fun — CapWords (app), Balatro (game); Visuals and Graphics — Feather: Draw in 3D (app), Infinity Nikki (game). Apple's category definition for Visuals and Graphics: "stunning imagery, skillfully drawn interfaces, and high-quality animations with a distinctive and cohesive theme" **(snippet)** — [Apple Newsroom, June 2025](https://www.apple.com/newsroom/2025/06/apple-unveils-winners-and-finalists-of-the-2025-apple-design-awards/); [Apple Design Awards 2025](https://developer.apple.com/design/awards/2025/)
- Monument Valley 3 is described as having "softer, more organic shapes" than its predecessors **(snippet)** — [Gamefile interview](https://www.gamefile.news/p/monument-valley-3-interview-ustwo-games-netflix). The *original* Monument Valley did not use a true lighting system; its shaders applied colour directly (older source, about the first game) **(snippet)** — [Creative Bloq](https://creativebloq.com/computer-arts/making-monument-valley-71412213)
- Duolingo treats character animation as the reward itself: animations that play when a learner gets something right are "a reward in themselves"; "Fun is the most important part of the work we do" (2023, older) — [Apple Developer, Behind the Design: Duolingo](https://developer.apple.com/news/?id=jhkvppla)

### Inferences
- What reads as "current" in these lists is *art direction and response*, not shader complexity: a restricted palette, one consistent shape language, custom animation on everything that changes, and objects that react when touched. A cube app can hit this with code-only assets.
- The recipe the brief asks about (soft studio lighting, rounded bevels, slightly glossy "toy plastic", soft contact shadow, softly graded backdrop, faint rim light) is, in my judgment, the right target for a single hero object, and it is what product-render and "toy" aesthetics use. I did not find a 2024–2026 primary source that states it as a standard, so it is a design recommendation, not a documented trend.
- What makes a 3D cube look dated (my judgment, consistent with the above): razor-sharp 90-degree edges with no bevel highlight; flat unlit or single-directional-light shading; pure black or flat single-colour background; fully saturated primary sticker colours with no tone mapping; hard aliased edges; linear-time rotation with no settle; no shadow grounding the object.
- Depth of field is not needed for one object on a plain backdrop; a pre-blurred or gradient backdrop gives the same "studio" separation for free (see section 3 for cost reasons).
- Because two 2026 winners are praised for Liquid Glass, the 2D chrome around the cube will be judged against iOS 26-era translucent, layered surfaces. uGUI cannot use the system material; a restrained imitation (soft translucent panels over the gradient backdrop, large corner radii) is the realistic route. This belongs mainly to the 2D-interface researcher's scope.

### Gaps
- No primary source found describing the rendering setup (lights, materials, post) of Monument Valley 3, Is This Seat Taken?, or any 2026 ADA finalist.
- I could not view imagery, so I cannot independently confirm which named apps use clay/toy-plastic 3D. (Not Boring) Camera being a Visuals and Graphics finalist is cited; what it looks like is not.
- No source found that ranks or documents "2027 expectations" for 3D style; anything claiming to is speculation.

## 2. How do existing Rubik's cube apps look, what is dated, and who is best in class?

### Takeaway
I found no independent review that compares cube apps visually, and I could not inspect their screenshots, so there is no sourced "best in class". What the text evidence does show is that the category competes on features (scanner, timer, number of cube sizes) and self-described "realistic 3D", and that even the best-rated teaching app is criticised for teaching memorisation without reasons — which is exactly where Cubewise differs.

### Cited Findings
- GoCube (Particula): 4.6/5 from about 2.4K ratings on the US App Store; 415.9 MB; requires iOS 15; needs the Bluetooth smart cube. Modes: Go-Learn (interactive tutorials with videos and real-time feedback from the physical cube), Go-Improve, Go-Compete, Go-Play — [App Store: GoCube](https://apps.apple.com/us/app/gocube/id1451476777)
- A 2025 GoCube reviewer said the tutorials rely on memorising steps and do not explain why the algorithms work; another said they "constantly have to reorientate and calibrate" the cube on iPad — [App Store: GoCube](https://apps.apple.com/us/app/gocube/id1451476777)
- One GoCube reviewer said the app "looks a little fuzzy" on an iPad Pro, guessing it was upscaled **(snippet)** — [App Store: GoCube](https://apps.apple.com/us/app/gocube/id1451476777)
- Rubik's Connected (the official smart cube app) is built on the same platform as GoCube **(snippet)** — [AppleInsider review](https://forums.appleinsider.com/discussion/219956)
- "Rubik's Cube Solver & Tutorial" (Itiel Maimon) lists 7 stages from "what's a Rubik's Cube?" to a full solve, every move animated in 3D, and says a camera scanner for 3x3 and 2x2 was added in July 2026; a reviewer called it kid friendly **(snippet)** — [App Store listing](https://apps.apple.com/app/id1462586503)
- "Rubix Cube Solver & Timer" advertises "realistic 3D graphics and animation" (developer's own claim) **(snippet)** — [App Store listing](https://apps.apple.com/us/app/id1604603007)
- "Cube Solver for Rubik's Puzzle" claims 16 cube sizes; a review criticised it as harder for beginners **(snippet)** — [App Store listing](https://apps.apple.com/gb/app/cube-solver/id6446096806)

### Inferences
- The category's selling points are utilitarian (scan, solve, time). Nobody found in this search positions on *feel*. A cube that looks and handles like a premium toy is therefore a visible differentiator, not table stakes.
- "Fuzzy on iPad Pro" suggests at least one leading app renders below native resolution or with weak anti-aliasing; crisp edges at native resolution with MSAA (section 3) are an easy win.
- The GoCube "memorise without why" complaint supports keeping the Cubewise rule that each step comes with its reason, and suggests the visuals should serve explanation (highlighting the piece, showing where it goes) rather than spectacle.

### Gaps
- Could not find store listings or reviews for ASolver, CubeStation or Magic Cube Puzzle 3D in this search; nothing to report on them.
- No visual inspection of any cube app was possible. "What looks dated about most of them" is unanswered by evidence; the list in section 1 Inferences is my general judgment, not an observation of these apps.
- Recommend the team spend 30 minutes with the top five store results on a phone and screenshot them side by side; that will answer this better than any web source I found.

## 3. Unity 6 URP on mobile: lighting, materials, shadows, AO, tone mapping, AA, HDR, frame rate

### Takeaway
For one hero object, Unity's own guidance points to a deliberately small setup: one shadow-casting main light, no real-time additional lights, SSAO avoided or heavily reduced, HDR and post-processing only if they earn their cost, and Neutral rather than ACES tone mapping when colours must stay true. Unity's documentation is inconsistent on MSAA for mobile, so that must be measured on device.

### Cited Findings

**Unity 6000.3 URP performance guidance**
- "Disable High Dynamic Range (HDR) if you don't need it... If you need HDR, set HDR Precision to 32 Bit." 64-bit avoids banding but "requires higher bandwidth and might make sampling slower" — [Unity 6000.3: Configure for better performance](https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/universal-render-pipeline/introduction/configure-for-better-performance); [Unity 6000.3: URP Asset reference](https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/universal-render-pipeline/urp-reference/universalrp-asset)
- Disable Depth Texture and Opaque Texture unless a shader needs them; minimise the number of cameras; enable the SRP Batcher; enable Native RenderPass on Metal/Vulkan — [Unity 6000.3: Configure for better performance](https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/universal-render-pipeline/introduction/configure-for-better-performance)
- "Set Additional Lights to Disabled, or Per Vertex if you use the Forward rendering path"; disable additional-light shadows — [Unity 6000.3: Configure for better performance](https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/universal-render-pipeline/introduction/configure-for-better-performance)
- "Avoid use of the Complex Lit shader... If you use the Complex Lit shader, disable Clear Coat." On lower-end mobile, Simple Lit for dynamic objects — [Unity 6000.3: Configure for better performance](https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/universal-render-pipeline/introduction/configure-for-better-performance)
- On mobile: set Depth Priming Mode to Disabled; on lower-end mobile set Store Actions to Auto or Discard, and if using Reflection Probes disable Probe Blending and Box Projection — [Unity 6000.3: Configure for better performance](https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/universal-render-pipeline/introduction/configure-for-better-performance)
- Set Volume Update Mode to Via Scripting so URP doesn't update volumes every frame — [Unity 6000.3: Configure for better performance](https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/universal-render-pipeline/introduction/configure-for-better-performance)

**Shadows**
- Soft Shadows: "Performance impact: High impact on platforms that use tile-based rendering, such as mobile platforms." Quality Low = "good balance of quality and performance for mobile platforms. Filtering method: 4 PCF taps"; Medium = 5x5 tent filter (default, desktop); High = 7x7 tent filter — [Unity 6000.3: URP Asset reference](https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/universal-render-pipeline/urp-reference/universalrp-asset)
- Reduce shadow Max Distance, Cascade Count and Main Light Shadow Resolution; "Disable Soft Shadows, or enable Soft Shadows but reduce Quality" — [Unity 6000.3: Configure for better performance](https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/universal-render-pipeline/introduction/configure-for-better-performance)

**Ambient occlusion**
- SSAO is a Renderer Feature, independent of post-processing Volumes — [Unity 6000.3: SSAO introduction](https://docs.unity.com/en-us/engine/6000.3/manual/lighting-overview/lighting/shadows-in-urp/post-processing-ssao/ssao)
- SSAO property costs per Unity: Downsample — very high impact (halving resolution cuts pixels by four, "reduces the load on the GPU significantly"); Blur Quality — very high (High/Bilateral = 3 passes, Medium/Gaussian = 2, Low/Kawase = 1); Radius — high; Samples — high (Low 4, Medium 8, High 12; going from 4 to 8 "doubles the computational load on the GPU"); "After Opaque can also increase performance on mobile devices that use tile-based rendering" — [Unity 6000.3: SSAO reference](https://docs.unity.com/en-us/engine/6000.3/manual/lighting-overview/lighting/shadows-in-urp/post-processing-ssao/ssao-renderer-feature-reference)
- Unity warns SSAO needs several passes with high performance impact on tile-based GPUs **(snippet)** — [Unity: untethered device optimization](https://docs.unity.com/en-us/engine/6000.6/manual/xr/graphics/untethered-device-optimization)

**Tone mapping and grading**
- Neutral: "range-remapping with minimal impact on color hue & saturation. It is generally a good starting point for extensive color grading." ACES: "a more cinematic look. It is more contrasted than Neutral, and has an effect on actual color hue & saturation." ACES HDR tonemapping is not supported on Android devices with Adreno 300-series GPUs — [Unity 6000.3: Tonemapping](https://docs.unity.com/en-us/engine/6000.3/manual/post-processing-and-full-screen-effects/urp/effect-list/tonemapping)
- Grading Mode: High Dynamic Range grades before tone mapping; Low Dynamic Range applies "a limited range of color grading after tonemapping". LUT size default 32 "provides a good balance of speed and quality" — [Unity 6000.3: URP Asset reference](https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/universal-render-pipeline/urp-reference/universalrp-asset)

**Anti-aliasing (sources conflict)**
- MSAA options are 2x, 4x, 8x; on mobile platforms without the StoreAndResolve store action, MSAA is ignored at runtime if Opaque Texture is enabled — [Unity 6000.3: URP Asset reference](https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/universal-render-pipeline/urp-reference/universalrp-asset)
- Unity's performance page says "Reduce or disable Anti-aliasing (MSAA), so that URP doesn't use memory bandwidth to copy frame buffer attachments into and out of memory" — [Unity 6000.3: Configure for better performance](https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/universal-render-pipeline/introduction/configure-for-better-performance); contradicted in emphasis by Android's Unity guidance that tile-based GPUs make MSAA efficient and "2X MSAA value provides a good balance between visual quality and performance" (written for XR) **(snippet)** — [Android Developers: URP Asset settings](https://developer.android.com/develop/xr/unity/performance/urp-asset-settings); and by older URP docs recommending FXAA on mobile **(snippet, URP 16 era)** — [URP 16 post-processing docs](https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@16.0/manual/integration-with-post-processing.html)
- STP upscaling forces TAA and needs compute shaders on non-GLES devices; FSR 1.0 needs shader model 4.5 — [Unity 6000.3: URP Asset reference](https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/universal-render-pipeline/urp-reference/universalrp-asset)
- Render Scale scales only the 3D render target; "UI rendering is left at the native resolution for the device" — [Unity 6000.3: URP Asset reference](https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/universal-render-pipeline/urp-reference/universalrp-asset)

**Post-processing**
- Older URP docs list Bloom (High Quality Filtering off), Chromatic Aberration and Color Grading as the most "mobile-friendly" effects and warn post-processing "can take up a lot of frame time"; Gaussian rather than Bokeh depth of field on lower-end devices **(snippet, URP 8–16 era docs)** — [URP post-processing docs](https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@16.0/manual/integration-with-post-processing.html)
- Unity has an "on-tile post-processing" path for tile-based GPUs covering colour grading, vignette, tone mapping, dithering and film grain; it requires integrated URP post-processing to be disabled. Search summaries disagreed on the minimum version (one said Unity 6.3, another 6.5) **(snippet, unresolved)** — [Unity: On-tile post-processing](https://docs.unity3d.com/Manual/on-tile-post-processing.html)

**Frame rate**
- On iOS and Android the default (`vSyncCount = 0`, `targetFrameRate = -1`) is "a fixed 30 fps to conserve battery power". ProMotion is disabled by default for new projects (native rate 60 Hz); when enabled, 120 Hz on supporting displays. To use the native rate: `Application.targetFrameRate = (int)Screen.currentResolution.refreshRateRatio.value;`. Rates that don't divide the refresh rate are rounded down — [Unity 6000.3: Application.targetFrameRate](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/application/targetframerate)
- Historic reports say the `CADisableMinimumFrameDurationOnPhone` Info.plist key is needed for 120 Hz on iPhone, and an old Unity bug meant "Enable ProMotion Support" alone did not work on iPhone 13 Pro (fixed in 2019.4.33f1). Not confirmed for Unity 6 **(snippet)** — [Unity Issue Tracker](https://issuetracker.unity3d.com/issues/enable-promotion-support-does-not-allow-iphone-13-pro-slash-pro-max-to-run-at-higher-refresh-rates); [Unity Discussions](https://discussions.unity.com/t/iphone-13-pro-high-refresh-rate-patch/857270)

**Rounded meshes in code**
- Catlike Coding's rounded-cube technique: clamp each grid vertex to an inner box `[roundness, size - roundness]` per axis; normal = `normalize(p - inner)`; final position = `inner + normal * roundness`. Normals are set by hand, not recalculated. Single mesh, no duplicate vertices; optional three submeshes per face pair (older tutorial, "Unity 5.0.1 and up", still valid maths) — [Catlike Coding: Rounded Cube](https://catlikecoding.com/unity/tutorials/rounded-cube/)

### Inferences
All of the following is a recommended starting configuration of mine for a 27-cubie hero object. Tune on an iPhone; none of these numbers are from a source.

- **Mesh.** Generate each cubie with the Catlike method: edge length 1, roundness about 0.08–0.12, 3–4 segments across the rounded edge (a few hundred vertices per cubie; 27 cubies is trivial). Hand-set normals give the long soft bevel highlight that makes plastic read as plastic. Stickers: a separate inset rounded-rectangle (corner radius about 0.12 of the face, raised or recessed about 0.01) so the body colour shows as a dark frame; or go "stickerless" with coloured faces and a darker seam. A slightly rounded sticker edge catching light is most of the "premium toy" impression.
- **Material.** URP Lit (not Complex Lit, per Unity). Body: near-black or dark grey, metallic 0, smoothness about 0.55–0.65. Stickers: metallic 0, smoothness about 0.35–0.5 (satin, not mirror). Avoid 100%-saturated sRGB primaries; pull each sticker colour slightly toward a shared warm or cool tone so the six read as a palette. Keep the SRP Batcher on (same shader, per-material colours).
- **Lighting.** One directional key light, warm-white, about 35–45 degrees above and to one side, intensity about 1.0–1.3, shadows on. No real-time additional lights (Unity: set to Disabled). Fill from ambient instead: `RenderSettings.ambientMode = Trilight` with a light sky colour, mid equator and a slightly coloured ground bounce. Rim light: fake it in the shader (a Fresnel term) or via the reflection cubemap rather than a second real light.
- **Reflections.** The glossy highlight needs something to reflect. Build a small cubemap in code (64 or 128 px per face: a dark-to-light vertical gradient plus one or two bright soft rectangles as "softboxes") and assign it as the custom environment reflection. This is what gives the studio look; it costs one cubemap sample that URP Lit already does. No Reflection Probe component, no blending, no box projection.
- **Grounding shadow.** Two options. (a) Real shadow: main light shadow map 1024, one cascade, Max Distance just beyond the cube (a few units), Soft Shadows on at Low quality (4 PCF taps, Unity's mobile recommendation). (b) Blob shadow: a transparent quad under the cube with a code-generated radial-gradient texture, scaled and faded with cube height. (b) is cheaper, softer than any PCF filter, and looks more like a product render; (a) reacts to layer turns. A blob plus no shadow map is a legitimate premium look. Either way, the shadow is what stops the cube looking like a floating tech demo.
- **Ambient occlusion.** Skip SSAO. For a single convex-ish object the visible AO is only in the seams between cubies, which a dark body colour already provides. If more depth is wanted, bake it: darken vertex colours toward cubie edges in the mesh generator. If SSAO is tried anyway: Downsample on, Samples Low (4), Blur Low (Kawase, 1 pass), After Opaque on, small Radius.
- **Tone mapping.** Use Neutral (or none), not ACES. Unity states ACES changes hue and saturation; in a cube app the six colours are the content, and this project also reserves pink for "do this", so hue fidelity matters more than a cinematic curve. Grading in LDR mode with a gentle contrast/saturation lift is enough.
- **HDR and bloom.** Default to HDR off and no bloom (Unity: disable HDR if not needed). If a glow is wanted for the "do this" pink highlight or a celebration, prefer a code-drawn additive halo sprite over full-screen bloom; if bloom is used, HDR 32-bit, High Quality Filtering off, high threshold so only deliberate emissive pixels bloom.
- **Anti-aliasing.** Given the conflicting documentation, test MSAA 4x first on iPhone (tile-based GPUs resolve MSAA on-tile; with one small object it should be cheap), fall back to 2x on low-end Android. Avoid FXAA as the only AA: it softens sticker edges and text. Keep Opaque Texture off or MSAA may be silently disabled on some mobile devices (Unity note above). Render Scale 1.0; the "fuzzy" complaint about a competitor shows users notice.
- **Depth of field.** Don't. Put the softness in the backdrop: a full-screen quad or camera background with a code-generated two- or three-stop gradient (optionally a faint radial vignette), colour-shifted per stage or lesson.
- **Frame rate.** Set `targetFrameRate` explicitly (the 30 fps default is a classic "feels dated" bug). Enable ProMotion in Player Settings and set the target to the display's refresh rate while the cube is animating or being dragged; consider dropping to a lower rate when nothing moves to save battery on a lesson screen that is static for long periods. Verify 120 Hz actually engages on a ProMotion iPhone with Unity 6000.3.28f1, and check whether the Info.plist key is still needed.
- **Cost summary.** One camera, about 54 draw-batches at most (SRP-batched), one light, optional one shadow map, no depth/opaque textures, no post or one cheap LDR pass: this should hold 120 fps on recent iPhones and 60 fps on mid-range Android. That expectation is mine and unmeasured.

### Gaps
- No Unity source found that states the relative cost of ACES vs Neutral on mobile, or gives a definitive MSAA recommendation for non-XR mobile in Unity 6. Needs device profiling (Xcode GPU profiler, Unity Profiler, Frame Debugger).
- Whether on-tile post-processing is available in 6000.3 is unresolved (conflicting snippets).
- Whether `CADisableMinimumFrameDurationOnPhone` is still required with Unity 6000.3's ProMotion setting is unconfirmed.
- No Unity blog or e-book page was successfully fetched on "hero object" lighting specifically; the lighting/reflection recipe above is my own.
- Did not research Adaptive Probe Volumes, light cookies or baked lighting: irrelevant for a single dynamic object generated in code.

## 4. Motion: springs vs curves, parameters, durations, staggering, transitions, over-animation

### Takeaway
Both platform owners have moved their default UI motion from fixed-duration easing curves to springs: Apple since iOS 17 (two parameters, duration and bounce), Google with Material 3 Expressive's spring tokens (damping ratio and stiffness, split into "spatial" motion that may overshoot and "effects" that never do). The practical rule from both: bounce is small (Apple: 0–0.3, cautious above 0.4; Material: damping 0.8–0.9 for movement, 1.0 for colour and opacity), and animations must be retargetable mid-flight.

### Cited Findings

**Apple (WWDC23 "Animate with springs", 2023 — older but still Apple's reference)**
- Springs are the only animation type that keeps continuity both from rest and from an initial velocity; when retargeted mid-animation a spring carries its current velocity toward the new target, so interruptions stay smooth — [WWDC Notes: Animate with springs](https://wwdcnotes.com/documentation/wwdc23-10158-animate-with-springs/)
- Springs are configured by two parameters, duration and bounce; bounce ranges from -1.0 to 1.0. SwiftUI's default `withAnimation` is a spring. Presets: smooth (no bounce), snappy (small bounce), bouncy (more) — [WWDC Notes: Animate with springs](https://wwdcnotes.com/documentation/wwdc23-10158-animate-with-springs/)
- Bounce guidance: about 0.15 "doesn't feel very bouncy"; about 0.3 is noticeably bouncy; "be cautious about using values higher than around 0.4" as they can look exaggerated for UI. "When you're not sure, use a spring with bounce 0." Session examples use duration 0.5–0.6 s with bounce 0.15–0.3 — [WWDC Notes: Animate with springs](https://wwdcnotes.com/documentation/wwdc23-10158-animate-with-springs/)
- Don't wait on a spring's settling duration (unpredictable); use the perceptual duration for follow-up actions — [WWDC Notes: Animate with springs](https://wwdcnotes.com/documentation/wwdc23-10158-animate-with-springs/)
- Linear animation has limited use (e.g. a repeating spinner); it lacks physical behaviour and can feel out of place — [WWDC Notes: Animate with springs](https://wwdcnotes.com/documentation/wwdc23-10158-animate-with-springs/)

**Material 3 Expressive (current AndroidX source)**
- Expressive scheme spring tokens (damping ratio, stiffness): fast spatial 0.6 / 800; default spatial 0.8 / 380; slow spatial 0.8 / 200; fast effects 1.0 / 3800; default effects 1.0 / 1600; slow effects 1.0 / 800 — [AndroidX: ExpressiveMotionTokens.kt](https://raw.githubusercontent.com/androidx/androidx/androidx-main/compose/material3/material3/src/commonMain/kotlin/androidx/compose/material3/tokens/ExpressiveMotionTokens.kt)
- Standard scheme spring tokens: fast spatial 0.9 / 1400; default spatial 0.9 / 700; slow spatial 0.9 / 300; effects identical to expressive (1.0 / 3800, 1600, 800) — [AndroidX: StandardMotionTokens.kt](https://raw.githubusercontent.com/androidx/androidx/androidx-main/compose/material3/material3/src/commonMain/kotlin/androidx/compose/material3/tokens/StandardMotionTokens.kt)
- The expressive scheme is Material's recommended scheme "for prominent UI elements and hero interactions"; spatial specs are for animations "that can overshoot their targets" such as shape or bounds changes **(snippet)** — [Android Developers: MotionScheme](https://developer.android.com/reference/kotlin/androidx/compose/material3/MotionScheme)

**Game feel ("juice")**
- "Juice it or lose it" (Jonasson and Purho, 2012 — old, still the canonical reference) is the origin of the "juice" vocabulary: layering tweening/easing, squash and stretch, shake, particles and sound on a working game to improve feel **(snippet)** — [Wikipedia: Game feel](https://www.wikipedia.org/wiki/Game_feel)
- A common squash-and-stretch example uses scale factors of about 1.3 and 0.7 **(snippet)** — [Amazon GameMaker docs: Juicing your movements](https://developer.amazon.com/docs/gamemaker/juicing-your-movements.html)
- Game Developer has articles on springs as "instant game feel" and on mistakes that drain juice (titles only seen) **(snippet)** — [Game Developer: Springs explained](https://gamedeveloper.com/game-platforms/instant-game-feel---springs-explained); [Game Developer: 6 mistakes](https://gamedeveloper.com/design/6-mistakes-that-ll-drain-the-juice-out-of-your-game)

**Reference points in shipping apps**
- Duolingo: "Animated progress bars and simple transitions show how far you've come and what's next"; character micro-movements mark each success (Dec 2024 showcase article, not a technical guide) — [60fps: Fun in Every Frame](https://60fpsdesign.substack.com/p/fun-in-every-frame)
- 2026 ADA: Tide Guide praised for custom animations filling full-screen charts; Is This Seat Taken? for playful responses to taps — [Apple Newsroom, June 2026](https://www.apple.com/newsroom/2026/06/apple-reveals-winners-of-the-2026-apple-design-awards/); [Apple Developer, ADA Q&A](https://developer.apple.com/news/?id=z12xq8fa)

### Inferences

**Converting between the two systems (my arithmetic).** With mass 1, a spring with stiffness k and damping ratio z has natural period T = 2*pi / sqrt(k). Apple's "duration" corresponds to T and "bounce" to 1 - z. So the Material tokens translate to:

| Material token | damping ratio / stiffness | Apple-style equivalent |
|---|---|---|
| Expressive fast spatial | 0.6 / 800 | about 0.22 s, bounce 0.4 |
| Expressive default spatial | 0.8 / 380 | about 0.32 s, bounce 0.2 |
| Expressive slow spatial | 0.8 / 200 | about 0.44 s, bounce 0.2 |
| Standard fast spatial | 0.9 / 1400 | about 0.17 s, bounce 0.1 |
| Standard default spatial | 0.9 / 700 | about 0.24 s, bounce 0.1 |
| Standard slow spatial | 0.9 / 300 | about 0.36 s, bounce 0.1 |
| Fast / default / slow effects | 1.0 / 3800, 1600, 800 | about 0.10 / 0.16 / 0.22 s, bounce 0 |

The Apple formulas behind this (recalled from the WWDC23 session slide, which the notes page only shows as an image — verify before relying on it): mass = 1; stiffness = (2*pi / duration)^2; damping = 4*pi*(1 - bounce) / duration for bounce >= 0. Note the "duration" is perceptual; a bouncy spring visibly settles later than that.

**A spring for Unity in code.** Unity has no built-in UI spring. A small struct holding value and velocity, stepped each frame (closed-form damped-harmonic solution, or semi-implicit Euler with a clamped time step), parameterised by (duration, bounce), covers everything below. Retargeting = change the target and keep the velocity. This one utility replaces most `Lerp`/`AnimationCurve` tweens and is what makes gestures interruptible.

**Suggested motion tokens for this app (starting points):**
- Button or tile press: scale to about 0.94–0.96 on touch-down with a fast critically damped spring (about 0.15 s, bounce 0); release with about 0.3 s, bounce 0.25–0.3. Respond on touch-down, not touch-up.
- Screen and panel movement: about 0.35–0.45 s, bounce 0–0.15.
- Hero/reward pop (star, badge, "stage done"): about 0.45–0.55 s, bounce 0.3–0.4; this is the only place for the higher bounce.
- Colour, opacity, glow: never bounce (Material's effects tokens are all damping 1.0); about 0.1–0.2 s.
- Staggered entrances: 25–50 ms between items, cap the total at about 300 ms (so later items start sooner in long lists); each item moves 8–16 pt and fades.
- Shared-element / zoom transition: the lesson card on the home page should grow into the lesson page, and the cube should be the same object travelling between positions, not cut and re-created. In a code-built uGUI app this means animating one RectTransform's bounds and the camera/cube transform with the same spring.
- Cube layer turn (demonstrated by the app): about 0.22–0.3 s for a quarter turn, bounce 0.1–0.2 so the layer overshoots by a degree or two and seats; fire haptic and click at the moment it first reaches 90 degrees, not at the end of settling. Slow "watch" mode for teaching: 0.45–0.6 s, bounce 0. Half turns about 1.4x the quarter-turn time, not 2x.
- Cube layer turn (dragged by the child): the layer follows the finger 1:1; on release a spring carries the finger's angular velocity to the nearest 90 degrees (this velocity hand-off is exactly what Apple says springs are for). Allow a new drag to grab the layer mid-settle.
- Whole-cube orbit: follow the finger directly, add slight inertia on release, spring back to the teaching orientation (yellow on top) when the lesson needs it.
- Squash and stretch on the cube itself: keep it very small (2–4% scale on a "solved" bounce). The 1.3/0.7 values quoted for platformer characters would make a rigid toy look like jelly.
- Idle life: a slow 1–2 degree sway or gentle breathing of the cube's shadow is enough; constant motion competes with instructions.

**What over-animation looks like (my synthesis of the cited cautions):** bounce above about 0.4 on ordinary controls; bouncing opacity or colour; everything on screen entering with the same long stagger every time; animations that block input until they finish; celebration on routine actions; linear-time motion mixed with springs; motion that plays identically the 50th time (shorten or skip repeats). For 7–10-year-olds, motion that delays the next tap is the main risk: they tap again.

**Accessibility.** Honour the OS Reduce Motion setting (replace movement with cross-fades, drop parallax and confetti) and make it a visible toggle in the grown-ups page. Not sourced in this research; standard platform practice.

### Gaps
- Could not fetch m3.material.io motion pages (JavaScript-rendered); token values are from AndroidX source, which is authoritative for Compose but I did not read Google's accompanying prose guidance on when to use each token.
- No official current duration table was retrieved for either platform. Material's legacy duration tokens (short 50–200 ms, medium 250–400 ms, long 450–600 ms) are from memory and unverified here.
- No primary source found for stagger timing or shared-element transition durations; the numbers above are mine.
- Did not find a 2024–2026 source on motion design specifically for children.
- iOS 26 Liquid Glass motion behaviour (morphing, fluid controls) was not researched here; likely covered by the 2D-interface researcher.

## 5. Haptics: when to use which, discrete "detent" clicks, and calling them from Unity

### Takeaway
Both Apple and Google say the same thing: short, crisp, discrete haptics tied one-to-one to a visible cause, co-designed with sound and animation, used sparingly, and always optional; buzzy long vibrations are worse than none. A cube turn is the textbook case for a single light "impact"/"click" at the snap. From Unity this needs a native bridge: Apple's official Core Haptics Unity plug-in, a small open-source package, or about a hundred lines of your own.

### Cited Findings

**Apple (HIG "Playing haptics")**
- Use system patterns only for their documented meanings; "If the documented use case for a pattern doesn't make sense in your app or game, avoid using the pattern to mean something else" — [Apple HIG: Playing haptics](https://developer.apple.com/design/human-interface-guidelines/playing-haptics)
- Build "a clear, causal relationship between each haptic and the action that causes it"; use haptics to complement visual and audio feedback, matching intensity and sharpness to the animation — [Apple HIG: Playing haptics](https://developer.apple.com/design/human-interface-guidelines/playing-haptics)
- "Often, the best haptic experience is one that people may not be conscious of, but miss when it's turned off." A haptic can feel right occasionally "but become tiresome when it plays frequently" — [Apple HIG: Playing haptics](https://developer.apple.com/design/human-interface-guidelines/playing-haptics)
- Prefer short haptics for discrete events; make haptics optional — [Apple HIG: Playing haptics](https://developer.apple.com/design/human-interface-guidelines/playing-haptics)
- Three generator families. **Impact** — "a physical metaphor that complements a visual experience, such as a tap when a view snaps into place": light, medium, heavy (collision between small/medium/large objects), rigid (hard, inflexible objects), soft (soft, flexible objects). **Selection** — feedback "while the values of a UI element are changing". **Notification** — outcome of a task: success, warning, error — [Apple HIG: Playing haptics](https://developer.apple.com/design/human-interface-guidelines/playing-haptics)
- Custom haptics (Core Haptics) are common in games: **transient** events are "brief and compact, often feeling like taps or impulses"; **continuous** events feel like sustained vibration; each has **sharpness** (soft/organic to crisp/mechanical) and **intensity**; audio can be synchronised — [Apple HIG: Playing haptics](https://developer.apple.com/design/human-interface-guidelines/playing-haptics)

**Android (haptics design principles and APIs)**
- "Less is more." Too much vibration is annoying and numbing and leads users to turn all haptics off — [Android Developers: Haptics design principles](https://developer.android.com/develop/ui/views/haptics/haptics-principles)
- Three classes: clear (crisp, for discrete events, imitating a mechanical action), rich (expressive, needs better actuators, or sequences of primitives), buzzy (noisy, ringing). "Given the choice of buzzy haptics or no haptics for touch feedback, choose no haptics" — [Android Developers: Haptics design principles](https://developer.android.com/develop/ui/views/haptics/haptics-principles)
- Frequent events should be very subtle; more important events stronger; ticks can grow in amplitude as a drag approaches a snap target — [Android Developers: Haptics design principles](https://developer.android.com/develop/ui/views/haptics/haptics-principles)
- "We strongly recommend co-design of visual, audio, and haptic effects"; out-of-sync haptics are unsettling and can make the actuator seem broken — [Android Developers: Haptics design principles](https://developer.android.com/develop/ui/views/haptics/haptics-principles)
- Avoid legacy one-shot vibrations (`createOneShot`, `Vibrator.vibrate(long)`). "A good keyclick haptic feedback signal should last between 10 to 20 milliseconds", yet an actuator may ring another 20–50 ms after a 20 ms input — [Android Developers: Haptics design principles](https://developer.android.com/develop/ui/views/haptics/haptics-principles)
- Prefer `HapticFeedbackConstants` for standard actions; otherwise `VibrationEffect` predefined effects and `VibrationEffect.Composition` primitives, which manufacturers tune to be crisp, short and pleasant — [Android Developers: Haptics design principles](https://developer.android.com/develop/ui/views/haptics/haptics-principles); [Android Developers: Custom haptic effects](https://developer.android.com/develop/ui/views/haptics/custom-haptic-effects)
- `VibrationEffect.Composition` arrived in Android 11 and has no automatic fallback: if one primitive is unsupported the whole effect does not play, so check `vibrator.areAllPrimitivesSupported(...)` and disable the whole consistent set if not. Primitives named on the page: CLICK, TICK, LOW_TICK, THUD, SPIN, QUICK_RISE, SLOW_RISE, QUICK_FALL; each takes a scale (e.g. `addPrimitive(PRIMITIVE_SPIN, 0.8f)`) and an optional delay — [Android Developers: Custom haptic effects](https://developer.android.com/develop/ui/views/haptics/custom-haptic-effects)
- From Android 16 (26Q4), `VibrationEffect.Builder` with presets (`PRESET_CLICK`, `PRESET_TICK`, `PRESET_LOW_TICK`, with scale) is the preferred API and has automatic framework-level fallback — [Android Developers: Custom haptic effects](https://developer.android.com/develop/ui/views/haptics/custom-haptic-effects)
- On devices without amplitude control, non-zero waveform amplitudes round up to 100%; check `hasAmplitudeControl()` — [Android Developers: Custom haptic effects](https://developer.android.com/develop/ui/views/haptics/custom-haptic-effects)

**From Unity**
- Apple publishes official Unity plug-ins including **Apple.CoreHaptics**, which "brings Apple's Core Haptics framework to Unity developers" and also includes UIKit's UIFeedbackGenerator API. Apache-2.0. Built with `python3 build.py`, producing `.tgz` packages; depends on Apple.Core. Repository minimums: iOS 15.6 — [GitHub: apple/unityplugins](https://github.com/apple/unityplugins)
- **RichHaptic** (MIT, built and tested against Unity 6000.3): the whole iOS native layer is one `.mm` file calling Core Haptics and the system generators; Android is JNI calls from C# to `VibrationEffect`; a post-build step links CoreHaptics.framework; nine presets (Selection, Success, Warning, Failure, Light to Heavy impact, RigidImpact, SoftImpact). Android presets are "an authored approximation", and it needs API 26+ for amplitude control — [GitHub: Acharad/RichHaptic](https://github.com/Acharad/RichHaptic)
- **Cap Haptics**: Unity package with Kotlin Android backend and Swift iOS plugin, open source, requires Unity 6000.3+, picks hardware primitives, OEM effects or waveforms at startup **(snippet)** — [Unity Asset Store: Cap Haptics](https://assetstore.unity.com/packages/tools/cap-haptics-3787843)
- Haptics only work on physical devices, not in the Editor or (for the Taptic Engine) the simulator **(snippet)** — [GitHub: mfdeveloper/Vibration](https://github.com/mfdeveloper/Vibration/blob/upm-package-embedded/README.md)

### Inferences

**A haptic vocabulary for this app (starting points; iOS / Android):**

| Event | iOS | Android | Notes |
|---|---|---|---|
| Layer reaches 90 degrees (child's own turn) | Impact `.rigid`, intensity about 0.6–0.7 (or Core Haptics transient, sharpness about 0.7) | `PRIMITIVE_CLICK` scale about 0.6–0.7 | The detent. Fire at the snap moment, in the same frame as the click sound. Rigid suits hard plastic per Apple's definitions. |
| Layer turned by the app (watching) | Impact `.light`, intensity about 0.4, or nothing | `PRIMITIVE_TICK` scale about 0.4, or nothing | Weaker than the child's own turns, so own actions feel most physical. Consider off during fast demonstrations. |
| Finger starts dragging a layer | nothing, or one very light tick | `PRIMITIVE_LOW_TICK` scale 0.3 | Optional. |
| Painting a sticker colour ("My real cube") | Selection | `PRIMITIVE_TICK` 0.5 | Value-changing control, which is what Selection is for. |
| Button press | Impact `.light` | `HapticFeedbackConstants` click / `PRIMITIVE_CLICK` 0.5 | Only on primary buttons. |
| Right answer in Spot | Impact `.soft` or `.medium` plus rising tone | CLICK 0.8 | |
| Stage or lesson finished | Notification `.success` | SLOW_RISE then CLICK, or two CLICKs 100 ms apart | The one "big" pattern. |
| Whole cube solved | Custom: 3–5 transients rising in intensity, synced to sparkle sounds | QUICK_RISE + CLICK sequence | Rare, so it can be rich. |
| Wrong answer / cube state impossible | nothing, or a single `.soft` | nothing | Do not use Notification `.error` or `.warning`: the project rule is never to tell a child off, and Apple says not to repurpose patterns. Let the coach's words carry it. |

- **Rate limiting.** In auto-play or fast scrambles (20 turns in a few seconds) drop haptics or thin them out; both platforms warn that frequent haptics become tiresome and numbing.
- **Latency.** On iOS call `prepare()` on the generator when a drag begins so the engine is awake at the snap; create generators once and reuse them. (General UIKit practice; not from a fetched source.)
- **Bridge choice.** For a no-dependency, everything-in-code project, the lightest route is your own bridge: one `.mm` file exposing three C functions (impact with style and intensity, selection, notification) called through `DllImport("__Internal")`, and on Android `AndroidJavaObject` calls to `Vibrator`/`VibrationEffect` with an `areAllPrimitivesSupported` check and a "no haptics" fallback rather than a buzz. RichHaptic (MIT, Unity 6000.3) is a readable reference for exactly this shape. Apple's official plug-in is the route if authored AHAP patterns are wanted later, at the cost of a Python build step and an extra package.
- **Settings.** A haptics toggle in the grown-ups page (Apple: make haptics optional). The app must read fine with haptics off, sound off, or both; a child may be on a hand-me-down phone with a weak actuator or on an iPad, which has no Taptic Engine.

### Gaps
- No source found describing how any specific puzzle or cube app implements per-step detent haptics; the table is my design, grounded in the platform definitions.
- Did not verify Apple.CoreHaptics compatibility with Unity 6000.3.28f1, nor its last update date.
- The exact Android API levels of individual primitives (some were added after Android 11) were not confirmed; check `areAllPrimitivesSupported` at runtime regardless.
- iPad has no haptic engine (general knowledge, not sourced here) — design must not depend on haptics.
- Apple's "Delivering Rich App Experiences with Haptics" developer article was referenced by the HIG but not read.

## 6. Sound: what characterises modern UI sound, and guidance for synthesised sounds

### Takeaway
The written guidance is old but consistent, and nothing newer contradicts it: UI sounds should be few, short, soft, mid-to-high pitched, built as one family of related variations, and the more often a sound plays the shorter and quieter it must be. I found no first-party description of Duolingo's sound design; only third-party observation that every correct answer gets a short cheerful note.

### Cited Findings
- Material's sound guidance: use sound selectively — building silence into a UI is as important as knowing when to apply sound; frequently repeated sounds should be short and pleasant enough to hear often without irritation (Material 2 era; page could not be fetched directly) **(snippet)** — [Material Design 2: Applying sound to UI](https://m2.material.io/design/sound/applying-sound-to-ui.html)
- Microsoft's Windows guidance: sounds in the mid-to-high range, about 600 Hz to 2 kHz, short and soft, pleasant rather than alarming, and designed as related variations on a theme so they sound like one family (old source) **(snippet)** — [Microsoft Learn: Sound](https://learn.microsoft.com/en-us/windows/win32/uxguide/vis-sound)
- "The more frequently a sound occurs in a product, the more subtle, shorter, and warmer it needs to be"; a feedback sound should not run much past the animation it accompanies **(snippet)** — [Toptal: UX sounds guide](https://www.toptal.com/designers/ux/ux-sounds-guide)
- Pitch carries positive or negative feeling; timbre shapes how a sound comes across **(snippet)** — [Design+Code: Intro to Sound Design](https://designcode.io/sound-design-intro)
- Duolingo exposes separate toggles for sound effects, haptic feedback, animations and motivational messages **(snippet)** — [Mobbin: Duolingo settings flow](https://mobbin.com/explore/flows/3a5e8505-eadc-40a8-87d3-0590af6a1c54)
- A third-party analysis observes that in Duolingo "every correct answer is followed by a cheerful little note", working as a learned cue for progress **(snippet, not first-party)** — [The Cognitive Load: A 40-day Duolingo streak](https://thecognitiveload.substack.com/p/a-40-day-duolingo-streak)
- Android and Apple both tell designers to design sound, haptics and visuals together and keep them in sync — [Android Developers: Haptics design principles](https://developer.android.com/develop/ui/views/haptics/haptics-principles); [Apple HIG: Playing haptics](https://developer.apple.com/design/human-interface-guidelines/playing-haptics)
- A sound-design article on Monument Valley 3's audio exists (not read) — [A Sound Effect: Monument Valley 3 game audio](https://www.asoundeffect.com/monument-valley-3-game-audio/)

### Inferences
Recipes for a code-only synthesiser (my recommendations; tune by ear on a phone speaker, which has almost no output below about 300–400 Hz):

- **One family.** Pick one key and one timbre family and derive everything from it: a major pentatonic scale (e.g. C–D–E–G–A) means any sequence of notes sounds agreeable, which matters when a child triggers them in any order.
- **Tap / button:** sine or soft triangle at about 700–1000 Hz, 30–60 ms, attack 2–5 ms (never zero: a zero attack clicks harshly), exponential decay. Quiet.
- **Cube turn "clack":** the signature sound. Two layers: a 5–15 ms burst of band-passed noise around 2–4 kHz (the plastic contact) plus a short damped sine around 250–500 Hz (the body), total 40–80 ms. Randomise pitch by about ±3% and level by about ±1 dB per turn so repeated turns don't sound like a machine gun. Time it to the 90-degree snap with the haptic.
- **Layer drag:** optional very quiet filtered-noise "scrape" whose level follows angular speed; skip it if in doubt.
- **Correct / step done:** two notes rising a third or fourth, about 80–100 ms each, soft bell-like timbre (sine plus a quiet octave or fifth partial, slower decay about 250 ms).
- **Progress within a lesson (three goes alone):** each success plays the next step up the pentatonic scale, so the third go resolves upward; children hear "nearly there" without reading. This is the pitched-sequence idea in the brief; it is widely used but I found no first-party source for it.
- **Stage complete:** a 3–4 note rising arpeggio, 400–700 ms total, with a little longer tail.
- **Whole cube solved:** the longest sound in the app, about 1.2–2 s: arpeggio plus a soft chord. Earned twice only in the last lesson.
- **Not-quite / try again:** no buzzer and no descending "fail" interval. A single soft, neutral, lower note (or nothing) fits "never tell a child off".
- **Warm-up due / gentle prompts:** single soft note; no repeating alerts.
- **Mixing.** UI sounds well below any celebratory sound; fast sequences (auto-play, scramble) should drop per-turn volume and cap polyphony at 2–3 voices. Respect the silent switch (use the ambient audio session category on iOS) and offer a sound toggle; children often use the app next to siblings or in a car.
- **What sounds dated:** long samples with reverb tails on every tap, arcade "bling" on routine actions, harsh square waves, identical repeats, and sounds that outlast their animation.

### Gaps
- No first-party Duolingo source on its sound design was found; the brief's Duolingo example is supported only by third-party observation.
- Material's sound pages could not be fetched (JavaScript-rendered); the cited points are from a search summary of the Material 2 page. I did not confirm whether Material 3 has updated sound guidance.
- No 2024–2026 source specific to procedural or synthesised UI sound was found; the recipes are mine.
- No research found on sound preferences of 7–10-year-olds specifically.

## 7. Celebration and reward effects

### Takeaway
Published UX opinion in 2024–2026 is that confetti is overused: celebration should be proportional to how much the moment matters to the user and how rarely it happens, should never block interaction, and should be removable under reduced-motion settings. Learning apps that do it well make the character or object itself celebrate, and keep full-screen effects for real milestones.

### Cited Findings
- An animation is justified when the event is important to the user and does not happen often; confetti for routine actions reads as overkill **(snippet)** — [UX Collective: The over-confetti-ing of digital experiences](https://uxdesign.cc/the-over-confetti-ing-of-digital-experiences-af523745db19)
- Celebration should be layered on real progress rather than replacing it; in the wrong context it can make a product look childish **(snippet; article returned 403 when fetched)** — [UX Planet: Why confetti celebrations backfire](https://uxplanet.org/why-confetti-celebrations-backfire-and-how-to-make-them-work-be838a6e7b8b)
- Overuse causes fatigue and weakens the effect; one common rule is to celebrate the first success and keep ordinary completions to a standard confirmation **(snippet, low-authority sources)** — [Digital Thrive](https://digitalthriveai.com/en-ca/resources/web-design/write-code-get-confetti/); [ScreensDesign: celebration screen examples](https://screensdesign.com/articles/mobile-app-celebration-screen-examples/)
- Confetti should not block interaction, and under reduced-motion settings the message should appear without the animation **(snippet)** — [21st.dev: confetti components](https://21st.dev/blog/react-confetti-components)
- Duolingo's lessons end with "lively illustrations and character confetti"; small character movements (a wing flap on a correct answer, a spin at a milestone) mark progress at smaller scales — [60fps: Fun in Every Frame](https://60fpsdesign.substack.com/p/fun-in-every-frame)
- Duolingo's character animations on a right answer are described as "a reward in themselves" (2023) — [Apple Developer, Behind the Design: Duolingo](https://developer.apple.com/news/?id=jhkvppla)
- Haptics guidance applies to celebration too: more important events may be stronger; frequent ones must be subtle — [Android Developers: Haptics design principles](https://developer.android.com/develop/ui/views/haptics/haptics-principles)

### Inferences
A three-tier scheme fits both the guidance and this app's structure (stages, lessons, the final whole-cube solve):

1. **Every correct step (many per minute): local and tiny.** The piece that just landed gives a brief glow or a 3–5% scale pulse; a handful (6–12) of small particles from that piece only; the detent click and a soft note. Under 400 ms, never blocks the next move.
2. **Lesson part or stage done (every few minutes): the cube celebrates.** The cube does a quick spin-and-settle with a spring (bounce about 0.3), solved faces sweep with a light highlight, a ring of 20–40 particles bursts from behind the cube in the stage's colours, success haptic, a 3–4 note arpeggio. About 0.8–1.2 s; the "next" button is already usable.
3. **Lesson finished, and above all the whole cube solved alone (rare): full screen.** Confetti from the top or from behind the cube across the whole screen (80–150 pieces, 1.5–2.5 s, gravity and slight rotation, pieces as simple quads in the six cube colours), the backdrop gradient shifts warmer, the longest sound, a rich haptic sequence. Shown once per achievement; repeat visits (warm-ups after 1, 3, 7, 16, 35 days) get tier 2, not tier 3.

- Make the cube the hero of the celebration, as Duolingo does with its characters: a cube app has no mascot by default, so the cube's own motion (a happy spin, a little hop with its shadow shrinking) carries the emotion and needs no art assets.
- Avoid pink in particles and confetti: in this project pink means only "do this".
- Particles are cheap in Unity with one code-built quad mesh and one material; keep them unlit, alpha-blended, and off when Reduce Motion is on (replace with the highlight sweep and the sound).
- A celebration that scales with effort ("alone, no help" gets tier 3; "with help" gets a warm tier 1–2) reinforces the teaching rule that a go with help doesn't count, without ever saying anything negative.

### Gaps
- Sources here are mostly opinion pieces and low-authority blogs, seen only as search summaries; one key article could not be fetched (403). I found no platform-owner (Apple/Google) guidance specific to celebration effects, and no research on celebration effects for children.
- No first-party description of how any 2026 ADA winner handles rewards.
- Particle counts, durations and the three-tier scheme are my recommendations, not sourced.
