using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

[RequireComponent(typeof(AudioSource))]
public class ChapterMusicZone : MonoBehaviour
{
    [Header("Chapter Müziði")]
    [SerializeField] private AudioClip chapterMusic;
    [SerializeField] private AudioMixerGroup musicMixerGroup;
    [SerializeField][Range(0f, 1f)] private float targetVolume = 0.8f;
    [SerializeField] private float fadeDuration = 1.0f;
    [SerializeField] private bool playOnStart = false;
    [SerializeField] private bool loop = true;

    [Header("Tetik Ayarý")]
    [SerializeField] private bool playOnPlayerTrigger = true;
    [SerializeField] private string playerTag = "Player";

    private static ChapterMusicZone s_activeZone;
    private AudioSource m_source;
    private Coroutine m_fadeRoutine;

    private void Awake()
    {
        m_source = GetComponent<AudioSource>();
        m_source.playOnAwake = false;
        m_source.loop = loop;
        m_source.spatialBlend = 0f;

        if (musicMixerGroup != null)
            m_source.outputAudioMixerGroup = musicMixerGroup;

        if (chapterMusic != null)
            m_source.clip = chapterMusic;
    }

    private void Start()
    {
        if (playOnStart && chapterMusic != null)
            ActivateZone();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!playOnPlayerTrigger || chapterMusic == null) return;
        if (other.CompareTag(playerTag))
            ActivateZone();
    }

    public void ActivateZone()
    {
        if (s_activeZone == this && m_source.isPlaying) return;

        if (s_activeZone != null && s_activeZone != this)
            s_activeZone.DeactivateZone(fadeDuration);

        s_activeZone = this;
        m_source.clip = chapterMusic;

        if (!m_source.isPlaying)
        {
            m_source.volume = 0f;
            m_source.Play();
        }

        StartFade(targetVolume);
    }

    public void DeactivateZone(float duration)
    {
        StartFade(0f, stopAfterFade: true, customDuration: duration);
    }

    private void StartFade(float goal, bool stopAfterFade = false, float customDuration = -1f)
    {
        if (m_fadeRoutine != null)
            StopCoroutine(m_fadeRoutine);

        float dur = customDuration >= 0f ? customDuration : fadeDuration;
        m_fadeRoutine = StartCoroutine(FadeRoutine(goal, stopAfterFade, dur));
    }

    private IEnumerator FadeRoutine(float goal, bool stopAfterFade, float dur)
    {
        float start = m_source.volume;
        float elapsed = 0f;

        while (elapsed < dur)
        {
            elapsed += Time.unscaledDeltaTime;
            m_source.volume = Mathf.Lerp(start, goal, Mathf.Clamp01(elapsed / dur));
            yield return null;
        }

        m_source.volume = goal;
        if (stopAfterFade && Mathf.Approximately(goal, 0f))
            m_source.Stop();

        m_fadeRoutine = null;
    }
}