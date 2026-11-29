using UnityEngine;
using System.Collections;

public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance;
    [SerializeField] CanvasGroup m_group;
    [SerializeField] float m_fadeTime = 0.6f;

    void Awake() { Instance = this; }

    public IEnumerator FadeOut() { yield return Fade(0f, 1f); }
    public IEnumerator FadeIn() { yield return Fade(1f, 0f); }

    IEnumerator Fade(float from, float to)
    {
        float t = 0f;
        while (t < m_fadeTime)
        {
            t += Time.deltaTime;
            m_group.alpha = Mathf.Lerp(from, to, t / m_fadeTime);
            yield return null;
        }
        m_group.alpha = to;
    }
}