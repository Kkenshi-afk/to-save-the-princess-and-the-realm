using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class AudioDuckingController : MonoBehaviour
{
    public static AudioDuckingController Instance { get; private set; }

    [Header("Mixer ve Parametreler")]
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private string musicParam = "MusicVol";
    [SerializeField] private string ambientParam = "AmbientVol";

    [Header("Seviyeler (dB)")]
    [SerializeField] private float normalMusicDb = 0f;
    [SerializeField] private float normalAmbientDb = 0f;
    [SerializeField] private float duckedMusicDb = -14f;
    [SerializeField] private float duckedAmbientDb = -10f;
    [SerializeField] private float fadeDuration = 0.35f;

    private Coroutine m_fadeRoutine;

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

    public void SetDucked(bool duck)
    {
        if (mixer == null) return;

        if (m_fadeRoutine != null)
            StopCoroutine(m_fadeRoutine);

        float targetMusic = duck ? duckedMusicDb : normalMusicDb;
        float targetAmbient = duck ? duckedAmbientDb : normalAmbientDb;
        m_fadeRoutine = StartCoroutine(FadeVolumes(targetMusic, targetAmbient));
    }

    private IEnumerator FadeVolumes(float targetMusic, float targetAmbient)
    {
        mixer.GetFloat(musicParam, out float startMusic);
        mixer.GetFloat(ambientParam, out float startAmbient);

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);
            mixer.SetFloat(musicParam, Mathf.Lerp(startMusic, targetMusic, t));
            mixer.SetFloat(ambientParam, Mathf.Lerp(startAmbient, targetAmbient, t));
            yield return null;
        }

        mixer.SetFloat(musicParam, targetMusic);
        mixer.SetFloat(ambientParam, targetAmbient);
        m_fadeRoutine = null;
    }
}