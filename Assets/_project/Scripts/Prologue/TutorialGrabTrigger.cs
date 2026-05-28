using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class TutorialGrabTrigger : MonoBehaviour
{
    public TutorialManager tm;
    void Start()
    {
        GetComponent<XRGrabInteractable>()
            .selectEntered.AddListener(_ => tm.grabComplete = true);
    }
}
