using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using TMPro;

public class BotController : MonoBehaviour
{
    [Header("References")]
    public Transform playerHead;
    public AudioSource audioSource;
    public Renderer bodyRenderer;
    public Transform faceContainer;
    public Transform leftHand;
    public Transform rightHand;

    [Header("Follow Settings")]
    public float followSpeed = 3f;
    public float rotateSpeed = 5f;
    public float rightOffset = 0.7f;
    public float forwardOffset = 1f;
    public float heightOffset = 0.1f;
    public float minDistanceFromPlayer = 0.8f;
    public LayerMask wallMask;

    [Header("Bob Settings")]
    public float idleBobAmount = 0.04f;
    public float idleBobSpeed = 1.2f;
    public float excitedBobAmount = 0.12f;
    public float excitedBobSpeed = 3.5f;

    [Header("Throw / Return")]
    public float returnDelay = 3f;

    [Header("Label")]
    public GameObject botLabelPrefab;
    public float labelOffsetY     = 0.2f;
    public float labelRightOffset = 0.5f;

    [Header("Interaction Menu")]
    public BotInteractionMenu interactionMenu;

    public static BotController Instance { get; private set; }

    public enum BotState { Following, Excited, Thrown, Returning, Spawning }
    BotState _state = BotState.Following;
    public BotState GetState() => _state;

    XRGrabInteractable _grabInteractable;
    Rigidbody _rb;
    GameObject _labelInstance;
    BotLabelDisplay _labelDisplay;
    bool _showingHint = false;

    Vector3 _velocity = Vector3.zero;
    Vector3 _targetPos;
    bool _isGrabbed = false;

    float _bobTimer = 0f;
    float _currentBobAmount;
    float _currentBobSpeed;

    Vector3 _leftHandBase;
    Vector3 _rightHandBase;
    float _handWaveTimer = 0f;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _grabInteractable = GetComponent<XRGrabInteractable>();

        if (_grabInteractable != null)
        {
            _grabInteractable.selectEntered.AddListener(OnGrabbed);
            _grabInteractable.selectExited.AddListener(OnReleased);
        }
        else
        {
            Debug.LogError("[Bot] XRGrabInteractable not found on Bot root.");
        }

        if (leftHand != null)  _leftHandBase  = leftHand.localPosition;
        if (rightHand != null) _rightHandBase = rightHand.localPosition;

        _currentBobAmount = idleBobAmount;
        _currentBobSpeed  = idleBobSpeed;

        if (botLabelPrefab != null)
        {
            _labelInstance = Instantiate(botLabelPrefab);
            _labelDisplay  = _labelInstance.GetComponent<BotLabelDisplay>();
            if (_labelDisplay == null)
                Debug.LogWarning("[Bot] BotLabelDisplay not found on label prefab.");
            _labelInstance.SetActive(false);
        }

        SetGlowColor(new Color(0.49f, 0.78f, 0.89f));

        if (_rb != null)
        {
            _rb.useGravity  = false;
            _rb.isKinematic = true;
        }
    }

    void Update()
    {
        switch (_state)
        {
            case BotState.Following: UpdateFollow(); break;
            case BotState.Excited:   UpdateFollow(); break;
            case BotState.Returning: UpdateReturn(); break;
            case BotState.Thrown:    break;
            case BotState.Spawning:  break;
        }

        UpdateBob();
        UpdateHands();
        UpdateLabel();
    }

    // Spawn animation
    public IEnumerator SpawnAnimation()
    {
        _state = BotState.Spawning;
        SetGlowColor(new Color(1f, 0.9f, 0.3f));

        Transform head = playerHead != null ? playerHead : Camera.main?.transform;

        // Spin 360° ease-out
        float spinDuration = 0.9f;
        float t = 0f;
        float startY = transform.eulerAngles.y;
        while (t < spinDuration)
        {
            t += Time.deltaTime;
            float p = 1f - Mathf.Pow(1f - Mathf.Clamp01(t / spinDuration), 3f);
            transform.rotation = Quaternion.Euler(0f, startY + 360f * p, 0f);
            yield return null;
        }

        // Face player
        Vector3 lookDir = head != null ? head.position - transform.position : Vector3.zero;
        lookDir.y = 0f;
        if (lookDir.sqrMagnitude < 0.01f)
            lookDir = head != null ? -head.forward : Vector3.forward;

        Quaternion fromRot = transform.rotation;
        Quaternion toRot   = Quaternion.LookRotation(lookDir.normalized);
        t = 0f;
        float faceDuration = 0.35f;
        while (t < faceDuration)
        {
            t += Time.deltaTime;
            transform.rotation = Quaternion.Slerp(fromRot, toRot, t / faceDuration);
            yield return null;
        }
        transform.rotation = toRot;

        ForceState(BotState.Following);
    }

    public void OnDoorUnlocked()
    {
        StopAllCoroutines();
        StartCoroutine(CelebrateDoorUnlock());
    }

    public void ForceState(BotState state)
    {
        _state = state;
        if (state == BotState.Excited)
        {
            _currentBobAmount = excitedBobAmount;
            _currentBobSpeed  = excitedBobSpeed;
            SetGlowColor(new Color(1f, 0.9f, 0.3f));
        }
        else if (state == BotState.Following)
        {
            _currentBobAmount = idleBobAmount;
            _currentBobSpeed  = idleBobSpeed;
            SetGlowColor(new Color(0.49f, 0.78f, 0.89f));
        }
    }

    IEnumerator CelebrateDoorUnlock()
    {
        ForceState(BotState.Excited);
        string name = GameManager.Instance != null
            ? GameManager.Instance.playerData.playerName : "Pemain";
        Debug.Log($"[KBot] Bagus sekali, {name}! Ayo ke ruangan berikutnya!");
        yield return new WaitForSeconds(3f);
        ForceState(BotState.Following);
    }

    // Follow player
    Vector3 GetTargetPosition()
    {
        Vector3 forward = playerHead.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.001f) forward = Vector3.forward;
        forward.Normalize();

        Vector3 right = Quaternion.Euler(0, 90, 0) * forward;

        Vector3 target = playerHead.position
                       + forward * forwardOffset
                       + right   * rightOffset
                       + Vector3.up * heightOffset;

        // Wall avoidance
        Vector3 dir = target - playerHead.position;
        float distance = dir.magnitude;
        if (distance > 0.01f &&
            Physics.Raycast(playerHead.position, dir.normalized,
                out RaycastHit hit, distance, wallMask))
        {
            target = hit.point - dir.normalized * 0.3f;
        }

        return target;
    }

    void UpdateFollow()
    {
        if (_isGrabbed) return;

        Vector3 target = GetTargetPosition();
        if (Vector3.Distance(transform.position, target) > 0.2f)
        {
            transform.position = Vector3.SmoothDamp(
                transform.position, target, ref _velocity, 1f / followSpeed, 2f);
        }
        else
        {
            _velocity = Vector3.zero;
        }

        PushAwayFromPlayer();
        FacePlayer();
    }

    // Return to player after throw
    void UpdateReturn()
    {
        Vector3 forward = playerHead.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.001f) forward = Vector3.forward;
        forward.Normalize();

        Vector3 right = Quaternion.Euler(0, 90, 0) * forward;

        _targetPos = playerHead.position
                   + forward * forwardOffset
                   + right   * rightOffset
                   + Vector3.up * heightOffset;

        transform.position = Vector3.SmoothDamp(
            transform.position, _targetPos, ref _velocity, 0.3f, 4f);

        PushAwayFromPlayer();
        FacePlayer();

        if (Vector3.Distance(transform.position, _targetPos) < 0.15f)
        {
            if (_rb != null) { _rb.isKinematic = false; _rb.useGravity = false; }
            _velocity = Vector3.zero;
            _state    = BotState.Following;
        }
    }

    void PushAwayFromPlayer()
    {
        float dist = Vector3.Distance(transform.position, playerHead.position);
        if (dist < minDistanceFromPlayer)
        {
            Vector3 pushDir = (transform.position - playerHead.position).normalized;
            if (pushDir.sqrMagnitude < 0.001f) pushDir = playerHead.forward;
            transform.position = playerHead.position + pushDir * minDistanceFromPlayer;
        }
    }

    void FacePlayer()
    {
        Vector3 lookDir = playerHead.position - transform.position;
        lookDir.y = 0f;
        if (lookDir.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(lookDir),
                Time.deltaTime * rotateSpeed);
        }
    }

    // Bob and hand animations
    void UpdateBob()
    {
        if (_isGrabbed || faceContainer == null) return;
        _bobTimer += Time.deltaTime * _currentBobSpeed;
        Vector3 local = faceContainer.localPosition;
        local.y = Mathf.Sin(_bobTimer) * _currentBobAmount * 0.5f;
        faceContainer.localPosition = local;
    }

    void UpdateHands()
    {
        if (_isGrabbed || leftHand == null || rightHand == null) return;

        _handWaveTimer += Time.deltaTime;

        if (_state == BotState.Excited)
        {
            float wave = Mathf.Sin(_handWaveTimer * 6f) * 0.08f;
            leftHand.localPosition  = _leftHandBase  + Vector3.up *  wave;
            rightHand.localPosition = _rightHandBase + Vector3.up * -wave;
        }
        else
        {
            float drift = Mathf.Sin(_handWaveTimer * 0.8f) * 0.02f;
            leftHand.localPosition  = Vector3.Lerp(leftHand.localPosition,
                _leftHandBase  + Vector3.up *  drift, Time.deltaTime * 3f);
            rightHand.localPosition = Vector3.Lerp(rightHand.localPosition,
                _rightHandBase + Vector3.up * -drift, Time.deltaTime * 3f);
        }
    }

    // Label position and billboard
    void UpdateLabel()
    {
        if (_labelInstance == null || !_labelInstance.activeSelf) return;

        _labelInstance.transform.position = transform.position
                                          + transform.right * labelRightOffset
                                          + Vector3.up      * labelOffsetY;

        Transform head = playerHead != null ? playerHead : Camera.main?.transform;
        if (head != null)
        {
            Vector3 dir = _labelInstance.transform.position - head.position;
            if (dir.sqrMagnitude > 0.001f)
                _labelInstance.transform.rotation = Quaternion.LookRotation(dir);
        }
    }

    // Show item word hint
    public void ShowItemHint(WordDataSO wordData)
    {
        if (_state == BotState.Excited) return;
        if (interactionMenu != null && interactionMenu.gameObject.activeSelf) return;
        if (_labelDisplay == null || _labelInstance == null || wordData == null) return;

        _labelDisplay.SetWord(wordData);
        _labelInstance.SetActive(true);
        _showingHint = true;
    }

    public void HideItemHint()
    {
        if (!_showingHint) return;
        _showingHint = false;
        if (_labelInstance != null) _labelInstance.SetActive(false);
    }

    public void OnItemDetected(WordDataSO wordData)
    {
        if (_state == BotState.Thrown || _state == BotState.Returning) return;
        StopAllCoroutines();
        StartCoroutine(ReactToItem(wordData));
    }

    // React to item shown by player
    IEnumerator ReactToItem(WordDataSO wordData)
    {
        _showingHint = false;
        ForceState(BotState.Excited);

        if (_labelDisplay != null && wordData != null)
        {
            _labelDisplay.SetWord(wordData);
            _labelInstance.SetActive(true);
        }

        yield return new WaitForSeconds(0.3f);
        if (wordData?.pronunciation != null)
            audioSource.PlayOneShot(wordData.pronunciation);

        yield return new WaitForSeconds(
            wordData?.pronunciation != null ? wordData.pronunciation.length : 1.5f);

        var director = FindFirstObjectByType<PrologueDirector>();
        director?.SetItemShownToBot();

        if (interactionMenu != null)
        {
            interactionMenu.Show(
                wordData,
                onNevermind:  () => ForceState(BotState.Following),
                onRatingDone: () =>
                {
                    director?.SetPronunciationDone();
                    ForceState(BotState.Following);
                });
        }
        else
        {
            ForceState(BotState.Following);
            yield return new WaitForSeconds(1.5f);
            if (_labelInstance != null) _labelInstance.SetActive(false);
        }
    }

    // Grab and throw
    void OnGrabbed(SelectEnterEventArgs args)
    {
        _isGrabbed = true;
        _state     = BotState.Thrown;
        _velocity  = Vector3.zero;
        StopAllCoroutines();
        if (_labelInstance != null) _labelInstance.SetActive(false);
        SetGlowColor(new Color(1f, 0.4f, 0.4f));
    }

    void OnReleased(SelectExitEventArgs args)
    {
        _isGrabbed = false;
        SetGlowColor(new Color(0.3f, 1f, 0.5f));
        FindFirstObjectByType<PrologueDirector>()?.SetKBotThrown();
        StartCoroutine(ReturnAfterDelay());
    }

    IEnumerator ReturnAfterDelay()
    {
        yield return new WaitForSeconds(returnDelay);

        _state            = BotState.Returning;
        _currentBobAmount = idleBobAmount;
        _currentBobSpeed  = idleBobSpeed;
        SetGlowColor(new Color(0.49f, 0.78f, 0.89f));

        if (_rb != null)
        {
            _rb.linearVelocity  = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
            _rb.useGravity      = false;
            _rb.isKinematic     = true;
        }
    }

    void SetGlowColor(Color color)
    {
        if (bodyRenderer == null) return;
        bodyRenderer.material.SetColor("_EmissionColor", color * 1.5f);
    }
}
