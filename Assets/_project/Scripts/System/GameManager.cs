// Assets/Scripts/GameManager.cs
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Data")]
    public PlayerDataSO playerData;

    [Header("Debug")]
    public bool debugMode = true;   // keep true for now

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SaveSystem.Load(playerData);
    }

    // ── Called from main menu buttons ─────────────────────────

    public void StartNewGame()
    {
        playerData.ResetAll();
        SaveSystem.DeleteSave();
        SceneManager.LoadScene("Prologue");
    }

    public void ContinueGame()
    {
        if (!playerData.HasSave) return;
        SceneManager.LoadScene(ChapterToScene(playerData.currentChapter));
    }

    public void DebugLoadChapter(int chapter)
    {
        if (!debugMode) return;
        SceneManager.LoadScene(ChapterToScene(chapter));
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    // ── Called when player walks through chapter door ─────────

    public void OnDoorUnlocked(int completedChapter)
    {
        switch (completedChapter)
        {
            case 0: playerData.prologueComplete = true; break;
            case 1: playerData.classroomComplete = true; break;
            case 2: playerData.marketComplete = true; break;
        }
        playerData.currentChapter = completedChapter + 1;
        SaveSystem.Save(playerData);
        SceneManager.LoadScene(ChapterToScene(playerData.currentChapter));
    }

    // ── Called after name confirmed in Prologue ───────────────

    public void OnNameConfirmed(string name)
    {
        playerData.playerName = name;
        SaveSystem.Save(playerData);
    }

    public string ChapterToScene(int chapter)
    {
        return chapter switch
        {
            0 => "Prologue",
            1 => "Classroom",
            2 => "Market",
            3 => "FinalRoom",
            _ => "MainMenu"
        };
    }
}