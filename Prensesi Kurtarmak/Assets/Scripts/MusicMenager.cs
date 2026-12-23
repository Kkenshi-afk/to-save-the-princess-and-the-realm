using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [SerializeField] float m_fadeDuration = 0.75f;
    [SerializeField] float m_defaultVolume = 0.6f;

    AudioSource m_source;
    Coroutine m_fadeRoutine;
    AudioClip m_lastZoneClip;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        m_source = GetComponent<AudioSource>();
        m_source.loop = true;
        m_source.playOnAwake = false;
    }

    public void PlayZoneMusic(AudioClip clip, float volume = -1f)
    {
        if (clip == null) return;
        m_lastZoneClip = clip;
        float targetVol = volume < 0f ? m_defaultVolume : volume;
        PlayClip(clip, targetVol);
    }

    public void PlayBossMusic(AudioClip clip, float volume = -1f)
    {
        if (clip == null) return;
        float targetVol = volume < 0f ? m_defaultVolume : volume;
        PlayClip(clip, targetVol);
    }

    public void RestoreZoneMusic(float volume = -1f)
    {
        if (m_lastZoneClip == null) return;
        float targetVol = volume < 0f ? m_defaultVolume : volume;
        PlayClip(m_lastZoneClip, targetVol);
    }

    void PlayClip(AudioClip nextClip, float targetVolume)
    {
        if (m_source.clip == nextClip && m_source.isPlaying) return;

        if (m_fadeRoutine != null)
            StopCoroutine(m_fadeRoutine);

        m_fadeRoutine = StartCoroutine(FadeToClip(nextClip, targetVolume));
    }

    IEnumerator FadeToClip(AudioClip nextClip, float targetVolume)
    {
        float startVol = m_source.isPlaying ? m_source.volume : 0f;

        if (m_source.isPlaying && m_source.clip != null)
        {
            for (float t = 0f; t < m_fadeDuration; t += Time.unscaledDeltaTime)
            {
                m_source.volume = Mathf.Lerp(startVol, 0f, t / m_fadeDuration);
                yield return null;
            }
        }

        m_source.clip = nextClip;
        m_source.volume = 0f;
        m_source.Play();

        for (float t = 0f; t < m_fadeDuration; t += Time.unscaledDeltaTime)
        {
            m_source.volume = Mathf.Lerp(0f, targetVolume, t / m_fadeDuration);
            yield return null;
        }

        m_source.volume = targetVolume;
        m_fadeRoutine = null;
    }
}