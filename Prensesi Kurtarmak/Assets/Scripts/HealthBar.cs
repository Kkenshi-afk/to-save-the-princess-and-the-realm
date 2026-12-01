using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBar : MonoBehaviour
{
    [SerializeField] Health m_target;          // boşsa kendi/parent Health, yoksa Player aranır
    [SerializeField] Image m_fillImage;        // ekran paneli için
    [SerializeField] Transform m_fillPivot;    // düşman barı için (X ölçeği değişir)
    [SerializeField] TMP_Text m_text;          // opsiyonel "100/100"
    [SerializeField] GameObject m_root;        // düşman barını gizlemek için (opsiyonel)
    [SerializeField] bool m_hideWhenFull = false;

    void Start()
    {
        if (m_target == null) m_target = GetComponentInParent<Health>();
        if (m_target == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) m_target = p.GetComponent<Health>();
        }
        if (m_target == null) { enabled = false; return; }

        m_target.Changed += Refresh;
        m_target.Died += () => { if (m_root != null && m_fillPivot != null) m_root.SetActive(false); };
        Refresh(m_target.Current, m_target.Max);
    }

    void OnDestroy() { if (m_target != null) m_target.Changed -= Refresh; }

    void Refresh(int current, int max)
    {
        float ratio = (float)current / max;
        if (m_fillImage != null) m_fillImage.fillAmount = ratio;
        if (m_fillPivot != null)
            m_fillPivot.localScale = new Vector3(ratio, m_fillPivot.localScale.y, 1f);
        if (m_text != null) m_text.text = current + "/" + max;
        if (m_root != null && m_hideWhenFull) m_root.SetActive(current < max);
    }
}
