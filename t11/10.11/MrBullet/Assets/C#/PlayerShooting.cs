using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerShooting : MonoBehaviour
{
    [Header("Shooting Settings")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Vector3 bulletOffset = new Vector3(0f, 0f, 0f);
    [SerializeField] private float extraDelayAfterBulletDisappears = 0.5f; // Chờ thêm cho nổ / ragdoll / va chạm nối tiếp

    [Header("Ammo & Star Settings")]
    [SerializeField] private int maxGoldenBullets = 3;  // Số lượng đạn vàng (đạt 3 sao)
    [SerializeField] private int maxGreyBullets = 1;    // Số lượng đạn xám dự phòng

    private int totalMaxAmmo;
    private int currentAmmoLeft;
    private int bulletsFired = 0;
    private bool isGameOver = false;                    // Khóa không cho bắn khi game đã kết thúc
    private GameObject lastFiredBullet;                 // Theo dõi viên đạn vừa bắn ra gần nhất

    [Header("UI Bullet Sprites")]
    [SerializeField] private Sprite activeBulletSprite;
    [SerializeField] private Sprite greyBulletSprite;
    [SerializeField] private List<Image> bulletIcons;

    [Header("Panels Kết Quả")]
    [SerializeField] private GameObject panel3Stars;      // Panel 3 sao
    [SerializeField] private GameObject panel2Stars;      // Panel 2 sao
    [SerializeField] private GameObject panel1Star;       // Panel 1 sao
    [SerializeField] private GameObject panel0StarsWin;   // Panel 0 sao (Vẫn THẮNG khi dùng hết sạch đạn)
    [SerializeField] private GameObject losePanel;        // Panel THUA (Hết đạn mà địch chưa chết)

    [Header("Panel Tiền Thưởng Độc Lập")]
    [SerializeField] private GameObject rewardPopupPanel; // Kéo RewardCanvas / RewardPopupPanel trong Scene vào đây
    [SerializeField] private TMP_Text rewardTmpText;      // Kéo RewardAmountText (TMP) vào đây
    [SerializeField] private Text rewardLegacyText;     // Hoặc kéo RewardAmountText (UI Text thường) vào đây
    [SerializeField] private bool hideWhenZero = false; // Bật nếu muốn ẩn panel khi earnedMoney == 0

    [Header("Mode & Level Settings")]
    [SerializeField] private string currentModeKey = "Mode1"; // Mode1, Mode2, Mode3
    [SerializeField] private string scenePrefix = "Stage";    // Stage, G-Stage, H-Stage
    [SerializeField] private int levelIndex = 1;              // Nhập số màn trên Inspector (VD: 1, 2...)

    void Start()
    {
        totalMaxAmmo = maxGoldenBullets + maxGreyBullets;
        currentAmmoLeft = totalMaxAmmo;
        bulletsFired = 0;
        isGameOver = false;
        lastFiredBullet = null;

        HideAllPanels();
        UpdateAmmoUI();
    }

    void Update()
    {
        if (isGameOver) return;

        // Bắn đạn ngay khi thả nút chuột trái
        if (Input.GetMouseButtonUp(0))
        {
            ShootBullet();
        }
    }

    private void ShootBullet()
    {
        if (currentAmmoLeft <= 0)
        {
            Debug.Log("Đã hết sạch đạn! Không thể bắn.");
            return;
        }

        if (bulletPrefab == null)
        {
            Debug.LogWarning("Chưa gán Bullet Prefab!");
            return;
        }

        bulletsFired++;
        currentAmmoLeft--;

        UpdateAmmoUI();

        Camera cam = Camera.main;
        if (cam == null) cam = FindObjectOfType<Camera>();

        if (cam != null)
        {
            Vector3 mousePosition = cam.ScreenToWorldPoint(Input.mousePosition);
            mousePosition.z = 0f;

            Vector3 spawnPosition = transform.TransformPoint(bulletOffset);
            Vector2 direction = (mousePosition - spawnPosition).normalized;

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Quaternion rotation = Quaternion.Euler(new Vector3(0, 0, angle));

            lastFiredBullet = Instantiate(bulletPrefab, spawnPosition, rotation);
        }

        Debug.Log("Số sao hiện tại: " + GetCurrentStars());

        // Nếu bắn hết viên đạn cuối cùng -> Chờ viên đạn cuối biến mất rồi mới kiểm tra thắng/thua
        if (currentAmmoLeft <= 0)
        {
            StartCoroutine(CheckLoseConditionAfterDelay());
        }
    }

    private void UpdateAmmoUI()
    {
        for (int i = 0; i < bulletIcons.Count; i++)
        {
            if (bulletIcons[i] != null)
            {
                if (i < bulletsFired)
                {
                    bulletIcons[i].gameObject.SetActive(false);
                }
                else
                {
                    bulletIcons[i].gameObject.SetActive(true);

                    if (i < maxGoldenBullets)
                    {
                        if (activeBulletSprite != null)
                            bulletIcons[i].sprite = activeBulletSprite;
                    }
                    else
                    {
                        if (greyBulletSprite != null)
                            bulletIcons[i].sprite = greyBulletSprite;
                    }
                }
            }
        }
    }

    public int GetCurrentStars()
    {
        if (bulletsFired <= maxGoldenBullets)
        {
            return 3;
        }
        else if (bulletsFired == maxGoldenBullets + 1)
        {
            return 2;
        }
        else if (bulletsFired < totalMaxAmmo)
        {
            return 1;
        }
        else if (bulletsFired == totalMaxAmmo)
        {
            return 0;
        }

        return 0;
    }

    public void TriggerWin()
    {
        if (isGameOver) return;
        isGameOver = true;

        int earnedStars = GetCurrentStars();
        int earnedMoney = 0;

        if (CurrencyManager.Instance != null)
        {
            earnedMoney = CurrencyManager.Instance.CompleteLevelWin(currentModeKey, levelIndex, earnedStars);
        }
        else
        {
            // Dự phòng nếu chưa đặt CurrencyManager trong Scene
            string bestStarKey = $"{currentModeKey}_Level_{levelIndex}_BestStars";
            int prevStars = PlayerPrefs.GetInt(bestStarKey, 0);
            if (earnedStars > prevStars)
            {
                earnedMoney = (Mathf.Min(earnedStars, 3) - Mathf.Min(prevStars, 3)) * 10;
                PlayerPrefs.SetInt(bestStarKey, earnedStars);
                int total = PlayerPrefs.GetInt("TotalDollars", 0) + earnedMoney;
                PlayerPrefs.SetInt("TotalDollars", total);
            }

            PlayerPrefs.SetInt($"{currentModeKey}_Level_{levelIndex}_Stars", earnedStars);

            int nextLevel = levelIndex + 1;
            string nextLevelKey = $"{currentModeKey}_NextLevelIndex";
            if (nextLevel > PlayerPrefs.GetInt(nextLevelKey, 1))
            {
                PlayerPrefs.SetInt(nextLevelKey, nextLevel);
            }
            PlayerPrefs.Save();
        }

        Debug.Log($"CHIẾN THẮNG! Đạt được: {earnedStars} sao, nhận thêm: +${earnedMoney}.");

        HideAllPanels();

        switch (earnedStars)
        {
            case 3:
                if (panel3Stars != null) panel3Stars.SetActive(true);
                break;
            case 2:
                if (panel2Stars != null) panel2Stars.SetActive(true);
                break;
            case 1:
                if (panel1Star != null) panel1Star.SetActive(true);
                break;
            default:
                if (panel0StarsWin != null) panel0StarsWin.SetActive(true);
                break;
        }

        ShowRewardPopup(earnedMoney);
    }

    private IEnumerator CheckLoseConditionAfterDelay()
    {
        // 1. Chờ đến khi viên đạn cuối cùng vừa bắn bị Destroy hoặc tắt active
        while (lastFiredBullet != null && lastFiredBullet.activeInHierarchy)
        {
            if (isGameOver) yield break;
            yield return null;
        }

        // 2. Nếu có LevelManager thì chờ thêm tới khi không còn đạn nào đang hoạt động
        while (LevelManager.Instance != null && LevelManager.Instance.GetActiveBulletsCount() > 0)
        {
            if (isGameOver) yield break;
            yield return null;
        }

        // 3. Chờ thêm một chút cho ragdoll / nổ / va chạm nối tiếp (ví dụ đạn trúng thùng TNT làm nổ chết địch)
        if (extraDelayAfterBulletDisappears > 0f)
        {
            yield return new WaitForSeconds(extraDelayAfterBulletDisappears);
        }

        if (isGameOver) yield break;

        if (LevelManager.Instance != null && LevelManager.Instance.AreAllEnemiesDead())
        {
            yield break;
        }

        TriggerLose();
    }

    public void TriggerLose()
    {
        if (isGameOver) return;
        isGameOver = true;

        Debug.Log("THẤT BẠI! Hết đạn hoặc trúng Hostage.");

        HideAllPanels();
        if (losePanel != null) losePanel.SetActive(true);
    }

    private void ShowRewardPopup(int earnedMoney)
    {
        if (rewardPopupPanel == null) return;

        if (hideWhenZero && earnedMoney <= 0)
        {
            rewardPopupPanel.SetActive(false);
            return;
        }

        string formatted = $"+{earnedMoney}";
        if (rewardTmpText != null) rewardTmpText.text = formatted;
        if (rewardLegacyText != null) rewardLegacyText.text = formatted;

        rewardPopupPanel.SetActive(true);
    }

    private void HideAllPanels()
    {
        if (panel3Stars != null) panel3Stars.SetActive(false);
        if (panel2Stars != null) panel2Stars.SetActive(false);
        if (panel1Star != null) panel1Star.SetActive(false);
        if (panel0StarsWin != null) panel0StarsWin.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
        if (rewardPopupPanel != null) rewardPopupPanel.SetActive(false);
    }

    public void LoadNextLevel()
    {
        int nextLevelIndex = levelIndex + 1;
        string nextSceneName = scenePrefix + nextLevelIndex;

        if (Application.CanStreamedLevelBeLoaded(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.Log("Đã là màn cuối cùng! Quay về MainMenu.");
            SceneManager.LoadScene("MainMenu");
        }
    }
}