using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BotInteractionMenu : MonoBehaviour
{
    [Header("Panels")]
    public CanvasGroup mainPanel;
    public CanvasGroup ratingPanel;
    public CanvasGroup resultPanel;

    [Header("Word Info")]
    public TextMeshProUGUI hangulText;
    public TextMeshProUGUI romanizedText;
    public TextMeshProUGUI indonesianText;

    [Header("Main Panel")]
    public Button howToPronounceBtn;
    public Button ratePronunciationBtn;
    public Button nevermindBtn;

    [Header("Rating Panel")]
    public TextMeshProUGUI ratingStatusText;

    [Header("Result Panel")]
    public TextMeshProUGUI scoreText;
    public Button          closeResultBtn;

    [Header("Dependencies")]
    public PronunciationRater rater;
    public AudioSource        audioSource;

    [Header("Position (local space, relative to KBot)")]
    [Tooltip("Negative X = bot's left. Adjust Y to set height.")]
    public Vector3 localOffset = new Vector3(-0.5f, 0.2f, 0f);

    WordDataSO _word;
    Action     _onNevermind;
    Action     _onRatingDone;
    Transform  _cam;

    void Awake()
    {
        _cam = Camera.main?.transform;
        transform.localPosition = localOffset;
        HideAll();
        gameObject.SetActive(false);
    }

    // Billboard toward player
    void LateUpdate()
    {
        if (_cam == null) _cam = Camera.main?.transform;
        if (_cam == null) return;

        Vector3 dir = transform.position - _cam.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(dir.normalized);
    }

    public void Show(WordDataSO word, Action onNevermind, Action onRatingDone)
    {
        _word         = word;
        _onNevermind  = onNevermind;
        _onRatingDone = onRatingDone;

        gameObject.SetActive(true);
        ShowPanel(mainPanel);
        PopulateWordInfo(word);
        WireMainButtons();
    }

    public void Hide()
    {
        StopAllCoroutines();
        rater?.Cancel();
        HideAll();
        gameObject.SetActive(false);
    }

    void WireMainButtons()
    {
        howToPronounceBtn.onClick.RemoveAllListeners();
        howToPronounceBtn.onClick.AddListener(OnHowToPronounce);

        ratePronunciationBtn.onClick.RemoveAllListeners();
        ratePronunciationBtn.onClick.AddListener(OnRatePronunciation);

        nevermindBtn.onClick.RemoveAllListeners();
        nevermindBtn.onClick.AddListener(OnNevermind);
    }

    void OnHowToPronounce()
    {
        if (_word?.pronunciation != null && audioSource != null)
            audioSource.PlayOneShot(_word.pronunciation);
    }

    void OnRatePronunciation()
    {
        if (rater == null) return;
        ShowPanel(ratingPanel);
        StopCoroutine("ListeningAnimation");
        StartCoroutine("ListeningAnimation");
        rater.StartRating(_word, OnRatingComplete, OnModelWaiting);
    }

    // Animated listening indicator
    IEnumerator ListeningAnimation()
    {
        string[] frames = {
            "Mendengarkan ●○○\nUcapkan kata dengan jelas",
            "Mendengarkan ●●○\nUcapkan kata dengan jelas",
            "Mendengarkan ●●●\nUcapkan kata dengan jelas",
            "Mendengarkan ○●●\nUcapkan kata dengan jelas",
            "Mendengarkan ○○●\nUcapkan kata dengan jelas",
        };
        int i = 0;
        while (true)
        {
            if (ratingStatusText) ratingStatusText.text = frames[i % frames.Length];
            i++;
            yield return new WaitForSeconds(0.35f);
        }
    }

    void OnNevermind()
    {
        Hide();
        _onNevermind?.Invoke();
    }

    void OnModelWaiting(float elapsed, float limit)
    {
        StopCoroutine("ListeningAnimation");
        if (ratingStatusText)
            ratingStatusText.text = $"Memasang model bahasa...\n{Mathf.FloorToInt(elapsed)}s / {Mathf.FloorToInt(limit)}s\n(hanya sekali saat pertama)";
    }

    void OnRatingComplete(int score, string recognized)
    {
        StopCoroutine("ListeningAnimation");
        if (ratingStatusText) ratingStatusText.text = "Memproses...";
        ShowPanel(resultPanel);

        string emoji   = score >= 80 ? "🎉" : score >= 60 ? "👍" : score >= 40 ? "💪" : "😊";
        string verdict = score >= 80 ? "Sempurna!"
                       : score >= 60 ? "Bagus!"
                       : score >= 40 ? "Coba lagi!"
                       : "Terus berlatih!";

        if (scoreText)
            scoreText.text = $"{emoji} {verdict}\n\nSkor: {score}/100\n\nKamu mengucapkan:\n\"{recognized}\"";

        if (closeResultBtn)
        {
            closeResultBtn.onClick.RemoveAllListeners();
            closeResultBtn.onClick.AddListener(() =>
            {
                ShowPanel(mainPanel);
                _onRatingDone?.Invoke();
            });
        }
    }

    void PopulateWordInfo(WordDataSO word)
    {
        if (hangulText)     hangulText.text     = word?.hangul     ?? "";
        if (romanizedText)  romanizedText.text  = word?.romanized  ?? "";
        if (indonesianText) indonesianText.text = word?.indonesian ?? "";
    }

    void ShowPanel(CanvasGroup target)
    {
        SetGroup(mainPanel,   mainPanel   == target);
        SetGroup(ratingPanel, ratingPanel == target);
        SetGroup(resultPanel, resultPanel == target);
    }

    void HideAll()
    {
        SetGroup(mainPanel,   false);
        SetGroup(ratingPanel, false);
        SetGroup(resultPanel, false);
    }

    static void SetGroup(CanvasGroup cg, bool on)
    {
        if (cg == null) return;
        cg.alpha          = on ? 1f : 0f;
        cg.interactable   = on;
        cg.blocksRaycasts = on;
    }
}
