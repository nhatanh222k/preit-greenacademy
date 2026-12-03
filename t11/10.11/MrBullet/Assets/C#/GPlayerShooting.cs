using System.Collections;
using System.Collections.Generic;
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

    [Header("Level Settings")]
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

        // 4. Trừ đạn
        bombsThrown++;
        currentAmmoLeft--;
        UpdateAmmoUI();

        Debug.Log("Số bom còn lại trong kho: " + currentAmmoLeft);

        // 5. Nếu vẫn còn đạn, tiến hành chờ 1 giây để hồi sinh bom trên tay
        if (currentAmmoLeft > 0)
        {
            Debug.Log("Đang chờ 1 giây để hồi sinh bom...");
            yield return new WaitForSeconds(respawnTime);

            if (bombInHandRenderer != null)
            {
                bombInHandRenderer.enabled = true;
                Debug.Log("ĐÃ HỒI SINH THÀNH CÔNG TRÊN TAY!");
            }

            canThrow = true;
        }
        else
        {
            Debug.Log("Đã hết sạch bom trong kho, không hồi sinh nữa.");
            StartCoroutine(CheckLoseConditionAfterDelay());
            // Giữ nguyên canThrow = false để khóa không cho ném nữa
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

        int earnedStars = GetCurrentStars();
        PlayerPrefs.SetInt("Level_" + levelIndex + "_Stars", earnedStars);

        int nextLevel = levelIndex + 1;
        int savedNextLevel = PlayerPrefs.GetInt("NextLevelIndex", 1);
        if (nextLevel > savedNextLevel)
        {
            PlayerPrefs.SetInt("NextLevelIndex", nextLevel);
        }
        PlayerPrefs.Save();

        HideAllPanels();

        switch (earnedStars)
        {
            case 3: if (panel3Stars != null) panel3Stars.SetActive(true); break;
            case 2: if (panel2Stars != null) panel2Stars.SetActive(true); break;
            case 1: if (panel1Star != null) panel1Star.SetActive(true); break;
            default: if (panel0StarsWin != null) panel0StarsWin.SetActive(true); break;
        }
    }

    private IEnumerator CheckLoseConditionAfterDelay()
    {
        // Đợi 3 giây (đúng bằng thời gian bom nổ) + một chút thời gian bay của bom
        yield return new WaitForSeconds(4.5f);

        // Sau khi bom nổ xong, kiểm tra lại số lượng quái còn lại
        // Nếu quái đã chết hết nhờ vụ nổ -> Dừng lại, không thua nữa (vì LevelManager đã gọi Win rồi)
        if (LevelManager.Instance != null && LevelManager.Instance.AreAllEnemiesDead())
        {
            yield break;
        }

        // Nếu hết bom, hết đạn mà quái vẫn sống -> Lúc này mới thực sự hiển thị Panel Thua
        if (losePanel != null)
        {
            losePanel.SetActive(true);
        }
    }

    public void TriggerLose()
    {
        if (isGameOver) return;
        isGameOver = true;

        HideAllPanels();
        if (losePanel != null) losePanel.SetActive(true);
    }

    private void HideAllPanels()
    {
        if (panel3Stars != null) panel3Stars.SetActive(false);
        if (panel2Stars != null) panel2Stars.SetActive(false);
        if (panel1Star != null) panel1Star.SetActive(false);
        if (panel0StarsWin != null) panel0StarsWin.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
    }

    public void LoadNextLevel()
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