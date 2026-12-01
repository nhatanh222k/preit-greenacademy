using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TNTBarrel : MonoBehaviour
{
    [Header("Cài đặt Vụ Nổ")]
    [SerializeField] private float explosionRadius = 4f;     // Bán kính ảnh hưởng của vụ nổ
    [SerializeField] private float explosionForce = 15f;    // Lực đẩy văng Enemy ra xa
    [SerializeField] private int explosionDamage = 5;       // Sát thương gây ra cho Enemy
    [SerializeField] private GameObject explosionVfxPrefab; // Prefab hiệu ứng nổ

    // Hàm này sẽ được gọi từ viên đạn khi bắn trúng TNT hoặc từ sự kiện va chạm
    public void Explode()
    {
        // 1. Tạo hiệu ứng nổ tại vị trí TNT
        if (explosionVfxPrefab != null)
        {
            Instantiate(explosionVfxPrefab, transform.position, Quaternion.identity);
        }

        // 2. Quét tất cả các đối tượng trong bán kính nổ
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, explosionRadius);

        foreach (Collider2D col in colliders)
        {
            // Kiểm tra xem đối tượng có phải là Enemy không
            Enemy enemy = col.GetComponentInParent<Enemy>();
            if (enemy != null)
            {
                // Tính toán hướng đẩy văng từ tâm vụ nổ tới vị trí của Enemy
                Vector2 blastDirection = (col.transform.position - transform.position).normalized;

                // Gây sát thương và truyền lực đẩy văng
                enemy.TakeDamage(explosionDamage, blastDirection * explosionForce);
            }
        }

        // 3. Xóa khối TNT khỏi game
        Destroy(gameObject);
    }

    // Tự động kích nổ khi bất kỳ bộ phận nào của Enemy đã chết va chạm vào khối TNT
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Enemy enemy = collision.collider.GetComponentInParent<Enemy>();
        if (enemy != null && enemy.IsDead)
        {
            Explode();
        }
    }

    // Vẽ vòng tròn bán kính nổ trong cửa sổ Scene để bạn dễ căn chỉnh
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}