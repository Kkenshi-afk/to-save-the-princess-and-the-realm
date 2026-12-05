using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D), typeof(Health))]
public class GroundEnemy : MonoBehaviour
{
    [Header("Hareket ve Algýlama")]
    [SerializeField] float m_speed = 2.5f;
    [SerializeField] float m_patrolDistance = 3f;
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
    [SerializeField] bool m_waitForHeroAttackEnd = true; // Kahraman vururken karþý saldýrý beklesin

    Rigidbody2D m_rb;
    Health m_health;
    Animator m_anim;
    Transform m_player;
    Health m_playerHealth;

    int m_dir = 1;
    float m_startX;
    float m_nextAttack, m_stunTimer;
    bool m_attacking;
    Coroutine m_attackRoutine;

    void Awake()
    {
        m_rb = GetComponent<Rigidbody2D>();
        m_health = GetComponent<Health>();
        m_anim = GetComponent<Animator>();
        m_startX = transform.position.x;
    }

    void OnEnable()
    {
        m_startX = transform.position.x;
        m_attacking = false;
        m_stunTimer = 0f;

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
        m_startX = transform.position.x;

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            m_player = p.transform;
            m_playerHealth = p.GetComponent<Health>();
        }

        if (m_waitForPlayer)
            m_dir = -1; // Boss baþlangýçta sola (oyuncuya) baksýn
    }

    void Update()
    {
        if (m_health != null && m_health.IsDead) return;

        if (m_stunTimer > 0f)
        {
            m_stunTimer -= Time.deltaTime;
            return;
        }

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
                m_attackRoutine = StartCoroutine(Attack());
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
                // Belirlenen kýsa mesafe içinde gidip gelme; sýnýr veya zemin bitince yön deðiþtir
                float offsetFromStart = transform.position.x - m_startX;
                if (offsetFromStart >= m_patrolDistance) m_dir = -1;
                else if (offsetFromStart <= -m_patrolDistance) m_dir = 1;
                else if (!hasGroundAhead) m_dir *= -1;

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
        SetBoolIfExists("isRunning", Mathf.Abs(vx) > 0.05f);
    }

    IEnumerator Attack()
    {
        m_attacking = true;
        m_rb.linearVelocity = new Vector2(0f, m_rb.linearVelocity.y);
        m_nextAttack = Time.time + m_attackCooldown;
        SetTriggerIfExists("Attack1");

        yield return new WaitForSeconds(m_attackHitDelay);

        // Kahraman saldýrý yapýyorsa saldýrýsýnýn bitmesini bekle
        if (m_waitForHeroAttackEnd)
        {
            while (HeroKnight2.IsAttacking)
            {
                yield return null;
            }
        }

        if (m_playerHealth != null && !m_playerHealth.IsDead && m_player != null)
        {
            float d = Vector2.Distance(transform.position, m_player.position);
            if (d <= m_attackRange + 0.5f)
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
        float awayX = (m_health != null) ? Mathf.Sign(transform.position.x - m_health.LastHitFrom.x) : -m_dir;
        if (Mathf.Approximately(awayX, 0f)) awayX = -m_dir;
        m_rb.linearVelocity = new Vector2(awayX * 3f, 0.5f);
        SetTriggerIfExists("Hurt");
    }

    void OnDied()
    {
        StopAttackRoutine();
        m_attacking = false;
        m_stunTimer = 0f;

        if (m_rb != null)
        {
            m_rb.linearVelocity = Vector2.zero;
            m_rb.simulated = false;
        }

        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
            col.enabled = false;

        SetBoolIfExists("isRunning", false);
        SetTriggerIfExists("Death");

        Destroy(gameObject, 2f);
        enabled = false;
    }

    void StopAttackRoutine()
    {
        if (m_attackRoutine != null)
        {
            StopCoroutine(m_attackRoutine);
            m_attackRoutine = null;
        }
    }

    void SetBoolIfExists(string paramName, bool value)
    {
        if (m_anim == null) return;
        foreach (AnimatorControllerParameter p in m_anim.parameters)
        {
            if (p.name == paramName && p.type == AnimatorControllerParameterType.Bool)
            {
                m_anim.SetBool(paramName, value);
                return;
            }
        }
    }

    void SetTriggerIfExists(string triggerName)
    {
        if (m_anim == null) return;
        foreach (AnimatorControllerParameter p in m_anim.parameters)
        {
            if (p.name == triggerName && p.type == AnimatorControllerParameterType.Trigger)
            {
                m_anim.SetTrigger(triggerName);
                return;
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        float centerX = Application.isPlaying ? m_startX : transform.position.x;
        Gizmos.DrawLine(new Vector3(centerX - m_patrolDistance, transform.position.y, 0f),
                        new Vector3(centerX + m_patrolDistance, transform.position.y, 0f));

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