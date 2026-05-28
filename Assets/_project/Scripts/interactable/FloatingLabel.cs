using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using TMPro;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class FloatingLabel : MonoBehaviour
{
    [Header("Data")]
    public WordDataSO wordData;

    [Header("Label Prefab")]
    public GameObject labelPrefab;

    [Header("Label Offset")]
    public Vector3 offset = new Vector3(0, 0, 0);

    [Header("Animation")]
    public float fadeSpeed = 6f;
    public float floatAmount = 0.02f;
    public float floatSpeed = 1.5f;

    // ── assign these directly in the PREFAB ──
    [Header("Label Text Fields (assign in prefab)")]
    public TextMeshProUGUI hangulText;
    public TextMeshProUGUI romanizedText;
    public TextMeshProUGUI indonesianText;

    GameObject _labelInstance;
    CanvasGroup _canvasGroup;
    bool _isVisible = false;
    float _floatTimer = 0f;

    void Start()
    {
        _labelInstance = Instantiate(
            labelPrefab,
            transform.position + offset,
            Quaternion.identity);

        // Get the reference map from the instance
        var refs = _labelInstance.GetComponent<LabelReferences>();

        if (refs == null)
        {
            Debug.LogError("[FloatingLabel] LabelReferences not found on prefab!");
            return;
        }

        // Fill text directly — no name lookup needed
        refs.hangulText.text = wordData.hangul;
        refs.romanizedText.text = wordData.romanized;
        refs.indonesianText.text = wordData.indonesian;

        _canvasGroup = refs.canvasGroup;
        _canvasGroup.alpha = 0f;
        _canvasGroup.interactable = false;
        _canvasGroup.blocksRaycasts = false;

        // XRI events
        var interactable = GetComponent<XRBaseInteractable>();
        if (interactable != null)
        {
            interactable.hoverEntered.AddListener(_ => ShowLabel());
            interactable.hoverExited.AddListener(_ => TryHideLabel());
            interactable.selectEntered.AddListener(_ => ShowLabel());
            interactable.selectExited.AddListener(_ => TryHideLabel());
        }
    }

    void Update()
    {
        if (_labelInstance == null) return;

        _floatTimer += Time.deltaTime * floatSpeed;
        float floatY = Mathf.Sin(_floatTimer) * floatAmount;

        _labelInstance.transform.position =
            transform.position + _baseOffset + Vector3.up * floatY;

        float targetAlpha = _isVisible ? 1f : 0f;
        _canvasGroup.alpha = Mathf.Lerp(
            _canvasGroup.alpha, targetAlpha, Time.deltaTime * fadeSpeed);
    }

    Vector3 _baseOffset => offset;

    void ShowLabel()
    {
        _isVisible = true;
    }

    void TryHideLabel()
    {
        var interactable = GetComponent<XRBaseInteractable>();
        if (interactable != null &&
            !interactable.isHovered &&
            !interactable.isSelected)
            _isVisible = false;
    }

    void OnDestroy()
    {
        if (_labelInstance != null)
            Destroy(_labelInstance);
    }
}