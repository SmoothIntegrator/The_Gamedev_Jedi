using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class EndgameTransition : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private CanvasGroup fadeGroup;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private string message = "You Won, Julius Caesar";

    [Header("Scene")]
    [SerializeField] private string endSceneName = "Endgame";
    [SerializeField] private float fadeDuration = 1.5f;
    [SerializeField] private float holdDuration = 2.0f;

    [Header("Audio")]
    [SerializeField] private AudioSource[] audioTracks;

    private bool isRunning;

    private void Awake()
    {
        EnsureUI();
        if (fadeGroup != null)
        {
            fadeGroup.alpha = 0f;
            fadeGroup.blocksRaycasts = false;
            fadeGroup.interactable = false;
        }

        if (messageText != null)
        {
            messageText.text = message;
            messageText.gameObject.SetActive(false);
        }
    }

    public void Begin()
    {
        if (isRunning)
        {
            return;
        }

        EnsureUI();
        if (fadeGroup == null)
        {
            if (!string.IsNullOrWhiteSpace(endSceneName))
            {
                SceneManager.LoadScene(endSceneName);
            }
            return;
        }

        StartCoroutine(PlaySequence());
    }

    private IEnumerator PlaySequence()
    {
        isRunning = true;

        if (fadeGroup != null)
        {
            fadeGroup.blocksRaycasts = true;
            fadeGroup.interactable = true;
        }

        if (messageText != null)
        {
            messageText.text = message;
            messageText.gameObject.SetActive(true);
        }

        if (audioTracks != null)
        {
            foreach (AudioSource track in audioTracks)
            {
                if (track != null)
                {
                    track.Play();
                }
            }
        }

        yield return Fade(0f, 1f);

        if (holdDuration > 0f)
        {
            yield return new WaitForSecondsRealtime(holdDuration);
        }

        if (!string.IsNullOrWhiteSpace(endSceneName))
        {
            SceneManager.LoadScene(endSceneName);
        }
    }

    private IEnumerator Fade(float from, float to)
    {
        if (fadeGroup == null)
        {
            yield break;
        }

        float elapsed = 0f;
        fadeGroup.alpha = from;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / Mathf.Max(0.0001f, fadeDuration));
            fadeGroup.alpha = Mathf.Lerp(from, to, t);
            yield return null;
        }

        fadeGroup.alpha = to;
    }

    private void EnsureUI()
    {
        if (fadeGroup != null && messageText != null)
        {
            return;
        }

        Canvas canvas = GetComponent<Canvas>();
        if (canvas == null)
        {
            canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        }
        canvas.sortingOrder = 1000;

        CanvasScaler scaler = GetComponent<CanvasScaler>();
        if (scaler == null)
        {
            scaler = gameObject.AddComponent<CanvasScaler>();
        }
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        if (GetComponent<GraphicRaycaster>() == null)
        {
            gameObject.AddComponent<GraphicRaycaster>();
        }

        Transform panelTransform = transform.Find("FadePanel");
        if (panelTransform == null)
        {
            GameObject panel = new GameObject("FadePanel", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            panelTransform = panel.transform;
            panelTransform.SetParent(transform, false);
        }

        RectTransform panelRect = panelTransform.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        Image panelImage = panelTransform.GetComponent<Image>();
        if (panelImage != null)
        {
            panelImage.color = Color.black;
        }

        fadeGroup = panelTransform.GetComponent<CanvasGroup>();

        Transform textTransform = panelTransform.Find("WinText");
        if (textTransform == null)
        {
            GameObject textObj = new GameObject("WinText", typeof(RectTransform), typeof(TextMeshProUGUI));
            textTransform = textObj.transform;
            textTransform.SetParent(panelTransform, false);
        }

        RectTransform textRect = textTransform.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.5f, 0.5f);
        textRect.anchorMax = new Vector2(0.5f, 0.5f);
        textRect.sizeDelta = new Vector2(900f, 200f);
        textRect.anchoredPosition = Vector2.zero;

        messageText = textTransform.GetComponent<TMP_Text>();
        if (messageText != null)
        {
            messageText.alignment = TextAlignmentOptions.Center;
            messageText.fontSize = 48f;
            messageText.color = Color.white;
        }
    }
}
