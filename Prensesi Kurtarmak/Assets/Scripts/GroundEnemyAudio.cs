using UnityEngine;
using UnityEngine.Audio;

[RequireComponent(typeof(AudioSource))]
public class GroundEnemyAudio : MonoBehaviour
{
    [Header("Mixer & Mesafe")]
    [SerializeField] private AudioMixerGroup sfxMixerGroup;
    [SerializeField] private float maxHearDistance = 14f;
    [SerializeField] private float minCooldown = 0.14f;

    [Header("3 Ses (Inspector'dan Sürükle)")]
    [SerializeField] private AudioClip hurtClip;
    [SerializeField] private AudioClip attackClip;
    [SerializeField] private AudioClip deathClip;

    [Header("Pitch Varyasyonu")]
    [SerializeField][Range(0.8f, 1.2f)] private float minPitch = 0.94f;
    [SerializeField][Range(0.8f, 1.2f)] private float maxPitch = 1.06f;

    private AudioSource source;
    private float lastHurtTime = -999f;
    private float lastAttackTime = -999f;
    private bool deathPlayed;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0.65f; // Yakındakiler net, uzaktakiler hafif
        source.rolloffMode = AudioRolloffMode.Linear;
        source.minDistance = 2f;
        source.maxDistance = maxHearDistance;

        if (sfxMixerGroup != null)
            source.outputAudioMixerGroup = sfxMixerGroup;
    }

    public void PlayHurt()
    {
        if (deathPlayed || hurtClip == null) return;
        if (Time.unscaledTime - lastHurtTime < minCooldown) return;
        lastHurtTime = Time.unscaledTime;
        PlayClip(hurtClip, 0.85f);
    }

    public void PlayAttack()
    {
        if (deathPlayed || attackClip == null) return;
        if (Time.unscaledTime - lastAttackTime < minCooldown) return;
        lastAttackTime = Time.unscaledTime;
        PlayClip(attackClip, 0.9f);
    }

    public void PlayDeath()
    {
        if (deathPlayed || deathClip == null) return;
        deathPlayed = true;
        PlayClip(deathClip, 1f);
    }

    private void PlayClip(AudioClip clip, float volumeScale)
    {
        source.pitch = Random.Range(minPitch, maxPitch);
        source.PlayOneShot(clip, volumeScale);
    }
}