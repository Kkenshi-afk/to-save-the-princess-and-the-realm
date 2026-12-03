using UnityEngine;
using UnityEngine.Video;
using UnityEngine.InputSystem;
using System.Collections;

public class IntroCinematicController : MonoBehaviour
{
    [Header("Video Bileşenleri")]
    [SerializeField] VideoPlayer m_videoPlayer;
    [SerializeField] GameObject m_videoUI;
    [SerializeField] HeroKnight2 m_playerScript;

    [Header("Atlama (Skip) Ayarı")]
    [SerializeField] bool m_allowSkip = true;

    bool m_isFinished = false;

    IEnumerator Start()
    {
        if (m_videoPlayer == null || m_videoUI == null)
        {
            EndCinematic();
            yield break;
        }

        // Önce oyun objelerinin Start() kurulumları (Can barı, karakter vb.) tamamlansın
        yield return null;

        // Arkadaki tüm oyunu (düşmanlar, fizik, zaman) tamamen dondur
        Time.timeScale = 0f;

        if (m_playerScript != null)
            m_playerScript.enabled = false;

        m_videoUI.SetActive(true);
        m_videoPlayer.loopPointReached += OnVideoFinished;
        m_videoPlayer.Play();
    }

    void Update()
    {
        if (m_isFinished || !m_allowSkip) return;

        // Time.timeScale = 0 iken bile tuş basımlarını yakalar
        Keyboard kb = Keyboard.current;
        if (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame))
        {
            EndCinematic();
        }
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        EndCinematic();
    }

    void EndCinematic()
    {
        if (m_isFinished) return;
        m_isFinished = true;

        if (m_videoPlayer != null)
        {
            m_videoPlayer.loopPointReached -= OnVideoFinished;
            m_videoPlayer.Stop();
        }

        if (m_videoUI != null)
            m_videoUI.SetActive(false);

        // Oyun zamanını ve şövalye kontrolünü tekrar başlat
        Time.timeScale = 1f;

        if (m_playerScript != null)
        {
            m_playerScript.enabled = true;
            Rigidbody2D rb = m_playerScript.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.bodyType = RigidbodyType2D.Dynamic;
                rb.WakeUp();
            }
        }
    }
}