using UnityEngine;
using UnityEngine.Audio;

[RequireComponent(typeof(AudioSource))]
public class FlyingEnemyAudio : MonoBehaviour
{
    [Header("Mixer & Mesafe")]
    [SerializeField] private AudioMixerGroup sfxMixerGroup;
    [SerializeField] private float maxHearDistance = 14f;

    [Header("Kanat Çırpma (2 Ses)")]
    [SerializeField] private AudioClip flapClipA;
    [SerializeField] private AudioClip flapClipB;
    [SerializeField] private float flapInterval = 0.38f;
    [SerializeField][Range(0f, 1f)] private float flapVolume = 0.45f;

    [Header("Ölüm Sesi")]
    [SerializeField] private AudioClip deathClip;

    [Header("Pitch Varyasyonu")]
    [SerializeField][Range(0.8f, 1.2f)] private float minPitch = 0.95f;
    [SerializeField][Range(0.8f, 1.2f)] private float maxPitch = 1.05f;

    private AudioSource source;
    private float nextFlapTime;
    private bool isDead;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0.7f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.minDistance = 2f;
        source.maxDistance = maxHearDistance;

        if (sfxMixerGroup != null)
            source.outputAudioMixerGroup = sfxMixerGroup;
    }

    private void Update()
    {
        if (isDead) return;
        if (Time.unscaledTime < nextFlapTime) return;

        nextFlapTime = Time.unscaledTime + flapInterval;
        AudioClip chosen = PickFlapClip();
        if (chosen == null) return;

        source.pitch = Random.Range(minPitch, maxPitch);
        source.PlayOneShot(chosen, flapVolume);
    }

    public void PlayDeath()
    {
        if (isDead) return;
        isDead = true;
        source.Stop();

        if (deathClip == null) return;
        source.pitch = Random.Range(minPitch, maxPitch);
        source.PlayOneShot(deathClip, 1f);
    }

    private AudioClip PickFlapClip()
    {
        if (flapClipA != null && flapClipB != null)
            return Random.value < 0.5f ? flapClipA : flapClipB;
        return flapClipA != null ? flapClipA : flapClipB;
    }
}