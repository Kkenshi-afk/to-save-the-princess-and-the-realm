using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ScrollPickup : MonoBehaviour
{
    [SerializeField] LoreScrollData scrollData;
    [SerializeField] bool autoOpenOnPickup = true;

    bool m_collected;

    public void Initialize(LoreScrollData data)
    {
        scrollData = data;
    }

    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (m_collected || scrollData == null) return;
        if (!other.CompareTag("Player")) return;

        m_collected = true;
        ScrollJournalManager.Instance?.UnlockScroll(scrollData, autoOpenOnPickup);
        Destroy(gameObject);
    }
}