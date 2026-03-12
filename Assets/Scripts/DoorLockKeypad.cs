using UnityEngine;

public class DoorLockKeypad : MonoBehaviour
{
    public string correctPassword = "VICTORY";

    public void TryPassword(string input)
    {
        if (input == correctPassword)
        {
            Debug.Log("Door Opened!");
        }
    }
}
