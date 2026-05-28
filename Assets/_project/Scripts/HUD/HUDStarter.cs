using UnityEngine;

public class HUDStarter : MonoBehaviour
{
    public string initialQuestText = "";

    void Start()
    {
        gameObject.SetActive(true);

        var hud = GetComponent<HUDController>();
        if (hud != null && !string.IsNullOrEmpty(initialQuestText))
            hud.SetQuestText(initialQuestText);
    }
}