using System.Collections.Generic;
using UnityEngine;

public class ScrollJournalManager : MonoBehaviour
{
    public static ScrollJournalManager Instance { get; private set; }

    [SerializeField] List<LoreScrollData> allScrolls = new List<LoreScrollData>();
    [SerializeField] ScrollReaderUI readerUI;

    readonly HashSet<string> m_unlockedIds = new HashSet<string>();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadUnlocked();
    }

    void LoadUnlocked()
    {
        m_unlockedIds.Clear();
        foreach (var scroll in allScrolls)
        {
            if (scroll == null || string.IsNullOrEmpty(scroll.scrollId)) continue;
            if (PlayerPrefs.GetInt("SCROLL_" + scroll.scrollId, 0) == 1)
                m_unlockedIds.Add(scroll.scrollId);
        }
    }

    ScrollReaderUI ResolveReaderUI()
    {
        if (readerUI != null)
            return readerUI;

        if (ScrollReaderUI.Instance != null)
        {
            readerUI = ScrollReaderUI.Instance;
            return readerUI;
        }

        readerUI = FindFirstObjectByType<ScrollReaderUI>(FindObjectsInactive.Include);
        return readerUI;
    }

    public void UnlockScroll(LoreScrollData data, bool openReader)
    {
        if (data == null || string.IsNullOrEmpty(data.scrollId)) return;

        m_unlockedIds.Add(data.scrollId);
        PlayerPrefs.SetInt("SCROLL_" + data.scrollId, 1);
        PlayerPrefs.Save();

        if (!openReader) return;

        ScrollReaderUI targetUI = ResolveReaderUI();
        if (targetUI != null)
            targetUI.Open(data);
    }

    public bool IsUnlocked(string scrollId) => m_unlockedIds.Contains(scrollId);
    public IReadOnlyList<LoreScrollData> AllScrolls => allScrolls;

    public void OpenScroll(LoreScrollData data)
    {
        if (data == null || !IsUnlocked(data.scrollId)) return;

        ScrollReaderUI targetUI = ResolveReaderUI();
        if (targetUI != null)
            targetUI.Open(data);
    }
}