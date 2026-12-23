using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("Sahne Ayarları")]
    [SerializeField] private string gameSceneName = "SampleScene";
    [SerializeField] private int gameSceneBuildIndex = 1;

    [Header("Butonlar")]
    [SerializeField] private Button continueButton;

    [Header("Kayıt Anahtarları")]
    [SerializeField] private string hasSaveKey = "HasSaveGame";
    [SerializeField] private string scrollSavePrefix = "ScrollUnlocked_";

    private void Start()
    {
        Time.timeScale = 1f;

        bool hasSave = PlayerPrefs.GetInt(hasSaveKey, 0) == 1;
        if (continueButton != null)
            continueButton.interactable = hasSave;
    }

    public void StartNewGame()
    {
        PlayerPrefs.SetInt(hasSaveKey, 0);

        string[] scrollIds =
        {
            "sin_01_gluttony",
            "sin_02_envy",
            "sin_03_wrath",
            "sin_04_lust",
            "sin_05_sloth",
            "sin_06_pride",
            "sin_07_pride"
        };

        foreach (string id in scrollIds)
            PlayerPrefs.DeleteKey(scrollSavePrefix + id);

        PlayerPrefs.SetInt(hasSaveKey, 1);
        PlayerPrefs.Save();

        LoadGameScene();
    }

    public void ContinueGame()
    {
        if (PlayerPrefs.GetInt(hasSaveKey, 0) != 1)
            return;

        Time.timeScale = 1f;
        LoadGameScene();
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void LoadGameScene()
    {
        if (!string.IsNullOrEmpty(gameSceneName) && Application.CanStreamedLevelBeLoaded(gameSceneName))
            SceneManager.LoadScene(gameSceneName);
        else
            SceneManager.LoadScene(gameSceneBuildIndex);
    }
}