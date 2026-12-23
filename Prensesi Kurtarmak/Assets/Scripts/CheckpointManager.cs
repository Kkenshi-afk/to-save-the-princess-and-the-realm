using System.Collections;
using System.Reflection;
using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance { get; private set; }

    Vector3 m_activeSpawnPos;
    AudioClip m_activeZoneMusic;
    bool m_hasCheckpoint;
    bool m_isRespawning;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetCheckpoint(Vector3 pos, AudioClip zoneMusic = null)
    {
        m_activeSpawnPos = pos;
        if (zoneMusic != null)
            m_activeZoneMusic = zoneMusic;
        m_hasCheckpoint = true;
    }

    public bool TryRespawn(Transform player, Health playerHealth, Rigidbody2D rb = null, float delay = 1.2f)
    {
        if (!m_hasCheckpoint) { Debug.LogWarning("[Respawn] Checkpoint yok!"); return false; }
        if (player == null) { Debug.LogWarning("[Respawn] Player null!"); return false; }
        if (m_isRespawning) { Debug.LogWarning("[Respawn] Zaten respawn suruyor!"); return false; }

        if (!m_hasCheckpoint || player == null || m_isRespawning) return false;
        StartCoroutine(RespawnRoutine(player, playerHealth, rb, delay));
        return true;
    }

    IEnumerator RespawnRoutine(Transform player, Health playerHealth, Rigidbody2D rb, float delay)
    {
        m_isRespawning = true;

        if (delay > 0f)
            yield return new WaitForSeconds(delay);

        if (player == null)
        {
            m_isRespawning = false;
            yield break;
        }

        if (rb == null)
            rb = player.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.simulated = true;
        }

        player.position = m_activeSpawnPos;

        if (m_activeZoneMusic != null && MusicManager.Instance != null)
            MusicManager.Instance.PlayZoneMusic(m_activeZoneMusic);

        if (playerHealth == null)
            playerHealth = player.GetComponent<Health>() ?? player.GetComponentInChildren<Health>();

        RestoreFullHealth(playerHealth);

        // Oyuncu scriptinde ekstra sıfırlama (isDead, animator, UI) varsa çalışır
        player.SendMessage("ReviveAtCheckpoint", SendMessageOptions.DontRequireReceiver);

        m_isRespawning = false;
    }

    void RestoreFullHealth(Health health)
    {
        if (health == null) return;

        var type = health.GetType();

        // Yaygın full-HP metot adlarını sırayla dene
        string[] methodNames = { "ReviveAtCheckpoint", "Revive", "ResetHealth", "RestoreFullHealth", "HealToFull", "FullHeal" };
        foreach (string methodName in methodNames)
        {
            MethodInfo method = type.GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (method != null && method.GetParameters().Length == 0)
            {
                method.Invoke(health, null);
                return;
            }
        }

        // Metot yoksa yaygın max/current alan veya property isimlerini eşitle
        object maxVal = GetMemberValue(type, health, "maxHealth", "MaxHealth", "m_maxHealth");
        if (maxVal != null)
        {
            SetMemberValue(type, health, maxVal, "currentHealth", "CurrentHealth", "health", "Health", "m_currentHealth");
        }
    }

    object GetMemberValue(System.Type type, object target, params string[] names)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        foreach (string name in names)
        {
            FieldInfo field = type.GetField(name, flags);
            if (field != null) return field.GetValue(target);

            PropertyInfo prop = type.GetProperty(name, flags);
            if (prop != null && prop.CanRead) return prop.GetValue(target);
        }
        return null;
    }

    void SetMemberValue(System.Type type, object target, object value, params string[] names)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        foreach (string name in names)
        {
            FieldInfo field = type.GetField(name, flags);
            if (field != null && field.FieldType == value.GetType())
            {
                field.SetValue(target, value);
                return;
            }

            PropertyInfo prop = type.GetProperty(name, flags);
            if (prop != null && prop.CanWrite && prop.PropertyType == value.GetType())
            {
                prop.SetValue(target, value);
                return;
            }
        }
    }
}