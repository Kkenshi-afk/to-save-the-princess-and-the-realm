using UnityEngine;
using System.Collections;

public class ZonePortal : MonoBehaviour
{
    [Header("Hedef Konum")]
    [SerializeField] Transform m_destinationPoint;

    [Header("Bölge Görselleri (Opsiyonel)")]
    [SerializeField] GameObject m_zoneToClose;
    [SerializeField] GameObject m_zoneToOpen;

    [Header("Ses ve Süre (Opsiyonel)")]
    [SerializeField] AudioSource m_musicToStop;
    [SerializeField] AudioSource m_musicToPlay;
    [SerializeField] float m_blackHoldTime = 0.25f;

    [Header("Hata Ayýklama")]
    [SerializeField] bool m_enableDebugLogs = true;

    static bool s_isTransitioning = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (s_isTransitioning || !other.CompareTag("Player")) return;

        if (m_destinationPoint == null)
        {
            Debug.LogWarning($"[ZonePortal] '{gameObject.name}' üzerinde Destination Point atanmamýþ!");
            return;
        }

        StartCoroutine(TeleportRoutine(other.gameObject));
    }

    IEnumerator TeleportRoutine(GameObject player)
    {
        s_isTransitioning = true;

        HeroKnight2 hero = player.GetComponent<HeroKnight2>();
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        Animator anim = player.GetComponent<Animator>();

        bool prevGravityScaleSet = false;
        float prevGravityScale = 1f;

        if (hero != null) hero.enabled = false;
        if (rb != null)
        {
            prevGravityScale = rb.gravityScale;
            prevGravityScaleSet = true;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.gravityScale = 0f;
            rb.simulated = false;
        }
        if (anim != null) anim.SetInteger("AnimState", 0);

        if (ScreenFader.Instance != null)
            yield return ScreenFader.Instance.FadeOut();

        if (m_zoneToClose != null) m_zoneToClose.SetActive(false);
        if (m_zoneToOpen != null) m_zoneToOpen.SetActive(true);

        Vector3 exactPos = new Vector3(m_destinationPoint.position.x, m_destinationPoint.position.y, 0f);
        ApplyPosition(player, rb, exactPos);

        if (m_enableDebugLogs)
        {
            Debug.Log($"[Portal] DestinationPoint World Pos: {m_destinationPoint.position}");
            Debug.Log($"[Portal] Player Pos Atanan: {player.transform.position}");
        }

        if (m_musicToStop != null) m_musicToStop.Stop();
        if (m_musicToPlay != null) m_musicToPlay.Play();

        if (m_blackHoldTime > 0f)
            yield return new WaitForSeconds(m_blackHoldTime);

        // Bekleme süresinde olasý dýþ müdahalelere karþý hedef konumu tazele
        ApplyPosition(player, rb, exactPos);

        if (ScreenFader.Instance != null)
            yield return ScreenFader.Instance.FadeIn();

        // FadeIn bittikten sonra da konumun deðiþmediðini doðrula ve gerekirse sabitle
        if (m_enableDebugLogs)
            Debug.Log($"[Portal] FadeIn Sonrasý Player Pos: {player.transform.position}");

        ApplyPosition(player, rb, exactPos);

        if (rb != null)
        {
            if (prevGravityScaleSet) rb.gravityScale = prevGravityScale;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.simulated = true;
        }

        if (hero != null) hero.enabled = true;
        s_isTransitioning = false;
    }

    void ApplyPosition(GameObject player, Rigidbody2D rb, Vector3 targetPos)
    {
        player.transform.position = targetPos;
        if (rb != null)
        {
            rb.position = targetPos;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }

    void OnDrawGizmos()
    {
        BoxCollider2D box = GetComponent<BoxCollider2D>();
        if (box != null)
        {
            Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.35f);
            Gizmos.DrawCube(transform.position + (Vector3)box.offset, box.size);
        }

        if (m_destinationPoint != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(m_destinationPoint.position, 0.35f);
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, m_destinationPoint.position);
        }
    }
}