using System.Collections;
using UnityEngine;

public class SecretDoor : MonoBehaviour
{
    private bool isOpen = false;
    private bool isAnimating = false;
    public float swingAngle = 90f;
    public float swingSpeed = 2f;

    private Quaternion closedRotation;
    private Quaternion openRotation;

    private void Start()
    {
        // Remember our starting rotations so we can perfectly open and close
        closedRotation = transform.rotation;
        openRotation = Quaternion.Euler(closedRotation.eulerAngles + new Vector3(0f, swingAngle, 0f));
    }

    public void ToggleDoor()
    {
        // Don't interrupt it if it's already swinging
        if (isAnimating) return;

        isOpen = !isOpen;
        StartCoroutine(SwingDoor(isOpen ? openRotation : closedRotation));
    }

    private IEnumerator SwingDoor(Quaternion targetRotation)
    {
        isAnimating = true;
        Quaternion startRotation = transform.rotation;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * swingSpeed;
            transform.rotation = Quaternion.Slerp(startRotation, targetRotation, t);
            yield return null;
        }

        transform.rotation = targetRotation;
        isAnimating = false;
    }
}