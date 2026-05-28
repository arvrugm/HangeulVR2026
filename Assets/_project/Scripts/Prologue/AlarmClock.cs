using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable))]
public class AlarmClock : MonoBehaviour
{
    [Header("Shake while ringing")]
    public bool  shakeWhileRinging = true;
    public float shakeAmount       = 0.004f;
    public float shakeSpeed        = 28f;

    XRGrabInteractable _grab;
    AudioSource        _audio;
    bool               _ringing = false;
    bool               _stopped = false;
    Vector3            _originPos;

    void Awake()
    {
        _grab = GetComponent<XRGrabInteractable>();
        _grab.selectEntered.AddListener(OnGrabbed);
        _originPos = transform.localPosition;
    }

    void OnDestroy()
    {
        if (_grab != null) _grab.selectEntered.RemoveListener(OnGrabbed);
    }

    // Called by PrologueDirector — uses its existing AudioSource and clip
    public void StartRinging(AudioSource source, AudioClip clip)
    {
        if (_stopped || source == null || clip == null) return;
        _audio      = source;
        _ringing    = true;
        _audio.clip = clip;
        _audio.loop = true;
        _audio.Play();
    }

    // Shake animation while ringing
    void Update()
    {
        if (!shakeWhileRinging || !_ringing) return;
        float offset = Mathf.Sin(Time.time * shakeSpeed) * shakeAmount;
        transform.localPosition = _originPos + new Vector3(offset, 0f, 0f);
    }

    // Player grabs clock to silence alarm
    void OnGrabbed(SelectEnterEventArgs args)
    {
        if (_stopped) return;
        _stopped = true;
        _ringing = false;
        if (_audio != null) { _audio.Stop(); _audio.loop = false; }
        transform.localPosition = _originPos;
        FindFirstObjectByType<PrologueDirector>()?.SetAlarmTurnedOff();
    }
}
