using UnityEngine;
using UnityEngine.Audio;

[RequireComponent(typeof(AudioSource))]
public class PlayerAudio : MonoBehaviour
{
    [Header("Mixer")]
    [SerializeField] private AudioMixerGroup sfxMixerGroup;

    [Header("Klipler")]
    [SerializeField] private AudioClip swingClip;
    [SerializeField] private AudioClip hitClip;
    [SerializeField] private AudioClip hurtClip;
    [SerializeField] private AudioClip jumpClip;
    [SerializeField] private AudioClip dashClip;
    [SerializeField] private AudioClip deathClip;

    [Header("Denge")]
    [SerializeField][Range(0.8f, 1.2f)] private float minPitch = 0.95f;
    [SerializeField][Range(0.8f, 1.2f)] private float maxPitch = 1.05f;
    [SerializeField] private float hurtCooldown = 0.18f;

    private AudioSource source;
    private float lastHurtTime = -999f;
    private bool deathPlayed;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f; // Oyuncu kendi sesi 2D net kalsın

        if (sfxMixerGroup != null)
            source.outputAudioMixerGroup = sfxMixerGroup;
    }

    public void PlaySwing() => PlayClip(swingClip, 0.85f);
    public void PlayHit() => PlayClip(hitClip, 0.95f);
    public void PlayJump() => PlayClip(jumpClip, 0.8f);
    public void PlayDash() => PlayClip(dashClip, 0.9f);

    public void PlayHurt()
    {
        if (deathPlayed || hurtClip == null) return;
        if (Time.unscaledTime - lastHurtTime < hurtCooldown) return;
        lastHurtTime = Time.unscaledTime;
        PlayClip(hurtClip, 1f);
    }

    public void PlayDeath()
    {
        if (deathPlayed || deathClip == null) return;
        deathPlayed = true;
        PlayClip(deathClip, 1f);
    }

    public void ResetDeathState()
    {
        deathPlayed = false;
    }

    private void PlayClip(AudioClip clip, float volumeScale)
    {
        if (clip == null) return;
        source.pitch = Random.Range(minPitch, maxPitch);
        source.PlayOneShot(clip, volumeScale);
    }
}