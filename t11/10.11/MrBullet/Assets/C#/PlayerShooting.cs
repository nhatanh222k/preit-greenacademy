using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerShooting : MonoBehaviour
{
    [Header("Shooting Settings")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Vector3 bulletOffset = new Vector3(0f, 0f, 0f);

    [Header("Ammo & Star Settings")]
    [SerializeField] private int maxGoldenBullets = 3;  // Số lượng đạn vàng (đạt 3 sao)
    [SerializeField] private int maxGreyBullets = 1;    // Số lượng đạn xám dự phòng

    private int totalMaxAmmo;
    private int currentAmmoLeft;
    private int bulletsFired = 0;
    private bool isGameOver = false;                    // Khóa không cho bắn khi game đã kết thúc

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
    [Header("Level Settings")]
    [SerializeField] private int levelIndex = 1; // Nhập số màn trên Inspector (VD: Stage1 nhập 1, Stage2 nhập 2)

    void Start()
    {
        totalMaxAmmo = maxGoldenBullets + maxGreyBullets;
        currentAmmoLeft = totalMaxAmmo;
        bulletsFired = 0;
        isGameOver = false;

        // Ẩn toàn bộ các bảng kết quả khi bắt đầu màn chơi
        //HideAllPanels();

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

        // 1. Tăng số đạn đã bắn và giảm số đạn còn lại
        bulletsFired++;
        currentAmmoLeft--;

        // 2. Cập nhật lại giao diện UI đạn
        UpdateAmmoUI();

        // 3. Spawn viên đạn bay ra trong game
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

        Debug.Log("Số sao hiện tại: " + GetCurrentStars());

        // 4. Nếu bắn hết sạch viên đạn cuối cùng (cả vàng lẫn xám) mà chưa thắng -> Kiểm tra điều kiện Thua sau một khoảng trễ nhỏ
        if (currentAmmoLeft <= 0)
        {
            StartCoroutine(CheckLoseConditionAfterDelay());
        }
    }

    // Hàm cập nhật hiển thị icon đạn trên UI (mất dần từ trái qua phải)
    private void UpdateAmmoUI()
    {
        for (int i = 0; i < bulletIcons.Count; i++)
        {
            if (bulletIcons[i] != null)
            {
                if (i < bulletsFired)
                {
                    bulletIcons[i].gameObject.SetActive(false); // Đã bắn -> Ẩn icon đi
                }
                else
                {
                    bulletIcons[i].gameObject.SetActive(true);  // Chưa bắn -> Hiện icon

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

    // Hàm tính số sao người chơi đạt được dựa trên số đạn đã bắn
    // Hàm tính số sao người chơi đạt được dựa trên số đạn đã bắn
    public int GetCurrentStars()
    {
        if (bulletsFired <= maxGoldenBullets)
        {
            return 3; // Dùng trong hạn mức đạn vàng -> 3 sao tuyệt đối!
        }
        else if (bulletsFired == maxGoldenBullets + 1)
        {
            return 2; // Lẹm sang viên đạn xám thứ nhất -> 2 sao
        }
        else if (bulletsFired < totalMaxAmmo)
        {
            return 1; // Vẫn còn trước viên đạn xám cuối cùng -> 1 sao
        }
        else if (bulletsFired == totalMaxAmmo)
        {
            return 0; // Dùng đến viên đạn cuối cùng mới hạ gục được địch -> 0 sao (Vẫn tính là thắng!)
        }

        return 0;
    }

    // --- CÁC HÀM XỬ LÝ THẮNG / THUA (GỌI TỪ BÊN NGOÀI HOẶC KHI HẾT ĐẠN) ---


    // Gọi hàm này khi tiêu diệt hết kẻ địch trong màn
    public void TriggerWin()
    {
        if (isGameOver) return;
        isGameOver = true;

        int earnedStars = GetCurrentStars();
        Debug.Log("CHIẾN THẮNG! Đạt được: " + earnedStars + " sao.");

        // 1. Lưu đè trực tiếp số sao của lần chơi này để ngoài Menu hiển thị y hệt Panel
        PlayerPrefs.SetInt("Level_" + levelIndex + "_Stars", earnedStars);

        // --- 2. TỰ ĐỘNG LƯU MÀN TIẾP THEO CHO NÚT PLAY Ở MENU ---
        int nextLevel = levelIndex + 1;
        int savedNextLevel = PlayerPrefs.GetInt("NextLevelIndex", 1);

        // Chỉ lưu khi màn tiếp theo lớn hơn tiến trình đã lưu trước đó
        if (nextLevel > savedNextLevel)
        {
            PlayerPrefs.SetInt("NextLevelIndex", nextLevel);
        }
        // ---------------------------------------------------------

        PlayerPrefs.Save();

        // Ẩn tất cả trước, sau đó bật đúng Panel theo số sao đạt được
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

    // Đợi 1.5 giây sau khi bắn viên đạn cuối cùng xem địch đã chết chưa, nếu chưa thì hiện bảng Thua
    // Đợi một khoảng thời gian ngắn để viên đạn cuối cùng kịp chạm đích và gây sát thương
    private IEnumerator CheckLoseConditionAfterDelay()
    {
        // Đợi 4 giây để chắc chắn hiệu ứng va chạm/ragdoll đã hoàn tất
        yield return new WaitForSeconds(4f);

        // Kiểm tra xem LevelManager đã tồn tại và toàn bộ quái đã bị tiêu diệt sạch chưa
        if (LevelManager.Instance != null && LevelManager.Instance.AreAllEnemiesDead())
        {
            // Nếu quái đã chết hết nhờ viên đạn cuối cùng -> Dừng lại, không hiện panel thua nữa
            yield break;
        }

        // Nếu hết đạn mà quái vẫn còn sống -> Lúc này mới chính thức bật Panel Thua
        if (!isGameOver)
        {
            TriggerLose();
        }
    }

    public void TriggerLose()
    {
        if (isGameOver) return;
        isGameOver = true;

        Debug.Log("THẤT BẠI! Hết đạn mà chưa tiêu diệt hết kẻ địch.");

        // Ẩn tất cả và chỉ bật Panel 0 sao (Thua)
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
    // Gán hàm này vào nút Next trên Panel chiến thắng
    public void LoadNextLevel()
    {
        // Tính tên màn tiếp theo dựa vào levelIndex hiện tại (VD: đang ở màn 1 -> sang màn 2 tên là "Stage2")
        int nextLevelIndex = levelIndex + 1;
        string nextSceneName = "Stage" + nextLevelIndex;

        // Kiểm tra xem Scene tiếp theo có tồn tại trong Build Settings không
        if (Application.CanStreamedLevelBeLoaded(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            // Nếu đây là màn cuối cùng và chưa làm màn tiếp theo, tạm thời quay về Menu chính
            Debug.Log("Đã là màn cuối cùng! Quay về MainMenu.");
            SceneManager.LoadScene("MainMenu");
        }
    }
}