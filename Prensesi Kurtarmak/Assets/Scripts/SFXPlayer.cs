using UnityEngine;
using UnityEngine.Audio;

[RequireComponent(typeof(AudioSource))]
public class SFXPlayer : MonoBehaviour
{
    public static SFXPlayer Instance { get; private set; }

    [SerializeField] private AudioMixerGroup sfxMixerGroup;
    [SerializeField][Range(0.8f, 1.2f)] private float minPitch = 0.94f;
    [SerializeField][Range(0.8f, 1.2f)] private float maxPitch = 1.06f;

    private AudioSource m_source;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        m_source = GetComponent<AudioSource>();
        m_source.playOnAwake = false;
        m_source.spatialBlend = 0f;
        if (sfxMixerGroup != null)
            m_source.outputAudioMixerGroup = sfxMixerGroup;
    }

    public void PlayOneShot(AudioClip clip, float volumeScale = 1f)
    {
        if (clip == null || m_source == null) return;
        m_source.pitch = Random.Range(minPitch, maxPitch);
        m_source.PlayOneShot(clip, volumeScale);
    }
}