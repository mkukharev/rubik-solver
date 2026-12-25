using System.IO;
using System.Linq;
using Cubewise.Cube;
using TMPro;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.TextCore.LowLevel;

namespace Cubewise.EditorTools
{
    /* Makes what the project needs but doesn't keep as files drawn by hand: the renderer's settings, materials, fonts, the
       icon and the one scene; then builds. scripts/unity.sh runs these headless. */
    public static class Setup
    {
        const string Folder = "Assets/Settings", Kept = "Assets/Resources", Scene = "Assets/Scenes/App.unity";
        /* what the phone shows before the app can draw: the colour at the top of every page, by day and by night */
        const string PaperHex = "fbf8f1", NightHex = "0e1524";
        /* what the phones and the shops know the app by; the name a child sees is app.name in each language's text */
        public const string Identifier = "nz.co.redium.daisycube";
        /* a line of a language's text file, by its name */
        static string Line(string file, string name) =>
            File.ReadAllLines(file).Where(line => line.StartsWith(name + " = ")).Select(line => line.Substring(name.Length + 3).Trim()).FirstOrDefault();
        static Color Paper => Ui.Hex(PaperHex);

        [MenuItem("Cubewise/Set up")]
        public static void All()
        {
            foreach (var folder in new[] { Folder, Kept + "/Materials", Kept + "/Fonts", Kept + "/Shaders", "Assets/Scenes", "Assets/Icon" }) Directory.CreateDirectory(folder);
            AssetDatabase.Refresh();
            Pipeline();
            Materials();
            Fonts();
            MakeScene();
            Icon();
            Player();
            AssetDatabase.SaveAssets();
            Debug.Log("[Cubewise] setup done");
        }

        static void Pipeline()
        {
            string rendererPath = Folder + "/Renderer.asset", path = Folder + "/URP.asset";
            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rendererPath);
            if (!renderer) { renderer = ScriptableObject.CreateInstance<UniversalRendererData>(); AssetDatabase.CreateAsset(renderer, rendererPath); }
            var urp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path);
            if (!urp) { urp = UniversalRenderPipelineAsset.Create(renderer); AssetDatabase.CreateAsset(urp, path); }
            urp.supportsHDR = false; urp.msaaSampleCount = 4; urp.shadowDistance = 0;
            var serialized = new SerializedObject(urp);
            serialized.FindProperty("m_MainLightShadowsSupported").boolValue = false;
            serialized.FindProperty("m_AdditionalLightShadowsSupported").boolValue = false;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(urp);
            GraphicsSettings.defaultRenderPipeline = urp;
            for (int level = 0; level < QualitySettings.names.Length; level++) { QualitySettings.SetQualityLevel(level, false); QualitySettings.renderPipeline = urp; QualitySettings.antiAliasing = urp.msaaSampleCount; }
        }

        static void Materials()
        {
            Material Make(string name, string shader, string colour, float smooth = 0)
            {
                var path = $"{Kept}/Materials/{name}.mat";
                var material = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (!material) { material = new Material(Shader.Find(shader)); AssetDatabase.CreateAsset(material, path); }
                material.shader = Shader.Find(shader);
                material.SetColor(material.HasProperty("_BaseColor") ? "_BaseColor" : "_Color", Ui.Hex(colour));
                if (material.HasProperty("_Gloss")) material.SetFloat("_Gloss", smooth);
                if (material.HasProperty("_Dome")) material.SetFloat("_Dome", name == "Sticker" ? 0.6f : 0);
                if (material.HasProperty("_Mark")) material.SetFloat("_Mark", 0);
                EditorUtility.SetDirty(material);
                return material;
            }
            Make("Plastic", "Cubewise/Toy", "14181c", 0.45f);
            Make("Sticker", "Cubewise/Toy", "ffffff", 0.8f);
            Make("Shadow", "Cubewise/Blob", "0d1a29");
            Make("Picture", "Cubewise/Picture", "ffffff");
            Make("Sign", "Cubewise/Sign", "ffffff");
            foreach (var arrow in new[] { Make("Arrow", "Universal Render Pipeline/Unlit", "e0176f"), Make("ArrowEdge", "Universal Render Pipeline/Unlit", "ffffff") })
                arrow.SetFloat("_Cull", (float)CullMode.Off);
        }

        static void Fonts()
        {
            /* every letter any language's file uses, but those a language has a font of its own for (Alphabet) */
            var letters = new string(Directory.GetFiles(Kept + "/Text", "*.txt").SelectMany(File.ReadAllText).Concat(" ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!?.,:;'()/+-×=").Where(letter => letter >= ' ' && !Alphabet.EastAsian(letter)).Distinct().ToArray());
            foreach (var name in new[] { "CubewiseSans-Medium", "CubewiseSans-ExtraBold" })
            {
                var path = $"{Kept}/Fonts/{name} SDF.asset";
                var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
                if (!font)
                {
                    font = TMP_FontAsset.CreateFontAsset(AssetDatabase.LoadAssetAtPath<Font>($"Assets/Fonts/{name}.ttf"), 90, 9, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
                    font.name = name + " SDF";
                    AssetDatabase.CreateAsset(font, path);
                    font.atlasTextures[0].name = font.name + " Atlas";
                    AssetDatabase.AddObjectToAsset(font.atlasTextures[0], font);
                    font.material.name = font.name + " Material";
                    AssetDatabase.AddObjectToAsset(font.material, font);
                }
                /* a new language's letters join the ones already there; one the font can't write is said at once */
                if (!font.TryAddCharacters(letters, out var missing)) Debug.LogError("[Cubewise] the font lacks: " + missing);
                EditorUtility.SetDirty(font);
            }
            /* bold words in a line use the bold letters, not the usual ones thickened */
            var medium = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>($"{Kept}/Fonts/CubewiseSans-Medium SDF.asset");
            medium.fontWeightTable[7].regularTypeface = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>($"{Kept}/Fonts/CubewiseSans-ExtraBold SDF.asset");
            EditorUtility.SetDirty(medium);
            /* a label has the default font for a moment before it's given its own */
            var settings = new SerializedObject(Resources.Load<TMP_Settings>("TMP Settings"));
            settings.FindProperty("m_defaultFontAsset").objectReferenceValue = medium;
            /* Korean is broken into lines between words, as it's written now, not between any two letters */
            settings.FindProperty("m_UseModernHangulLineBreakingRules").boolValue = true;
            settings.ApplyModifiedPropertiesWithoutUndo();
        }

        static void MakeScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var eye = new GameObject("screen", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>();
            eye.clearFlags = CameraClearFlags.SolidColor; eye.backgroundColor = Ui.Back; eye.cullingMask = 0; eye.depth = -10; eye.allowMSAA = false;
            Light();
            new GameObject("app", typeof(App));
            EditorSceneManager.SaveScene(scene, Scene);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Scene, true) };
        }

        static void Light()
        {
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.8f, 0.81f, 0.83f);
            RenderSettings.skybox = null;
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
            RenderSettings.reflectionIntensity = 0;
            var sun = new GameObject("light", typeof(Light)).GetComponent<Light>();
            sun.type = LightType.Directional; sun.intensity = 0.6f; sun.shadows = LightShadows.None;
            sun.transform.rotation = Quaternion.Euler(42, -30, 0);
        }

        /* the app's own cube, drawn once: a daisy on top, the first thing a child makes */
        /* The icon and the pictures of the first moment come from art/make.py, which puts them in Assets/Icon: one cube,
           made once, and everything else put together from it. An iPhone also gets a night icon and one for tinting
           (Start, below); Android gets a front, a back and a one-colour form, cut to whatever outline the phone has. */
        static void Icon()
        {
            Texture2D Picture(string name)
            {
                string path = $"Assets/Icon/{name}.png";
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                if (importer.mipmapEnabled || importer.textureCompression != TextureImporterCompression.Uncompressed || importer.npotScale != TextureImporterNPOTScale.None)
                {
                    importer.mipmapEnabled = false; importer.textureCompression = TextureImporterCompression.Uncompressed; importer.npotScale = TextureImporterNPOTScale.None;
                    importer.alphaIsTransparency = true; importer.maxTextureSize = 2048;
                    importer.SaveAndReimport();
                }
                return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            }
            var icon = Picture("Icon");
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
            foreach (var target_ in new[] { NamedBuildTarget.iOS, NamedBuildTarget.Android })
            {
                int count = PlayerSettings.GetIconSizes(target_, IconKind.Application).Length;
                PlayerSettings.SetIcons(target_, Enumerable.Repeat(icon, count).ToArray(), IconKind.Application);
            }
#if UNITY_ANDROID
            var kind = UnityEditor.Android.AndroidPlatformIconKind.Adaptive;
            var adaptive = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, kind);
            foreach (var one in adaptive)
            {
                one.SetTexture(Picture("AndroidBack"), 0);
                one.SetTexture(Picture("AndroidFront"), 1);
            }
            PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, kind, adaptive);
            Debug.Log($"[Cubewise] Android icon: {adaptive.Length} sizes, {(adaptive.Length > 0 ? adaptive[0].maxLayerCount : 0)} layers each");
#endif
            /* the loading page's pictures: as they are, not squeezed, and no smaller copies */
            foreach (string path in Directory.GetFiles(Kept + "/Art", "*.png"))
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(path.Replace('\\', '/'));
                if (!importer.mipmapEnabled && importer.textureCompression == TextureImporterCompression.Uncompressed && importer.npotScale == TextureImporterNPOTScale.None) continue;
                importer.mipmapEnabled = false; importer.textureCompression = TextureImporterCompression.Uncompressed; importer.npotScale = TextureImporterNPOTScale.None;
                importer.alphaIsTransparency = true; importer.wrapMode = TextureWrapMode.Clamp;
                importer.SaveAndReimport();
            }
        }

        static void Player()
        {
            /* the app sends nothing to anyone, and that includes Unity's count of what phones it runs on */
            var settings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
            settings.FindProperty("submitAnalytics").boolValue = false;
            settings.ApplyModifiedPropertiesWithoutUndo();
            PlayerSettings.companyName = "Redium";
            PlayerSettings.productName = "Daisy Cube";
            /* The version families see, as it's written in the shops: big change, something new, a fix. Whatever is sent
               with a change in it gets a version of its own (Maxim, 23 Dec 2026). The build number only counts up,
               one for every upload, and never starts again. */
            PlayerSettings.bundleVersion = "1.0.5";
            PlayerSettings.iOS.buildNumber = "6";
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.SplashScreen.show = false;
            PlayerSettings.SplashScreen.showUnityLogo = false;
            PlayerSettings.SplashScreen.backgroundColor = Paper;
            PlayerSettings.stripEngineCode = true;
            /* the app never asks which way it's tilted; an iPhone's app needs more than this to leave it alone (Still) */
            PlayerSettings.accelerometerFrequency = 0;
            foreach (var target in new[] { NamedBuildTarget.iOS, NamedBuildTarget.Android })
            {
                PlayerSettings.SetApplicationIdentifier(target, Identifier);
                PlayerSettings.SetScriptingBackend(target, ScriptingImplementation.IL2CPP);
            }
            PlayerSettings.iOS.targetOSVersionString = "15.0";
            PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneAndiPad;
            /* a tablet's window takes any shape, and the pages with it (App.Fit) */
            PlayerSettings.iOS.requiresFullScreen = false;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            /* the clock and the phone's own bar stay in sight (Bars.java); the engine hides the clock of an app that draws
               beside the camera */
            PlayerSettings.Android.startInFullscreen = false;
            PlayerSettings.Android.renderOutsideSafeArea = false;
            PlayerSettings.Android.preferredInstallLocation = AndroidPreferredInstallLocation.Auto;
            /* Google's own count of uploads, apart from Apple's: one up for every bundle sent */
            PlayerSettings.Android.bundleVersionCode = 3;
        }

#if UNITY_IOS
        /* Lets an iPhone with a fast screen draw as often as it can: scrolling and turning are smoother. And says why the
           app asks to add to the photos, which the phone shows its owner when the certificate is kept (photos.why). */
        [UnityEditor.Callbacks.PostProcessBuild]
        public static void Smooth(BuildTarget target, string path)
        {
            if (target != BuildTarget.iOS) return;
            var list = new UnityEditor.iOS.Xcode.PlistDocument();
            list.ReadFromFile(path + "/Info.plist");
            list.root.SetBoolean("CADisableMinimumFrameDurationOnPhone", true);
            /* no encryption but the phone's own, in talking to Apple's shop: said here, it isn't asked at every upload */
            list.root.SetBoolean("ITSAppUsesNonExemptEncryption", false);
            /* a phone is held upright; a tablet any way it's put down */
            list.root.values.Remove("UIRequiresFullScreen");
            void Held(string name, params string[] ways) { var all = list.root.CreateArray(name); foreach (var way in ways) all.AddString("UIInterfaceOrientation" + way); }
            Held("UISupportedInterfaceOrientations", "Portrait");
            Held("UISupportedInterfaceOrientations~ipad", "Portrait", "PortraitUpsideDown", "LandscapeLeft", "LandscapeRight");
            string Why(string file) => Line(file, "photos.why");
            list.root.SetString("NSPhotoLibraryAddUsageDescription", Why(Kept + "/Text/en.txt"));
            /* the languages the app speaks, for the phone's settings and the shop's page */
            var languages = list.root.CreateArray("CFBundleLocalizations");
            foreach (var file in Directory.GetFiles(Kept + "/Text", "*.txt").OrderBy(file => file)) languages.AddString(Path.GetFileNameWithoutExtension(file));
            list.WriteToFile(path + "/Info.plist");
            string projectPath = UnityEditor.iOS.Xcode.PBXProject.GetPBXProjectPath(path);
            var project = new UnityEditor.iOS.Xcode.PBXProject();
            project.ReadFromFile(projectPath);
            project.AddFrameworkToProject(project.GetUnityFrameworkTargetGuid(), "Photos.framework", false);
            /* the shop (Shop.swift) */
            project.AddFrameworkToProject(project.GetUnityFrameworkTargetGuid(), "StoreKit.framework", false);
            project.SetBuildProperty(project.GetUnityFrameworkTargetGuid(), "SWIFT_VERSION", "5.0");
            /* the phone asks in its owner's language */
            foreach (var file in Directory.GetFiles(Kept + "/Text", "*.txt"))
            {
                /* and shows the app under its name in that language: each has its own (app.name) */
                string language = Path.GetFileNameWithoutExtension(file), why = Why(file) ?? Why(Kept + "/Text/en.txt"), name = Line(file, "app.name");
                string Quoted(string text) => text.Replace("\"", "\\\"");
                Directory.CreateDirectory($"{path}/{language}.lproj");
                File.WriteAllText($"{path}/{language}.lproj/InfoPlist.strings", $"\"NSPhotoLibraryAddUsageDescription\" = \"{Quoted(why)}\";\n"
                    + (name == null ? "" : $"\"CFBundleDisplayName\" = \"{Quoted(name)}\";\n\"CFBundleName\" = \"{Quoted(name)}\";\n"));
                project.AddFileToBuild(project.GetUnityMainTargetGuid(), project.AddFolderReference($"{language}.lproj", $"{language}.lproj"));
            }
            project.WriteToFile(projectPath);
            /* Run from Xcode, the app sells from a file and not from Apple's shop: the two purchases at made-up prices
               (store/Daisy Cube.storekit), and Xcode's Debug menu shows what was bought and can take it back. A build for
               the shop isn't run from Xcode, so this never reaches a family. */
            string scheme = path + "/Unity-iPhone.xcodeproj/xcshareddata/xcschemes/Unity-iPhone.xcscheme", shop = Path.GetFullPath("../store/Daisy Cube.storekit");
            if (File.Exists(scheme) && File.Exists(shop) && !File.ReadAllText(scheme).Contains("StoreKitConfigurationFileReference"))
                File.WriteAllText(scheme, File.ReadAllText(scheme).Replace("   </LaunchAction>",
                    $"      <StoreKitConfigurationFileReference identifier = \"{shop}\">\n      </StoreKitConfigurationFileReference>\n   </LaunchAction>"));
        }
#endif

#if UNITY_IOS
        /* The engine gets hold of the phone's motion sensors at the start even when it's told to read none. A Mac running
           the iPad's app has no such sensors and makes them up from then on, as fast as it can: that took nearly two of
           its cores, all the time. So where none is to be read, the engine doesn't get hold of them. */
        [UnityEditor.Callbacks.PostProcessBuild(5)]
        public static void Still(BuildTarget target, string path)
        {
            if (target != BuildTarget.iOS) return;
            const string start = "extern \"C\" void UnityCoreMotionStart()\n{\n", none = "    if (UnityGetAccelerometerFrequency() <= 0 && !gEnableGyroscope) return; // Setup.Still\n";
            string file = path + "/Classes/iPhone_Sensors.mm", text = File.ReadAllText(file);
            if (text.Contains(none)) return;
            if (!text.Contains(start)) throw new BuildFailedException("The engine starts the motion sensors somewhere else now: see Setup.Still");
            File.WriteAllText(file, text.Replace(start, start + none));
        }

        /* An iPhone's first moment: the cube on the page's own colour, by day or by night as the phone is, exactly where
           the loading page (App.Loading) then has it, so nothing jumps. And the icon's night and tinted forms, which the
           phone picks between itself. Both are written over what Unity made: it has no setting for either. */
        [UnityEditor.Callbacks.PostProcessBuild(10)]
        public static void Start(BuildTarget target, string path)
        {
            if (target != BuildTarget.iOS) return;
            string pictures = path + "/Unity-iPhone/Images.xcassets", icons = pictures + "/AppIcon.appiconset";
            const string night = "\"appearances\" : [ { \"appearance\" : \"luminosity\", \"value\" : \"dark\" } ], ";
            const string info = "\"info\" : { \"author\" : \"xcode\", \"version\" : 1 }";
            foreach (var file in Directory.GetFiles(icons)) File.Delete(file);
            foreach (var name in new[] { "Icon", "IconNight", "IconTinted" }) File.Copy($"Assets/Icon/{name}.png", $"{icons}/{name}.png");
            File.WriteAllText(icons + "/Contents.json", "{ \"images\" : [\n"
                + "  { \"filename\" : \"Icon.png\", \"idiom\" : \"universal\", \"platform\" : \"ios\", \"size\" : \"1024x1024\" },\n"
                + "  { " + night + "\"filename\" : \"IconNight.png\", \"idiom\" : \"universal\", \"platform\" : \"ios\", \"size\" : \"1024x1024\" },\n"
                + "  { \"appearances\" : [ { \"appearance\" : \"luminosity\", \"value\" : \"tinted\" } ], \"filename\" : \"IconTinted.png\", \"idiom\" : \"universal\", \"platform\" : \"ios\", \"size\" : \"1024x1024\" }\n"
                + "], " + info + " }\n");

            Directory.CreateDirectory(pictures + "/LaunchCube.imageset");
            File.Copy("Assets/Icon/LaunchCube.png", pictures + "/LaunchCube.imageset/LaunchCube.png", true);
            File.Copy("Assets/Icon/LaunchCubeNight.png", pictures + "/LaunchCube.imageset/LaunchCubeNight.png", true);
            File.WriteAllText(pictures + "/LaunchCube.imageset/Contents.json", "{ \"images\" : [\n"
                + "  { \"filename\" : \"LaunchCube.png\", \"idiom\" : \"universal\" },\n"
                + "  { " + night + "\"filename\" : \"LaunchCubeNight.png\", \"idiom\" : \"universal\" }\n"
                + "], " + info + " }\n");
            string Colour(string hex) => "\"color\" : { \"color-space\" : \"srgb\", \"components\" : { \"alpha\" : \"1.000\", "
                + $"\"red\" : \"0x{hex.Substring(0, 2).ToUpper()}\", \"green\" : \"0x{hex.Substring(2, 2).ToUpper()}\", \"blue\" : \"0x{hex.Substring(4, 2).ToUpper()}\" }} }}";
            Directory.CreateDirectory(pictures + "/LaunchBack.colorset");
            File.WriteAllText(pictures + "/LaunchBack.colorset/Contents.json", "{ \"colors\" : [\n"
                + "  { " + Colour(PaperHex) + ", \"idiom\" : \"universal\" },\n"
                + "  { " + night + Colour(NightHex) + ", \"idiom\" : \"universal\" }\n"
                + "], " + info + " }\n");
            /* the cube: across the middle, its middle 44 hundredths of the way down, as wide as 86 hundredths of the
               screen but never taller than half of it. App.Loading says the same. */
            string board = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<document type=""com.apple.InterfaceBuilder3.CocoaTouch.Storyboard.XIB"" version=""3.0"" toolsVersion=""15702"" targetRuntime=""iOS.CocoaTouch"" propertyAccessControl=""none"" useAutolayout=""YES"" launchScreen=""YES"" useTraitCollections=""YES"" colorMatched=""YES"" initialViewController=""UnityLaunchScreen-ViewController"">
    <dependencies>
        <deployment identifier=""iOS""/>
        <plugIn identifier=""com.apple.InterfaceBuilder.IBCocoaTouchPlugin"" version=""15704""/>
        <capability name=""Named colors"" minToolsVersion=""9.0""/>
        <capability name=""documents saved in the Xcode 8 format"" minToolsVersion=""8.0""/>
    </dependencies>
    <scenes>
        <scene sceneID=""UnityLaunchScreen-Scene"">
            <objects>
                <viewController id=""UnityLaunchScreen-ViewController"" sceneMemberID=""viewController"">
                    <view key=""view"" userInteractionEnabled=""NO"" contentMode=""scaleToFill"" id=""UnityLaunchScreen-RootView"" userLabel=""RootView"">
                        <rect key=""frame"" x=""0.0"" y=""0.0"" width=""390"" height=""844""/>
                        <autoresizingMask key=""autoresizingMask"" widthSizable=""YES"" heightSizable=""YES""/>
                        <subviews>
                            <imageView userInteractionEnabled=""NO"" contentMode=""scaleAspectFit"" image=""LaunchCube"" translatesAutoresizingMaskIntoConstraints=""NO"" id=""UnityLaunchScreen-ImageView"" userLabel=""Cube"">
                                <rect key=""frame"" x=""27"" y=""204"" width=""335"" height=""335""/>
                                <constraints>
                                    <constraint firstAttribute=""width"" secondItem=""UnityLaunchScreen-ImageView"" secondAttribute=""height"" multiplier=""1:1"" id=""cube-square""/>
                                </constraints>
                            </imageView>
                        </subviews>
                        <color key=""backgroundColor"" name=""LaunchBack""/>
                        <constraints>
                            <constraint firstItem=""UnityLaunchScreen-ImageView"" firstAttribute=""centerX"" secondItem=""UnityLaunchScreen-RootView"" secondAttribute=""centerX"" id=""cube-across""/>
                            <constraint firstItem=""UnityLaunchScreen-ImageView"" firstAttribute=""centerY"" secondItem=""UnityLaunchScreen-RootView"" secondAttribute=""centerY"" multiplier=""0.88"" id=""cube-down""/>
                            <constraint firstItem=""UnityLaunchScreen-ImageView"" firstAttribute=""width"" secondItem=""UnityLaunchScreen-RootView"" secondAttribute=""width"" multiplier=""0.86"" priority=""750"" id=""cube-wide""/>
                            <constraint firstItem=""UnityLaunchScreen-ImageView"" firstAttribute=""width"" relation=""lessThanOrEqual"" secondItem=""UnityLaunchScreen-RootView"" secondAttribute=""width"" multiplier=""0.86"" id=""cube-no-wider""/>
                            <constraint firstItem=""UnityLaunchScreen-ImageView"" firstAttribute=""height"" relation=""lessThanOrEqual"" secondItem=""UnityLaunchScreen-RootView"" secondAttribute=""height"" multiplier=""0.5"" id=""cube-no-taller""/>
                        </constraints>
                    </view>
                </viewController>
                <placeholder placeholderIdentifier=""IBFirstResponder"" id=""UnityLaunchScreen-First"" userLabel=""First Responder"" sceneMemberID=""firstResponder""/>
            </objects>
        </scene>
    </scenes>
    <resources>
        <image name=""LaunchCube"" width=""1024"" height=""1024""/>
        <namedColor name=""LaunchBack"">
            <color red=""0.984"" green=""0.973"" blue=""0.945"" alpha=""1"" colorSpace=""custom"" customColorSpace=""sRGB""/>
        </namedColor>
    </resources>
</document>
";
            foreach (var file in Directory.GetFiles(path, "LaunchScreen-*.storyboard")) File.WriteAllText(file, board);
        }
#endif

#if UNITY_ANDROID
        /* An Android phone only lets an app find its reading voice if the app says beforehand that it will look for one. */
        sealed class Voice : UnityEditor.Android.IPostGenerateGradleAndroidProject
        {
            public int callbackOrder => 0;
            public void OnPostGenerateGradleAndroidProject(string path)
            {
                string file = path + "/src/main/AndroidManifest.xml", text = File.ReadAllText(file);
                if (text.Contains("TTS_SERVICE")) return;
                File.WriteAllText(file, text.Replace("</manifest>", "  <queries><intent><action android:name=\"android.intent.action.TTS_SERVICE\" /></intent></queries>\n</manifest>"));
            }
        }

        /* What the app says of itself to an Android phone, where Unity's words don't fit. It isn't a game: a Samsung phone
           would put it with the games, under a bar of its own. It wants no upright screen, or some tablets wouldn't be
           offered it. And a child's progress never goes into Google's cloud backup, as the app says that nothing leaves the
           device; straight from the old phone to a new one, it does go along. */
        sealed class Manners : UnityEditor.Android.IPostGenerateGradleAndroidProject
        {
            public int callbackOrder => 3;
            public void OnPostGenerateGradleAndroidProject(string path)
            {
                string file = path + "/src/main/AndroidManifest.xml", text = File.ReadAllText(file);
                text = text.Replace(" android:appCategory=\"game\"", "").Replace(" android:isGame=\"true\"", "");
                if (!text.Contains("dataExtractionRules"))
                    text = text.Replace("<application ", "<application android:dataExtractionRules=\"@xml/moving\" android:fullBackupContent=\"@xml/moving_before\" ")
                        .Replace("</manifest>", "  <uses-feature android:name=\"android.hardware.screen.portrait\" android:required=\"false\" />\n</manifest>");
                /* Every way up is allowed here, or an older tablet would show the app between two black bars; the activity
                   then holds a phone upright from its first moment, whatever the engine asks for (Bars.java). */
                text = text.Replace("android:screenOrientation=\"portrait\"", "android:screenOrientation=\"fullUser\"");
                File.WriteAllText(file, text);
                string activity = path + "/src/main/java/com/unity3d/player/UnityPlayerGameActivity.java", code = File.ReadAllText(activity);
                if (!code.Contains("cubewise.Bars"))
                {
                    foreach (var (line, with) in new[]
                    {
                        ("    protected UnityPlayerForGameActivity mUnityPlayer;\n", "{0}\n    @Override public void setRequestedOrientation(int wanted) {{ super.setRequestedOrientation(cubewise.Bars.way(this)); }}\n\n"),
                        ("        super.onCreate(savedInstanceState);\n", "        setRequestedOrientation(0);\n{0}"),
                        ("        super.onConfigurationChanged(newConfig);\n", "{0}        setRequestedOrientation(0);\n"),
                    })
                    {
                        if (!code.Contains(line)) throw new BuildFailedException("Unity's activity has changed: no line \"" + line.Trim() + "\"");
                        code = code.Replace(line, string.Format(with, line));
                    }
                    File.WriteAllText(activity, code);
                }

                const string Head = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n";
                string rules = path + "/src/main/res/xml";
                Directory.CreateDirectory(rules);
                /* since Android 12: what isn't named here, moving to another phone, takes everything along */
                File.WriteAllText(rules + "/moving.xml", Head + "<data-extraction-rules>\n  <cloud-backup>\n"
                    + string.Concat(new[] { "root", "file", "database", "sharedpref", "external" }.Select(where => $"    <exclude domain=\"{where}\" path=\".\" />\n"))
                    + "  </cloud-backup>\n</data-extraction-rules>\n");
                /* and before it */
                File.WriteAllText(rules + "/moving_before.xml", Head + "<full-backup-content>\n  <include domain=\"external\" path=\".\" requireFlags=\"deviceToDeviceTransfer\" />\n</full-backup-content>\n");

                /* Google's shop library brings a part that sends Google a log of how the library did, and with it the leave
                   to use the network. The app promises neither, so a family's build has neither: with nothing to send it, the
                   library drops its log, and buying goes through the Play app, which has a network of its own. Only the
                   release build: Unity's debugger wants the network in the others. */
                string release = path + "/../launcher/src/release";
                Directory.CreateDirectory(release);
                const string Sender = "com.google.android.datatransport.runtime.";
                File.WriteAllText(release + "/AndroidManifest.xml", Head
                    + "<manifest xmlns:android=\"http://schemas.android.com/apk/res/android\" xmlns:tools=\"http://schemas.android.com/tools\">\n"
                    + string.Concat(new[] { "INTERNET", "ACCESS_NETWORK_STATE" }.Select(leave => $"  <uses-permission android:name=\"android.permission.{leave}\" tools:node=\"remove\" />\n"))
                    + "  <application>\n"
                    + $"    <service android:name=\"{Sender}backends.TransportBackendDiscovery\" tools:node=\"remove\" />\n"
                    + $"    <service android:name=\"{Sender}scheduling.jobscheduling.JobInfoSchedulerService\" tools:node=\"remove\" />\n"
                    + $"    <receiver android:name=\"{Sender}scheduling.jobscheduling.AlarmManagerSchedulerBroadcastReceiver\" tools:node=\"remove\" />\n"
                    + "  </application>\n</manifest>\n");
            }
        }

        /* Google Play's shop (Shop.java): the library that talks to the Play app on the phone, and nothing else. It brings
           a newer Kotlin than Unity's own pieces were made with; the Kotlin list (bom) puts every part of it at one age. */
        sealed class Billing : UnityEditor.Android.IPostGenerateGradleAndroidProject
        {
            public int callbackOrder => 2;
            public void OnPostGenerateGradleAndroidProject(string path)
            {
                Add(path + "/build.gradle", "implementation 'com.android.billingclient:billing:9.2.1'");
                foreach (var file in new[] { path + "/build.gradle", path + "/../launcher/build.gradle" })
                    Add(file, "implementation platform('org.jetbrains.kotlin:kotlin-bom:1.8.22')");
            }

            /* Unity keeps the last build's files: each line goes in once */
            static void Add(string file, string line)
            {
                string text = File.ReadAllText(file);
                if (text.Contains(line)) return;
                int at = text.IndexOf("dependencies {", System.StringComparison.Ordinal) + "dependencies {".Length;
                File.WriteAllText(file, text.Insert(at, "\n    " + line));
            }
        }

        /* An Android phone's first moment is its own: the icon on a colour, then that colour until the app draws. Unity
           makes that colour black. It is the page's own here, by day and by night as the phone is. */
        sealed class First : UnityEditor.Android.IPostGenerateGradleAndroidProject
        {
            public int callbackOrder => 1;
            public void OnPostGenerateGradleAndroidProject(string path)
            {
                string values = path + "/src/main/res/values";
                foreach (var (folder, hex) in new[] { (values, PaperHex), (values + "-night", NightHex) })
                {
                    Directory.CreateDirectory(folder);
                    File.WriteAllText(folder + "/first.xml", $"<?xml version=\"1.0\" encoding=\"utf-8\"?>\n<resources>\n  <color name=\"firstMoment\">#{hex.ToUpper()}</color>\n</resources>\n");
                }
                foreach (var file in Directory.GetFiles(path + "/src/main/res", "styles.xml", SearchOption.AllDirectories))
                {
                    string text = File.ReadAllText(file);
                    File.WriteAllText(file, text.Replace("<item name=\"android:windowBackground\">@android:color/black</item>", "<item name=\"android:windowBackground\">@color/firstMoment</item>")
                        .Replace("@color/staticSplashScreenBackgroundColor", "@color/firstMoment")
                        .Replace("@color/windowSplashScreenAnimatedIconColor", "@drawable/first_cube"));
                }
                /* on that colour, the cube: the icon's front, which fits the circle the phone shows it in */
                foreach (var (folder, name) in new[] { ("drawable-xxxhdpi", "AndroidFront"), ("drawable-night-xxxhdpi", "AndroidFrontNight") })
                {
                    Directory.CreateDirectory($"{path}/src/main/res/{folder}");
                    File.Copy($"Assets/Icon/{name}.png", $"{path}/src/main/res/{folder}/first_cube.png", true);
                }
                /* and the icon's one-colour form, for a phone that colours its icons itself: Unity has no place for it */
                string launcher = path + "/../launcher/src/main/res";
                /* under the icon, the app's name in the phone's language: each has its own (app.name) */
                foreach (var file in Directory.GetFiles(Kept + "/Text", "*.txt"))
                {
                    string language = Path.GetFileNameWithoutExtension(file), name = Line(file, "app.name");
                    if (language == "en" || name == null) continue;
                    string folder = $"{launcher}/values-{(language.Contains("-") ? "b+" + language.Replace('-', '+') : language)}";
                    Directory.CreateDirectory(folder);
                    File.WriteAllText(folder + "/strings.xml", $"<?xml version=\"1.0\" encoding=\"utf-8\"?>\n<resources>\n  <string name=\"app_name\">{System.Security.SecurityElement.Escape(name).Replace("'", "\\'")}</string>\n</resources>\n");
                }
                File.Copy("Assets/Icon/AndroidOneColour.png", launcher + "/mipmap-xxxhdpi/ic_launcher_one_colour.png", true);
                foreach (var file in Directory.GetFiles(launcher + "/mipmap-anydpi-v26", "*.xml"))
                {
                    string text = File.ReadAllText(file);
                    if (!text.Contains("<monochrome")) File.WriteAllText(file, text.Replace("</adaptive-icon>", "    <monochrome android:drawable=\"@mipmap/ic_launcher_one_colour\"/>\n</adaptive-icon>"));
                }
            }
        }
#endif

        public static void BuildSimulator() => BuildIos(iOSSdkVersion.SimulatorSDK, "../build/ios-simulator", BuildOptions.Development);
        public static void BuildIphone() => BuildIos(iOSSdkVersion.DeviceSDK, "../build/ios", BuildOptions.None);
        /* for a phone in the hand: a development build, where "Unlock (test)" opens the paid lessons */
        public static void BuildIphoneTest() => BuildIos(iOSSdkVersion.DeviceSDK, "../build/ios-test", BuildOptions.Development);

        static void BuildIos(iOSSdkVersion sdk, string folder, BuildOptions options)
        {
            All();
            PlayerSettings.iOS.sdkVersion = sdk;
            PlayerSettings.iOS.simulatorSdkArchitecture = AppleMobileArchitectureSimulator.ARM64;
            /* the engine turns with the device wherever Info.plist lets it, which on a phone is nowhere (Smooth) */
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = PlayerSettings.allowedAutorotateToPortraitUpsideDown = true;
            PlayerSettings.allowedAutorotateToLandscapeLeft = PlayerSettings.allowedAutorotateToLandscapeRight = true;
            Build(BuildTarget.iOS, folder, options);
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK;
        }

        public static void BuildAndroid()
        {
            All();
            EditorUserBuildSettings.buildAppBundle = false;
            Build(BuildTarget.Android, "../build/cubewise.apk", BuildOptions.Development);
        }

        /* As a family gets it, the way Google Play wants it (scripts/android.sh). Signed with the upload key the
           script hands over, which is never written into the project; without one it's signed for trying only. */
        public static void BuildAndroidRelease()
        {
            All();
            string key = System.Environment.GetEnvironmentVariable("CUBEWISE_KEYSTORE");
            bool signed = !string.IsNullOrEmpty(key);
            PlayerSettings.Android.useCustomKeystore = signed;
            if (signed)
            {
                PlayerSettings.Android.keystoreName = key;
                PlayerSettings.Android.keyaliasName = System.Environment.GetEnvironmentVariable("CUBEWISE_KEY_NAME");
                PlayerSettings.Android.keystorePass = PlayerSettings.Android.keyaliasPass = System.Environment.GetEnvironmentVariable("CUBEWISE_KEY_WORD");
            }
            EditorUserBuildSettings.buildAppBundle = true;
#if UNITY_ANDROID
            /* the names inside the engine, so that a crash in Google's console can be read */
            UnityEditor.Android.UserBuildSettings.DebugSymbols.level = Unity.Android.Types.DebugSymbolLevel.SymbolTable;
            UnityEditor.Android.UserBuildSettings.DebugSymbols.format = Unity.Android.Types.DebugSymbolFormat.IncludeInBundle;
#endif
            Build(BuildTarget.Android, "../build/release/daisycube.aab", BuildOptions.None);
            EditorUserBuildSettings.buildAppBundle = false;
            PlayerSettings.Android.useCustomKeystore = false;
            PlayerSettings.Android.keystoreName = PlayerSettings.Android.keyaliasName = "";
            AssetDatabase.SaveAssets();
        }

        static void Build(BuildTarget target, string path, BuildOptions options)
        {
            Directory.CreateDirectory("../build");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { Scene }, locationPathName = path, target = target, options = options });
            Debug.Log($"[Cubewise] {target}: {report.summary.result}, {report.summary.totalErrors} errors, {report.summary.totalSize / 1048576} MB, {report.summary.totalTime.TotalSeconds:0} s");
            if (report.summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);
        }
    }
}
