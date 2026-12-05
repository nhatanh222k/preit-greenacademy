using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HPlayerShooting : MonoBehaviour
{
    [Header("Shooting Settings")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Vector3 bulletOffset = new Vector3(0f, 0f, 0f);

    [Header("Ammo & Star Settings")]
    [SerializeField] private int maxGoldenBullets = 3;
    [SerializeField] private int maxGreyBullets = 1;

    private int totalMaxAmmo;
    private int currentAmmoLeft;
    private int bulletsFired = 0;
    private bool isGameOver = false;

    [Header("UI Bullet Sprites")]
    [SerializeField] private Sprite activeBulletSprite;
    [SerializeField] private Sprite greyBulletSprite;
    [SerializeField] private List<Image> bulletIcons;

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
        totalMaxAmmo = maxGoldenBullets + maxGreyBullets;
        currentAmmoLeft = totalMaxAmmo;
        bulletsFired = 0;
        isGameOver = false;

        UpdateAmmoUI();
    }

    void Update()
    {
        if (isGameOver) return;

        if (Input.GetMouseButtonUp(0))
        {
            ShootBullet();
        }
    }

    private void ShootBullet()
    {
        if (currentAmmoLeft <= 0) return;
        if (bulletPrefab == null) return;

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

            Instantiate(bulletPrefab, spawnPosition, rotation);
        }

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
        if (bulletsFired <= maxGoldenBullets) return 3;
        else if (bulletsFired == maxGoldenBullets + 1) return 2;
        else if (bulletsFired < totalMaxAmmo) return 1;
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
    }

    private IEnumerator CheckLoseConditionAfterDelay()
    {
        yield return new WaitForSeconds(4f);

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

        Debug.Log("THẤT BẠI! Bắn trúng Hostage hoặc hết đạn.");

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
        int nextLevelIndex = levelIndex + 1;
        string nextSceneName = "Stage" + nextLevelIndex;

        if (Application.CanStreamedLevelBeLoaded(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
}