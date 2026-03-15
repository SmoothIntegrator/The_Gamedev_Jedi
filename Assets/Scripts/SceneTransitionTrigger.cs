using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitionTrigger : MonoBehaviour
{
    [Header("Transition")]
    public string sceneName;
    public string requiredTag = "Player";
    public float delaySeconds = 0f;

    private bool _loading;

    private void OnTriggerEnter(Collider other)
    {
        if (_loading)
        {
            return;
        }

        if (!string.IsNullOrEmpty(requiredTag) && !other.CompareTag(requiredTag))
        {
            return;
        }

        _loading = true;
        if (delaySeconds > 0f)
        {
            Invoke(nameof(LoadScene), delaySeconds);
        }
        else
        {
            LoadScene();
        }
    }

    private void LoadScene()
    {
        if (string.IsNullOrWhiteSpace(sceneName))
        {
            return;
        }

        SceneManager.LoadScene(sceneName);
    }
}
