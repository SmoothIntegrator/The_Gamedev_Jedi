using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public float interactRange = 3f;
    
    public Vector3 inspectionRotationOffset = new Vector3(90f, 0f, 0f);
    
    public DialogueManager dialogueManager;
public Transform holdPosition;

    private GameObject heldObject;
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private Vector3 originalScale;
    private Transform originalParent;
    
    private bool hasHeardBrutus;
private Camera _camera;

    private void Awake()
    {
        _camera = GetComponent<Camera>();
    }

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.E))
        {
            return;
        }

        if (heldObject == null)
        {
            Ray ray = _camera != null
                ? _camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f))
                : new Ray(transform.position, transform.forward);

            if (Physics.Raycast(ray, out RaycastHit hit, interactRange))
            {
                if (hit.collider != null && hit.collider.CompareTag("Interactable"))
                {
                    heldObject = hit.collider.gameObject;
                    originalParent = heldObject.transform.parent;
                    originalPosition = heldObject.transform.position;
                    originalRotation = heldObject.transform.rotation;
                    originalScale = heldObject.transform.localScale;

                    if (holdPosition != null)
                    {
                        heldObject.transform.SetParent(holdPosition);
                        heldObject.transform.localPosition = Vector3.zero;
                        

                    if (!hasHeardBrutus && dialogueManager != null)
                    {
                        dialogueManager.ShowDialogue(
                            "BRUTUS",
                            "Welcome to your trial, Jay Cee. I am Brutus, your guide through the dark. You are entombed within these walls, and no amount of force will grant you passage. You must conquer the room with your intellect. Heed my warning: meaning is born at the center and flows to the edge. There is a painting to the right of the door. I have always found it... rather interesting. Take a moment to look at it before we leave.",
                            15f);
                        hasHeardBrutus = true;
                    }
heldObject.transform.localRotation = Quaternion.Euler(inspectionRotationOffset);
                    }
                }
                else if (hit.collider != null && hit.collider.CompareTag("PasswordDoor") && Input.GetKeyDown(KeyCode.E))
                {
                    DoorLock doorLock = hit.collider.GetComponent<DoorLock>();
                    if (doorLock != null)
                    {
                        doorLock.OpenDoorUI();
                    }
                }
            }
        }
        else
        {
            heldObject.transform.SetParent(originalParent);
            heldObject.transform.position = originalPosition;
            heldObject.transform.rotation = originalRotation;
            heldObject.transform.localScale = originalScale;
            heldObject = null;
        }
    }
}





