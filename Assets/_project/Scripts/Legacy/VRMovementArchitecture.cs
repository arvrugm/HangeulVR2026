using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning;

public class VRMovementArchitecture : MonoBehaviour
{
    [Header("Movement Components")]
    // We use 'MonoBehaviour' or 'LocomotionProvider' if the specific 
    // class name is giving namespace errors.
    [SerializeField] private MonoBehaviour smoothMove;
    [SerializeField] private TeleportationProvider teleportMove;
    [SerializeField] private SnapTurnProvider snapTurn;

    public void SetMovementMode(bool useSmoothMove)
    {
        // Rationale: Using .enabled toggles the provider on the Quest 2 
        // to save battery and processing power.
        if (smoothMove != null) smoothMove.enabled = useSmoothMove;
        if (teleportMove != null) teleportMove.enabled = !useSmoothMove;

        if (snapTurn != null) snapTurn.enabled = true;
    }
}