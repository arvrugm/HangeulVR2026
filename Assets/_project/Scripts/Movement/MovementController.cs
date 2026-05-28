using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;
using UnityEngine.InputSystem;

public class MovementController : MonoBehaviour
{
    // ── Settings ──────────────────────────────────────────────
    [Header("Settings Asset")]
    public MovementSettings settings;

    // ── Providers ─────────────────────────────────────────────
    [Header("Locomotion Providers")]
    public DynamicMoveProvider continuousMove;
    public ContinuousTurnProvider continuousTurn;
    public SnapTurnProvider snapTurn;
    public TeleportationProvider teleportProvider;

    // ── Teleport interactors ──────────────────────────────────
    [Header("Teleport Interactor GameObjects")]
    public GameObject leftTeleportInteractor;
    public GameObject rightTeleportInteractor;

    // ── Comfort ───────────────────────────────────────────────
    [Header("Comfort - Acceleration")]
    public float accelerationTime = 0.15f;
    public float decelerationTime = 0.08f;

    [Header("Comfort - Input")]
    public InputActionReference leftMoveAction;

    // ── Internal ──────────────────────────────────────────────
    float _currentSpeedMultiplier = 0f;
    float _baseSpeed;

    [Header("Speed")]
    public float defaultMoveSpeed = 2f;

    // ─────────────────────────────────────────────────────────

    void Start()
    {
        if (continuousMove != null)
        {
            // use component value if set, otherwise use default
            _baseSpeed = continuousMove.moveSpeed > 0
                ? continuousMove.moveSpeed
                : defaultMoveSpeed;

            // make sure the component has a valid speed
            continuousMove.moveSpeed = _baseSpeed;
        }

        Invoke(nameof(ApplyMode), 0.3f);
    }

    void OnEnable()
    {
        Invoke(nameof(ApplyMode), 0.1f);
    }

    void Update()
    {
        if (settings == null || continuousMove == null) return;
        if (settings.useTeleport) return;

        // read move input
        bool hasInput = false;
        if (leftMoveAction != null)
        {
            hasInput = leftMoveAction.action
                .ReadValue<Vector2>().magnitude > 0.1f;
        }

        // smooth acceleration
        float target = hasInput ? 1f : 0f;
        float rate = hasInput
            ? (1f / accelerationTime)
            : (1f / decelerationTime);

        _currentSpeedMultiplier = Mathf.MoveTowards(
            _currentSpeedMultiplier, target,
            rate * Time.deltaTime);

        continuousMove.moveSpeed = _baseSpeed * _currentSpeedMultiplier;
    }

    // ── Public API ────────────────────────────────────────────

    public void ApplyMode()
    {
        if (settings == null)
        {
            Debug.LogError("[MovementController] settings asset is NULL");
            return;
        }

        bool tp = settings.useTeleport;
        Debug.Log($"[MovementController] ApplyMode — useTeleport = {tp}");

        // movement
        if (continuousMove != null)
            continuousMove.enabled = !tp;
        else
            Debug.LogWarning("[MovementController] continuousMove is NULL");

        // turn — both always on
        if (continuousTurn != null)
            continuousTurn.enabled = true;
        else
            Debug.LogWarning("[MovementController] continuousTurn is NULL");

        if (snapTurn != null)
            snapTurn.enabled = true;
        else
            Debug.LogWarning("[MovementController] snapTurn is NULL");

        // teleport
        if (teleportProvider != null)
            teleportProvider.enabled = tp;
        else
            Debug.LogWarning("[MovementController] teleportProvider is NULL");

        // teleport ray GameObjects
        if (leftTeleportInteractor != null)
            leftTeleportInteractor.SetActive(tp);
        else
            Debug.LogWarning("[MovementController] leftTeleportInteractor is NULL");

        if (rightTeleportInteractor != null)
            rightTeleportInteractor.SetActive(tp);
        else
            Debug.LogWarning("[MovementController] rightTeleportInteractor is NULL");

        // reset speed multiplier when switching modes
        _currentSpeedMultiplier = tp ? 0f : 1f;
        if (continuousMove != null)
            continuousMove.moveSpeed = _baseSpeed;
    }

    public void ToggleMode()
    {
        if (settings == null) return;
        settings.useTeleport = !settings.useTeleport;
        ApplyMode();
    }

    // ── Locomotion lock (used by HUD menu) ───────────────────

    public void SetMovementEnabled(bool active)
    {
        if (continuousMove != null)
            continuousMove.enabled = active && !settings.useTeleport;

        if (teleportProvider != null)
            teleportProvider.enabled = active && settings.useTeleport;

        if (leftTeleportInteractor != null)
            leftTeleportInteractor.SetActive(active && settings.useTeleport);

        if (rightTeleportInteractor != null)
            rightTeleportInteractor.SetActive(active && settings.useTeleport);
    }
}