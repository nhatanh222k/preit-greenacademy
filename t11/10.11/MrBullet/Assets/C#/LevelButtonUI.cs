using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelButtonUI : MonoBehaviour
{
    [Header("Cấu hình màn chơi")]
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
        // Lấy số sao đã lưu của màn này (mặc định là 0 nếu chưa chơi)
        // Key lưu trữ sẽ có dạng: "Level_1_Stars", "Level_2_Stars"...
        int savedStars = PlayerPrefs.GetInt("Level_" + levelIndex + "_Stars", 0);

        // Duyệt qua từng ngôi sao để đổi ảnh
        for (int i = 0; i < starImages.Length; i++)
        {
            if (i < savedStars)
            {
                // Nếu số thứ tự ngôi sao nhỏ hơn số sao đạt được -> Đổi thành sao sáng
                starImages[i].sprite = starOnSprite;
            }
            else
            {
                // Ngược lại giữ nguyên sao tối
                starImages[i].sprite = starOffSprite;
            }
        }
    }
}
