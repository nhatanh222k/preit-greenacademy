using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelButtonUI : MonoBehaviour
{
    [Header("Cấu hình màn chơi")]
    [SerializeField] private string modeKey = "Mode1"; // Mode1, Mode2, Mode3
    [SerializeField] private int levelIndex = 1; // Số thứ tự của màn này (VD: Màn 1, Màn 2...)

    [Header("Danh sách hình sao của nút này (Từ trái sang phải)")]
    [SerializeField] private Image[] starImages; // Kéo 3 Image sao vào đây

    [Header("Sprite hình ảnh")]
    [SerializeField] private Sprite starOffSprite; // Ảnh sao tối
    [SerializeField] private Sprite starOnSprite;  // Ảnh sao sáng

    void Start()
    {
        UpdateLevelStars();
    }

    public void UpdateLevelStars()
    {
        // Ưu tiên đọc key theo mode giống PlayerShooting: "Mode1_Level_1_Stars"
        // Nếu chưa có thì dự phòng đọc key cũ: "Level_1_Stars"
        string modeStarKey = $"{modeKey}_Level_{levelIndex}_Stars";
        string legacyStarKey = $"Level_{levelIndex}_Stars";

        int savedStars = PlayerPrefs.HasKey(modeStarKey)
            ? PlayerPrefs.GetInt(modeStarKey, 0)
            : PlayerPrefs.GetInt(legacyStarKey, 0);

        if (starImages == null) return;

        for (int i = 0; i < starImages.Length; i++)
        {
            if (starImages[i] == null) continue;

            if (i < savedStars)
            {
                starImages[i].sprite = starOnSprite;
            }
            else
            {
                starImages[i].sprite = starOffSprite;
            }
        }
    }
}
