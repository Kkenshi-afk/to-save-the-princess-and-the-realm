using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] Transform m_target;      // takip edilecek karakter
    [SerializeField] float m_smooth = 6f;       // yatay takip yumuþaklýðý
    [SerializeField] bool m_lockFixedYOnStart = true;

    public float fixedY = 0f;                 // kameranýn sabit Y yüksekliði
    public float minX = -1000f;               // sahnenin sol sýnýrý
    public float maxX = 1000f;                // sahnenin sað sýnýrý

    void Start()
    {
        if (m_lockFixedYOnStart)
            fixedY = transform.position.y;
    }

    void LateUpdate()
    {
        if (m_target == null) return;

        float x = Mathf.Clamp(m_target.position.x, minX, maxX);
        Vector3 goal = new Vector3(x, fixedY, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, goal, m_smooth * Time.deltaTime);
    }

    // Iþýnlanmada sýnýr ve istenirse yeni sabit Y yüksekliðini anýnda uygulamak için
    public void Snap(float newMinX, float newMaxX, float newY)
    {
        minX = newMinX;
        maxX = newMaxX;
        fixedY = newY;

        float x = m_target != null ? Mathf.Clamp(m_target.position.x, minX, maxX) : transform.position.x;
        transform.position = new Vector3(x, fixedY, transform.position.z);
    }

    // Sadece yatayda hedefe anýnda otururken mevcut sabit Y yüksekliðini korumak için
    public void SnapHorizontalOnly()
    {
        float x = m_target != null ? Mathf.Clamp(m_target.position.x, minX, maxX) : transform.position.x;
        transform.position = new Vector3(x, fixedY, transform.position.z);
    }
}