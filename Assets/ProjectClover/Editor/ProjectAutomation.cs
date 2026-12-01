using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ProjectClover.Editor
{
    public static class ProjectAutomation
    {
        public const string EditorVersion = "6000.6.11f1";
        public const string StartupScene = "Assets/Scenes/CloverVillage.unity";

        // Explicit one-time setup; ordinary validation never changes project settings.
        public static void Configure()
        {
            PlayerSettings.companyName = "Project Clover";
            PlayerSettings.productName = "Project Clover";
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, "com.cwsnodgras21.projectclover");
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.iOS, ScriptingImplementation.IL2CPP);
            PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneOnly;
            PlayerSettings.iOS.buildNumber = "1";
            EditorSettings.serializationMode = SerializationMode.ForceText;
            VersionControlSettings.mode = "Visible Meta Files";
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(StartupScene, true) };
            AssetDatabase.SaveAssets();
            ValidateCompilation();
        }

        public static void ValidateCompilation()
        {
            if (Application.unityVersion != EditorVersion)
                throw new InvalidOperationException($"Use Unity {EditorVersion}; found {Application.unityVersion}.");
            if (EditorUtility.scriptCompilationFailed)
                throw new InvalidOperationException("Unity script compilation failed.");
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).ToArray();
            if (scenes.Length == 0 || scenes.Any(s => !File.Exists(s.path)))
                throw new InvalidOperationException("Build scenes must exist and include at least one enabled scene.");
            Debug.Log("CLOVER_COMPILATION_OK");
        }

        public static void ExportIOS()
        {
            ValidateCompilation();
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.iOS)
                throw new InvalidOperationException("Start Unity with -buildTarget iOS.");
            var output = Environment.GetEnvironmentVariable("CLOVER_IOS_OUTPUT");
            if (string.IsNullOrWhiteSpace(output)) output = "Builds/iOS";
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                locationPathName = output,
                target = BuildTarget.iOS,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException($"iOS export failed: {report.summary.result}, {report.summary.totalErrors} errors.");
            Debug.Log("CLOVER_IOS_EXPORT_OK");
        }

        public static void BuildWeb()
        {
            ValidateCompilation();
            var output = Path.GetFullPath("Builds/Web");
            if (Directory.Exists(output))
                throw new InvalidOperationException("Move Builds/Web before starting a fresh build.");
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = false;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                locationPathName = output,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException($"Web build failed: {report.summary.result}, {report.summary.totalErrors} errors.");
            File.Copy("deploy/web/vercel.json", Path.Combine(output, "vercel.json"), true);
            Debug.Log("CLOVER_WEB_BUILD_OK");
        }
    }
}
