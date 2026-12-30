using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace LastHorizon {
    public static class PocSetup {
        const string ScenePath = "Assets/LastHorizon/Scenes/CoastalHighway.unity";
        const string SettingsDir = "Assets/LastHorizon/Rendering";

        [MenuItem("Last Horizon/Prepare PoC")]
        public static void Prepare() {
            Directory.CreateDirectory(SettingsDir);
            Directory.CreateDirectory("Assets/LastHorizon/Scenes");
            AssetDatabase.Refresh();
            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(SettingsDir + "/MobileRenderer.asset");
            if (!renderer) {
                renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(renderer, SettingsDir + "/MobileRenderer.asset");
            }
            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(SettingsDir + "/MobileURP.asset");
            if (!pipeline) {
                pipeline = ScriptableObject.CreateInstance<UniversalRenderPipelineAsset>();
                AssetDatabase.CreateAsset(pipeline, SettingsDir + "/MobileURP.asset");
            }
            var so = new SerializedObject(pipeline);
            var list = so.FindProperty("m_RendererDataList");
            if (list == null) throw new System.InvalidOperationException("URP renderer setting not found.");
            list.arraySize = 1;
            list.GetArrayElementAtIndex(0).objectReferenceValue = renderer;
            so.FindProperty("m_DefaultRendererIndex").intValue = 0;
            so.ApplyModifiedPropertiesWithoutUndo();
            pipeline.renderScale = 0.85f;
            pipeline.msaaSampleCount = 2;
            pipeline.shadowDistance = 65;
            GraphicsSettings.defaultRenderPipeline = pipeline;
            QualitySettings.renderPipeline = pipeline;
            EditorUtility.SetDirty(pipeline);
            // Never overwrite a previously customized scene.
            if (!File.Exists(ScenePath)) {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var world = new GameObject("Coastal Highway").AddComponent<PocWorld>();
                world.litShader = Shader.Find("Universal Render Pipeline/Lit");
                EditorSceneManager.SaveScene(scene, ScenePath);
            } else {
                var scene = EditorSceneManager.OpenScene(ScenePath);
                var world = Object.FindFirstObjectByType<PocWorld>();
                if (!world) world = new GameObject("Coastal Highway").AddComponent<PocWorld>();
                if (!world.litShader) {
                    world.litShader = Shader.Find("Universal Render Pipeline/Lit");
                    EditorUtility.SetDirty(world);
                    EditorSceneManager.MarkSceneDirty(scene);
                    EditorSceneManager.SaveScene(scene);
                }
            }
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            PlayerSettings.productName = "The Last Horizon";
            PlayerSettings.companyName = "Last Horizon";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "com.lasthorizon.racing");
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.iOS, "com.lasthorizon.racing");
            AssetDatabase.SaveAssets();
            Debug.Log("PoC scene prepared. Use Play or Build Profiles for a device build.");
        }
    }
}
