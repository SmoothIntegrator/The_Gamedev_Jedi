using UnityEngine;

public class TorchPickup : MonoBehaviour
{
    [Header("Hold Pose")]
    public Vector3 heldLocalPosition = new Vector3(0.35f, -0.25f, 0.65f);
    public Vector3 heldLocalEuler = new Vector3(0f, 0f, 0f);
    public Vector3 heldLocalScale = Vector3.one;

    [Header("View Damping")]
    [Tooltip("How much of the camera pitch the torch should follow. 1 = fully follows, 0 = stabilized.")]
    [Range(0f, 1f)] public float pitchFollow = 0.25f;
    [Tooltip("Smoothing time for pitch stabilization.")]
    public float pitchDampTime = 0.08f;

    [Header("Pickup Behaviour")]
    public bool disableCollidersOnPickup = true;
    public bool makeRigidbodyKinematicOnPickup = true;

    private bool _isHeld;
    private Transform _pitchSource;
    private float _pitchVelocity;
    private float _counterPitch;

    public bool IsHeld => _isHeld;

    private void LateUpdate()
    {
        if (!_isHeld)
        {
            return;
        }

        // Keep pose stable and apply pitch damping after camera updates.
        transform.localPosition = heldLocalPosition;
        transform.localScale = heldLocalScale;

        Transform source = _pitchSource != null ? _pitchSource : transform.parent;
        if (source == null)
        {
            return;
        }

        float camPitch = NormalizeAngle(source.localEulerAngles.x);

        // If pitchFollow is 1, targetCounter is 0 (fully follows camera). If 0, we fully counteract pitch.
        float targetCounter = -camPitch * (1f - pitchFollow);
        _counterPitch = Mathf.SmoothDampAngle(_counterPitch, targetCounter, ref _pitchVelocity, Mathf.Max(0.001f, pitchDampTime));

        Vector3 euler = heldLocalEuler;
        euler.x += _counterPitch;
        transform.localRotation = Quaternion.Euler(euler);
    }

    public void PickUp(Transform socket)
    {
        if (_isHeld)
        {
            return;
        }

        if (socket == null)
        {
            Camera cam = Camera.main;
            socket = cam != null ? cam.transform : null;
        }

        if (socket == null)
        {
            return;
        }

        // Prefer the camera that owns this socket as pitch source (fallback to Camera.main).
        Camera socketCamera = socket.GetComponentInParent<Camera>();
        if (socketCamera == null)
        {
            socketCamera = Camera.main;
        }
        _pitchSource = socketCamera != null ? socketCamera.transform : socket;

        transform.SetParent(socket, false);
        transform.localPosition = heldLocalPosition;
        transform.localRotation = Quaternion.Euler(heldLocalEuler);
        transform.localScale = heldLocalScale;

        if (makeRigidbodyKinematicOnPickup)
        {
            Rigidbody rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.velocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.isKinematic = true;
                rb.detectCollisions = false;
            }
        }

        if (disableCollidersOnPickup)
        {
            Collider[] colliders = GetComponentsInChildren<Collider>(true);
            for (int i = 0; i < colliders.Length; i++)
            {
                colliders[i].enabled = false;
            }
        }

        _isHeld = true;
    }

    public void PutAway()
    {
        if (!_isHeld)
        {
            return;
        }

        // Detach so it does not stay under the camera when we disable it for inventory.
        transform.SetParent(null, true);
        _isHeld = false;
        _pitchVelocity = 0f;
        _counterPitch = 0f;
    }

    private static float NormalizeAngle(float degrees)
    {
        // Converts 0..360 into -180..180 for stable smoothing.
        return Mathf.Repeat(degrees + 180f, 360f) - 180f;
    }
}
