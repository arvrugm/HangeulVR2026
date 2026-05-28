using UnityEngine;
using TMPro;

public class BotLabelDisplay : MonoBehaviour
{
    public TextMeshProUGUI hangulText;
    public TextMeshProUGUI romanizedText;
    public TextMeshProUGUI indonesianText;

    public void SetWord(WordDataSO wordData)
    {
        if (wordData == null) return;
        if (hangulText     != null) hangulText.text     = wordData.hangul;
        if (romanizedText  != null) romanizedText.text  = wordData.romanized;
        if (indonesianText != null) indonesianText.text = wordData.indonesian;
    }
}
