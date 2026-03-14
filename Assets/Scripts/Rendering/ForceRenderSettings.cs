using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class ForceRenderSettings
{
    private static bool _hooked;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void ApplyRuntime()
    {
        EnsureHooked();
        ApplyForSceneName(SceneManager.GetActiveScene().name);
    }

#if UNITY_EDITOR
    [UnityEditor.InitializeOnLoadMethod]
    private static void ApplyInEditor()
    {
        if (!UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode)
        {
            // In edit mode, avoid forcing settings globally; apply only for scenes we explicitly target.
            ApplyForSceneName(SceneManager.GetActiveScene().name);
        }
    }
#endif

    private static void EnsureHooked()
    {
        if (_hooked)
        {
            return;
        }

        _hooked = true;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Important: use the scene parameter here. During transitions, GetActiveScene()
        // can briefly report the previous scene, causing us to re-apply the wrong overrides.
        ApplyForSceneName(scene.name);
    }

    private static void ApplyForSceneName(string sceneName)
    {
        // Only override the scenes that need it.
        if (sceneName == "Level 1")
        {
            ApplyLevel1ReadabilityFloor();
            return;
        }

        // Ensure Level 2 stays dark even when coming from a brighter scene.
        if (sceneName == "Level 2")
        {
            ApplyLevel2DarkDefaults();
        }
    }

    private static void ApplyLevel1ReadabilityFloor()
    {
        RenderSettings.ambientMode = AmbientMode.Flat;

        // A tiny ambient floor prevents pitch-black patches while staying moody.
        RenderSettings.ambientLight = new Color(0.02f, 0.02f, 0.02f, 1f);
        RenderSettings.ambientIntensity = 1f;

        // Allow a little reflection so materials don't go dead-black outside direct light.
        RenderSettings.reflectionIntensity = 0.18f;

        RenderSettings.fog = false;
    }

    private static void ApplyLevel2DarkDefaults()
    {
        // Mirrors the authored RenderSettings in Assets/Scenes/Level 2.unity.
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = Color.black;
        RenderSettings.ambientIntensity = 0f;
        RenderSettings.reflectionIntensity = 0f;
        RenderSettings.skybox = null;
        RenderSettings.fog = false;
    }
}
