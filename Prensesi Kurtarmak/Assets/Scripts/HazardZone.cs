using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class HazardZone : MonoBehaviour
{
    public enum HazardType
    {
        Spikes,
        Pendulum
    }

    [Header("Tuzak Ayarı")]
    [SerializeField] private HazardType hazardType = HazardType.Spikes;
    [SerializeField] private int damage = 15;
    [SerializeField] private float tickInterval = 0.65f;
    [SerializeField] private bool respectPlayerRollInvulnerability = true;

    private float m_nextDamageTime;

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (Time.time < m_nextDamageTime) return;

        Health health = other.GetComponentInParent<Health>();
        if (health == null || !health.IsPlayer || health.IsDead) return;

        HeroKnight2 knight = health.GetComponent<HeroKnight2>();
        if (respectPlayerRollInvulnerability && knight != null && knight.IsInvulnerable)
            return;

        health.TakeDamage(damage, transform.position);
        m_nextDamageTime = Time.time + tickInterval;
    }

    public HazardType Type => hazardType;
}