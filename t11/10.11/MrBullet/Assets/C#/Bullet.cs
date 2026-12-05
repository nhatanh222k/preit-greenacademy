using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Bullet Settings")]
    [SerializeField] private float speed = 10f;
    [SerializeField] private float lifetime = 10f;
    [SerializeField] private int maxBounces = 10;
    [SerializeField] private float minCollisionInterval = 0.1f;

    [Header("Effects")]
    [SerializeField] private GameObject bloodEffectPrefab; // Prefab máu cho Enemy/Hostage
    [SerializeField] private GameObject crateEffectPrefab;  // Prefab hiệu ứng vỡ thùng

    private Rigidbody2D rb;

    private int bounceCount = 0;
    private float lastCollisionTime = -1f;

    private Vector2 moveDirection;

    // Ghi nhớ Enemy và Hostage đã trúng
    private HashSet<Enemy> hitEnemies = new HashSet<Enemy>();
    private HashSet<Hostage> hitHostages = new HashSet<Hostage>();

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        rb.gravityScale = 0f;

        moveDirection = transform.right.normalized;
        rb.velocity = moveDirection * speed;

        Destroy(gameObject, lifetime);
    }

    private void Destroy()
    {
        if(LevelManager.Instance != null)
        {
            LevelManager.Instance.RegisterBulletDestroyed();
        }
    }
    // Phát hiện Enemy hoặc Hostage (Is Trigger ON)
    private void OnTriggerEnter2D(Collider2D other)
    {
        // --- 1. KIỂM TRA NẾU BẮN TRÚNG HOSTAGE ---
        Hostage hostage = other.GetComponentInParent<Hostage>();
        if (hostage != null)
        {
            if (hitHostages.Add(hostage))
            {
                Vector2 hitDir = rb != null ? rb.velocity.normalized : transform.right;
                hostage.TakeDamage(1, hitDir);

                // Tạo hiệu ứng máu khi bắn trúng Hostage (nếu có)
                if (bloodEffectPrefab != null)
                {
                    GameObject blood = Instantiate(bloodEffectPrefab, transform.position, Quaternion.identity);
                    Destroy(blood, 1f);
                }

                // Hủy viên đạn ngay lập tức sau khi bắn trúng con tin
                Destroy(gameObject);
            }
            return;
        }

        // --- 2. KIỂM TRA NẾU BẮN TRÚNG ENEMY ---
        Enemy enemy = other.GetComponentInParent<Enemy>();
        if (enemy != null)
        {
            // Mỗi Enemy chỉ nhận sát thương một lần
            if (hitEnemies.Add(enemy))
            {
                Vector2 hitDir = rb != null ? rb.velocity.normalized : transform.right;
                enemy.TakeDamage(1, hitDir);

                // Tạo hiệu ứng máu cho Enemy
                if (bloodEffectPrefab != null)
                {
                    GameObject blood = Instantiate(bloodEffectPrefab, transform.position, Quaternion.identity);
                    Destroy(blood, 1f);
                }
            }
            return;
        }

        // --- 3. KIỂM TRA NẾU BẮN TRÚNG CRATE (Thùng gỗ) ---
        if (other.CompareTag("Crate"))
        {
            if (crateEffectPrefab != null)
            {
                Instantiate(crateEffectPrefab, transform.position, Quaternion.identity);
            }

            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }

    // Phát hiện Wall (Is Trigger OFF)
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (Time.time - lastCollisionTime < minCollisionInterval)
            return;

        lastCollisionTime = Time.time;
        if (collision.gameObject.CompareTag("Crate"))
        {
            if (crateEffectPrefab != null)
            {
                ContactPoint2D contact = collision.GetContact(0);
                Instantiate(crateEffectPrefab, contact.point, Quaternion.identity);
            }

            Destroy(collision.gameObject);
        }
        TNTBarrel tnt = collision.gameObject.GetComponent<TNTBarrel>();
        if (tnt != null)
        {
            tnt.Explode();
        }
        bounceCount++;

        if (bounceCount > maxBounces)
        {
            Destroy(gameObject);
        }
    }
}