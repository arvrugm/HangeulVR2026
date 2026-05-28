using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    [Header("Canvases")]
    public GameObject mainCanvas;
    public GameObject settingsCanvas;
    public GameObject chapterCanvas;

    [Header("Buttons")]
    public Button continueBtn;
    public TextMeshProUGUI continueBtnText;
    public Button newGameBtn;
    public Button chapterBtn;
    public Button settingsBtn;
    public Button quitBtn;

    [Header("Settings")]
    public Toggle movementToggle;
    public MovementSettings movementSettings;
    public Button settingsBackBtn;

    [Header("Chapter")]
    public Button chapterBackBtn;
    public Button ch0Btn, ch1Btn, ch2Btn, ch3Btn;

    void Start()
    {
        // grey out continue if no save
        bool hasSave = GameManager.Instance.playerData.HasSave;
        continueBtn.interactable = hasSave;
        Color c = continueBtnText.color;
        c.a = hasSave ? 1f : 0.35f;
        continueBtnText.color = c;

        // debug only
        chapterBtn.gameObject.SetActive(GameManager.Instance.debugMode);

        // main buttons
        continueBtn.onClick.AddListener(() =>
            GameManager.Instance.ContinueGame());
        newGameBtn.onClick.AddListener(() =>
            GameManager.Instance.StartNewGame());
        chapterBtn.onClick.AddListener(() => ShowPanel(chapterCanvas));
        settingsBtn.onClick.AddListener(() => ShowPanel(settingsCanvas));
        quitBtn.onClick.AddListener(Quit);

        // settings
        movementToggle.SetIsOnWithoutNotify(movementSettings.useTeleport);
        movementToggle.onValueChanged.AddListener(v =>
            movementSettings.useTeleport = v);
        settingsBackBtn.onClick.AddListener(ShowMain);

        // chapter
        ch0Btn.onClick.AddListener(() => GameManager.Instance.DebugLoadChapter(0));
        ch1Btn.onClick.AddListener(() => GameManager.Instance.DebugLoadChapter(1));
        ch2Btn.onClick.AddListener(() => GameManager.Instance.DebugLoadChapter(2));
        ch3Btn.onClick.AddListener(() => GameManager.Instance.DebugLoadChapter(3));
        chapterBackBtn.onClick.AddListener(ShowMain);

        ShowMain();
    }

    void ShowPanel(GameObject panel)
    {
        mainCanvas.SetActive(false);
        settingsCanvas.SetActive(false);
        chapterCanvas.SetActive(false);
        panel.SetActive(true);
    }

    void ShowMain()
    {
        mainCanvas.SetActive(true);
        settingsCanvas.SetActive(false);
        chapterCanvas.SetActive(false);
    }

    void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}