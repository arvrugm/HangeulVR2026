using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using TMPro;
using UnityEngine.UI;
using Unity.XR.CoreUtils;

public class PrologueDirector : MonoBehaviour
{
    public enum Phase
    {
        Dream, WakeUp, Email, KBotSpawn,
        NameInput, KBotGreet, KBotTeach, Chapter1
    }

    public Phase currentPhase;

    [Header("Dream")]
    public GameObject dreamLayer;
    public TutorialManager tutorialManager;
    public EyeBlinkEffect eyeBlink;
    public Material dreamSkybox;
    public Material dormSkybox;

    [Header("Spawn Points")]
    public Transform dreamSpawnPoint;
    public Transform bedroomSpawnPoint;

    [Header("Dorm Room")]
    public HUDController hud;
    public AudioSource ambientSource;
    public AudioClip alarmClip;
    public AudioClip whooshClip;
    public AlarmClock alarmClock;

    [Header("Email")]
    public GameObject emailCanvas;
    public Button trainingLinkButton;
    public AudioClip emailOpenClip;
    public CanvasGroup emailCanvasGroup;
    public EmailNotificationPopup emailPopup;

    [Header("Name Input")]
    public GameObject nameInputCanvas;
    public TMP_InputField nameInputField;
    public Button confirmNameButton;
    public TextMeshProUGUI dearText;

    [Header("KBot")]
    public GameObject kbotObject;
    public BotController botController;
    public Transform kbotSpawnPoint;
    public AudioSource botAudio;
    public AudioClip spawnPopClip;

    [Header("KBot Lines")]
    public AudioClip line_Hello;
    public AudioClip line_WhatName;
    public AudioClip line_NiceToMeet;
    public AudioClip line_FindItem;
    public AudioClip line_ShowMe;
    public AudioClip line_Repeat;
    public AudioClip line_ThrowMe;
    public AudioClip line_LetsStart;

    [Header("Subtitles")]
    public TextMeshProUGUI subtitleText;
    public CanvasGroup subtitleGroup;

    [Header("Step 6 - KBot Teach")]
    public GameObject tutorialTablePrefab;
    public Transform tableSpawnPoint;
    public GameObject classroomDoorObject;

    bool _trainingLinkClicked = false;
    bool _alarmTurnedOff      = false;
    bool _nameConfirmed       = false;
    bool _itemGrabbed         = false;
    bool _itemShownToBot      = false;
    bool _pronunciationDone   = false;
    bool _kbotThrown          = false;

    void Start()
    {
        kbotObject.SetActive(false);
        emailCanvas.SetActive(false);
        nameInputCanvas.SetActive(false);
        hud.gameObject.SetActive(false);

        if (classroomDoorObject != null) classroomDoorObject.SetActive(false);

        if (GameManager.Instance.playerData.prologueComplete)
        {
            SkipToChapter();
            return;
        }

        StartCoroutine(RunPrologue());
    }

    IEnumerator RunPrologue()
    {
        yield return StartCoroutine(Phase_Dream());
        yield return StartCoroutine(Phase_WakeUp());
        yield return StartCoroutine(Phase_Email());
        yield return StartCoroutine(Phase_KBotSpawn());
        yield return StartCoroutine(Phase_NameInput());
        yield return StartCoroutine(Phase_KBotGreet());
        yield return StartCoroutine(Phase_KBotTeach());
        yield return StartCoroutine(Phase_Chapter1());
    }

    // Dream sequence
    IEnumerator Phase_Dream()
    {
        currentPhase = Phase.Dream;

        if (dreamSkybox != null) { RenderSettings.skybox = dreamSkybox; DynamicGI.UpdateEnvironment(); }

        eyeBlink.SetClosed();
        MovePlayerTo(dreamSpawnPoint);
        dreamLayer.SetActive(true);

        hud.SetQuestText("Selesaikan Tutorial");

        yield return null;
        yield return null;

        if (hud.movementController != null)
        {
            hud.movementController.settings.useTeleport = false;
            hud.movementController.ApplyMode();
        }

        yield return StartCoroutine(eyeBlink.OpenEyes(1.2f));
        yield return new WaitForSeconds(0.5f);
        yield return StartCoroutine(tutorialManager.RunTutorial());
        yield return new WaitForSeconds(0.3f);

        if (alarmClip != null) ambientSource.PlayOneShot(alarmClip);

        yield return StartCoroutine(ShowSubtitle("Aku mendengar sebuah suara...", 1f));

        yield return StartCoroutine(eyeBlink.CloseEyes(1f));

        // Eyes closed — swap skybox and teleport to dorm
        if (dormSkybox != null) { RenderSettings.skybox = dormSkybox; DynamicGI.UpdateEnvironment(); }

        dreamLayer.SetActive(false);
        MovePlayerTo(bedroomSpawnPoint);

        yield return new WaitForSeconds(0.3f);
    }

    // Wake up — silence the alarm
    IEnumerator Phase_WakeUp()
    {
        currentPhase = Phase.WakeUp;

        hud.gameObject.SetActive(true);

        if (alarmClock != null) alarmClock.StartRinging(ambientSource, alarmClip);

        yield return StartCoroutine(eyeBlink.OpenEyes(2f));

        hud.SetQuestText("⏰ Matikan alarmnya!");
        yield return StartCoroutine(ShowSubtitle("...BRRING! Matikan alarmnya!", 2f));

        yield return new WaitUntil(() => _alarmTurnedOff);
        yield return new WaitForSeconds(0.5f);

        hud.SetQuestText("📧 Saya punya email baru.");
        yield return new WaitForSeconds(2f);

        hud.ShowEmailNotification();
        yield return new WaitUntil(() => emailCanvas.activeSelf);
    }

    // Read email and click training link
    IEnumerator Phase_Email()
    {
        currentPhase = Phase.Email;

        yield return new WaitForSeconds(0.3f);

        trainingLinkButton.onClick.AddListener(OnTrainingLinkClicked);
        yield return new WaitUntil(() => _trainingLinkClicked);

        if (whooshClip != null) ambientSource.PlayOneShot(whooshClip);

        yield return StartCoroutine(FadeCanvas(emailCanvasGroup, 1f, 0f, 0.2f));
        emailCanvas.SetActive(false);

        yield return new WaitForSeconds(0.2f);
    }

    void OnTrainingLinkClicked() => _trainingLinkClicked = true;

    // KBot appears
    IEnumerator Phase_KBotSpawn()
    {
        currentPhase = Phase.KBotSpawn;

        yield return StartCoroutine(eyeBlink.Blink(0.15f, 0.05f, 0.15f));

        kbotObject.SetActive(true);
        kbotObject.transform.position = kbotSpawnPoint.position;

        if (spawnPopClip != null) botAudio.PlayOneShot(spawnPopClip);

        yield return StartCoroutine(botController.SpawnAnimation());
        yield return new WaitForSeconds(0.3f);

        yield return StartCoroutine(SayLine(line_Hello,
            "Halo! Aku KBot!\nAku akan jadi guru bahasa Koreamu!"));

        yield return new WaitForSeconds(0.3f);
    }

    // Player enters their name
    IEnumerator Phase_NameInput()
    {
        currentPhase = Phase.NameInput;

        yield return StartCoroutine(SayLine(line_WhatName, "Tunggu... siapa namamu?"));

        nameInputCanvas.SetActive(true);

        CanvasGroup nameInputCG = nameInputCanvas.GetComponent<CanvasGroup>();
        if (nameInputCG != null)
            yield return StartCoroutine(FadeCanvas(nameInputCG, 0f, 1f, 0.4f));

        if (nameInputField != null)
        {
            nameInputField.ActivateInputField();
            nameInputField.onValueChanged.AddListener(OnNameFieldChanged);
        }

        confirmNameButton.interactable = false;
        confirmNameButton.onClick.AddListener(OnNameConfirmed);

        yield return new WaitUntil(() => _nameConfirmed);

        if (nameInputField != null) nameInputField.DeactivateInputField();

        string playerName = GameManager.Instance.playerData.playerName;
        if (dearText != null) dearText.text = "Dear " + playerName + ",\nSelamat datang! 🎉";

        yield return new WaitForSeconds(1.2f);

        if (nameInputCG != null)
            yield return StartCoroutine(FadeCanvas(nameInputCG, 1f, 0f, 0.3f));

        nameInputCanvas.SetActive(false);
    }

    void OnNameFieldChanged(string value)
    {
        if (confirmNameButton != null)
            confirmNameButton.interactable = value.Trim().Length >= 2;
        if (dearText != null)
            dearText.text = value.Length > 0 ? "Dear " + value + "," : "Dear ______,";
    }

    void OnNameConfirmed()
    {
        if (nameInputField == null) return;
        string name = nameInputField.text.Trim();
        if (name.Length < 2) return;
        GameManager.Instance.OnNameConfirmed(name);
        _nameConfirmed = true;
    }

    // KBot greets player by name
    IEnumerator Phase_KBotGreet()
    {
        currentPhase = Phase.KBotGreet;

        string name = GameManager.Instance.playerData.playerName;

        botController.ForceState(BotController.BotState.Excited);
        yield return StartCoroutine(SayLine(line_NiceToMeet, name + ", senang bertemu denganmu!"));
        botController.ForceState(BotController.BotState.Following);

        yield return new WaitForSeconds(0.5f);
    }

    // KBot teaches — grab item, show it, pronounce, throw bot
    IEnumerator Phase_KBotTeach()
    {
        currentPhase = Phase.KBotTeach;

        hud.SetQuestText("Temukan benda di kamar");
        yield return StartCoroutine(SayLine(line_FindItem, "Pertama, coba temukan benda di kamar!"));

        yield return new WaitUntil(() => _itemGrabbed);

        if (tutorialTablePrefab != null && tableSpawnPoint != null)
            Instantiate(tutorialTablePrefab, tableSpawnPoint.position, tableSpawnPoint.rotation);

        hud.SetQuestText("Tunjukkan benda ke KBot");
        yield return StartCoroutine(SayLine(line_ShowMe, "Bagus! Sekarang tunjukkan benda itu ke aku!"));

        yield return new WaitUntil(() => _itemShownToBot);

        hud.SetQuestText("Coba nilai pengucapanmu");
        yield return StartCoroutine(SayLine(line_Repeat, "Tirukan! Tekan tombol penilaian pengucapan!"));

        yield return new WaitUntil(() => _pronunciationDone);

        yield return new WaitForSeconds(0.5f);
        yield return StartCoroutine(SayLine(line_ThrowMe, "Ngomong-ngomong... bisakah kamu melemparku? 😄"));

        yield return new WaitUntil(() => _kbotThrown);
        yield return new WaitUntil(() => botController.GetState() == BotController.BotState.Following);

        yield return new WaitForSeconds(0.5f);
        yield return StartCoroutine(SayLine(line_LetsStart, "Haha! Sekarang mari mulai pelajaran sungguhan!"));
    }

    // Classroom door appears — prologue complete
    IEnumerator Phase_Chapter1()
    {
        currentPhase = Phase.Chapter1;

        if (classroomDoorObject != null)
        {
            Vector3 targetScale = classroomDoorObject.transform.localScale;
            classroomDoorObject.SetActive(true);
            classroomDoorObject.transform.localScale = Vector3.zero;

            float t = 0f;
            while (t < 0.4f)
            {
                t += Time.deltaTime;
                classroomDoorObject.transform.localScale =
                    Vector3.Lerp(Vector3.zero, targetScale, t / 0.4f);
                yield return null;
            }
            classroomDoorObject.transform.localScale = targetScale;

            classroomDoorObject.GetComponent<DoorController>()?.UnlockDoor();
        }

        hud.SetQuestText("Lewati pintu");
        yield return StartCoroutine(SayLine(null, "Pintunya terbuka! Masuk ke kelas! 🚪"));
    }

    // Skip prologue for returning players
    void SkipToChapter()
    {
        dreamLayer.SetActive(false);
        emailCanvas.SetActive(false);
        nameInputCanvas.SetActive(false);
        kbotObject.SetActive(true);
        hud.gameObject.SetActive(true);
        eyeBlink.SetOpen();

        if (classroomDoorObject != null)
        {
            classroomDoorObject.SetActive(true);
            classroomDoorObject.GetComponent<DoorController>()?.UnlockDoor();
        }

        hud.SetQuestText("Temukan item dan letakkan di meja");
    }

    // Public flags set by other scripts
    public void SetAlarmTurnedOff()    => _alarmTurnedOff    = true;
    public void SetItemGrabbed()       => _itemGrabbed       = true;
    public void SetItemShownToBot()    => _itemShownToBot    = true;
    public void SetPronunciationDone() => _pronunciationDone = true;
    public void SetKBotThrown()        => _kbotThrown        = true;

    public void OpenEmailPanel()
    {
        emailCanvas.SetActive(true);
        StartCoroutine(FadeCanvas(emailCanvasGroup, 0f, 1f, 0.3f));
    }

    // Helpers
    void MovePlayerTo(Transform target)
    {
        if (target == null) { Debug.LogError("[Prologue] Spawn point is NULL"); return; }

        XROrigin xrOrigin = FindFirstObjectByType<XROrigin>();
        if (xrOrigin == null) { Debug.LogError("[Prologue] XROrigin not found"); return; }

        xrOrigin.transform.position = target.position;
        xrOrigin.transform.rotation = target.rotation;
    }

    IEnumerator SayLine(AudioClip clip, string subtitle)
    {
        if (subtitleText != null) subtitleText.text = subtitle;
        if (subtitleGroup != null)
            yield return StartCoroutine(FadeCanvas(subtitleGroup, 0f, 1f, 0.3f));

        if (clip != null)
        {
            botAudio.PlayOneShot(clip);
            yield return new WaitForSeconds(clip.length + 0.4f);
        }
        else
        {
            yield return new WaitForSeconds(3f);
        }

        if (subtitleGroup != null)
            yield return StartCoroutine(FadeCanvas(subtitleGroup, 1f, 0f, 0.3f));
    }

    IEnumerator ShowSubtitle(string text, float duration)
    {
        if (subtitleText != null) subtitleText.text = text;
        if (subtitleGroup != null)
            yield return StartCoroutine(FadeCanvas(subtitleGroup, 0f, 1f, 0.3f));
        yield return new WaitForSeconds(duration);
        if (subtitleGroup != null)
            yield return StartCoroutine(FadeCanvas(subtitleGroup, 1f, 0f, 0.3f));
    }

    IEnumerator FadeCanvas(CanvasGroup cg, float from, float to, float dur)
    {
        if (cg == null) yield break;
        float t = 0f;
        cg.alpha = from;
        while (t < dur)
        {
            t += Time.deltaTime;
            cg.alpha = Mathf.Lerp(from, to, t / dur);
            yield return null;
        }
        cg.alpha = to;
    }
}
