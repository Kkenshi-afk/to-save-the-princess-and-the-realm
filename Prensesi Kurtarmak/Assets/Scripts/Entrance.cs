using UnityEngine;
using System.Collections;

public class LevelTransition : MonoBehaviour
{
    [Header("Bölge ve Konum")]
    [SerializeField] GameObject m_oldBackground;   // orman
    [SerializeField] GameObject m_newBackground;   // maðara / oburluk koridoru
    [SerializeField] Transform m_spawnPoint;       // karakterin çýkacaðý nokta (Background dýþýnda olmalý)

    [Header("Ses (Opsiyonel)")]
    [SerializeField] AudioSource m_oldMusic;
    [SerializeField] AudioSource m_newMusic;

    [Header("Geçiþ Ayarlarý")]
    [SerializeField] float m_blackScreenHold = 0.3f;

    bool m_busy = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (m_busy || !other.CompareTag("Player")) return;
        StartCoroutine(Transition(other.gameObject));
    }

    IEnumerator Transition(GameObject player)
    {
        m_busy = true;

        HeroKnight2 hero = player.GetComponent<HeroKnight2>();
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        Animator anim = player.GetComponent<Animator>();

        // 1. Oyuncuyu kilitle ve fiziði durdur
        if (hero != null) hero.enabled = false;
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
        if (anim != null) anim.SetInteger("AnimState", 0);

        // 2. Ekran kararýr
        if (ScreenFader.Instance != null)
            yield return ScreenFader.Instance.FadeOut();

        // 3. Arka planlarý deðiþtir
        if (m_oldBackground != null) m_oldBackground.SetActive(false);
        if (m_newBackground != null) m_newBackground.SetActive(true);

        // 4. Karakteri tam m_spawnPoint konumuna taþý
        if (m_spawnPoint != null)
        {
            // SpawnPoint'in Parallax objesinin altýnda kalmadýðýndan emin ol
            Vector3 targetPos = m_spawnPoint.position;
            player.transform.position = targetPos;

            if (rb != null)
            {
                rb.position = targetPos;
                rb.linearVelocity = Vector2.zero;
            }

            Debug.Log($"[LevelTransition] Spawn hedefi: {targetPos} | Gerçekleþen konum: {player.transform.position}");
        }

        // 5. Müzik geçiþi
        if (m_oldMusic != null) m_oldMusic.Stop();
        if (m_newMusic != null) m_newMusic.Play();

        if (m_blackScreenHold > 0f)
            yield return new WaitForSeconds(m_blackScreenHold);

        // 6. Ekran açýlýr ve kontrol geri gelir
        if (ScreenFader.Instance != null)
            yield return ScreenFader.Instance.FadeIn();

        // Tekrar tam spawn noktasýnda olduðundan emin olup kontrolü ver
        if (m_spawnPoint != null)
            player.transform.position = m_spawnPoint.position;

        if (hero != null) hero.enabled = true;
        m_busy = false;
    }
}