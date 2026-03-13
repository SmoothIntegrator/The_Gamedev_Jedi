using System.Collections;
using TMPro;
using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    public GameObject subtitlePanel;
    public TMP_Text subtitleText;

    private IEnumerator DialogueRoutine(string name, string text, float duration)
    {
        subtitlePanel.SetActive(true);
        subtitleText.text = "<b>" + name + ":</b> " + text;
        yield return new WaitForSeconds(duration);
        subtitlePanel.SetActive(false);
    }

    public void ShowDialogue(string name, string text, float duration)
    {
        StopAllCoroutines();
        StartCoroutine(DialogueRoutine(name, text, duration));
    }
}
