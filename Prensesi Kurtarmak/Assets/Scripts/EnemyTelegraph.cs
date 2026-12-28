using System.Collections;
using UnityEngine;

public class EnemyTelegraph : MonoBehaviour
{
    [Header("Hedef")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Renkler")]
    [SerializeField] private Color telegraphColor = new Color(1f, 0.32f, 0.22f, 1f);
    [SerializeField] private Color hitFlashColor = Color.white;

    [Header("Süreler")]
    [SerializeField] private float defaultWindup = 0.28f;
    [SerializeField] private float hitFlashDuration = 0.08f;

    private Color m_baseColor = Color.white;
    private Coroutine m_routine;
    private bool m_initialized;
    private bool m_isTelegraphing;

    public bool IsTelegraphing => m_isTelegraphing;

    private void Awake() => EnsureInit();

    private void OnEnable()
    {
        EnsureInit();
        m_isTelegraphing = false;
        if (spriteRenderer != null)
            spriteRenderer.color = m_baseColor;
    }

    private void EnsureInit()
    {
        if (m_initialized) return;
        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer != null)
            m_baseColor = spriteRenderer.color;

        m_initialized = true;
    }

    public void SetBaseColor(Color color)
    {
        EnsureInit();
        m_baseColor = color;
        if (spriteRenderer != null && m_routine == null)
            spriteRenderer.color = m_baseColor;
    }

    public void PlayTelegraph(float duration = -1f)
    {
        EnsureInit();
        if (spriteRenderer == null) return;

        float dur = duration > 0f ? duration : defaultWindup;
        StartFlash(telegraphColor, dur, setTelegraphFlag: true);
    }

    public void PlayHitFlash()
    {
        EnsureInit();
        if (spriteRenderer == null) return;

        StartFlash(hitFlashColor, hitFlashDuration, setTelegraphFlag: false);
    }

    public void ClearTelegraph()
    {
        if (m_routine != null)
        {
            StopCoroutine(m_routine);
            m_routine = null;
        }
        m_isTelegraphing = false;
        if (spriteRenderer != null)
            spriteRenderer.color = m_baseColor;
    }

    private void StartFlash(Color flashColor, float duration, bool setTelegraphFlag)
    {
        if (m_routine != null)
            StopCoroutine(m_routine);

        m_routine = StartCoroutine(FlashRoutine(flashColor, duration, setTelegraphFlag));
    }

    private IEnumerator FlashRoutine(Color flashColor, float duration, bool setTelegraphFlag)
    {
        m_isTelegraphing = setTelegraphFlag;
        spriteRenderer.color = flashColor;
        yield return new WaitForSeconds(duration);
        spriteRenderer.color = m_baseColor;
        m_isTelegraphing = false;
        m_routine = null;
    }
}