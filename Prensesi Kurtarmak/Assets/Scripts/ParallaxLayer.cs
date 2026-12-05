using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    [SerializeField] Transform m_cameraTransform;
    [Range(0f, 1f)]
    [SerializeField] float m_parallaxEffect = 0.3f; // 0: Zemine tamamen sabit, 1: Kamerayla birlikte gider

    Vector3 m_lastCamPos;

    void Start()
    {
        if (m_cameraTransform == null)
            m_cameraTransform = Camera.main.transform;

        m_lastCamPos = m_cameraTransform.position;
    }

    void LateUpdate()
    {
        Vector3 delta = m_cameraTransform.position - m_lastCamPos;
        transform.position += new Vector3(delta.x * m_parallaxEffect, delta.y * m_parallaxEffect, 0f);
        m_lastCamPos = m_cameraTransform.position;
    }
}