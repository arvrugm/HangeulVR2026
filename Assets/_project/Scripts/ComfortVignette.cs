using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

public class ComfortVignette : MonoBehaviour
{
    [Header("References")]
    public Volume postProcessVolume;       // a Global Volume in your scene
    public DynamicMoveProvider moveProvider;

    [Header("Vignette Settings")]
    [Range(0f, 1f)] public float maxIntensity = 0.55f;
    [Range(0f, 1f)] public float minIntensity = 0f;
    public float smoothSpeed = 8f;

    Vignette _vignette;
    float _targetIntensity;

    void Start()
    {
        postProcessVolume.profile.TryGet(out _vignette);

        if (_vignette == null)
        {
            // Add vignette to the volume profile at runtime
            _vignette = postProcessVolume.profile.Add<Vignette>(true);
            _vignette.color.value = Color.black;
            _vignette.rounded.value = true;
            _vignette.smoothness.value = 0.4f;
        }
    }

    void Update()
    {
        // Check if player is actually moving
        bool isMoving = moveProvider.enabled &&
                        moveProvider.leftHandMoveInput.ReadValue().sqrMagnitude > 0.01f;

        _targetIntensity = isMoving ? maxIntensity : minIntensity;

        float current = _vignette.intensity.value;
        _vignette.intensity.value = Mathf.Lerp(
            current, _targetIntensity, Time.deltaTime * smoothSpeed);
    }
}