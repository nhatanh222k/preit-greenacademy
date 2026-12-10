using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuCurrencyUI : MonoBehaviour
{
    [Header("Text hiển thị tổng tiền")]
    [SerializeField] private TMP_Text tmpMoneyText;      // Kéo Text (TMP) vào đây nếu dùng TextMeshPro
    [SerializeField] private Text legacyMoneyText;     // Hoặc kéo UI Text thường vào đây

    [Header("Định dạng hiển thị")]
    [SerializeField] private string prefix = "$";      // Ví dụ: "$" -> "$120", hoặc "" -> "120"
    [SerializeField] private string playerPrefsKey = "TotalDollars";

    void OnEnable()
    {
        RefreshMoneyUI();
    }

    void Start()
    {
        RefreshMoneyUI();
    }

    public void RefreshMoneyUI()
    {
        int totalMoney = PlayerPrefs.GetInt(playerPrefsKey, 0);
        string displayValue = $"{prefix}{totalMoney}";

        if (tmpMoneyText != null)
            tmpMoneyText.text = displayValue;

        if (legacyMoneyText != null)
            legacyMoneyText.text = displayValue;
    }
}