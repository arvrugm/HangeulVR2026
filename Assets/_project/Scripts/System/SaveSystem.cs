// Assets/Scripts/Data/SaveSystem.cs
using UnityEngine;

public static class SaveSystem
{
    public static void Save(PlayerDataSO data)
    {
        PlayerPrefs.SetString("playerName", data.playerName);
        PlayerPrefs.SetInt("currentChapter", data.currentChapter);
        PlayerPrefs.SetInt("prologueComplete", data.prologueComplete ? 1 : 0);
        PlayerPrefs.SetInt("classroomComplete", data.classroomComplete ? 1 : 0);
        PlayerPrefs.SetInt("marketComplete", data.marketComplete ? 1 : 0);
        PlayerPrefs.Save();
        Debug.Log($"[Save] Saved — chapter {data.currentChapter}");
    }

    public static void Load(PlayerDataSO data)
    {
        data.playerName = PlayerPrefs.GetString("playerName", "");
        data.currentChapter = PlayerPrefs.GetInt("currentChapter", 0);
        data.prologueComplete = PlayerPrefs.GetInt("prologueComplete", 0) == 1;
        data.classroomComplete = PlayerPrefs.GetInt("classroomComplete", 0) == 1;
        data.marketComplete = PlayerPrefs.GetInt("marketComplete", 0) == 1;
        Debug.Log($"[Save] Loaded — chapter {data.currentChapter}, name '{data.playerName}'");
    }

    public static void DeleteSave()
    {
        PlayerPrefs.DeleteAll();
        Debug.Log("[Save] Save deleted");
    }
}