using UnityEngine;
using UnityEngine.UI;

public class StaminaBarUI : MonoBehaviour
{
    [Header("Bağlantılar")]
    [SerializeField] private StaminaSystem staminaSystem;
    [SerializeField] private Image fillImage; // Image Type: Filled, Fill Method: Horizontal

    [Header("Renkler & Geçiş")]
    [SerializeField] private Color normalColor = new Color(0.79f, 0.65f, 0.28f, 1f);
    [SerializeField] private Color lowColor = new Color(0.68f, 0.20f, 0.20f, 1f);
    [SerializeField][Range(0f, 1f)] private float lowThreshold = 0.25f;
    [SerializeField] private float smoothSpeed = 18f;

    private float m_targetFill = 1f;

    private void Awake()
    {
        if (staminaSystem == null)
        {
            HeroKnight2 knight = FindFirstObjectByType<HeroKnight2>();
            if (knight != null) staminaSystem = knight.GetComponent<StaminaSystem>();
        }
    }

    private void OnEnable()
    {
        if (staminaSystem != null)
        {
            staminaSystem.OnStaminaChanged += HandleChanged;
            HandleChanged(staminaSystem.Current, staminaSystem.Max);
            if (fillImage != null) fillImage.fillAmount = m_targetFill;
        }
    }

    private void OnDisable()
    {
        if (staminaSystem != null)
            staminaSystem.OnStaminaChanged -= HandleChanged;
    }

    private void Update()
    {
        if (fillImage == null || staminaSystem == null) return;

        float current = fillImage.fillAmount;
        if (m_targetFill > current + 0.5f)
            current = m_targetFill;

        fillImage.fillAmount = Mathf.Lerp(current, m_targetFill, Time.unscaledDeltaTime * smoothSpeed);
        fillImage.color = m_targetFill <= lowThreshold ? lowColor : normalColor;
    }

    private void HandleChanged(float current, float max)
    {
        m_targetFill = max <= 0f ? 0f : Mathf.Clamp01(current / max);
    }
}