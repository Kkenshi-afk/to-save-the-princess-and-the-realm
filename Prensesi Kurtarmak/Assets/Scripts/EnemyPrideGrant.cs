using UnityEngine;

public class EnemyPrideGrant : MonoBehaviour
{
    public enum EnemyCategory { AutoDetect, Fly, Ground, Boss }

    [SerializeField] private EnemyCategory category = EnemyCategory.AutoDetect;
    [SerializeField] private bool overrideXp = false;
    [SerializeField] private float customXp = 20f;
    [SerializeField] private float flyEnemyXp = 15f;
    [SerializeField] private float groundEnemyXp = 20f;
    [SerializeField] private float bossXp = 30f;

    private bool granted;

    public void GrantPride()
    {
        if (granted) return;
        granted = true;

        float xp = overrideXp ? customXp : category switch
        {
            EnemyCategory.Fly => flyEnemyXp,
            EnemyCategory.Boss => bossXp,
            _ => groundEnemyXp
        };

        PrideMeter.Instance?.AddPrideXp(xp);
    }
}