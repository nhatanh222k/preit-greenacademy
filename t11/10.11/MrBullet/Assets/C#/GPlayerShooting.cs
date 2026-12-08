using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GPlayerShooting : MonoBehaviour
{
    [Header("Bomb Settings")]
    [SerializeField] private GameObject bombPrefab;
    [SerializeField] private Transform handPoint;
    [SerializeField] private SpriteRenderer bombInHandRenderer;
    [SerializeField] private float respawnTime = 1f;

    [Header("Ammo & Star Settings")]
    [SerializeField] private int maxGoldenBombs = 3;
    [SerializeField] private int maxGreyBombs = 1;

    private int totalMaxAmmo;
    private int currentAmmoLeft;
    private int bombsThrown = 0;
    private bool isGameOver = false;
    private bool canThrow = true;

    [Header("UI Bomb Sprites")]
    [SerializeField] private Sprite activeBombSprite;
    [SerializeField] private Sprite greyBombSprite;
    [SerializeField] private List<Image> bombIcons;

    [Header("Panels Kết Quả")]
    [SerializeField] private GameObject panel3Stars;
    [SerializeField] private GameObject panel2Stars;
    [SerializeField] private GameObject panel1Star;
    [SerializeField] private GameObject panel0StarsWin;
    [SerializeField] private GameObject losePanel;

    [Header("Panel Tiền Thưởng Độc Lập")]
    [SerializeField] private GameObject rewardPopupPanel; // Kéo RewardCanvas / RewardPopupPanel trong Scene vào đây
    [SerializeField] private TMP_Text rewardTmpText;      // Kéo RewardAmountText (TMP) vào đây
    [SerializeField] private Text rewardLegacyText;     // Hoặc kéo RewardAmountText (UI Text thường) vào đây
    [SerializeField] private bool hideWhenZero = false; // Bật nếu muốn ẩn panel khi earnedMoney == 0

    [Header("Mode & Level Settings")]
    [SerializeField] private string currentModeKey = "Mode2"; // Mode1, Mode2, Mode3
    [SerializeField] private string scenePrefix = "G-Stage";   // Stage, G-Stage, H-Stage
    [SerializeField] private int levelIndex = 1;

    void Start()
    {
        totalMaxAmmo = maxGoldenBombs + maxGreyBombs;
        currentAmmoLeft = totalMaxAmmo;
        bombsThrown = 0;
        isGameOver = false;
        canThrow = true;

        HideAllPanels();
        UpdateAmmoUI();

        if (bombInHandRenderer != null)
            bombInHandRenderer.enabled = true;
    }

    void Update()
    {
        if (isGameOver || !canThrow) return;

        if (Input.GetMouseButtonUp(0))
        {
            StartCoroutine(ThrowBombRoutine());
        }
    }

    private IEnumerator ThrowBombRoutine()
    {
        if (currentAmmoLeft <= 0) yield break;
        if (bombPrefab == null) yield break;

        canThrow = false;

        // 1. Ẩn bom trên tay
        if (bombInHandRenderer != null)
            bombInHandRenderer.enabled = false;

        // 2. Hướng ném
        Camera cam = Camera.main;
        if (cam == null) cam = FindObjectOfType<Camera>();

        if (cam != null)
        {
            Vector3 mousePos = Input.mousePosition;
            mousePos.z = Mathf.Abs(cam.transform.position.z);
            Vector3 target = cam.ScreenToWorldPoint(mousePos);
            target.z = 0f;

            Vector3 spawnPos = handPoint != null ? handPoint.position : transform.position;
            Vector2 direction = ((Vector2)(target - spawnPos)).normalized;
            if (direction.sqrMagnitude < 0.001f) direction = Vector2.right;

            // 3. Tạo bom
            GameObject thrownBomb = Instantiate(bombPrefab, spawnPos, Quaternion.identity);
            Rigidbody2D rb = thrownBomb.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = direction * 12f;
            }
        }

        // 4. Trừ đạn
        bombsThrown++;
        currentAmmoLeft--;
        UpdateAmmoUI();

        Debug.Log("Số bom còn lại trong kho: " + currentAmmoLeft);

        // 5. Nếu vẫn còn đạn, chờ hồi sinh bom trên tay
        if (currentAmmoLeft > 0)
        {
            Debug.Log("Đang chờ hồi sinh bom...");
            yield return new WaitForSeconds(respawnTime);

            if (!isGameOver && bombInHandRenderer != null)
            {
                bombInHandRenderer.enabled = true;
                Debug.Log("ĐÃ HỒI SINH THÀNH CÔNG TRÊN TAY!");
            }

            if (!isGameOver)
            {
                canThrow = true;
            }
        }
        else
        {
            Debug.Log("Đã hết sạch bom trong kho, không hồi sinh nữa.");
            StartCoroutine(CheckLoseConditionAfterDelay());
        }
    }

    private void UpdateAmmoUI()
    {
        for (int i = 0; i < bombIcons.Count; i++)
        {
            if (bombIcons[i] != null)
            {
                if (i < bombsThrown)
                {
                    bombIcons[i].gameObject.SetActive(false);
                }
                else
                {
                    bombIcons[i].gameObject.SetActive(true);
                    if (i < maxGoldenBombs)
                    {
                        if (activeBombSprite != null) bombIcons[i].sprite = activeBombSprite;
                    }
                    else
                    {
                        if (greyBombSprite != null) bombIcons[i].sprite = greyBombSprite;
                    }
                }
            }
        }
    }

    public int GetCurrentStars()
    {
        if (bombsThrown <= maxGoldenBombs) return 3;
        else if (bombsThrown == maxGoldenBombs + 1) return 2;
        else if (bombsThrown < totalMaxAmmo) return 1;
        else return 0;
    }

    public void TriggerWin()
    {
        if (isGameOver) return;
        isGameOver = true;
        canThrow = false;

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
            case 3: if (panel3Stars != null) panel3Stars.SetActive(true); break;
            case 2: if (panel2Stars != null) panel2Stars.SetActive(true); break;
            case 1: if (panel1Star != null) panel1Star.SetActive(true); break;
            default: if (panel0StarsWin != null) panel0StarsWin.SetActive(true); break;
        }

        ShowRewardPopup(earnedMoney);
    }

    private IEnumerator CheckLoseConditionAfterDelay()
    {
        // Chờ đến khi toàn bộ bom/đạn trên màn hình biến mất (nếu có đăng ký với LevelManager)
        while (LevelManager.Instance != null && LevelManager.Instance.GetActiveBulletsCount() > 0)
        {
            yield return null;
        }

        // Chờ thêm một khoảng thời gian cho bom nổ / văng ragdoll / sát thương hoàn tất
        yield return new WaitForSeconds(4.5f);

        if (LevelManager.Instance != null && LevelManager.Instance.AreAllEnemiesDead())
        {
            yield break;
        }

        if (!isGameOver)
        {
            TriggerLose();
        }
    }

    public void TriggerLose()
    {
        if (isGameOver) return;
        isGameOver = true;
        canThrow = false;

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
            int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
            if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(nextSceneIndex);
            }
            else
            {
                SceneManager.LoadScene("MainMenu");
            }
        }
    }
}