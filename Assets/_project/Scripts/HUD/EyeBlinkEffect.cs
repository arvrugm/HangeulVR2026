using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class EyeBlinkEffect : MonoBehaviour
{
    [Header("Lids")]
    public RectTransform topLid;
    public RectTransform bottomLid;

    [Header("Settings")]
    public float closedHeight = 600f;
    public float openHeight = 0f;
    public float blinkDuration = 02.5f;

    void Start()
    {
        // start closed
        SetLids(closedHeight);
    }

    // ── Public API ────────────────────────────────────────────

    // eyes closed → open (wake up)
    public IEnumerator OpenEyes(float duration = -1)
    {
        float dur = duration > 0 ? duration : blinkDuration;
        yield return AnimateLids(closedHeight, openHeight, dur);
    }

    // eyes open → closed
    public IEnumerator CloseEyes(float duration = -1)
    {
        float dur = duration > 0 ? duration : blinkDuration;
        yield return AnimateLids(openHeight, closedHeight, dur);
    }

    // full blink: close then open
    public IEnumerator Blink(float closeTime = 1f, float holdTime = 0.5f,
                              float openTime = 1f)
    {
        yield return CloseEyes(closeTime);
        yield return new WaitForSeconds(holdTime);
        yield return OpenEyes(openTime);
    }

    // instant black screen
    public void SetClosed() => SetLids(closedHeight);
    public void SetOpen() => SetLids(openHeight);

    // ── Internal ──────────────────────────────────────────────

    void SetLids(float height)
    {
        topLid.sizeDelta = new Vector2(topLid.sizeDelta.x, height);
        bottomLid.sizeDelta = new Vector2(bottomLid.sizeDelta.x, height);
    }

    IEnumerator AnimateLids(float from, float to, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float h = Mathf.Lerp(from, to, t / duration);
            SetLids(h);
            yield return null;
        }
        SetLids(to);
    }
}