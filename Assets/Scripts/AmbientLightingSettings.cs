using UnityEngine;
using UnityEngine.Rendering;

[ExecuteAlways]
public class AmbientLightingSettings : MonoBehaviour
{
    private void OnEnable()
    {
        Apply();
    }

    private void OnValidate()
    {
        Apply();
    }

    private static void Apply()
    {
        RenderSettings.ambientMode = AmbientMode.Flat;
                RenderSettings.ambientLight = new Color(0.35f, 0.28f, 0.18f);
    }
}
