using System.Collections;
using UnityEngine;

public class CameraShake2D : MonoBehaviour
{
    public static CameraShake2D Instance { get; private set; }

    [SerializeField] private float maxOffset = 0.04f;

    private Vector3 m_baseLocalPos;
    private Vector3 m_currentOffset;
    private Coroutine m_shakeRoutine;

    public Vector3 CurrentOffset => m_currentOffset;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        m_baseLocalPos = transform.localPosition;
    }

    private void OnEnable()
    {
        m_baseLocalPos = transform.localPosition;
        m_currentOffset = Vector3.zero;
    }

    public void Shake(float intensity = 0.015f, float duration = 0.045f)
    {
        if (intensity <= 0f || duration <= 0f) return;

        if (m_shakeRoutine != null)
            StopCoroutine(m_shakeRoutine);

        m_shakeRoutine = StartCoroutine(ShakeRoutine(intensity, duration));
    }

    private IEnumerator ShakeRoutine(float intensity, float duration)
    {
        float elapsed = 0f;
        Vector3 prevOffset = Vector3.zero;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float damper = 1f - Mathf.Clamp01(elapsed / duration);

            Vector2 raw = Random.insideUnitCircle * (intensity * damper);
            Vector3 clamped = new Vector3(
                Mathf.Clamp(raw.x, -maxOffset, maxOffset),
                Mathf.Clamp(raw.y, -maxOffset, maxOffset),
                0f
            );

            // Önceki ofseti geri alıp yenisini ekle (takip scripti ile birikmeyi azaltır)
            transform.localPosition -= prevOffset;
            m_currentOffset = clamped;
            transform.localPosition += m_currentOffset;
            prevOffset = m_currentOffset;

            yield return null;
        }

        transform.localPosition -= prevOffset;
        m_currentOffset = Vector3.zero;
        m_shakeRoutine = null;
    }

    private void OnDisable()
    {
        if (m_shakeRoutine != null)
        {
            StopCoroutine(m_shakeRoutine);
            m_shakeRoutine = null;
        }

        transform.localPosition -= m_currentOffset;
        m_currentOffset = Vector3.zero;
    }
}