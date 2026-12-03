using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class BossHealthBarUI : MonoBehaviour
{
    [Header("Bağlantılar")]
    [SerializeField] Health m_bossHealth;       // Sahnedeki Boss_HeavyBandit objesi
    [SerializeField] Image m_fillImage;         // BossHealthBar_Fill objesi
    [SerializeField] GameObject m_barContainer; // Gizlenip açılacak ana çerçeve (HeavyBandit_Health)

    [Header("Görünürlük Mesafeleri")]
    [SerializeField] float m_showDistance = 10f; // Oyuncu Boss'a bu mesafeye girince bar açılır
    [SerializeField] float m_hideDistance = 10f; // Oyuncu Boss'tan bu mesafeden fazla uzaklaşırsa bar gizlenir

    Transform m_player;
    bool m_isBossDead = false;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) m_player = p.transform;

        if (m_barContainer != null)
            m_barContainer.SetActive(false);

        if (m_bossHealth != null)
        {
            m_bossHealth.Changed += OnHealthChanged;
            m_bossHealth.Died += OnBossDied;
            UpdateFill(m_bossHealth.Current, m_bossHealth.Max);
        }
    }

    void Update()
    {
        if (m_isBossDead || m_barContainer == null || m_player == null)
            return;

        // Boss objesi sahneden silindiyse (Destroy) barı kapat
        if (m_bossHealth == null)
        {
            m_barContainer.SetActive(false);
            return;
        }

        float distance = Vector2.Distance(m_player.position, m_bossHealth.transform.position);

        // Oyuncu menzile girdiyse göster, uzaklaştıysa veya başka alana geçtiyse gizle
        if (!m_barContainer.activeSelf && distance <= m_showDistance)
        {
            m_barContainer.SetActive(true);
        }
        else if (m_barContainer.activeSelf && distance > m_hideDistance)
        {
            m_barContainer.SetActive(false);
        }
    }

    void OnHealthChanged(int current, int max)
    {
        if (!m_isBossDead && m_barContainer != null && !m_barContainer.activeSelf)
            m_barContainer.SetActive(true);

        UpdateFill(current, max);
    }

    void UpdateFill(int current, int max)
    {
        if (m_fillImage != null && max > 0)
            m_fillImage.fillAmount = (float)current / max;
    }

    void OnBossDied()
    {
        m_isBossDead = true;
        UpdateFill(0, 1);
        StartCoroutine(HideAfterDelay(2f));
    }

    IEnumerator HideAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (m_barContainer != null)
            m_barContainer.SetActive(false);
    }

    void OnDestroy()
    {
        if (m_bossHealth != null)
        {
            m_bossHealth.Changed -= OnHealthChanged;
            m_bossHealth.Died -= OnBossDied;
        }
    }
}