using UnityEngine;

public class BossIdentity : MonoBehaviour
{
    public enum GunahBossTipi
    {
        Acgozluluk,   // Boss_HeavyBandit (Açgözlülük)
        Oburluk,      // OburlukBoss
        Ofke,         // OfkeBoss
        Kiskanclik,   // KýskançlýkBoss
        Tembellik,    // TembellikBoss
        Sehvet,       // ÞehvetBoss
        Kibir         // Kibir / Final fazý
    }

    [Header("Kimlik")]
    [SerializeField] private GunahBossTipi gunahTipi = GunahBossTipi.Acgozluluk;
    [SerializeField] private EnemyTelegraph telegraph;
    [SerializeField] private Color baseTint = Color.white;

    [Header("Kibir (PrideMeter)")]
    [SerializeField] private PrideMeter prideMeter;
    [SerializeField] private int defeatPrideXp = 140;
    [SerializeField] private int phase2PrideXp = 60;
    [SerializeField] private float defaultTelegraphDuration = 0.55f;

    private bool m_phase2Triggered;
    private bool m_defeatedTriggered;

    public GunahBossTipi GunahTipi => gunahTipi;

    private void Awake()
    {
        if (telegraph == null)
            telegraph = GetComponent<EnemyTelegraph>();
        if (prideMeter == null)
            prideMeter = PrideMeter.Instance != null ? PrideMeter.Instance : FindFirstObjectByType<PrideMeter>();

        telegraph?.SetBaseColor(baseTint);
    }

    public void BeginTelegraph(float customDuration = -1f)
    {
        float dur = customDuration > 0f ? customDuration : defaultTelegraphDuration;
        telegraph?.PlayTelegraph(dur);
    }

    public void NotifyPhase2()
    {
        if (m_phase2Triggered) return;
        m_phase2Triggered = true;
        AddPrideXpToMeter(phase2PrideXp);
    }

    public void NotifyDefeated()
    {
        if (m_defeatedTriggered) return;
        m_defeatedTriggered = true;
        telegraph?.ClearTelegraph();
        AddPrideXpToMeter(defeatPrideXp);
    }

    private void AddPrideXpToMeter(int amount)
    {
        if (amount <= 0) return;

        PrideMeter meter = prideMeter != null ? prideMeter : PrideMeter.Instance;
        meter?.AddPrideXp(amount);
    }
}