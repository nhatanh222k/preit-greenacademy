using UnityEngine;
using System.Collections;

public class Bomb : MonoBehaviour
{
    [Header("Explosion Settings")]
    [SerializeField] private float explosionDelay = 3f;     // Thời gian phát nổ (3 giây)
    [SerializeField] private float explosionRadius = 3.5f;  // Bán kính vùng sát thương
    [SerializeField] private float explosionDamage = 50f;   // Lượng sát thương gây ra
    [SerializeField] private GameObject explosionEffectPrefab; // Hiệu ứng nổ chính
    [SerializeField] private GameObject bloodEffectPrefab;     // Prefab hiệu ứng máu khi trúng bom

    private bool hasExploded = false;

    void Start()
    {
        StartCoroutine(ExplodeAfterDelay());
    }

    private IEnumerator ExplodeAfterDelay()
    {
        yield return new WaitForSeconds(explosionDelay);
        Explode();
    }

    private void Explode()
    {
        if (hasExploded) return;
        hasExploded = true;

        // 1. Tạo hiệu ứng nổ tại vị trí quả bom
        if (explosionEffectPrefab != null)
        {
            Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
        }

        // 2. Quét tất cả các đối tượng trong bán kính nổ
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, explosionRadius);

        foreach (Collider2D hit in colliders)
        {
            // Kiểm tra xem đối tượng có phải là Enemy (hoặc bộ phận con của Enemy) không
            Enemy enemy = hit.GetComponentInParent<Enemy>();

            if (enemy != null)
            {
                Debug.Log("Bom gây sát thương lên Enemy: " + enemy.gameObject.name);

                // Tính hướng văng từ tâm quả bom đến kẻ địch
                Vector2 hitDir = (hit.transform.position - transform.position).normalized;
                if (hitDir == Vector2.zero) hitDir = Vector2.up;

                // Gây sát thương và đẩy ragdoll
                enemy.TakeDamage((int)explosionDamage, hitDir);

                // --- TẠO HIỆU ỨNG MÁU KHI NỔ TRÚNG ENEMY ---
                if (bloodEffectPrefab != null)
                {
                    Vector2 bloodPoint = hit.ClosestPoint(transform.position);
                    GameObject blood = Instantiate(bloodEffectPrefab, bloodPoint, Quaternion.identity);
                    Destroy(blood, 1f);
                }
            }

            // Phá hủy thùng gỗ nếu trúng vùng nổ
            if (hit.CompareTag("Crate"))
            {
                Destroy(hit.gameObject);
            }
        }

        // 3. Hủy quả bom sau khi nổ xong
        Destroy(gameObject);
    }

    // Vẽ vòng tròn bán kính nổ trong Scene view (Chỉ duy nhất 1 hàm này ở cuối file)
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}