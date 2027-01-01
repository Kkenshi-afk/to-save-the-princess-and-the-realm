using System;
using UnityEngine;

public class StaminaSystem : MonoBehaviour
{
    [Header("Stamina Havuzu")]
    [SerializeField] private float maxStamina = 100f;

    [Header("Dolum Hızları")]
    [SerializeField] private float idleRegenPerSecond = 32f;
    [SerializeField] private float moveRegenPerSecond = 19f;
    [SerializeField] private float regenDelay = 0.25f;

    [Header("Hamle Maliyetleri")]
    [SerializeField] private float rollCost = 20f;
    [SerializeField] private float attackCost = 10f;
    [SerializeField] private float blockStartCost = 8f;
    [SerializeField] private float blockHoldDrainPerSecond = 11f;
    [SerializeField] private float jumpCost = 6f;

    public float Current { get; private set; }
    public float Max => maxStamina;
    public float Normalized => maxStamina <= 0f ? 0f : Mathf.Clamp01(Current / maxStamina);
    public bool IsExhausted => Current <= 0.05f;

    public float RollCost => rollCost;
    public float AttackCost => attackCost;
    public float BlockStartCost => blockStartCost;
    public float JumpCost => jumpCost;

    public event Action<float, float> OnStaminaChanged;

    private float m_regenTimer;

    private void Awake()
    {
        RestoreFull();
    }

    public void TickRegeneration(bool isMoving, bool isBlocking, bool isRolling, bool isDead)
    {
        if (isDead) return;

        if (m_regenTimer > 0f)
        {
            m_regenTimer = Mathf.Max(0f, m_regenTimer - Time.deltaTime);
            return;
        }

        // Aktif yuvarlanma sırasında dolumu beklet; dururken ve koşarken dolsun
        if (isRolling) return;

        if (Current < maxStamina)
        {
            float rate = isBlocking
                ? moveRegenPerSecond * 0.45f
                : (isMoving ? moveRegenPerSecond : idleRegenPerSecond);

            Current = Mathf.Min(maxStamina, Current + rate * Time.deltaTime);
            OnStaminaChanged?.Invoke(Current, maxStamina);
        }
    }

    public bool HasEnough(float amount)
    {
        return Current >= amount - 0.001f;
    }

    public bool TrySpend(float amount, float delayMultiplier = 1f)
    {
        if (amount <= 0f) return true;
        if (!HasEnough(amount)) return false;

        Current = Mathf.Max(0f, Current - amount);
        m_regenTimer = Mathf.Max(m_regenTimer, regenDelay * delayMultiplier);
        OnStaminaChanged?.Invoke(Current, maxStamina);
        return true;
    }

    public void DrainBlockContinuous(float deltaTime)
    {
        if (deltaTime <= 0f || blockHoldDrainPerSecond <= 0f) return;

        Current = Mathf.Max(0f, Current - blockHoldDrainPerSecond * deltaTime);
        m_regenTimer = Mathf.Max(m_regenTimer, regenDelay * 0.65f);
        OnStaminaChanged?.Invoke(Current, maxStamina);
    }

    public void RestoreFull()
    {
        Current = Mathf.Max(1f, maxStamina);
        m_regenTimer = 0f;
        OnStaminaChanged?.Invoke(Current, maxStamina);
    }
}