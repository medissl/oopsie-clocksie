using System;
using System.IO;
using System.Reflection;
using OopsieClocksie;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.Recorder;
using UnityEditor.Recorder.Encoder;
using UnityEditor.Recorder.Input;
using UnityEngine;

public static class ClocksieRelease
{
    public const string Version = "1.0.0";
    static RecorderController recorder;
    static RecorderControllerSettings recorderSettings;

    static string[] Scenes()
    {
        var scenes = new string[ClockChapter.Count];
        for (int i = 0; i < scenes.Length; i++) scenes[i] = "Assets/Scenes/" + ClockChapter.SceneName(i + 1) + ".unity";
        return scenes;
    }

    [MenuItem("Oopsie Clocksie/Release/Configure")]
    public static void Configure()
    {
        PlayerSettings.productName = "Oopsie Clocksie";
        // Keep the existing PlayerPrefs identity when moving from the prototype to release.
        PlayerSettings.companyName = "Oopsie Clocksie";
        PlayerSettings.bundleVersion = Version;
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.defaultIsNativeResolution = false;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.defaultWebScreenWidth = 960;
        PlayerSettings.defaultWebScreenHeight = 540;
        PlayerSettings.WebGL.template = "PROJECT:Clocksie";
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.dataCaching = true;
        PlayerSettings.WebGL.initialMemorySize = 128;
        PlayerSettings.WebGL.maximumMemorySize = 1024;
        PlayerSettings.stripEngineCode = true;
        PlayerSettings.SetManagedStrippingLevel(UnityEditor.Build.NamedBuildTarget.WebGL, ManagedStrippingLevel.Low);
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
        const string iconPath = "Assets/Release/Brand/app-icon.png";
        if (File.Exists(iconPath))
        {
            AssetDatabase.ImportAsset(iconPath);
            var importer = (TextureImporter)AssetImporter.GetAtPath(iconPath);
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(iconPath);
            var sizes = PlayerSettings.GetIconSizes(UnityEditor.Build.NamedBuildTarget.Unknown, IconKind.Any);
            PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown, Array.ConvertAll(sizes, _ => icon), IconKind.Any);
        }
        var entries = Array.ConvertAll(Scenes(), s => new EditorBuildSettingsScene(s, true));
        EditorBuildSettings.scenes = entries;
        EditorUserBuildSettings.development = false;
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Oopsie Clocksie/Release/Build Windows")]
    public static void BuildWindows() => Build(BuildTarget.StandaloneWindows64, "Builds/Release/Windows/OopsieClocksie.exe", "windows");

    [MenuItem("Oopsie Clocksie/Release/Build Browser")]
    public static void BuildBrowser()
    {
        // The MP4 has one source in Git; copy it into the HTML bundle at build time.
        File.Copy("Publishing/Media/oopsie-clocksie-trailer.mp4", "Assets/WebGLTemplates/Clocksie/trailer.mp4", true);
        AssetDatabase.Refresh();
        Build(BuildTarget.WebGL, "Builds/Release/WebGL", "webgl");
    }

    static void Build(BuildTarget target, string output, string name)
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play before building.");
        Configure();
        Directory.CreateDirectory("Publishing/Release");
        Directory.CreateDirectory(Path.GetDirectoryName(output));
        File.WriteAllText("Publishing/Release/" + name + "-build.txt", "Building " + Version);
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = Scenes(), locationPathName = output, target = target,
            options = BuildOptions.None
        });
        bool outputExists = File.Exists(target == BuildTarget.WebGL ? Path.Combine(output, "index.html") : output);
        string result = report.summary.result + "\nVersion " + Version + "\nBytes " + report.summary.totalSize + "\nErrors " + report.summary.totalErrors + "\nWarnings " + report.summary.totalWarnings + "\nOutput present " + outputExists;
        File.WriteAllText("Publishing/Release/" + name + "-build.txt", result);
        if (report.summary.result != BuildResult.Succeeded || report.summary.totalErrors != 0 || !outputExists)
            throw new Exception(name + " build failed: " + result);
    }

    public static void StartRecording(string name)
    {
        if (!EditorApplication.isPlaying) throw new InvalidOperationException("Recording needs Play mode.");
        StopRecording();
        Directory.CreateDirectory("Publishing/Raw");
        recorderSettings = ScriptableObject.CreateInstance<RecorderControllerSettings>();
        recorderSettings.SetRecordModeToManual();
        recorderSettings.FrameRate = 30;
        recorderSettings.CapFrameRate = true;
        var movie = ScriptableObject.CreateInstance<MovieRecorderSettings>();
        movie.name = name;
        movie.Enabled = true;
        movie.OutputFile = Path.GetFullPath("Publishing/Raw/" + name);
        movie.ImageInputSettings = new GameViewInputSettings { OutputWidth = 1280, OutputHeight = 720 };
        movie.AudioInputSettings.PreserveAudio = true;
        movie.EncoderSettings = new CoreEncoderSettings
        {
            Codec = CoreEncoderSettings.OutputCodec.MP4,
            EncodingQuality = CoreEncoderSettings.VideoEncodingQuality.High
        };
        recorderSettings.AddRecorderSettings(movie);
        recorder = new RecorderController(recorderSettings);
        recorder.PrepareRecording();
        if (!recorder.StartRecording()) throw new Exception("Recorder did not start.");
    }

    public static void StopRecording()
    {
        recorder?.StopRecording();
        recorder = null;
        if (recorderSettings != null) UnityEngine.Object.DestroyImmediate(recorderSettings);
        recorderSettings = null;
    }

    public static void ExportBrand()
    {
        Directory.CreateDirectory("Publishing/Media");
        var game = UnityEngine.Object.FindFirstObjectByType<ClocksieGame>();
        using (var s = new PixelSurface())
        {
            s.Clear(Color.clear);
            typeof(OpeningSequence).GetMethod("Logo", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(game.Opening, new object[] { s });
            s.Upload();
            File.WriteAllBytes("Publishing/Media/native-logo.png", s.Texture.EncodeToPNG());
            s.Clear(OpeningArt.Night);
            game.Opening.Art.AngryGod(s, new Rect(0, 0, 640, 360), 2, true);
            s.Upload();
            File.WriteAllBytes("Publishing/Media/native-god.png", s.Texture.EncodeToPNG());
        }
        Card("01-card", "YOU HIT SNOOZE.", "TIME HIT BACK.");
        Card("02-card", "FIVE CHAPTERS.", "ONE VERY PETTY GOD.");
        Card("03-card", "FIND A SECRET SHORTCUT.", "REGRET FINDING IT.");
        Card("04-card", "TIME HEALS NOTHING.", "PLAY FREE. TIPS OPTIONAL.");
    }

    static void Card(string name, string headline, string subline)
    {
        using (var s = new PixelSurface())
        {
            s.Clear(OpeningArt.Night);
            s.Rect(42, 80, 556, 2, PixelArt.Gold);
            s.Rect(42, 278, 556, 2, PixelArt.Gold);
            s.Text(headline, 320, 148, 3, OpeningArt.Paper, true);
            s.Text(subline, 320, 201, 2, PixelArt.Gold, true);
            s.Upload();
            File.WriteAllBytes("Publishing/Media/" + name + ".png", s.Texture.EncodeToPNG());
        }
    }
}
