using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

public class HeroKnight2 : MonoBehaviour
{
    [SerializeField] float m_speed = 4.0f;
    [SerializeField] float m_jumpForce = 7.5f;
    [SerializeField] float m_rollForce = 6.0f;
    [SerializeField] float m_crouchSpeedMultiplier = 0.5f;
    [SerializeField] bool m_noBlood = false;
    [SerializeField] GameObject m_slideDust;

    [Header("Hareket Hissi (Coyote & Buffer)")]
    [SerializeField] float m_coyoteTime = 0.12f;
    [SerializeField] float m_jumpBufferTime = 0.14f;

    [Header("Saldırı")]
    [SerializeField] int m_attackDamage = 10;
    [SerializeField] float m_attackRange = 0.6f;
    [SerializeField] Vector2 m_attackOffset = new Vector2(0.8f, 0.8f);
    [SerializeField] float m_attackHitDelay = 0.15f;
    [SerializeField] float m_counterWindowAfterHit = 0.25f;
    [SerializeField] LayerMask m_enemyLayer;

    [Header("Stamina")]
    [SerializeField] private StaminaSystem m_stamina;

    [Header("Hitstop & Kamera Sarsıntısı")]
    [SerializeField] float m_hitstopDuration = 0.01f;
    [SerializeField] float m_hitstopTimeScale = 0.025f;
    [SerializeField] float m_hitShakeIntensity = 0.0075f;
    [SerializeField] float m_hitShakeDuration = 0.0225f;
    [SerializeField] float m_hurtShakeIntensity = 0.01f;
    [SerializeField] float m_hurtShakeDuration = 0.03f;

    [Header("Ses (Opsiyonel)")]
    [SerializeField] private PlayerAudio m_audio;

    public static bool IsAttacking { get; private set; }
    public bool IsInvulnerable => m_rolling;
    public bool IsBlocking => m_isBlocking && !m_rolling;

    private Animator m_animator;
    private Rigidbody2D m_body2d;
    private Health m_health;
    private Sensor_HeroKnight m_groundSensor;
    private Sensor_HeroKnight m_wallSensorR1;
    private Sensor_HeroKnight m_wallSensorR2;
    private Sensor_HeroKnight m_wallSensorL1;
    private Sensor_HeroKnight m_wallSensorL2;
    private Coroutine m_attackRoutine;
    private bool m_isWallSliding = false;
    private bool m_grounded = false;
    private bool m_rolling = false;
    private bool m_isBlocking = false;
    private bool m_crouching = false;
    private int m_facingDirection = 1;
    private int m_currentAttack = 0;
    private float m_timeSinceAttack = 0.0f;
    private float m_delayToIdle = 0.0f;
    private float m_rollDuration = 8.0f / 14.0f;
    private float m_rollCurrentTime;
    private float m_coyoteCounter;
    private float m_jumpBufferCounter;

    void OnDisable()
    {
        IsAttacking = false;
        m_isBlocking = false;
        m_attackRoutine = null;
    }

    void OnDestroy()
    {
        if (m_health != null)
        {
            m_health.Hurt -= OnHurt;
            m_health.Died -= OnDeath;
            m_health.Revived -= OnRevive;
        }
    }

    void Start()
    {
        m_animator = GetComponent<Animator>();
        m_body2d = GetComponent<Rigidbody2D>();
        if (m_stamina == null)
            m_stamina = GetComponent<StaminaSystem>();
        if (m_audio == null)
            m_audio = GetComponent<PlayerAudio>();

        m_groundSensor = transform.Find("GroundSensor").GetComponent<Sensor_HeroKnight>();
        m_wallSensorR1 = transform.Find("WallSensor_R1").GetComponent<Sensor_HeroKnight>();
        m_wallSensorR2 = transform.Find("WallSensor_R2").GetComponent<Sensor_HeroKnight>();
        m_wallSensorL1 = transform.Find("WallSensor_L1").GetComponent<Sensor_HeroKnight>();
        m_wallSensorL2 = transform.Find("WallSensor_L2").GetComponent<Sensor_HeroKnight>();

        m_health = GetComponent<Health>();
        if (m_health != null)
        {
            m_health.DamageFilter = d =>
            {
                if (m_rolling) return 0;
                bool blocking = m_isBlocking && !m_rolling;
                return blocking ? Mathf.Max(1, d / 2) : d;
            };
            m_health.Hurt += OnHurt;
            m_health.Died += OnDeath;
            m_health.Revived += OnRevive;
        }
    }

    void Update()
    {
        if (m_health != null && m_health.IsDead) return;

        m_timeSinceAttack += Time.deltaTime;

        if (m_rolling)
            m_rollCurrentTime += Time.deltaTime;

        if (m_rollCurrentTime > m_rollDuration)
            m_rolling = false;

        if (!m_grounded && m_groundSensor.State())
        {
            m_grounded = true;
            m_animator.SetBool("Grounded", m_grounded);
        }

        if (m_grounded && !m_groundSensor.State())
        {
            m_grounded = false;
            m_animator.SetBool("Grounded", m_grounded);
        }

        if (m_grounded)
            m_coyoteCounter = m_coyoteTime;
        else
            m_coyoteCounter = Mathf.Max(0f, m_coyoteCounter - Time.deltaTime);

        Keyboard kb = Keyboard.current;
        Mouse mouse = Mouse.current;

        float inputX = 0f;
        bool deathPressed = false;
        bool rollPressed = false;
        bool jumpPressed = false;
        bool crouchHeld = false;
        bool attackPressed = false;
        bool blockPressed = false;
        bool blockHeld = false;
        bool blockReleased = false;

        if (kb != null)
        {
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) inputX -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) inputX += 1f;

            deathPressed = kb.eKey.wasPressedThisFrame;
            rollPressed = kb.leftShiftKey.wasPressedThisFrame;
            jumpPressed = kb.spaceKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame;
            crouchHeld = kb.sKey.isPressed;
        }

        if (jumpPressed)
            m_jumpBufferCounter = m_jumpBufferTime;
        else
            m_jumpBufferCounter = Mathf.Max(0f, m_jumpBufferCounter - Time.deltaTime);

        if (mouse != null)
        {
            attackPressed = mouse.leftButton.wasPressedThisFrame;
            blockPressed = mouse.rightButton.wasPressedThisFrame;
            blockHeld = mouse.rightButton.isPressed;
            blockReleased = mouse.rightButton.wasReleasedThisFrame;
        }

        if (inputX > 0)
        {
            GetComponent<SpriteRenderer>().flipX = false;
            m_facingDirection = 1;
        }
        else if (inputX < 0)
        {
            GetComponent<SpriteRenderer>().flipX = true;
            m_facingDirection = -1;
        }

        m_crouching = crouchHeld && m_grounded && !m_rolling;
        SetBoolIfExists("Crouch", m_crouching);

        if (!m_rolling)
        {
            float speed = m_crouching ? m_speed * m_crouchSpeedMultiplier : m_speed;
            m_body2d.linearVelocity = new Vector2(inputX * speed, m_body2d.linearVelocity.y);
        }

        // Blok tutarken stamina tüketimi; biterse veya tuş bırakılırsa blok düşer
        if (m_isBlocking && !m_rolling)
        {
            if (!blockHeld || m_stamina == null || m_stamina.IsExhausted)
            {
                m_isBlocking = false;
                SetBoolIfExists("IdleBlock", false);
            }
            else
            {
                m_stamina.DrainBlockContinuous(Time.deltaTime);
                if (m_stamina.IsExhausted)
                {
                    m_isBlocking = false;
                    SetBoolIfExists("IdleBlock", false);
                }
            }
        }

        bool isMoving = Mathf.Abs(inputX) > Mathf.Epsilon && m_grounded && !m_rolling;
        bool isBlockingNow = m_isBlocking && !m_rolling;
        m_stamina?.TickRegeneration(isMoving, isBlockingNow, m_rolling, m_health != null && m_health.IsDead);

        m_animator.SetFloat("AirSpeedY", m_body2d.linearVelocity.y);

        m_isWallSliding = (m_wallSensorR1.State() && m_wallSensorR2.State()) || (m_wallSensorL1.State() && m_wallSensorL2.State());
        m_animator.SetBool("WallSlide", m_isWallSliding);

        // Death (test tuşu: E)
        if (deathPressed && !m_rolling)
        {
            m_animator.SetBool("noBlood", m_noBlood);
            m_animator.SetTrigger("Death");
            m_audio?.PlayDeath();
        }
        // Attack (stamina yetmezse vurmaz)
        else if (attackPressed && m_timeSinceAttack > 0.25f && !m_rolling)
        {
            if (m_stamina != null && !m_stamina.TrySpend(m_stamina.AttackCost, 1.0f))
                goto SkipActionTriggers;

            m_isBlocking = false;
            SetBoolIfExists("IdleBlock", false);
            m_currentAttack++;

            if (m_currentAttack > 3)
                m_currentAttack = 1;

            if (m_timeSinceAttack > 1.0f)
                m_currentAttack = 1;

            m_animator.SetTrigger("Attack" + m_currentAttack);
            m_timeSinceAttack = 0.0f;
            m_audio?.PlaySwing();

            if (m_attackRoutine != null)
                StopCoroutine(m_attackRoutine);
            m_attackRoutine = StartCoroutine(DoAttackHit());
        }
        // Block (stamina yetmezse blok açmaz)
        else if (blockPressed && !m_rolling)
        {
            if (m_stamina != null && !m_stamina.TrySpend(m_stamina.BlockStartCost, 0.8f))
                goto SkipActionTriggers;

            m_isBlocking = true;
            m_animator.SetTrigger("Block");
            SetBoolIfExists("IdleBlock", true);
        }
        else if (blockReleased)
        {
            m_isBlocking = false;
            SetBoolIfExists("IdleBlock", false);
        }
        // Roll (RollCost yoksa kesinlikle çalışmaz)
        else if (rollPressed && !m_rolling && !m_isWallSliding && m_grounded)
        {
            if (m_stamina != null && !m_stamina.TrySpend(m_stamina.RollCost, 1.2f))
                goto SkipActionTriggers;

            m_isBlocking = false;
            SetBoolIfExists("IdleBlock", false);
            m_rolling = true;
            m_rollCurrentTime = 0f;
            m_animator.SetTrigger("Roll");
            m_audio?.PlayDash();
            m_body2d.linearVelocity = new Vector2(m_facingDirection * m_rollForce, m_body2d.linearVelocity.y);
        }
        // Jump (stamina yetmezse zıplamaz)
        else if (m_jumpBufferCounter > 0f && m_coyoteCounter > 0f && !m_rolling)
        {
            if (m_stamina != null && !m_stamina.TrySpend(m_stamina.JumpCost, 0.7f))
            {
                m_jumpBufferCounter = 0f;
                goto SkipActionTriggers;
            }

            m_jumpBufferCounter = 0f;
            m_coyoteCounter = 0f;

            m_animator.SetTrigger("Jump");
            m_grounded = false;
            m_animator.SetBool("Grounded", m_grounded);
            m_audio?.PlayJump();
            m_body2d.linearVelocity = new Vector2(m_body2d.linearVelocity.x, m_jumpForce);
            m_groundSensor.Disable(0.2f);
        }

    SkipActionTriggers:
        if (Mathf.Abs(inputX) > Mathf.Epsilon && !m_rolling)
        {
            m_delayToIdle = 0.05f;
            m_animator.SetInteger("AnimState", 1);
        }
        else if (!m_rolling)
        {
            m_delayToIdle -= Time.deltaTime;
            if (m_delayToIdle < 0)
                m_animator.SetInteger("AnimState", 0);
        }
    }

    IEnumerator DoAttackHit()
    {
        IsAttacking = true;
        yield return new WaitForSeconds(m_attackHitDelay);

        Vector2 p = AttackPoint();
        HashSet<Health> alreadyHit = new HashSet<Health>();
        bool hitAny = false;

        foreach (Collider2D c in Physics2D.OverlapCircleAll(p, m_attackRange, m_enemyLayer))
        {
            Health h = c.GetComponentInParent<Health>();
            if (h != null && h != m_health && alreadyHit.Add(h))
            {
                h.TakeDamage(m_attackDamage, transform.position);
                hitAny = true;
            }
        }

        if (hitAny)
        {
            m_audio?.PlayHit();
            HitstopManager.Instance?.Trigger(m_hitstopDuration, m_hitstopTimeScale);
            CameraShake2D.Instance?.Shake(m_hitShakeIntensity, m_hitShakeDuration);
        }

        yield return new WaitForSeconds(m_counterWindowAfterHit);
        IsAttacking = false;
        m_attackRoutine = null;
    }

    Vector2 AttackPoint()
    {
        return (Vector2)transform.position + new Vector2(m_facingDirection * m_attackOffset.x, m_attackOffset.y);
    }

    void OnHurt()
    {
        if (m_health != null && m_health.IsDead) return;
        m_animator.SetTrigger("Hurt");
        m_audio?.PlayHurt();
        CameraShake2D.Instance?.Shake(m_hurtShakeIntensity, m_hurtShakeDuration);
    }

    void OnDeath()
    {
        IsAttacking = false;
        m_isBlocking = false;
        if (m_attackRoutine != null)
        {
            StopCoroutine(m_attackRoutine);
            m_attackRoutine = null;
        }
        if (m_body2d != null)
        {
            m_body2d.linearVelocity = Vector2.zero;
            m_body2d.angularVelocity = 0f;
        }
        m_animator.ResetTrigger("Hurt");
        m_animator.ResetTrigger("Attack1");
        m_animator.ResetTrigger("Attack2");
        m_animator.ResetTrigger("Attack3");
        m_animator.SetBool("noBlood", m_noBlood);
        m_animator.SetTrigger("Death");
        m_audio?.PlayDeath();
        enabled = false;
    }

    void OnRevive()
    {
        enabled = true;
        m_audio?.ResetDeathState();
        m_stamina?.RestoreFull();

        IsAttacking = false;
        m_isBlocking = false;
        m_attackRoutine = null;
        m_rolling = false;
        m_crouching = false;
        m_isWallSliding = false;
        m_rollCurrentTime = 0f;
        m_coyoteCounter = 0f;
        m_jumpBufferCounter = 0f;
        m_currentAttack = 0;
        m_timeSinceAttack = 1.0f;
        m_delayToIdle = 0f;

        if (m_body2d != null)
        {
            m_body2d.simulated = true;
            m_body2d.linearVelocity = Vector2.zero;
            m_body2d.angularVelocity = 0f;
        }

        if (m_groundSensor != null)
        {
            m_grounded = m_groundSensor.State();
            m_animator.SetBool("Grounded", m_grounded);
        }

        if (m_animator != null)
        {
            m_animator.ResetTrigger("Death");
            m_animator.ResetTrigger("Hurt");
            m_animator.ResetTrigger("Jump");
            m_animator.ResetTrigger("Roll");
            m_animator.ResetTrigger("Attack1");
            m_animator.ResetTrigger("Attack2");
            m_animator.ResetTrigger("Attack3");
            SetBoolIfExists("IdleBlock", false);
            m_animator.SetBool("WallSlide", false);
            SetBoolIfExists("Crouch", false);
            m_animator.SetInteger("AnimState", 0);
            m_animator.SetFloat("AirSpeedY", 0f);
            m_animator.Play("Idle", 0, 0f);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector2 off = new Vector2(m_facingDirection * m_attackOffset.x, m_attackOffset.y);
        Gizmos.DrawWireSphere((Vector2)transform.position + off, m_attackRange);
    }

    bool HasAnimatorBool(string paramName)
    {
        if (m_animator == null) return false;
        foreach (AnimatorControllerParameter p in m_animator.parameters)
        {
            if (p.name == paramName && p.type == AnimatorControllerParameterType.Bool)
                return true;
        }
        return false;
    }

    void SetBoolIfExists(string paramName, bool value)
    {
        foreach (AnimatorControllerParameter p in m_animator.parameters)
        {
            if (p.name == paramName && p.type == AnimatorControllerParameterType.Bool)
            {
                m_animator.SetBool(paramName, value);
                return;
            }
        }
    }

    void AE_SlideDust()
    {
        Vector3 spawnPosition;

        if (m_facingDirection == 1)
            spawnPosition = m_wallSensorR2.transform.position;
        else
            spawnPosition = m_wallSensorL2.transform.position;

        if (m_slideDust != null)
        {
            GameObject dust = Instantiate(m_slideDust, spawnPosition, gameObject.transform.localRotation) as GameObject;
            dust.transform.localScale = new Vector3(m_facingDirection, 1, 1);
        }
    }
}