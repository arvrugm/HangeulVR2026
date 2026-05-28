using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRBaseInteractable))]
[RequireComponent(typeof(FloatingLabel))]
public class ItemWordLabel : MonoBehaviour
{
    XRBaseInteractable _interactable;
    WordDataSO         _wordData;
    int                _hoverCount = 0;
    bool               _isSelected = false;

    void Awake()
    {
        _wordData     = GetComponent<FloatingLabel>().wordData;
        _interactable = GetComponent<XRBaseInteractable>();

        _interactable.hoverEntered.AddListener(OnHoverEnter);
        _interactable.hoverExited.AddListener(OnHoverExit);
        _interactable.selectEntered.AddListener(OnSelectEnter);
        _interactable.selectExited.AddListener(OnSelectExit);
    }

    void OnDestroy()
    {
        if (_interactable == null) return;
        _interactable.hoverEntered.RemoveListener(OnHoverEnter);
        _interactable.hoverExited.RemoveListener(OnHoverExit);
        _interactable.selectEntered.RemoveListener(OnSelectEnter);
        _interactable.selectExited.RemoveListener(OnSelectExit);
    }

    void OnHoverEnter(HoverEnterEventArgs args)
    {
        _hoverCount++;
        BotController.Instance?.ShowItemHint(_wordData);
    }

    void OnHoverExit(HoverExitEventArgs args)
    {
        _hoverCount = Mathf.Max(0, _hoverCount - 1);
        if (_hoverCount == 0 && !_isSelected)
            BotController.Instance?.HideItemHint();
    }

    void OnSelectEnter(SelectEnterEventArgs args)
    {
        _isSelected = true;
        BotController.Instance?.ShowItemHint(_wordData);
    }

    void OnSelectExit(SelectExitEventArgs args)
    {
        _isSelected = false;
        if (_hoverCount == 0)
            BotController.Instance?.HideItemHint();
    }
}
