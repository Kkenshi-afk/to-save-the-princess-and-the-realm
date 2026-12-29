using System;

using UnityEngine;



public enum EndingPath

{

    Dawn,

    Pride

}



public class PrideMeter : MonoBehaviour

{

    public static PrideMeter Instance { get; private set; }



    private const string PrideXpKey = "safaga_pride_xp";

    private const string PrideLevelKey = "safaga_pride_level";



    [Header("XP & Level Ayarları")]

    [SerializeField] private float currentXp = 0f;

    [SerializeField] private float xpPerLevel = 200f;

    [SerializeField] private int currentLevel = 0;



    [Header("Final Eşiği (0-100)")]

    [SerializeField] private float maxReferenceXp = 1600f;

    [Range(0f, 100f)]

    [SerializeField] private float prideEndingThresholdPercent = 80f;



    public float CurrentXp => currentXp;

    public int CurrentLevel => currentLevel;

    public float MaxReferenceXp => maxReferenceXp;

    public float PrideThresholdXp => Mathf.Max(0f, maxReferenceXp * (prideEndingThresholdPercent / 100f));



    /// <summary>

    /// Toplam 1600 XP havuzuna göre 0..1 arası dolum (level atlayınca sıfırlanmaz).

    /// </summary>

    public float TotalProgress01 => PridePercent / 100f;



    /// <summary>

    /// Mevcut seviye içindeki ilerleme (0..1). Tam katta barın 0'a düşmemesi korunur.

    /// </summary>

    public float LevelProgress01

    {

        get

        {

            if (xpPerLevel <= 0f) return 0f;



            float mod = currentXp % xpPerLevel;

            if (Mathf.Approximately(mod, 0f) && currentXp > 0f)

                return 1f;



            return Mathf.Clamp01(mod / xpPerLevel);

        }

    }



    public float PridePercent

    {

        get

        {

            if (maxReferenceXp <= 0f) return 0f;

            return Mathf.Clamp((currentXp / maxReferenceXp) * 100f, 0f, 100f);

        }

    }



    public event Action<float, int, float> OnPrideUpdated;



    private void Awake()

    {

        if (Instance != null && Instance != this)

        {

            Destroy(gameObject);

            return;

        }



        Instance = this;

        DontDestroyOnLoad(gameObject);



        LoadFromPrefs();

        Notify();

    }



    private void OnDestroy()

    {

        if (Instance == this)

            Instance = null;

    }



    private void OnValidate()

    {

        currentXp = Mathf.Max(0f, currentXp);

        xpPerLevel = Mathf.Max(1f, xpPerLevel);

        maxReferenceXp = Mathf.Max(1f, maxReferenceXp);

        currentLevel = CalculateLevel(currentXp);

    }



    public void AddPrideXp(float amount)

    {

        if (amount <= 0f) return;



        int previousLevel = currentLevel;

        currentXp = Mathf.Max(0f, currentXp + amount);

        currentLevel = CalculateLevel(currentXp);



        Save();

        Notify();



        if (currentLevel > previousLevel)

            OnLevelUp(currentLevel);

    }



    public void SetPrideXp(float exactXp)

    {

        int previousLevel = currentLevel;

        currentXp = Mathf.Clamp(exactXp, 0f, Mathf.Max(maxReferenceXp, exactXp));

        currentLevel = CalculateLevel(currentXp);



        Save();

        Notify();



        if (currentLevel > previousLevel)

            OnLevelUp(currentLevel);

    }



    public void ResetPride()

    {

        currentXp = 0f;

        currentLevel = 0;



        Save();

        Notify();

    }



    public EndingPath ResolveEndingPath()

    {

        return PridePercent >= prideEndingThresholdPercent ? EndingPath.Pride : EndingPath.Dawn;

    }



    protected virtual void OnLevelUp(int newLevel) { }



    private int CalculateLevel(float xp)

    {

        float step = Mathf.Max(1f, xpPerLevel);

        return Mathf.FloorToInt(xp / step);

    }



    private void LoadFromPrefs()

    {

        currentXp = Mathf.Max(0f, PlayerPrefs.GetFloat(PrideXpKey, 0f));

        int calculatedLevel = CalculateLevel(currentXp);

        int savedLevel = Mathf.Max(0, PlayerPrefs.GetInt(PrideLevelKey, calculatedLevel));

        currentLevel = Mathf.Max(calculatedLevel, savedLevel);

    }



    private void Save()

    {

        PlayerPrefs.SetFloat(PrideXpKey, currentXp);

        PlayerPrefs.SetInt(PrideLevelKey, currentLevel);

        PlayerPrefs.Save();

    }



    private void Notify()

    {

        OnPrideUpdated?.Invoke(currentXp, currentLevel, PridePercent);

    }
}

    