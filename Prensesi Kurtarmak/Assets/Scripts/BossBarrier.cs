using UnityEngine;

public class BossBarrier : MonoBehaviour
{
    [SerializeField] Health m_bossHealth; // Geçiþi kilitleyen Boss'un Health bileþeni

    void Start()
    {
        if (m_bossHealth != null)
            m_bossHealth.Died += UnlockPath;
    }

    void UnlockPath()
    {
        // Boss öldüðünde bariyeri ve varsa kapý görselini kapat
        gameObject.SetActive(false);
    }

    void OnDestroy()
    {
        if (m_bossHealth != null)
            m_bossHealth.Died -= UnlockPath;
    }
}