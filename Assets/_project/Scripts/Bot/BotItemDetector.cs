using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class BotItemDetector : MonoBehaviour
{
    public BotController bot;
    public float detectionCooldown = 2f;

    float _lastDetectionTime = -99f;

    void OnTriggerStay(Collider other)
    {
        if (bot == null) return;
        if (Time.time - _lastDetectionTime < detectionCooldown) return;

        var grab = other.GetComponent<XRGrabInteractable>();
        if (grab == null || !grab.isSelected) return;

        var label = other.GetComponent<FloatingLabel>();
        if (label == null || label.wordData == null) return;

        _lastDetectionTime = Time.time;
        bot.OnItemDetected(label.wordData);

        var director = FindFirstObjectByType<PrologueDirector>();
        director?.SetItemShownToBot();
    }
}