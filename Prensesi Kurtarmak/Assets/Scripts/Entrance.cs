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

        // Karakter kontrolünü kilitle
        HeroKnight hero = player.GetComponent<HeroKnight>();
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        Animator anim = player.GetComponent<Animator>();
        hero.enabled = false;
        rb.linearVelocity = Vector2.zero;
        anim.SetInteger("AnimState", 0);

        // Ekran kararýr
        yield return ScreenFader.Instance.FadeOut();

        // Arka planý ve konumu deðiþtir
        m_oldBackground.SetActive(false);
        m_newBackground.SetActive(true);
        player.transform.position = m_spawnPoint.position;

        if (m_oldMusic != null) m_oldMusic.Stop();
        if (m_newMusic != null) m_newMusic.Play();

        yield return new WaitForSeconds(0.3f);

        // Ekran açýlýr, kontrol geri gelir
        yield return ScreenFader.Instance.FadeIn();
        hero.enabled = true;
        m_busy = false;
    }
}