using System;
using System.Collections;
using UnityEngine;

// Vosk RecognitionListener proxy (Android device only)
#if UNITY_ANDROID && !UNITY_EDITOR
class VoskListener : AndroidJavaProxy
{
    public string LastResult { get; private set; } = "";
    public bool   IsDone     { get; private set; }

    public VoskListener() : base("org.vosk.android.RecognitionListener") { }

    public void Reset() { LastResult = ""; IsDone = false; }

    void onPartialResult(string hypothesis) { }

    void onResult(string hypothesis)
    {
        string t = ParseText(hypothesis);
        if (!string.IsNullOrWhiteSpace(t)) { LastResult = t; IsDone = true; }
    }

    void onFinalResult(string hypothesis)
    {
        LastResult = ParseText(hypothesis);
        IsDone = true;
    }

    void onError(AndroidJavaObject exception) { IsDone = true; }
    void onTimeout()                          { IsDone = true; }

    // Parse {"text": "..."} without a JSON library
    static string ParseText(string json)
    {
        const string key = "\"text\"";
        int ki = json.IndexOf(key); if (ki < 0) return "";
        int co = json.IndexOf(':', ki + key.Length); if (co < 0) return "";
        int q1 = json.IndexOf('"', co + 1); if (q1 < 0) return "";
        int q2 = json.IndexOf('"', q1 + 1); if (q2 < 0) return "";
        return json.Substring(q1 + 1, q2 - q1 - 1);
    }
}
#endif

public class PronunciationRater : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Maximum seconds to wait for speech before timing out.")]
    public float timeoutSeconds = 7f;

    bool _busy;
    Action<float, float> onWaiting;

#if UNITY_ANDROID && !UNITY_EDITOR
    AndroidJavaObject _recognizer;
    AndroidJavaObject _speechService;
    VoskListener      _listener;
#endif

    public void StartRating(WordDataSO word, Action<int, string> onComplete,
                             Action<float, float> onModelWaiting = null)
    {
        if (_busy) Cancel();
        onWaiting = onModelWaiting;
        StartCoroutine(DoRecognition(word, onComplete));
    }

    public void Cancel()
    {
        StopAllCoroutines();
        _busy = false;
#if UNITY_ANDROID && !UNITY_EDITOR
        ShutdownService();
#endif
    }

    // Recognition coroutine
    IEnumerator DoRecognition(WordDataSO word, Action<int, string> onComplete)
    {
        _busy = true;

#if UNITY_ANDROID && !UNITY_EDITOR

        if (VoskModelInstaller.Instance == null)
        {
            _busy = false;
            onComplete?.Invoke(0, "(VoskManager tidak ada di scene)");
            yield break;
        }

        if (VoskModelInstaller.InstallFailed)
        {
            _busy = false;
            onComplete?.Invoke(0, "ERR: " + (VoskModelInstaller.LastError ?? "instalasi gagal"));
            yield break;
        }

        // Wait for model install to finish (first run only)
        float waitModel = 0f, waitLimit = 180f, lastReport = 5f;
        while (!VoskModelInstaller.IsReady && !VoskModelInstaller.InstallFailed && waitModel < waitLimit)
        {
            waitModel += Time.deltaTime;
            if (waitModel >= lastReport) { onWaiting?.Invoke(waitModel, waitLimit); lastReport += 5f; }
            yield return null;
        }

        if (VoskModelInstaller.InstallFailed || !VoskModelInstaller.IsReady || VoskModelInstaller.VoskModel == null)
        {
            _busy = false;
            onComplete?.Invoke(0, "ERR: " + (VoskModelInstaller.LastError ?? "model tidak siap setelah timeout"));
            yield break;
        }

        // Init Recognizer and SpeechService
        bool initDone = false, initError = false;
        _listener = new VoskListener();
        _listener.Reset();

        var activity = new AndroidJavaClass("com.unity3d.player.UnityPlayer")
                           .GetStatic<AndroidJavaObject>("currentActivity");

        activity.Call("runOnUiThread", new AndroidJavaRunnable(() =>
        {
            try
            {
                _recognizer    = new AndroidJavaObject("org.vosk.Recognizer",
                                     VoskModelInstaller.VoskModel, 16000.0f);
                _speechService = new AndroidJavaObject("org.vosk.android.SpeechService",
                                     _recognizer, 16000.0f);
                _speechService.Call<bool>("startListening", _listener);
            }
            catch (Exception e)
            {
                Debug.LogError("[Vosk] SpeechService init failed: " + e.Message);
                initError = true;
            }
            finally { initDone = true; }
        }));

        float initWait = 0f;
        while (!initDone && initWait < 3f) { initWait += Time.deltaTime; yield return null; }

        if (initError)
        {
            _busy = false;
            onComplete?.Invoke(0, "(gagal mulai merekam)");
            yield break;
        }

        // Wait for result or timeout
        float elapsed = 0f;
        while (_listener != null && !_listener.IsDone && elapsed < timeoutSeconds)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }

        string recognized = _listener?.LastResult ?? "";
        ShutdownService();

#else
        // Editor mock — pretend user said the word correctly
        yield return new WaitForSeconds(1.5f);
        string recognized = word?.hangul ?? "";
#endif

        _busy = false;
        string display = string.IsNullOrWhiteSpace(recognized) ? "(tidak terdengar)" : recognized;
        onComplete?.Invoke(Score(recognized, word), display);
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    // Cleanup Vosk service
    void ShutdownService()
    {
        try   { _speechService?.Call("stop"); _speechService?.Call("shutdown"); }
        catch { }
        finally
        {
            _speechService?.Dispose(); _speechService = null;
            _recognizer?.Dispose();   _recognizer    = null;
            _listener = null;
        }
    }
#endif

    // Scoring — best match across all tokens handles extra/repeated words
    static int Score(string recognized, WordDataSO word)
    {
        if (word == null || string.IsNullOrWhiteSpace(recognized)) return 0;

        recognized = recognized.Trim().ToLower();
        string hangul    = (word.hangul    ?? "").Trim().ToLower();
        string romanized = (word.romanized ?? "").Trim().ToLower();

        if (recognized == hangul || recognized == romanized) return 100;

        int best = Mathf.Max(
            LevenshteinSimilarity(recognized, hangul),
            LevenshteinSimilarity(recognized, romanized));

        string[] tokens = recognized.Split(
            new char[] { ' ', ',', '.', '?', '!', '\n', '\r' },
            System.StringSplitOptions.RemoveEmptyEntries);

        foreach (string token in tokens)
        {
            if (token == hangul || token == romanized) return 100;
            int s = Mathf.Max(
                LevenshteinSimilarity(token, hangul),
                LevenshteinSimilarity(token, romanized));
            if (s > best) best = s;
        }

        return best;
    }

    static int LevenshteinSimilarity(string a, string b)
    {
        if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b)) return 0;
        float ratio = 1f - (float)LevenshteinDistance(a, b) / Mathf.Max(a.Length, b.Length);
        return Mathf.RoundToInt(ratio * 100f);
    }

    static int LevenshteinDistance(string a, string b)
    {
        int[,] dp = new int[a.Length + 1, b.Length + 1];
        for (int i = 0; i <= a.Length; i++) dp[i, 0] = i;
        for (int j = 0; j <= b.Length; j++) dp[0, j] = j;
        for (int i = 1; i <= a.Length; i++)
            for (int j = 1; j <= b.Length; j++)
                dp[i, j] = a[i-1] == b[j-1]
                    ? dp[i-1, j-1]
                    : 1 + Mathf.Min(dp[i-1, j], Mathf.Min(dp[i, j-1], dp[i-1, j-1]));
        return dp[a.Length, b.Length];
    }

    void OnDestroy() => Cancel();
}
