using UnityEngine;

[CreateAssetMenu(menuName = "KoreanVR/Player Data")]
public class PlayerDataSO : ScriptableObject
{
    public string playerName = "";
    public int currentChapter = 0;
    public bool prologueComplete;
    public bool classroomComplete;
    public bool marketComplete;

    public bool HasSave => !string.IsNullOrEmpty(playerName);

    public void ResetAll()
    {
        playerName = "";
        currentChapter = 0;
        prologueComplete = false;
        classroomComplete = false;
        marketComplete = false;
    }
}