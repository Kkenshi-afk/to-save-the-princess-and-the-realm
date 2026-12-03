using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D), typeof(Health))]
public class GroundEnemy : MonoBehaviour
{
    [Header("Hareket ve Algýlama")]
    [SerializeField] float m_speed = 2.5f;
    [SerializeField] float m_detectRange = 6f;
    [SerializeField] float m_attackRange = 1.3f;
    [SerializeField] bool m_spriteFacesRight = true;
    [SerializeField] bool m_waitForPlayer = false; // Sadece Boss objesinde iþaretlenecek
    [SerializeField] Transform m_groundCheck;
    [SerializeField] LayerMask m_groundLayer;

    [Header("Saldýrý")]
    [SerializeField] int m_damage = 15;
    [SerializeField] float m_attackCooldown = 1.6f;
    [SerializeField] float m_attackHitDelay = 0.3f;

    Rigidbody2D m_rb;
    Health m_health;
    Animator m_anim;
    SpriteRenderer m_sr;
    Transform m_player;
    Health m_playerHealth;

    int m_dir = 1;
    float m_nextAttack, m_stunTimer;
    bool m_attacking;

    void Awake()
    {
        m_rb = GetComponent<Rigidbody2D>();
        m_health = GetComponent<Health>();
        m_anim = GetComponent<Animator>();
        m_sr = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) { m_player = p.transform; m_playerHealth = p.GetComponent<Health>(); }
        if (m_waitForPlayer) m_dir = -1; // Boss baþlangýçta sola (oyuncuya) baksýn
        m_health.Hurt += OnHurt;
        m_health.Died += OnDied;
    }

    void Update()
    {
        if (m_health.IsDead) return;
        if (m_stunTimer > 0f) { m_stunTimer -= Time.deltaTime; return; }

        bool playerAlive = m_player != null && m_playerHealth != null && !m_playerHealth.IsDead;
        float distX = playerAlive ? Mathf.Abs(m_player.position.x - transform.position.x) : Mathf.Infinity;
        float distY = playerAlive ? Mathf.Abs(m_player.position.y - transform.position.y) : Mathf.Infinity;

        // Önünde zemin var mý kontrolü (uçurumdan düþmemek için)
        bool hasGroundAhead = m_groundCheck == null || Physics2D.OverlapCircle(m_groundCheck.position, 0.2f, m_groundLayer);

        if (playerAlive && distX <= m_attackRange && distY < 1.5f)
        {
            // Saldýrý menzilinde: dur ve vur
            m_dir = (m_player.position.x >= transform.position.x) ? 1 : -1;
            Move(0f);
            if (!m_attacking && Time.time >= m_nextAttack)
                StartCoroutine(Attack());
        }
        else if (playerAlive && distX <= m_detectRange && distY < 2.5f && !m_attacking)
        {
            // Oyuncuyu gördü: üzerine koþ (önünde zemin varsa)
            m_dir = (m_player.position.x >= transform.position.x) ? 1 : -1;
            Move(hasGroundAhead ? m_dir * m_speed : 0f);
        }
        else if (!m_attacking)
        {
            if (m_waitForPlayer)
            {
                // Boss modu: oyuncu menzile girene kadar yerinde sabit bekle
                Move(0f);
            }
            else
            {
                // Normal düþman devriyesi: zemin bitince geri dön
                if (!hasGroundAhead) m_dir *= -1;
                Move(m_dir * m_speed * 0.6f);
            }
        }

        // Yön çevirme (GroundCheck de düþmanla birlikte döner)
        Vector3 s = transform.localScale;
        float absX = Mathf.Abs(s.x);
        s.x = ((m_dir == 1) == m_spriteFacesRight) ? absX : -absX;
        transform.localScale = s;
    }

    void Move(float vx)
    {
        m_rb.linearVelocity = new Vector2(vx, m_rb.linearVelocity.y);
        if (m_anim != null) m_anim.SetBool("isRunning", Mathf.Abs(vx) > 0.05f);
    }

    IEnumerator Attack()
    {
        m_attacking = true;
        m_rb.linearVelocity = new Vector2(0f, m_rb.linearVelocity.y);
        m_nextAttack = Time.time + m_attackCooldown;
        if (m_anim != null) m_anim.SetTrigger("Attack1");

        yield return new WaitForSeconds(m_attackHitDelay);

        if (m_playerHealth != null && !m_playerHealth.IsDead)
        {
            float d = Vector2.Distance(transform.position, m_player.position);
            if (d <= m_attackRange + 0.5f)
                m_playerHealth.TakeDamage(m_damage, transform.position);
        }

        yield return new WaitForSeconds(0.4f);
        m_attacking = false;
    }

    void OnHurt()
    {
        StopAllCoroutines();
        m_attacking = false;
        m_stunTimer = 0.35f;
        float awayX = Mathf.Sign(transform.position.x - m_health.LastHitFrom.x);
        m_rb.linearVelocity = new Vector2(awayX * 3f, 0.5f);
        if (m_anim != null) m_anim.SetTrigger("Hurt");
    }

    void OnDied()
    {
        StopAllCoroutines();
        m_attacking = false;
        m_rb.linearVelocity = Vector2.zero;
        if (m_anim != null) m_anim.SetTrigger("Death");
        Destroy(gameObject, 2f);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, m_detectRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, m_attackRange);
        if (m_groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(m_groundCheck.position, 0.2f);
        }
    }
}