using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Checkpoint : MonoBehaviour
{
    [Header("Spawn & Music")]
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private AudioClip zoneMusic;
    [SerializeField] private float musicVolume = -1f;

    [Header("Visual Feedback (Optional)")]
    [SerializeField] private SpriteRenderer indicatorRenderer;
    [SerializeField] private Color activeColor = new Color(1f, 0.72f, 0.25f, 1f);

    [Header("Behavior")]
    [SerializeField] private bool activateOnce = true;

    private bool isActivated;

    private void Reset()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
            col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activateOnce && isActivated) return;
        if (!other.CompareTag("Player")) return;

        isActivated = true;

        Vector3 targetPos = spawnPoint != null ? spawnPoint.position : transform.position;

        if (CheckpointManager.Instance != null)
            CheckpointManager.Instance.SetCheckpoint(targetPos, zoneMusic);

        if (zoneMusic != null && MusicManager.Instance != null)
            MusicManager.Instance.PlayZoneMusic(zoneMusic, musicVolume);

        if (indicatorRenderer != null)
            indicatorRenderer.color = activeColor;
    }
}