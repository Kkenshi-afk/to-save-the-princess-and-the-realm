using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PrideBarUI : MonoBehaviour
{
    [Header("HealthBar Mantığı (Filled Image)")]
    [SerializeField] private Image fillImage;
    [SerializeField] private float smoothSpeed = 12f;

    [Header("Opsiyonel Metinler")]
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text percentText;

    private float targetFill;

    private void OnEnable()
    {
        if (PrideMeter.Instance != null)
        {
            PrideMeter.Instance.OnPrideUpdated += HandlePrideUpdated;
            HandlePrideUpdated(
                PrideMeter.Instance.CurrentXp,
                PrideMeter.Instance.CurrentLevel,
                PrideMeter.Instance.PridePercent
            );
        }
    }

    private void OnDisable()
    {
        if (PrideMeter.Instance != null)
            PrideMeter.Instance.OnPrideUpdated -= HandlePrideUpdated;
    }

    private void Update()
    {
        if (fillImage == null) return;

        // Time.timeScale = 0 iken de barın donmaması için unscaledDeltaTime
        float t = 1f - Mathf.Exp(-smoothSpeed * Time.unscaledDeltaTime);
        fillImage.fillAmount = Mathf.Lerp(fillImage.fillAmount, targetFill, t);
    }

    private void HandlePrideUpdated(float xp, int level, float percent)
    {
        targetFill = PrideMeter.Instance != null
            ? Mathf.Clamp01(PrideMeter.Instance.LevelProgress01)
            : 0f;

        if (levelText != null)
            levelText.text = $"LV.{level}";

        if (percentText != null)
            percentText.text = $"{percent:0}%";
    }
}