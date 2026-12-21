using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace SirIsaac.EditorTools
{
    /// <summary>
    /// Builds the game for the browser (WebGL) into Builds/WebGL.
    /// Run it from the menu "Sir Isaac/Build WebGL" or in batchmode with
    /// -executeMethod SirIsaac.EditorTools.WebGLBuild.Build (see Tools/build_webgl.sh).
    /// </summary>
    public static class WebGLBuild
    {
        /// <summary>Output folder, relative to the project root. Builds/ is git-ignored.</summary>
        public const string OutputDir = "Builds/WebGL";

        /// <summary>Custom page template in Assets/WebGLTemplates/SirIsaac.</summary>
        public const string Template = "PROJECT:SirIsaac";

        /// <summary>Initial WebGL heap in MB. The art and audio live in Resources (about 107 MB on disk).</summary>
        public const int InitialMemoryMb = 256;

        [MenuItem("Sir Isaac/Build WebGL", priority = 100)]
        public static void BuildFromMenu()
        {
            var ok = BuildPlayer();
            EditorUtility.DisplayDialog("Build WebGL", ok ? "Build listo en " + OutputDir : "El build falló. Revisa la Console.", "OK");
        }

        /// <summary>Batchmode entry point. Exits with code 0 on success and 1 on failure.</summary>
        public static void Build()
        {
            var ok = false;
            try
            {
                ok = BuildPlayer();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }

        static bool BuildPlayer()
        {
            ApplySettings();

            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            if (scenes.Length == 0)
            {
                Debug.LogError("[WebGLBuild] No enabled scenes in Build Settings.");
                return false;
            }

            var projectRoot = Path.GetDirectoryName(Application.dataPath);
            var output = Path.Combine(projectRoot, OutputDir);
            if (Directory.Exists(output)) Directory.Delete(output, true);
            Directory.CreateDirectory(output);

            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = output,
                targetGroup = BuildTargetGroup.WebGL,
                target = BuildTarget.WebGL,
                options = BuildOptions.None,
            };
            var report = BuildPipeline.BuildPlayer(options);
            var summary = report.summary;
            Debug.Log("[WebGLBuild] " + summary.result + " in " + summary.totalTime + ", "
                + (summary.totalSize / (1024 * 1024)) + " MB, " + summary.totalErrors + " error(s), output: " + output);
            return summary.result == BuildResult.Succeeded;
        }

        /// <summary>
        /// WebGL settings that work on a plain static host such as Vercel:
        /// Gzip with the JavaScript decompression fallback, so the compressed files
        /// are named .unityweb and the browser does not need Content-Encoding headers.
        /// </summary>
        public static void ApplySettings()
        {
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.WebGL.template = Template;
            PlayerSettings.WebGL.initialMemorySize = InitialMemoryMb;
            PlayerSettings.WebGL.memoryGrowthMode = WebGLMemoryGrowthMode.Geometric;
            PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
            PlayerSettings.WebGL.threadsSupport = false;
            PlayerSettings.WebGL.dataCaching = true;
            PlayerSettings.stripEngineCode = true;
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, ManagedStrippingLevel.Medium);
            PlayerSettings.defaultWebScreenWidth = 1152;
            PlayerSettings.defaultWebScreenHeight = 648;
            PlayerSettings.runInBackground = true;
            PlayerSettings.SetStackTraceLogType(LogType.Log, StackTraceLogType.None);
            PlayerSettings.SetStackTraceLogType(LogType.Warning, StackTraceLogType.None);
        }
    }
}
