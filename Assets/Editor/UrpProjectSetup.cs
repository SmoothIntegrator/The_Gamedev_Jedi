using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GameDevJedi2.Editor
{
    [InitializeOnLoad]
    public static class UrpProjectSetup
    {
        private const string SetupKey = "GameDevJedi2.URP.SetupComplete";
        private const string RootFolder = "Assets/Settings";
        private const string RenderingFolder = RootFolder + "/Rendering";
        private const string RendererAssetPath = RenderingFolder + "/ForwardRenderer.asset";
        private const string PipelineAssetPath = RenderingFolder + "/UniversalRenderPipelineAsset.asset";

        static UrpProjectSetup()
        {
            EditorApplication.delayCall += EnsureConfigured;
        }

        [MenuItem("Tools/Rendering/Configure URP For Project")]
        public static void ForceConfigure()
        {
            EditorPrefs.DeleteKey(SetupKey);
            EnsureConfigured();
        }

        private static void EnsureConfigured()
        {
            if (EditorPrefs.GetBool(SetupKey, false))
            {
                return;
            }

            EnsureFolders();

            var rendererData = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererAssetPath);
            if (rendererData == null)
            {
                rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(rendererData, RendererAssetPath);
            }

            var pipelineAsset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelineAssetPath);
            if (pipelineAsset == null)
            {
                pipelineAsset = ScriptableObject.CreateInstance<UniversalRenderPipelineAsset>();
                var serialized = new SerializedObject(pipelineAsset);
                var rendererList = serialized.FindProperty("m_RendererDataList");
                rendererList.arraySize = Mathf.Max(rendererList.arraySize, 1);
                rendererList.GetArrayElementAtIndex(0).objectReferenceValue = rendererData;
                serialized.FindProperty("m_DefaultRendererIndex").intValue = 0;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                AssetDatabase.CreateAsset(pipelineAsset, PipelineAssetPath);
            }

            GraphicsSettings.defaultRenderPipeline = pipelineAsset;
            AssignPipelineToAllQualityLevels(pipelineAsset);

            AssetDatabase.SaveAssets();
            EditorPrefs.SetBool(SetupKey, true);

            // Best-effort material upgrade. Third-party and sample assets may still need manual fixes.
            EditorApplication.delayCall += UpgradeMaterials;

            Debug.Log("URP configured for this project. Assets created under Assets/Settings/Rendering.");
        }

        private static void EnsureFolders()
        {
            if (!AssetDatabase.IsValidFolder(RootFolder))
            {
                AssetDatabase.CreateFolder("Assets", "Settings");
            }

            if (!AssetDatabase.IsValidFolder(RenderingFolder))
            {
                AssetDatabase.CreateFolder(RootFolder, "Rendering");
            }
        }

        private static void AssignPipelineToAllQualityLevels(RenderPipelineAsset pipelineAsset)
        {
            var method = typeof(QualitySettings).GetMethod(
                "SetRenderPipelineAssetAt",
                BindingFlags.Public | BindingFlags.Static,
                null,
                new[] { typeof(int), typeof(RenderPipelineAsset) },
                null);

            if (method != null)
            {
                for (var i = 0; i < QualitySettings.names.Length; i++)
                {
                    method.Invoke(null, new object[] { i, pipelineAsset });
                }

                return;
            }

            QualitySettings.renderPipeline = pipelineAsset;
        }

        private static void UpgradeMaterials()
        {
            EditorApplication.ExecuteMenuItem("Edit/Render Pipeline/Universal Render Pipeline/Upgrade Project Materials to UniversalRP Materials");
        }
    }
}
