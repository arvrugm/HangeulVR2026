using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;

public class VoskModelInstaller : MonoBehaviour
{
    public static VoskModelInstaller Instance { get; private set; }
    public static bool   IsReady       { get; private set; }
    public static bool   InstallFailed { get; private set; }
    public static string LastError     { get; private set; }
    public static string ModelPath     { get; private set; }

#if UNITY_ANDROID && !UNITY_EDITOR
    public static AndroidJavaObject VoskModel { get; private set; }
#endif

    [Header("Status UI")]
    public TMPro.TextMeshProUGUI statusText;

    const string ModelFolderName = "vosk-model-ko";
    const string ReadyFlagFile   = "vosk_model_ready.flag";

    void Awake()
    {
        // Singleton — persist across scenes
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start() => StartCoroutine(Setup());

    IEnumerator Setup()
    {
#if UNITY_EDITOR
        ModelPath = Path.Combine(Application.streamingAssetsPath, ModelFolderName);
        Log("Editor: skipping install, using StreamingAssets directly");
        IsReady = true;
        yield break;

#else
        string destRoot = Path.Combine(Application.persistentDataPath, ModelFolderName);
        string flagPath = Path.Combine(Application.persistentDataPath, ReadyFlagFile);
        ModelPath = destRoot;

        // Request microphone permission
#if UNITY_ANDROID
        if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(
                UnityEngine.Android.Permission.Microphone))
        {
            Log("Meminta izin mikrofon...");
            UnityEngine.Android.Permission.RequestUserPermission(
                UnityEngine.Android.Permission.Microphone);
            yield return new WaitForSeconds(1.5f);
        }
#endif

        // Already installed — just load
        if (File.Exists(flagPath))
        {
            Log("Model sudah terpasang, memuat...");
            yield return LoadModel();
            yield break;
        }

        // Read filelist.txt
        Log("Membaca daftar file model...");
        string filelistUrl = Application.streamingAssetsPath + "/" + ModelFolderName + "/filelist.txt";
        List<string> files = null;

        using (var req = UnityWebRequest.Get(filelistUrl))
        {
            yield return req.SendWebRequest();
            if (req.result == UnityWebRequest.Result.Success)
            {
                files = req.downloadHandler.text
                    .Split('\n')
                    .Select(l => l.Trim())
                    .Where(l => l.Length > 0 && l != "filelist.txt")
                    .ToList();
            }
        }

        if (files == null || files.Count == 0)
        {
            LastError     = "filelist.txt tidak ditemukan atau kosong";
            InstallFailed = true;
            Log("ERROR: " + LastError + "\nDi Unity Editor: Tools → Vosk → Generate filelist.txt");
            yield break;
        }

        // Copy files to persistent storage
        int total = files.Count;
        for (int i = 0; i < total; i++)
        {
            string rel  = files[i];
            string src  = Application.streamingAssetsPath + "/" + ModelFolderName + "/" + rel;
            string dest = Path.Combine(destRoot, rel.Replace('/', Path.DirectorySeparatorChar));

            Directory.CreateDirectory(Path.GetDirectoryName(dest));

            using (var req = UnityWebRequest.Get(src))
            {
                yield return req.SendWebRequest();

                if (req.result != UnityWebRequest.Result.Success)
                {
                    LastError     = $"gagal menyalin: {rel} | {req.error} | HTTP {req.responseCode}";
                    InstallFailed = true;
                    Log("ERROR: " + LastError);
                    yield break;
                }

                File.WriteAllBytes(dest, req.downloadHandler.data);
            }

            Log($"Memasang model... {(float)(i+1)/total*100f:0}%  ({i+1}/{total})");
            yield return null;
        }

        File.WriteAllText(flagPath, "ready");
        Log("Instalasi selesai!");
        yield return LoadModel();
#endif
    }

    // Load Vosk model on the UI thread
    IEnumerator LoadModel()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        Log("Memuat model bahasa Vosk...");

        // Verify key file exists before loading
        string checkFile = Path.Combine(ModelPath, "am", "final.mdl");
        if (!File.Exists(checkFile))
        {
            LastError     = $"am/final.mdl tidak ada di:\n{ModelPath}";
            InstallFailed = true;
            Log("ERROR: " + LastError);
            yield break;
        }

        bool   done        = false;
        bool   error       = false;
        string errorDetail = "";

        var activity = new AndroidJavaClass("com.unity3d.player.UnityPlayer")
                           .GetStatic<AndroidJavaObject>("currentActivity");

        activity.Call("runOnUiThread", new AndroidJavaRunnable(() =>
        {
            try   { VoskModel = new AndroidJavaObject("org.vosk.Model", ModelPath); }
            catch (Exception e)
            {
                errorDetail = e.GetType().Name + ": " + e.Message;
                Debug.LogError("[Vosk] " + errorDetail);
                error = true;
            }
            finally { done = true; }
        }));

        while (!done) yield return null;

        if (error)
        {
            LastError     = errorDetail;
            InstallFailed = true;
            Log("ERROR: " + LastError);
            yield break;
        }
#endif
        Log("Vosk siap ✓");
        IsReady = true;
        yield break;
    }

    void Log(string msg)
    {
        if (statusText != null) statusText.text = msg;
        Debug.Log("[Vosk] " + msg);
    }

    void OnDestroy()
    {
        if (Instance != this) return;
#if UNITY_ANDROID && !UNITY_EDITOR
        VoskModel?.Dispose();
        VoskModel = null;
#endif
        IsReady  = false;
        Instance = null;
    }
}
