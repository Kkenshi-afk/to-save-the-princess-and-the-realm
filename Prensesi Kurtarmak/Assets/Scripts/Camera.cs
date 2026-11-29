using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] Transform m_target;      // karakter
    [SerializeField] float m_smooth = 6f;
    public float fixedY = 0f;                 // kameranýn sabit yüksekliði
    public float minX = -1000f;               // sahnenin sol sýnýrý
    public float maxX = 1000f;                // sahnenin sað sýnýrý

    void LateUpdate()
    {
        float x = Mathf.Clamp(m_target.position.x, minX, maxX);
        Vector3 goal = new Vector3(x, fixedY, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, goal, m_smooth * Time.deltaTime);
    }

    // Iþýnlanmada kamerayý anýnda taþýmak için
    public void Snap(float newMinX, float newMaxX, float newY)
    {
        minX = newMinX; maxX = newMaxX; fixedY = newY;
        float x = Mathf.Clamp(m_target.position.x, minX, maxX);
        transform.position = new Vector3(x, fixedY, transform.position.z);
    }
}