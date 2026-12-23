using UnityEngine;

[RequireComponent(typeof(Health))]
public class BossScrollDropper : MonoBehaviour
{
    [SerializeField] LoreScrollData scrollData;
    [SerializeField] ScrollPickup scrollPickupPrefab;
    [SerializeField] Vector2 spawnOffset = new Vector2(0f, 0.5f);
    [SerializeField] float popUpForce = 4f;

    Health m_health;
    bool m_dropped;

    void Awake()
    {
        m_health = GetComponent<Health>();
    }

    void OnEnable()
    {
        if (m_health != null)
            m_health.Died += HandleBossDied;
    }

    void OnDisable()
    {
        if (m_health != null)
            m_health.Died -= HandleBossDied;
    }

    void HandleBossDied()
    {
        if (m_dropped || scrollData == null || scrollPickupPrefab == null) return;
        m_dropped = true;

        Vector3 pos = transform.position + (Vector3)spawnOffset;
        ScrollPickup pickup = Instantiate(scrollPickupPrefab, pos, Quaternion.identity);
        pickup.Initialize(scrollData);

        Rigidbody2D rb = pickup.GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.linearVelocity = new Vector2(0f, popUpForce);
    }
}