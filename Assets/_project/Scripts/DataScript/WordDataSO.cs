using UnityEngine;

[CreateAssetMenu(menuName = "KoreanVR/Word Data")]
public class WordDataSO : ScriptableObject
{
    [Header("Text")]
    public string hangul;       
    public string romanized;      
    public string indonesian;      

    [Header("Audio")]
    public AudioClip pronunciation;
}