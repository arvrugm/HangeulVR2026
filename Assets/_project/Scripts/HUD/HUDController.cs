using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDController : MonoBehaviour
{
    // ── Quest Panel ───────────────────────────────────────────
    [Header("Quest Panel")]
    public TextMeshProUGUI questText;
    public GameObject questPanel;

    // ── Menu ──────────────────────────────────────────────────
    [Header("Menu")]
    public GameObject expandedMenu;
    public GameObject settingsPanel;
    public Button menuButton;

    // ── Settings ──────────────────────────────────────────────
    [Header("Settings")]
    public MovementController movementController;
    public MovementSettings movementSettings;
    public Toggle movementToggle;

    // ── Email Popup ───────────────────────────────────────────
    [Header("Email Popup")]
    public EmailNotificationPopup emailPopup;

    // ── Follow ────────────────────────────────────────────────
    [Header("Follow Settings")]
    public Transform cameraTransform;
    public float hudDistance = 0.5f;
    public float hudHeight = -0.1f;
    public float followSpeed = 8f;
    public float rotationSpeed = 6f;

    // ── Internal ──────────────────────────────────────────────
    bool _menuOpen = false;

    // ─────────────────────────────────────────────────────────

    void Awake()
    {
        if (cameraTransform == null)
            cameraTransform = Camera.main?.transform;
    }

    void OnEnable()
    {
        SnapToCamera();
    }

    void Start()
    {
        if (expandedMenu != null) expandedMenu.SetActive(false);
        SetExpandedMenu(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);

        if (questPanel != null)
            questPanel.SetActive(true);

        _menuOpen = false;

        if (menuButton != null)
            menuButton.onClick.AddListener(ToggleMenu);

        if (movementToggle != null && movementSettings != null)
        {
            movementToggle.SetIsOnWithoutNotify(movementSettings.useTeleport);
            movementToggle.onValueChanged.AddListener(OnMovementToggleChanged);
        }
    }

    void LateUpdate()
    {
        if (cameraTransform == null) return;

        Vector3 forward = cameraTransform.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.001f) forward = Vector3.forward;
        forward.Normalize();

        Vector3 targetPos = cameraTransform.position
                          + forward * hudDistance
                          + Vector3.up * hudHeight;

        Quaternion targetRot = Quaternion.LookRotation(forward);

        transform.position = Vector3.Lerp(
            transform.position, targetPos,
            Time.deltaTime * followSpeed);

        transform.rotation = Quaternion.Slerp(
            transform.rotation, targetRot,
            Time.deltaTime * rotationSpeed);
    }

    // ── Snap ──────────────────────────────────────────────────

    void SnapToCamera()
    {
        if (cameraTransform == null)
            cameraTransform = Camera.main?.transform;
        if (cameraTransform == null) return;

        Vector3 forward = cameraTransform.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.001f) forward = Vector3.forward;
        forward.Normalize();

        transform.position = cameraTransform.position
                           + forward * hudDistance
                           + Vector3.up * hudHeight;

        transform.rotation = Quaternion.LookRotation(forward);
    }

    // ── Safe setactive helpers ────────────────────────────────

    void SetExpandedMenu(bool active)
    {
        if (expandedMenu != null)
            expandedMenu.SetActive(active);
        else
            Debug.LogWarning("[HUD] expandedMenu is NULL");
    }

    void SetSettingsPanel(bool active)
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(active);
        else
            Debug.LogWarning("[HUD] settingsPanel is NULL");
    }

    // ── Menu ──────────────────────────────────────────────────

    public void ToggleMenu()
    {
        _menuOpen = !_menuOpen;

        var tm = FindFirstObjectByType<TutorialManager>();
        if (tm != null) tm.menuOpenComplete = true;

        if (_menuOpen)
        {
            SetLocomotion(false);
            ShowMain();
        }
        else
        {
            if (expandedMenu != null) expandedMenu.SetActive(false);
            if (settingsPanel != null) settingsPanel.SetActive(false);
            SetLocomotion(true);
        }
    }

    public void ShowMain()
    {
        expandedMenu.SetActive(_menuOpen);
        if (!_menuOpen) settingsPanel.SetActive(false);
    }

    public void ShowSettings()
    {
        if (expandedMenu != null) expandedMenu.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    public void BackToMain()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (expandedMenu != null) expandedMenu.SetActive(true);
    }

    public void ResumeGame()
    {
        if (expandedMenu != null) expandedMenu.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        _menuOpen = false;
        SetLocomotion(true);
    }

    public void BackToMainMenu()
    {
        if (GameManager.Instance != null)
        {
            SaveSystem.Save(GameManager.Instance.playerData);
            GameManager.Instance.LoadMainMenu();
        }
    }

    // ── Locomotion ────────────────────────────────────────────

    void SetLocomotion(bool active)
    {
        if (movementController != null)
            movementController.SetMovementEnabled(active);
    }

    void OnMovementToggleChanged(bool isTeleport)
    {
        if (movementSettings != null)
            movementSettings.useTeleport = isTeleport;

        if (movementController != null)
            movementController.ApplyMode();

        if (isTeleport)
        {
            var tm = FindFirstObjectByType<TutorialManager>();
            if (tm != null) tm.teleportToggled = true;
        }
    }

    // ── Quest text ────────────────────────────────────────────

    public void SetQuestText(string text)
    {
        if (questText != null)
            questText.text = text;
        Debug.Log($"[HUD] Quest: {text}");
    }

    // ── Email notification ────────────────────────────────────

    public void ShowEmailNotification()
    {
        Debug.Log("[HUD] ShowEmailNotification called");
        if (emailPopup != null)
            emailPopup.ShowPopup(OnEmailIconPressed);
        else
            Debug.LogWarning("[HUD] emailPopup is NULL");
    }

    public void HideEmailNotification()
    {
        if (emailPopup != null)
            emailPopup.HidePopup();
    }

    public void OnEmailIconPressed()
    {
        HideEmailNotification();
        var director = FindFirstObjectByType<PrologueDirector>();
        if (director != null)
            director.OpenEmailPanel();
        else
            Debug.LogWarning("[HUD] PrologueDirector not found");
    }
}