using UnityEngine;

[RequireComponent(typeof(Health))]
public class PlayerReviveBridge : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] string dieTriggerName = "Die";
    [SerializeField] string idleStateName = "Idle";
    [SerializeField] Behaviour[] scriptsToReenable; // örn: PlayerController, PlayerAttack

    Health health;
    Rigidbody2D rb;

    void Awake()
    {
        health = GetComponent<Health>();
        rb = GetComponent<Rigidbody2D>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    void OnEnable()
    {
        if (health != null)
            health.Revived += HandleRevived;
    }

    void OnDisable()
    {
        if (health != null)
            health.Revived -= HandleRevived;
    }

    void HandleRevived()
    {
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.simulated = true;
        }

        if (scriptsToReenable != null)
        {
            foreach (var script in scriptsToReenable)
            {
                if (script != null)
                    script.enabled = true;
            }
        }

        if (animator != null)
        {
            if (!string.IsNullOrEmpty(dieTriggerName))
                animator.ResetTrigger(dieTriggerName);

            if (!string.IsNullOrEmpty(idleStateName))
                animator.Play(idleStateName, 0, 0f);
        }
    }
}