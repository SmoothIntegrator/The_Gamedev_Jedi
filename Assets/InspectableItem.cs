using UnityEngine;

public class InspectableItem : MonoBehaviour
{
    [Header("Display")]
    public string displayName;
    public Texture2D inspectionImage;
    [TextArea(6, 20)] public string readableText;
    [Range(0.2f, 0.95f)] public float imageWidthPercent = 0.7f;
    [Range(0.2f, 0.95f)] public float imageHeightPercent = 0.8f;

    [Header("3D Preview Fallback")]
    public bool use3DPreviewWhenNoImage = true;
    public float inspectDistanceOverride = -1f;
    public float inspectScaleMultiplierOverride = -1f;
    public Vector3 inspectionRotationOffsetOverride = new Vector3(float.NaN, float.NaN, float.NaN);

    public string GetDisplayName()
    {
        return string.IsNullOrWhiteSpace(displayName) ? gameObject.name.Replace('_', ' ') : displayName;
    }

    public bool HasRotationOverride()
    {
        return !float.IsNaN(inspectionRotationOffsetOverride.x)
            && !float.IsNaN(inspectionRotationOffsetOverride.y)
            && !float.IsNaN(inspectionRotationOffsetOverride.z);
    }

    public bool HasReadableText()
    {
        return !string.IsNullOrWhiteSpace(readableText);
    }
}
