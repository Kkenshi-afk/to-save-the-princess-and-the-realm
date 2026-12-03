using UnityEngine;
using System.Collections;

public class LevelTransition : MonoBehaviour
{
    [SerializeField] GameObject m_oldBackground;   // orman
    [SerializeField] GameObject m_newBackground;   // maðara
    [SerializeField] Transform m_spawnPoint;       // maðarada karakterin çýkacaðý yer
    [SerializeField] AudioSource m_oldMusic;       // opsiyonel
    [SerializeField] AudioSource m_newMusic;       // opsiyonel

    bool m_busy = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (m_busy || !other.CompareTag("Player")) return;
        StartCoroutine(Transition(other.gameObject));
    }

    IEnumerator Transition(GameObject player)
    {
        m_busy = true;

        // Karakter kontrolünü kilitle (HeroKnight2 olarak güncellendi)
        HeroKnight2 hero = player.GetComponent<HeroKnight2>();
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        Animator anim = player.GetComponent<Animator>();

        if (hero != null) hero.enabled = false;
        if (rb != null) rb.linearVelocity = Vector2.zero;
        if (anim != null) anim.SetInteger("AnimState", 0);

        // Ekran kararýr
        if (ScreenFader.Instance != null)
            yield return ScreenFader.Instance.FadeOut();

        // Arka planý ve konumu deðiþtir
        if (m_oldBackground != null) m_oldBackground.SetActive(false);
        if (m_newBackground != null) m_newBackground.SetActive(true);
        if (m_spawnPoint != null) player.transform.position = m_spawnPoint.position;

        if (m_oldMusic != null) m_oldMusic.Stop();
        if (m_newMusic != null) m_newMusic.Play();

        yield return new WaitForSeconds(0.3f);

        // Ekran açýlýr, kontrol geri gelir
        if (ScreenFader.Instance != null)
            yield return ScreenFader.Instance.FadeIn();

        if (hero != null) hero.enabled = true;
        m_busy = false;
    }
}