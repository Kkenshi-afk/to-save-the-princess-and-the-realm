using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D), typeof(Health))]
public class GroundEnemy : MonoBehaviour
{
    [Header("Hareket ve Algýlama")]
    [SerializeField] float m_speed = 2.5f;
    [SerializeField] float m_patrolDistance = 3f;
    [SerializeField] float m_detectRange = 6f;
    [SerializeField] float m_detectVerticalTolerance = 4.0f;
    [SerializeField] float m_attackRange = 2.0f;
    [SerializeField] bool m_spriteFacesRight = true;
    [SerializeField] bool m_waitForPlayer = false;
    [SerializeField] bool m_stopAtEdgeWhenChasing = false;
    [SerializeField] Transform m_groundCheck;
    [SerializeField] float m_groundCheckRadius = 0.25f;
    [SerializeField] LayerMask m_groundLayer;

    [Header("Saldýrý")]
    [SerializeField] int m_damage = 15;
    [SerializeField] float m_attack2DamageMultiplier = 1.25f;
    [SerializeField] float m_attackCooldown = 1.5f;
    [SerializeField] float m_attackHitDelay = 0.35f;
    [SerializeField] float m_attackRecoverTime = 0.45f;
    [SerializeField] float m_hitReachBonus = 0.9f;
    [SerializeField] float m_attack2ReachBonus = 1.2f;
    [SerializeField] float m_verticalHitTolerance = 4.0f;
    [SerializeField] Vector2 m_playerHitOffset = new Vector2(0f, 0.7f);

    [Header("Kibir XP")]
    [SerializeField] bool m_isBoss = false;
    [SerializeField] float m_prideXp = 20f;
    [SerializeField] float m_bossPrideXp = 30f;
    [SerializeField] bool m_logMissingPrideMeterOnce = false;

    Rigidbody2D m_rb;
    Health m_health;
    Animator m_anim;
    Collider2D m_col;
    EnemyPrideGrant m_prideGrant;
    Transform m_player;
    Health m_playerHealth;

    int m_dir = 1;
    int m_attackIndex = 0;
    float m_startX;
    float m_nextAttack, m_stunTimer;
    bool m_attacking;
    bool m_prideGranted;
    static bool s_loggedMissingPrideMeter;
    Coroutine m_attackRoutine;

    void Awake()
    {
        m_rb = GetComponent<Rigidbody2D>();
        m_health = GetComponent<Health>();
        m_prideGrant = GetComponent<EnemyPrideGrant>();
        m_anim = GetComponent<Animator>();
        if (m_anim == null)
            m_anim = GetComponentInChildren<Animator>();

        m_col = GetComponent<Collider2D>();

        if (m_rb != null)
            m_rb.freezeRotation = true;

        if (m_anim != null)
            m_anim.applyRootMotion = false;

        m_startX = transform.position.x;
    }

    void OnEnable()
    {
        m_startX = transform.position.x;
        m_attacking = false;
        m_prideGranted = false;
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
        ResolvePlayerReference();

        if (m_waitForPlayer)
            m_dir = -1;

        ApplyFacing();
    }

    void ResolvePlayerReference()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            m_player = p.transform;
            m_playerHealth = p.GetComponentInParent<Health>();
            if (m_playerHealth == null)
                m_playerHealth = p.GetComponentInChildren<Health>();
        }
    }

    float GetSelfCenterY()
    {
        return m_col != null ? m_col.bounds.center.y : transform.position.y;
    }

    float GetPlayerCenterY()
    {
        if (m_player == null) return transform.position.y;
        Collider2D pCol = m_player.GetComponent<Collider2D>();
        if (pCol != null) return pCol.bounds.center.y;
        return m_player.position.y + m_playerHitOffset.y;
    }

    void Update()
    {
        if (m_health != null && m_health.IsDead) return;

        if (m_player == null || m_playerHealth == null)
            ResolvePlayerReference();

        if (m_stunTimer > 0f)
        {
            m_stunTimer -= Time.deltaTime;
            return;
        }

        bool playerAlive = m_player != null && m_playerHealth != null && !m_playerHealth.IsDead;
        float selfY = GetSelfCenterY();
        float playerY = GetPlayerCenterY();

        float distX = playerAlive ? Mathf.Abs(m_player.position.x - transform.position.x) : Mathf.Infinity;
        float distY = playerAlive ? Mathf.Abs(playerY - selfY) : Mathf.Infinity;

        bool hasGroundAhead = m_groundCheck == null || m_groundLayer.value == 0 ||
                              Physics2D.OverlapCircle(m_groundCheck.position, m_groundCheckRadius, m_groundLayer);

        if (!m_attacking)
        {
            if (playerAlive && distX <= m_attackRange && distY <= m_verticalHitTolerance)
            {
                m_dir = (m_player.position.x >= transform.position.x) ? 1 : -1;
                Move(0f);
                if (Time.time >= m_nextAttack)
                    m_attackRoutine = StartCoroutine(Attack());
            }
            else if (playerAlive && distX <= m_detectRange && distY <= m_detectVerticalTolerance)
            {
                m_dir = (m_player.position.x >= transform.position.x) ? 1 : -1;
                bool canMove = !m_stopAtEdgeWhenChasing || hasGroundAhead;
                Move(canMove ? m_dir * m_speed : 0f);
            }
            else if (m_waitForPlayer)
            {
                Move(0f);
            }
            else
            {
                float offsetFromStart = transform.position.x - m_startX;
                if (offsetFromStart >= m_patrolDistance) m_dir = -1;
                else if (offsetFromStart <= -m_patrolDistance) m_dir = 1;
                else if (m_groundCheck != null && m_groundLayer.value != 0 && !hasGroundAhead) m_dir *= -1;

                Move(m_dir * m_speed * 0.6f);
            }
        }

        ApplyFacing();
    }

    void ApplyFacing()
    {
        Vector3 s = transform.localScale;
        float absX = Mathf.Abs(s.x);
        s.x = ((m_dir == 1) == m_spriteFacesRight) ? absX : -absX;
        transform.localScale = s;
    }

    void Move(float vx)
    {
        if (m_rb != null)
            m_rb.linearVelocity = new Vector2(vx, m_rb.linearVelocity.y);

        bool running = Mathf.Abs(vx) > 0.05f;
        SetBoolIfExists("isRunning", running);
        SetBoolIfExists("Run", running);
        SetFloatIfExists("Speed", Mathf.Abs(vx));
    }

    IEnumerator Attack()
    {
        m_attacking = true;
        if (m_rb != null)
            m_rb.linearVelocity = new Vector2(0f, m_rb.linearVelocity.y);

        SetBoolIfExists("isRunning", false);
        SetBoolIfExists("Run", false);
        SetFloatIfExists("Speed", 0f);
        m_nextAttack = Time.time + m_attackCooldown;

        bool useAttack2 = HasTriggerParam("Attack2") && (m_attackIndex % 2 == 1);
        string triggerName = useAttack2 ? "Attack2" : "Attack1";
        m_attackIndex++;

        SetTriggerIfExists(triggerName);

        yield return new WaitForSeconds(m_attackHitDelay);

        if (m_player == null || m_playerHealth == null)
            ResolvePlayerReference();

        if (m_health != null && !m_health.IsDead && m_playerHealth != null && !m_playerHealth.IsDead && m_player != null)
        {
            float dx = Mathf.Abs((m_player.position.x + m_playerHitOffset.x) - transform.position.x);
            float dy = Mathf.Abs(GetPlayerCenterY() - GetSelfCenterY());

            float reachBonus = useAttack2 ? m_attack2ReachBonus : m_hitReachBonus;
            int appliedDamage = useAttack2
                ? Mathf.RoundToInt(m_damage * m_attack2DamageMultiplier)
                : m_damage;

            if (dx <= m_attackRange + reachBonus && dy <= m_verticalHitTolerance)
            {
                m_playerHealth.TakeDamage(appliedDamage, transform.position);
            }
        }

        yield return new WaitForSeconds(m_attackRecoverTime);
        m_attacking = false;
        m_attackRoutine = null;
    }

    void OnHurt()
    {
        StopAttackRoutine();
        m_attacking = false;
        m_stunTimer = 0.25f;
        float awayX = (m_health != null) ? Mathf.Sign(transform.position.x - m_health.LastHitFrom.x) : -m_dir;
        if (Mathf.Approximately(awayX, 0f)) awayX = -m_dir;
        if (m_rb != null)
            m_rb.linearVelocity = new Vector2(awayX * 1.5f, m_rb.linearVelocity.y);
        SetTriggerIfExists("Hurt");
    }

    void OnDied()
    {
        GrantPrideOnce();
        StopAttackRoutine();
        m_attacking = false;
        m_stunTimer = 0f;

        if (m_rb != null)
        {
            m_rb.linearVelocity = Vector2.zero;
            m_rb.simulated = false;
        }

        if (m_col != null)
            m_col.enabled = false;

        SetBoolIfExists("isRunning", false);
        SetBoolIfExists("Run", false);
        SetFloatIfExists("Speed", 0f);
        SetTriggerIfExists("Death");

        Destroy(gameObject, 2f);
        enabled = false;
    }

    void GrantPrideOnce()
    {
        if (m_prideGranted) return;
        m_prideGranted = true;

        if (PrideMeter.Instance == null)
        {
            if (m_logMissingPrideMeterOnce && !s_loggedMissingPrideMeter)
            {
                s_loggedMissingPrideMeter = true;
                Debug.LogWarning("PrideMeter sahnede bulunamadý; kibir XP atlandý.");
            }
            return;
        }

        if (m_prideGrant != null)
        {
            m_prideGrant.GrantPride();
            return;
        }

        float xpToGrant = m_isBoss ? m_bossPrideXp : m_prideXp;
        PrideMeter.Instance.AddPrideXp(xpToGrant);
    }

    void StopAttackRoutine()
    {
        if (m_attackRoutine != null)
        {
            StopCoroutine(m_attackRoutine);
            m_attackRoutine = null;
        }
    }

    bool HasTriggerParam(string triggerName)
    {
        if (m_anim == null) return false;
        foreach (AnimatorControllerParameter p in m_anim.parameters)
        {
            if (p.name == triggerName && p.type == AnimatorControllerParameterType.Trigger)
                return true;
        }
        return false;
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

    void SetFloatIfExists(string paramName, float value)
    {
        if (m_anim == null) return;
        foreach (AnimatorControllerParameter p in m_anim.parameters)
        {
            if (p.name == paramName && p.type == AnimatorControllerParameterType.Float)
            {
                m_anim.SetFloat(paramName, value);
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
            Gizmos.DrawWireSphere(m_groundCheck.position, m_groundCheckRadius);
        }
    }
}