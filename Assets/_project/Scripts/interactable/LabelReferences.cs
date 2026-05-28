using UnityEngine;
using TMPro;

// Sits on the FloatingLabelPrefab root
// so FloatingLabel.cs can find the text fields reliably
public class LabelReferences : MonoBehaviour
{
    public TextMeshProUGUI hangulText;
    public TextMeshProUGUI romanizedText;
    public TextMeshProUGUI indonesianText;
    public CanvasGroup canvasGroup;
}