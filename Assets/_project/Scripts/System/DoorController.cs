using UnityEngine;

public class DoorController : MonoBehaviour
{
    [Header("Chapter")]
    public int chapterIndex;

    [Header("Door visuals")]
    public Animator doorAnimator;
    public GameObject lockedIndicator;
    public GameObject unlockedIndicator;

    bool _unlocked = false;

    // Call this manually for now to test
    // PlacementTable system will call it later
    public void UnlockDoor()
    {
        if (_unlocked) return;
        _unlocked = true;

        if (doorAnimator != null) doorAnimator.SetTrigger("Open");
        if (lockedIndicator != null) lockedIndicator.SetActive(false);
        if (unlockedIndicator != null) unlockedIndicator.SetActive(true);

        var bot = FindFirstObjectByType<BotController>();
        if (bot != null) bot.OnDoorUnlocked();

        Debug.Log($"[Door] Chapter {chapterIndex} unlocked");
    }

    void OnTriggerEnter(Collider other)
    {
        if (!_unlocked) return;
        if (!other.CompareTag("Player")) return;
        GameManager.Instance.OnDoorUnlocked(chapterIndex);
    }
}