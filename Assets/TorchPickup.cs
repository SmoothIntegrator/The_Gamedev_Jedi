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
    private Transform _socket;
    private Transform _pitchSource;
    private float _pitchVelocity;
    private float _counterPitch;

    public bool IsHeld => _isHeld;

    private void LateUpdate()
    {
        if (!_isHeld || _socket == null)
        {
            return;
        }

        Transform source = _pitchSource != null ? _pitchSource : _socket;
        float camPitch = NormalizeAngle(source.localEulerAngles.x);

        float targetCounter = -camPitch * (1f - pitchFollow);
        _counterPitch = Mathf.SmoothDampAngle(_counterPitch, targetCounter, ref _pitchVelocity, Mathf.Max(0.001f, pitchDampTime));

        Vector3 euler = heldLocalEuler;
        euler.x += _counterPitch;

        // Follow the socket in world space without parenting.
        transform.position = _socket.TransformPoint(heldLocalPosition);
        transform.rotation = _socket.rotation * Quaternion.Euler(euler);
        transform.localScale = heldLocalScale;
    }

    // Can be called repeatedly (e.g. after loading a new scene) to follow a new socket.
    public void PickUp(Transform socket)
    {
        if (socket == null)
        {
            Camera cam = Camera.main;
            socket = cam != null ? cam.transform : null;
        }

        if (socket == null)
        {
            return;
        }

        _socket = socket;

        Camera socketCamera = socket.GetComponentInParent<Camera>();
        if (socketCamera == null)
        {
            socketCamera = Camera.main;
        }
        _pitchSource = socketCamera != null ? socketCamera.transform : socket;

        // Ensure the torch itself is not parented to the player so it can survive scene loads safely.
        if (transform.parent != null)
        {
            transform.SetParent(null, true);
        }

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
        gameObject.SetActive(true);
    }

    public void PutAway()
    {
        _isHeld = false;
        _socket = null;
        _pitchVelocity = 0f;
        _counterPitch = 0f;
    }

    private static float NormalizeAngle(float degrees)
    {
        return Mathf.Repeat(degrees + 180f, 360f) - 180f;
    }
}
