using UnityEngine;

public class PursuitFogController : MonoBehaviour
{
    public enum TravelDirection
    {
        LeftToRight,
        RightToLeft
    }

    [Header("Harita & Karakter")]
    [SerializeField] private Transform player;
    [SerializeField] private float levelStartX = -20f;
    [SerializeField] private float levelEndX = 80f;
    [SerializeField] private TravelDirection direction = TravelDirection.LeftToRight;

    [Header("Tetik & Takip")]
    [Range(0f, 1f)]
    [SerializeField] private float triggerProgress = 0.5f; // Haritanın yarısı
    [SerializeField] private float behindDistance = 12f;     // Arkamızdan ne kadar geride dursun
    [SerializeField] private float followSpeed = 3.2f;
    [SerializeField] private bool keepFollowingAfterTrigger = true;

    [Header("Sis Parçacıkları & Kibir")]
    [SerializeField] private ParticleSystem fogParticles;
    [SerializeField] private float baseEmissionRate = 18f;
    [SerializeField] private float prideEmissionBoost = 24f;

    private bool m_activated;
    private float m_pride01;

    private void Awake()
    {
        if (player == null)
        {
            HeroKnight2 knight = FindFirstObjectByType<HeroKnight2>();
            if (knight != null) player = knight.transform;
        }

        SetEmission(0f);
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

    private void HandlePrideUpdated(float xp, int level, float percent)
    {
        m_pride01 = Mathf.Clamp01(percent / 100f);
    }

    private void Update()
    {
        if (player == null) return;

        float span = Mathf.Max(0.01f, levelEndX - levelStartX);
        float rawProgress = (player.position.x - levelStartX) / span;
        float progress = direction == TravelDirection.LeftToRight
            ? Mathf.Clamp01(rawProgress)
            : Mathf.Clamp01(1f - rawProgress);

        if (progress >= triggerProgress)
            m_activated = true;

        if (!m_activated && !keepFollowingAfterTrigger)
        {
            SetEmission(0f);
            return;
        }

        float targetRate = m_activated
            ? baseEmissionRate + (m_pride01 * prideEmissionBoost)
            : 0f;
        SetEmission(targetRate);

        if (!m_activated) return;

        float backSign = direction == TravelDirection.LeftToRight ? -1f : 1f;
        float desiredX = player.position.x + (backSign * behindDistance);

        // Sisin geriye kaçmasını istemiyorsan tek yönde kilitle
        if (direction == TravelDirection.LeftToRight)
            desiredX = Mathf.Max(transform.position.x, desiredX);
        else
            desiredX = Mathf.Min(transform.position.x, desiredX);

        Vector3 nextPos = new Vector3(
            Mathf.Lerp(transform.position.x, desiredX, Time.deltaTime * followSpeed),
            transform.position.y,
            transform.position.z
        );
        transform.position = nextPos;
    }

    private void SetEmission(float rate)
    {
        if (fogParticles == null) return;
        var emission = fogParticles.emission;
        emission.rateOverTime = rate;
    }
}