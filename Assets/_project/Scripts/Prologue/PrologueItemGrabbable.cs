using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class PrologueItemGrabbable : MonoBehaviour
{
    void Start()
    {
        var grab = GetComponent<XRGrabInteractable>();
        if (grab == null)
        {
            Debug.LogError("[PrologueItemGrabbable] No XRGrabInteractable on " + gameObject.name, this);
            return;
        }

        grab.selectEntered.AddListener(_ =>
        {
            var director = FindFirstObjectByType<PrologueDirector>();
            if (director != null)
                director.SetItemGrabbed();
        });
    }
}
