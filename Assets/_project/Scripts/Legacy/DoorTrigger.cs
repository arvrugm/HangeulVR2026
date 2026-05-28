using UnityEngine;

public class DoorTrigger : MonoBehaviour
{
    [Tooltip("Exact name of the scene to load")]
    [SerializeField] private string targetSceneName;

    // Safety: Only trigger if the "Player" enters, not a rolling pen.
    private void OnTriggerEnter(Collider other)
    {
        // Check if the object colliding is the Player
        // NOTE: You MUST set the tag "Player" on your XR Origin's Camera or Root object.
        if (other.CompareTag("Player"))
        {
            Debug.Log($"Player entered door. Loading {targetSceneName}...");

            // Call your existing singleton
            if (SceneTransition.Instance != null)
            {
                SceneTransition.Instance.LoadLevel(targetSceneName);
            }
            else
            {
                Debug.LogError("SceneLoader Instance not found! Did you start from the Bootstrap scene?");
            }
        }
    }
}