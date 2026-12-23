using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class CutscenePlayer : MonoBehaviour
{
    public static CutscenePlayer Instance { get; private set; }

    [SerializeField] GameObject m_cutsceneRoot;   // Raw Image içeren panel
    [SerializeField] VideoPlayer m_videoPlayer;
    [SerializeField] bool m_allowSkip = true;

    bool m_isPlaying;
    bool m_skipRequested;

    public bool IsPlaying => m_isPlaying;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (m_cutsceneRoot != null)
            m_cutsceneRoot.SetActive(false);
    }

    void Update()
    {
        if (!m_isPlaying || !m_allowSkip) return;
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Space))
            m_skipRequested = true;
    }

    public void PlayCutscene(VideoClip clip, Action onComplete)
    {
        if (clip == null || m_videoPlayer == null)
        {
            onComplete?.Invoke();
            return;
        }
        StartCoroutine(PlayRoutine(clip, onComplete));
    }

    IEnumerator PlayRoutine(VideoClip clip, Action onComplete)
    {
        m_isPlaying = true;
        m_skipRequested = false;

        if (m_cutsceneRoot != null)
            m_cutsceneRoot.SetActive(true);

        m_videoPlayer.Stop();
        m_videoPlayer.clip = clip;
        m_videoPlayer.Prepare();

        while (!m_videoPlayer.isPrepared && !m_skipRequested)
            yield return null;

        m_videoPlayer.Play();

        while (m_videoPlayer.isPlaying && !m_skipRequested)
            yield return null;

        m_videoPlayer.Stop();

        if (m_cutsceneRoot != null)
            m_cutsceneRoot.SetActive(false);

        m_isPlaying = false;
        onComplete?.Invoke();
    }
}