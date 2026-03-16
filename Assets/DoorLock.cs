using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class DoorLock : MonoBehaviour
{
    public GameObject doorUI;
    public TMP_InputField passwordInput;
    public MonoBehaviour playerMovementScript;
    public string correctPassword = "RASEAC";
    public string nextSceneName = "Level 2";
    public bool useEndgameTransition = false;
    public EndgameTransition endgameTransition;

    [SerializeField] private Button submitButton;
    [SerializeField] private Button closeButton;

    private void Start()
    {
        if (doorUI != null)
        {
            if (submitButton == null)
            {
                Transform submitTransform = doorUI.transform.Find("Button_Submit");
                if (submitTransform != null)
                {
                    submitButton = submitTransform.GetComponent<Button>();
                }
            }

            if (closeButton == null)
            {
                Transform closeTransform = doorUI.transform.Find("Button_Close");
                if (closeTransform != null)
                {
                    closeButton = closeTransform.GetComponent<Button>();
                }
            }
        }

        if (submitButton != null)
        {
            submitButton.onClick.AddListener(CheckPassword);
        }

        if (closeButton != null)
        {
            closeButton.onClick.AddListener(CloseDoorUI);
        }
    }

    public void OpenDoorUI()
    {
        if (doorUI != null)
        {
            doorUI.SetActive(true);
        }

        if (playerMovementScript != null)
        {
            playerMovementScript.enabled = false;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void CloseDoorUI()
    {
        if (doorUI != null)
        {
            doorUI.SetActive(false);
        }

        if (playerMovementScript != null)
        {
            playerMovementScript.enabled = true;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void CheckPassword()
    {
        if (passwordInput == null)
        {
            return;
        }

        string entered = passwordInput.text.ToUpper().Trim();
        string target = (correctPassword ?? "").ToUpper().Trim();
        if (entered == target)
        {
            CloseDoorUI();
            if (useEndgameTransition)
            {
                EndgameTransition transition = endgameTransition != null
                    ? endgameTransition
                    : FindObjectOfType<EndgameTransition>();

                if (transition != null)
                {
                    transition.Begin();
                    return;
                }
            }

            if (!string.IsNullOrWhiteSpace(nextSceneName))
            {
                SceneManager.LoadScene(nextSceneName);
            }
        }
        else
        {
            passwordInput.text = "";
        }
    }
}
