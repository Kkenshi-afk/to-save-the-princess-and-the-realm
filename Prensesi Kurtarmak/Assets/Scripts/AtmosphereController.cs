using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class AtmosphereController : MonoBehaviour
{
    [Header("Işıklar")]
    [SerializeField] private Light2D globalLight;
    [SerializeField] private Light2D playerLantern;
    [SerializeField] private Transform playerTarget;

    [Header("Sis / Görsel Daraltma")]
    [SerializeField] private Volume postProcessVolume;
    [SerializeField] private Image fallbackVignetteOverlay; // Volume yoksa opsiyonel UI karartma
    [SerializeField] private float baseGlobalIntensity = 0.30f;
    [SerializeField] private float prideGlobalDip = 0.14f;
    [SerializeField] private float lanternFollowSmooth = 12f;

    [Header("Kibir Eşiği")]
    [SerializeField] private float prideThresholdPercent = 80f;

    private Vignette m_vignette;
    private float m_targetPride01;

    private void Awake()
    {
        if (playerTarget == null)
        {
            HeroKnight2 knight = FindFirstObjectByType<HeroKnight2>();
            if (knight != null) playerTarget = knight.transform;
        }

        if (postProcessVolume != null && postProcessVolume.profile != null)
            postProcessVolume.profile.TryGet(out m_vignette);
    }

    private void OnEnable()
    {
        if (PrideMeter.Instance != null)
        {
            PrideMeter.Instance.OnPrideUpdated += HandlePrideUpdated;
            HandlePrideUpdated(PrideMeter.Instance.CurrentXp, PrideMeter.Instance.CurrentLevel, PrideMeter.Instance.PridePercent);
        }
    }

    private void OnDisable()
    {
        if (PrideMeter.Instance != null)
            PrideMeter.Instance.OnPrideUpdated -= HandlePrideUpdated;
    }

    private void Update()
    {
        if (playerLantern != null && playerTarget != null)
        {
            playerLantern.transform.position = Vector3.Lerp(
                playerLantern.transform.position,
                playerTarget.position,
                Time.deltaTime * lanternFollowSmooth
            );
        }

        ApplyAtmosphere(Time.deltaTime);
    }

    private void HandlePrideUpdated(float xp, int level, float percent)
    {
        m_targetPride01 = Mathf.Clamp01(percent / 100f);
    }

    private void ApplyAtmosphere(float dt)
    {
        bool aboveThreshold = (m_targetPride01 * 100f) >= prideThresholdPercent;
        float targetGlobal = Mathf.Max(0.06f, baseGlobalIntensity - m_targetPride01 * prideGlobalDip);
        if (aboveThreshold) targetGlobal *= 0.72f;

        if (globalLight != null)
            globalLight.intensity = Mathf.Lerp(globalLight.intensity, targetGlobal, dt * 4f);

        float targetVignette = Mathf.Lerp(0.22f, 0.54f, m_targetPride01) + (aboveThreshold ? 0.10f : 0f);
        targetVignette = Mathf.Clamp01(targetVignette);

        if (m_vignette != null)
            m_vignette.intensity.value = Mathf.Lerp(m_vignette.intensity.value, targetVignette, dt * 4f);

        if (fallbackVignetteOverlay != null)
        {
            Color c = fallbackVignetteOverlay.color;
            c.a = Mathf.Lerp(c.a, targetVignette * 0.45f, dt * 4f);
            fallbackVignetteOverlay.color = c;
        }
    }
}