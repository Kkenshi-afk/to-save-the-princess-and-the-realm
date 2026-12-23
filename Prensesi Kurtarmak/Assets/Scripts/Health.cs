using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] int m_maxHealth = 100;
    [SerializeField] float m_invulnerableTime = 0f;   // hasar sonrası dokunulmazlık

    [Header("Player & Respawn")]
    [SerializeField] bool m_autoDetectPlayerTag = true;
    [SerializeField] bool m_isPlayerOverride = false;
    [SerializeField] float m_respawnDelay = 1.2f;
    [SerializeField] bool m_destroyEnemyOnDeath = false;
    [SerializeField] float m_enemyDestroyDelay = 1.5f;

    public int Current { get; private set; }
    public int Max => m_maxHealth;
    public bool IsDead { get; private set; }
    public Vector2 LastHitFrom { get; private set; }
    public bool IsPlayer => m_isPlayerOverride || (m_autoDetectPlayerTag && CompareTag("Player"));

    public event Action<int, int> Changed;   // (şimdiki, max)
    public event Action Hurt;
    public event Action Died;
    public event Action Revived;

    // Hasarı değiştirmek için (roll = 0, blok = yarı gibi)
    public Func<int, int> DamageFilter;

    float m_nextHitTime;
    bool m_respawnScheduled;

    void Awake()
    {
        Current = Mathf.Max(1, m_maxHealth);
        Changed?.Invoke(Current, m_maxHealth);
    }

    public void TakeDamage(int amount, Vector2 hitFrom)
    {
        if (IsDead || Time.time < m_nextHitTime) return;

        if (DamageFilter != null)
            amount = DamageFilter(amount);

        if (amount <= 0) return;

        LastHitFrom = hitFrom;
        Current = Mathf.Max(0, Current - amount);
        m_nextHitTime = Time.time + m_invulnerableTime;

        Changed?.Invoke(Current, m_maxHealth);

        if (Current == 0)
        {
            IsDead = true;
            Died?.Invoke();
            HandleDeath();
        }
        else
        {
            Hurt?.Invoke();
        }
    }

    public void Heal(int amount)
    {
        if (IsDead || amount <= 0) return;
        Current = Mathf.Min(m_maxHealth, Current + amount);
        Changed?.Invoke(Current, m_maxHealth);
    }

    public void ReviveAtCheckpoint()
    {
        IsDead = false;
        m_respawnScheduled = false;
        m_nextHitTime = 0f;
        Current = m_maxHealth;

        Changed?.Invoke(Current, m_maxHealth);
        Revived?.Invoke();
    }

    void HandleDeath()
    {
        if (IsPlayer)
        {
            if (m_respawnScheduled) return;

            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            bool started = CheckpointManager.Instance != null &&
                           CheckpointManager.Instance.TryRespawn(transform, this, rb, m_respawnDelay);

            if (started)
                m_respawnScheduled = true;

            return;
        }

        if (m_destroyEnemyOnDeath)
            Destroy(gameObject, m_enemyDestroyDelay);
    }
}