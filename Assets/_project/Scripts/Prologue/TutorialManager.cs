using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;

public class TutorialManager : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI promptText;
    public TextMeshProUGUI subText;
    public CanvasGroup promptGroup;

    [Header("Scene refs")]
    public Transform playerStart; 
    public GameObject dreamGrabObject;
    public HUDController hud;
    public MovementController movementController;

    [Header("Thresholds")]
    public float moveDistanceRequired = 1.5f;

    [HideInInspector] public bool moveComplete = false;
    [HideInInspector] public bool menuOpenComplete = false;
    [HideInInspector] public bool teleportToggled = false;
    [HideInInspector] public bool teleportComplete = false;
    [HideInInspector] public bool grabComplete = false;

    Transform _playerHead;

    Vector3 _lastHeadPos;
    bool _trackingTeleport = false;

    void Start()
    {
        _playerHead = Camera.main.transform;
    }

    public IEnumerator RunTutorial()
    {
        // Step 1 — joystick movement
        yield return RunStep(
            "Gerakkan dengan joystick kiri",
            "Use the left joystick to move",
            WaitForMove());

        // show HUD 
        if (hud != null)
        {
            hud.gameObject.SetActive(true);
        }

        yield return new WaitForSeconds(0.5f);

        // Step 2 — open HUD menu
        yield return RunStep(
            "Buka menu dengan tombol ≡",
            "Press the ≡ button on your HUD",
            WaitForFlag(() => menuOpenComplete));

        // Step 3 — toggle teleport
        yield return RunStep(
            "Ganti toggle ke mode teleport",
            "Toggle teleport mode in Settings",
            WaitForFlag(() => teleportToggled));

        // Step 4 — teleport
        StartTrackingTeleport();
        yield return RunStep(
            "Arahkan joystick kanan kedepan dan lepas",
            "Push and release right joystick",
            WaitForFlag(() => teleportComplete));

        // Step 5 — grab
        yield return RunStep(
            "Ambil benda yang bersinar",
            "Grab the glowing object",
            WaitForFlag(() => grabComplete));
    }

    IEnumerator RunStep(string korean, string english,
                        IEnumerator condition)
    {
        promptText.text = korean;
        subText.text = english;
        yield return FadeGroup(promptGroup, 0f, 1f, 0.5f);
        yield return condition;
        yield return new WaitForSeconds(0.3f);
        yield return FadeGroup(promptGroup, 1f, 0f, 0.4f);
        yield return new WaitForSeconds(0.2f);
    }

    IEnumerator WaitForMove()
    {
        Vector3 startPos = _playerHead.position;
        while (true)
        {
            float dist = Vector3.Distance(
                new Vector3(_playerHead.position.x, 0,
                            _playerHead.position.z),
                new Vector3(startPos.x, 0, startPos.z));

            if (dist >= moveDistanceRequired) { moveComplete = true; yield break; }
            yield return null;
        }
    }

    IEnumerator WaitForFlag(System.Func<bool> flag)
    {
        yield return new WaitUntil(flag);
    }

    IEnumerator FadeGroup(CanvasGroup cg, float from,
                          float to, float dur)
    {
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

    // add this method
    public void StartTrackingTeleport()
    {
        _lastHeadPos = _playerHead.position;
        _trackingTeleport = true;
    }

    void Update()
    {
        if (!_trackingTeleport) return;
        if (teleportComplete) return;

        float moved = Vector3.Distance(_playerHead.position, _lastHeadPos);

        // teleport moves player instantly — joystick never moves this fast in one frame
        if (moved > 0.5f)
        {
            teleportComplete = true;
            _trackingTeleport = false;
        }

        _lastHeadPos = _playerHead.position;
    }
}