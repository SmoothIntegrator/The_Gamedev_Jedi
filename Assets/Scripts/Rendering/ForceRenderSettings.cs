using UnityEngine;
using UnityEngine.Rendering;

public static class ForceRenderSettings
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void ApplyRuntime()
    {
        Apply();
    }

#if UNITY_EDITOR
    [UnityEditor.InitializeOnLoadMethod]
    private static void ApplyInEditor()
    {
        if (!UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Apply();
        }
    }
#endif

    private static void Apply()
    {
        // Keep whatever skybox the scene/URP has (if any). Forcing null removes reflection contribution that helps readability.
        RenderSettings.ambientMode = AmbientMode.Flat;

        // A tiny ambient floor prevents pitch-black patches while staying moody.
        RenderSettings.ambientLight = new Color(0.02f, 0.02f, 0.02f, 1f);
        RenderSettings.ambientIntensity = 1f;

        // Allow a little reflection so materials don't go dead-black outside direct light.
        RenderSettings.reflectionIntensity = 0.18f;

        RenderSettings.fog = false;
    }
}
