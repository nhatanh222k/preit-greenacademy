using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    private int totalEnemies = 0;
    private int deadEnemiesCount = 0;
    private bool hasWon = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // Tự động đếm tổng số lượng Enemy có tag "Enemy" trong màn khi bắt đầu
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        totalEnemies = enemies.Length;
        deadEnemiesCount = 0;
        hasWon = false;

        Debug.Log("Tổng số Enemy cần tiêu diệt trong màn này: " + totalEnemies);
    }

    // Mỗi khi 1 con Enemy chết, nó sẽ gọi hàm này
    public void RegisterEnemyDeath()
    {
        if (hasWon) return;

        deadEnemiesCount++;
        Debug.Log("Đã hạ gục: " + deadEnemiesCount + " / " + totalEnemies);

        // ĐÃ TIÊU DIỆT SẠCH SẼ TẤT CẢ QUÁI -> KÍCH HOẠT THẮNG
        if (deadEnemiesCount >= totalEnemies)
        {
            hasWon = true;

            PlayerShooting player = FindObjectOfType<PlayerShooting>();
            if (player != null)
            {
                player.TriggerWin();
            }
        }
    }
}
