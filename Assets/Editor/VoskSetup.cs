#if UNITY_EDITOR
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class VoskSetup
{
    const string ModelFolderName = "vosk-model-ko";
    const string FilelistName    = "filelist.txt";

    // Auto-run before every build
    class BuildPreprocessor : IPreprocessBuildWithReport
    {
        public int callbackOrder => 0;
        public void OnPreprocessBuild(BuildReport report) => GenerateFilelist(silent: true);
    }

    [MenuItem("Tools/Vosk/Check model folder")]
    static void CheckModelFolder()
    {
        string path = Path.Combine(Application.streamingAssetsPath, ModelFolderName);

        if (!Directory.Exists(path))
        {
            EditorUtility.DisplayDialog("Vosk — Model Not Found",
                "Folder tidak ditemukan:\n" + path +
                "\n\nLangkah:\n" +
                "1. Download vosk-model-small-ko-0.22.zip\n" +
                "2. Ekstrak isinya ke Assets/StreamingAssets/vosk-model-ko/",
                "OK");
            return;
        }

        int count = Directory.GetFiles(path, "*", SearchOption.AllDirectories)
            .Count(f => !f.EndsWith(".meta") && !f.EndsWith(FilelistName));

        EditorUtility.DisplayDialog("Vosk — Model Found",
            $"Model ditemukan di:\n{path}\n\n{count} file terdeteksi.\nSiap untuk build.", "OK");
    }

    [MenuItem("Tools/Vosk/Generate filelist.txt")]
    static void GenerateFilelistMenu() => GenerateFilelist(silent: false);

    [MenuItem("Tools/Vosk/Clear installed flag (force re-install on device)")]
    static void ClearInstalledFlag()
    {
        EditorUtility.DisplayDialog("Vosk",
            "Untuk memaksa re-install di device:\n" +
            "Hapus app dari Quest lalu install ulang.\n\n" +
            "Atau via ADB:\n" +
            "adb shell rm /sdcard/Android/data/<pkg>/files/vosk_model_ready.flag",
            "OK");
    }

    public static void GenerateFilelist(bool silent = false)
    {
        string modelPath    = Path.Combine(Application.streamingAssetsPath, ModelFolderName);
        string filelistPath = Path.Combine(modelPath, FilelistName);

        if (!Directory.Exists(modelPath))
        {
            if (!silent)
                EditorUtility.DisplayDialog("Vosk",
                    "Folder vosk-model-ko tidak ditemukan di StreamingAssets.", "OK");
            return;
        }

        var files = Directory.GetFiles(modelPath, "*", SearchOption.AllDirectories)
            .Where(f => !f.EndsWith(".meta") && !Path.GetFileName(f).Equals(FilelistName))
            .Select(f => f.Replace(modelPath, "")
                          .TrimStart(Path.DirectorySeparatorChar, '/')
                          .Replace(Path.DirectorySeparatorChar, '/'))
            .OrderBy(f => f)
            .ToArray();

        File.WriteAllLines(filelistPath, files);
        AssetDatabase.Refresh();

        if (!silent)
            EditorUtility.DisplayDialog("Vosk", $"filelist.txt dibuat dengan {files.Length} file.", "OK");
        else
            Debug.Log($"[Vosk] filelist.txt generated — {files.Length} files");
    }
}
#endif
