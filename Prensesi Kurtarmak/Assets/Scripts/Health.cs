using UnityEngine;
using System;

public class Health : MonoBehaviour
{
    [SerializeField] int m_maxHealth = 100;
    [SerializeField] float m_invulnerableTime = 0f;   // hasar sonrası dokunulmazlık

    public int Current { get; private set; }
    public int Max => m_maxHealth;
    public bool IsDead { get; private set; }
    public Vector2 LastHitFrom { get; private set; }

    public event Action<int, int> Changed;   // (şimdiki, max)
    public event Action Hurt;
    public event Action Died;

    // Hasarı değiştirmek için (roll = 0, blok = yarı gibi)
    public Func<int, int> DamageFilter;

    float m_nextHitTime;

    void Awake() { Current = m_maxHealth; }

    public void TakeDamage(int amount, Vector2 hitFrom)
    {
        if (IsDead || Time.time < m_nextHitTime) return;
        if (DamageFilter != null) amount = DamageFilter(amount);
        if (amount <= 0) return;

        LastHitFrom = hitFrom;
        Current = Mathf.Max(0, Current - amount);
        m_nextHitTime = Time.time + m_invulnerableTime;
        Changed?.Invoke(Current, m_maxHealth);

        if (Current == 0) { IsDead = true; Died?.Invoke(); }
        else Hurt?.Invoke();
    }

    public void Heal(int amount)
    {
        if (IsDead) return;
        Current = Mathf.Min(m_maxHealth, Current + amount);
        Changed?.Invoke(Current, m_maxHealth);
    }
}
