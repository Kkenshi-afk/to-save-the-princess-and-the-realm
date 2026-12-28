using System.Collections;
using UnityEngine;

public class HitstopManager : MonoBehaviour
{
    public static HitstopManager Instance { get; private set; }

    private Coroutine m_hitstopRoutine;
    private bool m_isStopping;
    private float m_previousTimeScale = 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void Trigger(float duration = 0.04f, float timeScaleDuringStop = 0.25f)
    {
        if (duration <= 0f) return;

        // Oyun zaten pause (0) ise hitstop ile scale'i bozma
        if (Time.timeScale <= 0.01f && !m_isStopping) return;

        if (!m_isStopping)
            m_previousTimeScale = Mathf.Clamp(Time.timeScale, 0.1f, 1f);

        if (m_hitstopRoutine != null)
            StopCoroutine(m_hitstopRoutine);

        m_hitstopRoutine = StartCoroutine(HitstopRoutine(duration, Mathf.Clamp(timeScaleDuringStop, 0.05f, 1f)));
    }

    private IEnumerator HitstopRoutine(float duration, float stopScale)
    {
        m_isStopping = true;
        Time.timeScale = stopScale;

        yield return new WaitForSecondsRealtime(duration);

        // Sadece hitstop sırasında dokunulan scale'i geri al
        if (m_isStopping && Mathf.Abs(Time.timeScale - stopScale) < 0.05f)
            Time.timeScale = m_previousTimeScale;

        m_isStopping = false;
        m_hitstopRoutine = null;
    }

    private void OnDisable()
    {
        RestoreTimeScaleIfNeeded();
    }

    private void OnDestroy()
    {
        RestoreTimeScaleIfNeeded();
    }

    private void RestoreTimeScaleIfNeeded()
    {
        if (m_isStopping)
        {
            Time.timeScale = m_previousTimeScale > 0.1f ? m_previousTimeScale : 1f;
            m_isStopping = false;
        }
    }
}