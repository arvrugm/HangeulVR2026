using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;

public class SceneTransition : MonoBehaviour
{
    public static SceneTransition Instance;

    [Header("UI References")]
    [SerializeField] private CanvasGroup fadeCanvasGroup;
    [SerializeField] private GameObject loadingSpinner;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void LoadLevel(string sceneName)
    {
        StartCoroutine(TransitionRoutine(sceneName));
    }

    private IEnumerator TransitionRoutine(string sceneName)
    {
        // Fade to black(Timer as duration)
        float timer = 0f;
        while (timer < 0.5f)
        {
            timer += Time.deltaTime;
            fadeCanvasGroup.alpha = Mathf.Lerp(0, 1, timer / 0.5f);
            yield return null;
        }
        fadeCanvasGroup.alpha = 1;

        if (loadingSpinner) loadingSpinner.SetActive(true);

        // Async Load
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

        // Prevent scene from activating until scene ready
        operation.allowSceneActivation = false;
        while (operation.progress < 0.9f)
        {
            yield return null;
        }

        // 3. Clean up memory
        System.GC.Collect();

        operation.allowSceneActivation = true;

        yield return null;

        // Fade In
        if (loadingSpinner) loadingSpinner.SetActive(false);
        timer = 0f;
        while (timer < 0.5f)
        {
            timer += Time.deltaTime;
            fadeCanvasGroup.alpha = Mathf.Lerp(1, 0, timer / 0.5f);
            yield return null;
        }
        fadeCanvasGroup.alpha = 0;
    }
}