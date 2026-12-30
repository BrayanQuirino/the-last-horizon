using UnityEditor;
using UnityEngine;

namespace LastHorizon {
    public static class CloudBuildHooks {
        // Unity Build Automation: Advanced settings > Pre-export method.
        // No tests are run. The exported Web player is intended for manual device review.
        public static void PreExport() {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
                throw new System.InvalidOperationException("Configure the Unity Cloud target for WebGL.");
            PocSetup.Prepare();
            PlayerSettings.WebGL.template = "APPLICATION:PWA";
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.defaultWebScreenWidth = 1280;
            PlayerSettings.defaultWebScreenHeight = 720;
            AssetDatabase.SaveAssets();
            Debug.Log("Cloud Web PWA settings prepared.");
        }
    }
}
