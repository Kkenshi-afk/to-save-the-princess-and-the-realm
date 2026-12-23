using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ScrollReaderUI : MonoBehaviour
{
    public static ScrollReaderUI Instance { get; private set; }

    [Header("Scroll Reader UI")]
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text subtitleText;
    [SerializeField] private TMP_Text bodyText;
    [SerializeField] private Image sealImage;
    [SerializeField] private Button closeButton;

    [Header("Kapanış Ekranı (Final)")]
    [SerializeField] private string finalScrollId = "sin_07_pride";
    [SerializeField] private GameObject endingPanel;
    [SerializeField] private Image endingBackdropImage;
    [SerializeField] private TMP_Text finalSentenceText;
    [SerializeField] private GameObject endingActionsRoot;
    [SerializeField][TextArea] private string finalSentence = "Şafak sökmedi; yalnızca kimin neye dönüştüğü açığa çıktı.";
    [SerializeField] private float spaceUnlockDelay = 0.25f;

    private bool isFinalScrollOpen;
    private bool isEndingActive;
    private bool actionsShown;
    private float endingOpenedUnscaledTime;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (panelRoot == null)
            panelRoot = gameObject;

        // panelRoot scriptin kendi objesiyse Awake'te kapatma; sadece çocuk/panel objesiyse kapat
        if (panelRoot != gameObject)
            panelRoot.SetActive(false);

        if (endingPanel != null && endingPanel != panelRoot)
            endingPanel.SetActive(false);

        if (endingActionsRoot != null)
            endingActionsRoot.SetActive(false);

        if (closeButton != null)
        {
            closeButton.onClick.RemoveListener(Close);
            closeButton.onClick.AddListener(Close);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;

        if (closeButton != null)
            closeButton.onClick.RemoveListener(Close);
    }

    private void Update()
    {
        if (!isEndingActive || actionsShown)
            return;

        if (Time.unscaledTime - endingOpenedUnscaledTime < spaceUnlockDelay)
            return;

        bool spacePressed = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        if (spacePressed)
        {
            actionsShown = true;
            if (endingActionsRoot != null)
                endingActionsRoot.SetActive(true);
        }
    }

    public void Open(LoreScrollData data)
    {
        if (data == null) return;

        if (panelRoot == null)
            panelRoot = gameObject;

        isEndingActive = false;
        actionsShown = false;
        if (endingActionsRoot != null)
            endingActionsRoot.SetActive(false);

        isFinalScrollOpen = !string.IsNullOrEmpty(finalScrollId) && data.scrollId == finalScrollId;

        if (titleText != null) titleText.text = data.title;
        if (subtitleText != null) subtitleText.text = data.subtitle;
        if (bodyText != null) bodyText.text = data.loreText;

        if (sealImage != null)
        {
            sealImage.sprite = data.portraitOrSeal;
            sealImage.gameObject.SetActive(data.portraitOrSeal != null);
        }

        panelRoot.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Close()
    {
        Debug.Log($"[ScrollReaderUI] Close calisti | isFinalScrollOpen={isFinalScrollOpen} | panelRoot={panelRoot?.name}");

        if (panelRoot != null)
            panelRoot.SetActive(false);

        if (isFinalScrollOpen && endingPanel != null && endingPanel != panelRoot)
        {
            isFinalScrollOpen = false;
            isEndingActive = true;
            actionsShown = false;
            endingOpenedUnscaledTime = Time.unscaledTime;

            if (endingBackdropImage != null)
            {
                Color c = endingBackdropImage.color;
                c.a = 1f;
                endingBackdropImage.color = c;
            }

            if (finalSentenceText != null)
                finalSentenceText.text = finalSentence;

            if (endingActionsRoot != null)
                endingActionsRoot.SetActive(false);

            endingPanel.SetActive(true);
            Time.timeScale = 0f;
            return;
        }

        isFinalScrollOpen = false;
        Time.timeScale = 1f;
    }
}