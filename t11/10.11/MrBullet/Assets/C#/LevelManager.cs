using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    private int totalEnemies = 0;
    private int deadEnemiesCount = 0;
    private bool hasWon = false;
    private bool hasLost = false;

    private int activeBulletsCount = 0;
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // Chỉ đếm những đối tượng mang chuẩn tag "Enemy"
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        totalEnemies = enemies.Length;
        deadEnemiesCount = 0;
        hasWon = false;
        hasLost = false;

        Debug.Log("Tổng số Enemy cần tiêu diệt trong màn này: " + totalEnemies);
    }

    public void RegisterEnemyDeath()
    {
        if (hasWon || hasLost) return;

        deadEnemiesCount++;
        Debug.Log("Đã hạ gục: " + deadEnemiesCount + " / " + totalEnemies);

        if (deadEnemiesCount >= totalEnemies)
        {
            StartCoroutine(DelayedWinCheck());
        }
    }
    private IEnumerator DelayedWinCheck()
    {
        // Đợi 0.2 giây để đảm bảo các va chạm nối tiếp phía sau (như trúng Hostage) kịp chạy xong
        yield return new WaitForSeconds(1f);

        // Nếu trong lúc chờ đợi mà Hostage bị bắn trúng (hasLost chuyển thành true), thì tuyệt đối không được Thắng nữa
        if (hasLost) yield break;

        // Đảm bảo không còn đạn đang bay trên màn hình (nếu bạn đang dùng biến đạn, hoặc có thể bỏ qua dòng này nếu không dùng)
        if (hasWon || hasLost) yield break;

        hasWon = true;

        // 1. Kiểm tra HPlayerShooting (script bạn đang dùng trong Scene)
        HPlayerShooting hPlayer = FindObjectOfType<HPlayerShooting>();
        if (hPlayer != null)
        {
            hPlayer.TriggerWin();
            yield break;
        }

        // 2. Kiểm tra GPlayerShooting
        GPlayerShooting gPlayer = FindObjectOfType<GPlayerShooting>();
        if (gPlayer != null)
        {
            gPlayer.TriggerWin();
            yield break;
        }

        // 3. Kiểm tra PlayerShooting thông thường
        PlayerShooting normalPlayer = FindObjectOfType<PlayerShooting>();
        if (normalPlayer != null)
        {
            normalPlayer.TriggerWin();
            yield break;
        }

        Debug.LogWarning("Không tìm thấy script PlayerShooting nào để gọi TriggerWin!");

    }

    public void RegisterBulletSpawn()
    {
        activeBulletsCount++;
    }
    public void RegisterBulletDestroyed()
    {
        activeBulletsCount = Mathf.Max(0, activeBulletsCount - 1);
        Debug.Log("Số đạn còn lại trên màn hình: " + activeBulletsCount);
    }
    // Hàm gọi khi Hostage chết hoặc hết đạn
    public void GameOver()
    {
        if (hasWon || hasLost) return;
        hasLost = true;

        Debug.Log("Game Over!");

        // 1. Kiểm tra HPlayerShooting
        HPlayerShooting hPlayer = FindObjectOfType<HPlayerShooting>();
        if (hPlayer != null)
        {
            hPlayer.TriggerLose();
            return;
        }

        // 2. Kiểm tra GPlayerShooting
        GPlayerShooting gPlayer = FindObjectOfType<GPlayerShooting>();
        if (gPlayer != null)
        {
            gPlayer.TriggerLose();
            return;
        }

        // 3. Kiểm tra PlayerShooting thông thường
        PlayerShooting normalPlayer = FindObjectOfType<PlayerShooting>();
        if (normalPlayer != null)
        {
            normalPlayer.TriggerLose();
            return;
        }

        Debug.LogWarning("Không tìm thấy script PlayerShooting nào để kích hoạt Panel Thua!");
    }

    public bool AreAllEnemiesDead()
    {
        return deadEnemiesCount >= totalEnemies;
    }
}