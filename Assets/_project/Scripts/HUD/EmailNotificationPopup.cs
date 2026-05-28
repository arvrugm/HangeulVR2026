using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class EmailNotificationPopup : MonoBehaviour
{
    [Header("References")]
    public CanvasGroup canvasGroup;
    public RectTransform panelRect;
    public Button openEmailButton;
    public Image pulseRing;

    [Header("Timing")]
    public float riseTime = 0.8f;
    public float riseDistance = 150f;
    public float pulseSpeed = 1.5f;
    public float pulseMin = 0.9f;
    public float pulseMax = 1.15f;

    Vector2 _restPos;
    bool _isVisible = false;

    void Awake()
    {
        _restPos = panelRect.anchoredPosition;
    }

    void Start()
    {
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        gameObject.SetActive(false);
    }

    public void ShowPopup(System.Action onClicked)
    {
        StopAllCoroutines();
        _isVisible = false;
        gameObject.SetActive(true);
        openEmailButton.onClick.RemoveAllListeners();
        openEmailButton.onClick.AddListener(() =>
        {
            onClicked?.Invoke();
            HidePopup();
        });
        StartCoroutine(RiseIn());
    }

    public void HidePopup()
    {
        StopAllCoroutines();
        _isVisible = false;
        StartCoroutine(FadeOut());
    }

    IEnumerator RiseIn()
    {
        Vector2 startPos = _restPos + Vector2.down * riseDistance;
        panelRect.anchoredPosition = startPos;
        canvasGroup.alpha = 0f;

        float t = 0f;
        while (t < riseTime)
        {
            t += Time.deltaTime;
            float p = t / riseTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, p);
            panelRect.anchoredPosition = Vector2.Lerp(startPos, _restPos, p);
            yield return null;
        }

        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        panelRect.anchoredPosition = _restPos;
        _isVisible = true;

        StartCoroutine(PulseLoop());
    }

    IEnumerator PulseLoop()
    {
        while (_isVisible)
        {
            float t = 0f;
            while (t < 1f / pulseSpeed)
            {
                t += Time.deltaTime;
                float s = Mathf.Lerp(pulseMin, pulseMax,
                    Mathf.Sin(t * pulseSpeed * Mathf.PI));
                if (pulseRing != null)
                    pulseRing.transform.localScale = Vector3.one * s;
                yield return null;
            }
        }
    }

    IEnumerator FadeOut()
    {
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        float t = 0f;
        while (t < 0.3f)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, t / 0.3f);
            yield return null;
        }
        canvasGroup.alpha = 0f;
        panelRect.anchoredPosition = _restPos;
        gameObject.SetActive(false);
    }
}
