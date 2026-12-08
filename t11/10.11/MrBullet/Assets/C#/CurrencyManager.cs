using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance;

    private const string TOTAL_MONEY_KEY = "TotalDollars";
    private const int DOLLARS_PER_STAR = 10;
    private const int MAX_DOLLARS_PER_LEVEL = 30;

    public event Action<int> OnMoneyChanged;

    public int CurrentMoney { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            CurrentMoney = PlayerPrefs.GetInt(TOTAL_MONEY_KEY, 0);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        OnMoneyChanged?.Invoke(CurrentMoney);
    }

    /// <summary>
    /// Dùng chung cho PlayerShooting, HPlayerShooting, GPlayerShooting khi thắng màn.
    /// Trả về số tiền thực nhận thêm trong lần thắng này.
    /// </summary>
    public int CompleteLevelWin(string modeKey, int levelIndex, int earnedStars)
    {
        earnedStars = Mathf.Clamp(earnedStars, 0, 3);

        string bestStarKey = $"{modeKey}_Level_{levelIndex}_BestStars";
        int previousBestStars = PlayerPrefs.GetInt(bestStarKey, 0);

        int deltaMoney = 0;
        if (earnedStars > previousBestStars)
        {
            int previousReward = Mathf.Min(previousBestStars * DOLLARS_PER_STAR, MAX_DOLLARS_PER_LEVEL);
            int newReward = Mathf.Min(earnedStars * DOLLARS_PER_STAR, MAX_DOLLARS_PER_LEVEL);
            deltaMoney = Mathf.Max(0, newReward - previousReward);

            PlayerPrefs.SetInt(bestStarKey, earnedStars);
            CurrentMoney += deltaMoney;
            PlayerPrefs.SetInt(TOTAL_MONEY_KEY, CurrentMoney);
        }

        // Lưu màn tiếp theo cho riêng mode hiện tại
        int nextLevel = levelIndex + 1;
        string nextLevelKey = $"{modeKey}_NextLevelIndex";
        if (nextLevel > PlayerPrefs.GetInt(nextLevelKey, 1))
        {
            PlayerPrefs.SetInt(nextLevelKey, nextLevel);
        }

        PlayerPrefs.Save();
        OnMoneyChanged?.Invoke(CurrentMoney);
        return deltaMoney;
    }

    public bool SpendMoney(int amount)
    {
        if (amount <= 0) return true;
        if (CurrentMoney < amount) return false;

        CurrentMoney -= amount;
        PlayerPrefs.SetInt(TOTAL_MONEY_KEY, CurrentMoney);
        PlayerPrefs.Save();

        OnMoneyChanged?.Invoke(CurrentMoney);
        return true;
    }
}
