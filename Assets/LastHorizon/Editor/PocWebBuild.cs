using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace LastHorizon {
    public static class PocWebBuild {
        [MenuItem("Last Horizon/Build Web PWA")]
        public static void Build() {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL)) {
                EditorUtility.DisplayDialog("Web Build Support required", "Install Web Build Support for this Unity version using Unity Hub.", "OK");
                return;
            }
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL) {
                EditorUtility.DisplayDialog("Switch to Web first", "In File > Build Profiles, select Web and switch platform. Then run this command again.", "OK");
                return;
            }
            PocSetup.Prepare();
            PlayerSettings.WebGL.template = "APPLICATION:PWA";
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.defaultWebScreenWidth = 1280;
            PlayerSettings.defaultWebScreenHeight = 720;
            AssetDatabase.SaveAssets();
            const string output = "Builds/Web";
            Directory.CreateDirectory(output);
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes = new[] {"Assets/LastHorizon/Scenes/CoastalHighway.unity"},
                locationPathName = output,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded) {
                Debug.LogError("Web build did not succeed. Nothing was published.");
                return;
            }
            Debug.Log("Web PWA built locally in Builds/Web. Publish the complete output to the play/ folder only after a successful build.");
        }
    }
}
