using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IronBlockController : MonoBehaviour
{
    [Header("Lực sát thương khi rơi trúng")]
    [SerializeField] private int damageAmount = 1;
    [SerializeField] private float impactForceMultiplier = 5f;

    [Header("Effects")]
    [SerializeField] private GameObject bloodEffectPrefab; // Kéo Prefab máu vào đây trên Inspector

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Enemy enemy = collision.GetComponent<Enemy>();

        if (enemy != null && !enemy.IsDead)
        {
            // Tính hướng đẩy văng
            Vector2 hitDirection = (collision.transform.position - transform.position).normalized;
            if (hitDirection.y > -0.2f) hitDirection.y = -0.5f;

            // Gây sát thương và đẩy văng Enemy
            enemy.TakeDamage(damageAmount, hitDirection * impactForceMultiplier);

            // --- TẠO HIỆU ỨNG MÁU NHƯ VIÊN ĐẠN ---
            if (bloodEffectPrefab != null)
            {
                Vector2 hitPoint = transform.position;
                GameObject blood = Instantiate(bloodEffectPrefab, hitPoint, Quaternion.identity);
                Destroy(blood, 1f); // Tự hủy sau 1 giây
            }
        }
    }

    // Nếu khối sắt dùng va chạm vật lý thường (OnCollisionEnter2D):
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Enemy enemy = collision.gameObject.GetComponent<Enemy>();

        if (enemy != null && !enemy.IsDead)
        {
            Vector2 hitDirection = (collision.transform.position - transform.position).normalized;
            if (hitDirection.y > -0.2f) hitDirection.y = -0.5f;

            enemy.TakeDamage(damageAmount, hitDirection * impactForceMultiplier);

            if (bloodEffectPrefab != null)
            {
                Vector2 hitPoint = transform.position;
                GameObject blood = Instantiate(bloodEffectPrefab, hitPoint, Quaternion.identity);
                Destroy(blood, 1f);
            }
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

}
