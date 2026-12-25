using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D), typeof(Health))]
public class FlyingEnemy : MonoBehaviour
{
    [Header("Hareket")]
    [SerializeField] float m_speed = 2f;
    [SerializeField] float m_detectRange = 6f;     // oyuncuyu fark etme mesafesi
    [SerializeField] float m_patrolDistance = 2f;
    [SerializeField] float m_bobAmount = 0.15f;    // havada hafif sallanma
    [SerializeField] bool m_spriteFacesRight = false;

    [Header("Saldırı")]
    [SerializeField] int m_damage = 10;
    [SerializeField] float m_attackRange = 1.2f;   // bu mesafeye gelince saldırır
    [SerializeField] float m_attackCooldown = 1.5f;
    [SerializeField] float m_attackHitDelay = 0.35f;
    [SerializeField] Vector2 m_aimOffset = new Vector2(0f, 0.8f); // oyuncunun gövdesi

    [Header("Kibir XP")]
    [SerializeField] float m_prideXp = 15f;

    Rigidbody2D m_rb;
    Health m_health;
    Animator m_anim;
    SpriteRenderer m_sr;
    EnemyPrideGrant m_prideGrant;
    Transform m_player;
    Health m_playerHealth;
    Vector2 m_startPos;
    float m_nextAttack, m_stunTimer;
    int m_dir = 1;
    bool m_attacking;
    bool m_prideGranted;
    Coroutine m_attackRoutine;

    void Awake()
    {
        m_rb = GetComponent<Rigidbody2D>();
        m_health = GetComponent<Health>();
        m_prideGrant = GetComponent<EnemyPrideGrant>();
        m_anim = GetComponent<Animator>();
        m_sr = GetComponent<SpriteRenderer>();
    }

    void OnEnable()
    {
        m_prideGranted = false;
        if (m_health != null)
        {
            m_health.Hurt -= OnHurt;
            m_health.Died -= OnDied;
            m_health.Hurt += OnHurt;
            m_health.Died += OnDied;
        }
    }

    void OnDisable()
    {
        if (m_health != null)
        {
            m_health.Hurt -= OnHurt;
            m_health.Died -= OnDied;
        }
        StopAttackRoutine();
    }

    void Start()
    {
        m_startPos = transform.position;
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            m_player = p.transform;
            m_playerHealth = p.GetComponentInParent<Health>();
            if (m_playerHealth == null)
                m_playerHealth = p.GetComponentInChildren<Health>();
        }
    }

    void Update()
    {
        if (m_health == null || m_health.IsDead) return;
        if (m_stunTimer > 0f) { m_stunTimer -= Time.deltaTime; return; }

        bool playerAlive = m_player != null && m_playerHealth != null && !m_playerHealth.IsDead;
        Vector2 target = playerAlive ? (Vector2)m_player.position + m_aimOffset : m_startPos;
        Vector2 toTarget = target - (Vector2)transform.position;
        float dist = toTarget.magnitude;

        Vector2 vel = Vector2.zero;

        if (playerAlive && dist <= m_attackRange)
        {
            // Saldırı mesafesi: dur ve vur
            m_dir = toTarget.x >= 0 ? 1 : -1;
            if (!m_attacking && Time.time >= m_nextAttack)
                m_attackRoutine = StartCoroutine(Attack());
        }
        else if (playerAlive && dist <= m_detectRange)
        {
            // Oyuncuyu fark etti: üstüne uç
            m_dir = toTarget.x >= 0 ? 1 : -1;
            vel = toTarget.normalized * m_speed;
        }
        else
        {
            // Devriye: başlangıç noktasının etrafında sağa sola
            float x = transform.position.x;
            if (x > m_startPos.x + m_patrolDistance) m_dir = -1;
            else if (x < m_startPos.x - m_patrolDistance) m_dir = 1;
            float bob = Mathf.Sin(Time.time * 2f) * m_bobAmount;
            float yFix = (m_startPos.y + bob) - transform.position.y;
            vel = new Vector2(m_dir * m_speed * 0.5f, yFix * 3f);
        }

        if (m_attacking) vel = Vector2.zero;
        m_rb.linearVelocity = vel;
        if (m_sr != null) m_sr.flipX = (m_dir == 1) != m_spriteFacesRight;
    }

    IEnumerator Attack()
    {
        m_attacking = true;
        m_nextAttack = Time.time + m_attackCooldown;
        SetTrigger(Random.value < 0.5f ? "Attack1" : "Attack2");

        yield return new WaitForSeconds(m_attackHitDelay);

        // Vuruş anında oyuncu hâlâ yakındaysa hasar ver
        if (m_player != null && m_playerHealth != null && !m_playerHealth.IsDead)
        {
            float d = Vector2.Distance(transform.position, (Vector2)m_player.position + m_aimOffset);
            if (d <= m_attackRange + 0.4f)
                m_playerHealth.TakeDamage(m_damage, transform.position);
        }

        yield return new WaitForSeconds(0.4f);
        m_attacking = false;
        m_attackRoutine = null;
    }

    void OnHurt()
    {
        StopAttackRoutine();
        m_attacking = false;
        m_stunTimer = 0.35f;
        Vector2 away = ((Vector2)transform.position - m_health.LastHitFrom).normalized;
        m_rb.linearVelocity = new Vector2(away.x * 3f, 1f);
        SetTrigger("Hurt");
    }

    void OnDied()
    {
        GrantPrideOnce();
        StopAttackRoutine();
        m_attacking = false;
        m_rb.linearVelocity = Vector2.zero;
        m_rb.gravityScale = 2f;                 // ölünce yere düşer
        SetTrigger("Death");
        Destroy(gameObject, 2f);
        enabled = false;
    }

    void GrantPrideOnce()
    {
        if (m_prideGranted) return;
        m_prideGranted = true;

        if (m_prideGrant != null)
            m_prideGrant.GrantPride();
        else
            PrideMeter.Instance?.AddPrideXp(m_prideXp);
    }

    void StopAttackRoutine()
    {
        if (m_attackRoutine != null)
        {
            StopCoroutine(m_attackRoutine);
            m_attackRoutine = null;
        }
    }

    void SetTrigger(string n)
    {
        if (m_anim != null) m_anim.SetTrigger(n);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, m_detectRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, m_attackRange);
    }
}