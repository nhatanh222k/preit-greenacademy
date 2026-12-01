
using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    [Header("Enemy Settings")]
    [SerializeField] private int health = 1;
    [SerializeField] private float ragdollForce = 3f;

    [Header("Head Settings")]
    [SerializeField] private SpriteRenderer headRenderer;
    [SerializeField] private Sprite deadHead;

    [Header("Ragdoll Impact & TNT Settings")]
    [SerializeField] private float minVelocityToDamage = 8f;     // Tốc độ tối thiểu để tính sát thương rơi
    [SerializeField] private float damageMultiplier = 2f;     // Hệ số nhân sát thương
    [SerializeField] private float minTNTTriggerVelocity = 3f; // Tốc độ tối thiểu để kích nổ TNT khi rơi trúng
    private bool hasDealtFallDamage = false;

    private bool isDead = false;
    public bool IsDead => isDead;

    public void TakeDamage(int damage, Vector2 hitDirection)
    {
        if (isDead) return;

        health -= damage;

        if (health <= 0)
        {
            Die(hitDirection);
        }
    }

    private void Die(Vector2 hitDirection)
    {
        if (isDead) return;

        isDead = true;
        gameObject.tag = "Untagged";

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.RegisterEnemyDeath();
        }

        // 1. Đổi hình ảnh đầu chết
        if (headRenderer != null && deadHead != null)
        {
            headRenderer.sprite = deadHead;
        }

        // 2. Chuyển toàn bộ Enemy sang DeadEnemy
        int deadLayer = LayerMask.NameToLayer("DeadEnemy");

        if (deadLayer != -1)
        {
            SetLayerRecursively(transform, deadLayer);
        }
        else
        {
            Debug.LogWarning("Chưa tạo Layer DeadEnemy!");
        }

        // 3. Tắt Rigidbody và Collider của object cha
        Collider2D parentCol = GetComponent<Collider2D>();
        if (parentCol != null)
            parentCol.enabled = false;

        Rigidbody2D parentRb = GetComponent<Rigidbody2D>();
        if (parentRb != null)
            parentRb.simulated = false;

        // 4. Lấy Rigidbody và Collider của các bộ phận
        Rigidbody2D[] childRbs = GetComponentsInChildren<Rigidbody2D>();
        Collider2D[] childCols = GetComponentsInChildren<Collider2D>();

        // 5. Thiết lập Collider cho ragdoll
        foreach (Collider2D col in childCols)
        {
            if (col.transform == transform) continue;

            col.enabled = true;
            col.isTrigger = false;
        }

        // 6. Tạo vật liệu ma sát
        PhysicsMaterial2D slipMat = new PhysicsMaterial2D("NoSlipMaterial");
        slipMat.friction = 1f;
        slipMat.bounciness = 0f;

        foreach (Collider2D col in childCols)
        {
            if (col.transform == transform) continue;

            col.sharedMaterial = slipMat;
        }

        // 7. Chuyển các bộ phận thành Dynamic (Bay xa trước, rơi nặng sau)
        foreach (Rigidbody2D rb in childRbs)
        {
            if (rb.gameObject == gameObject) continue;

            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.simulated = true;
            rb.gravityScale = 0.2f; // Lúc đầu trọng lực rất nhẹ giúp quái bay bổng và văng xa
            rb.constraints = RigidbodyConstraints2D.None;
            rb.drag = 0.1f;           // Lực cản thấp để giữ đà bay

            // Lực đẩy theo hướng viên đạn hoặc vụ nổ
            rb.AddForce(
                hitDirection.normalized * ragdollForce,
                ForceMode2D.Impulse
            );

            // Xoay nhẹ ngẫu nhiên
            rb.AddTorque(
                Random.Range(-2f, 2f),
                ForceMode2D.Impulse
            );

            // Kích hoạt trễ: Sau khi bay được một chút sẽ tăng trọng lực để rơi cắm đầu xuống
            StartCoroutine(IncreaseGravityAfterDelay(rb, 1f));
        }

        Debug.Log("Enemy đã chết!");
    }

    // --- XỬ LÝ VA CHẠM KHI RAGDOLL ---
    public void HandleRagdollCollision(Collision2D collision)
    {
        if (!isDead) return;

        // 1. Kiểm tra nếu chạm vào khối TNT -> KÍCH NỔ NGAY LẬP TỨC
        TNTBarrel tnt = collision.gameObject.GetComponent<TNTBarrel>();
        if (tnt != null)
        {
            Debug.Log("Enemy chạm vào TNT -> Nổ ngay lập tức!");
            tnt.Explode();
            return;
        }

        // 2. Kiểm tra nếu chạm vào Thùng gỗ (Crate) -> PHÁ VỠ NGAY LẬP TỨC
        if (collision.gameObject.CompareTag("Crate"))
        {
            Debug.Log("Enemy chạm vào thùng gỗ -> Phá hủy ngay!");
            Destroy(collision.gameObject);
            return;
        }

        // 3. Xử lý sát thương va chạm lên Enemy khác (nếu vẫn muốn giữ)
        if (hasDealtFallDamage) return;

        float impactVelocity = collision.relativeVelocity.magnitude;
        if (impactVelocity >= minVelocityToDamage)
        {
            int fallDamage = Mathf.RoundToInt(impactVelocity * damageMultiplier);
            Debug.Log("Enemy chịu sát thương va chạm: " + fallDamage);

            Enemy otherEnemy = collision.gameObject.GetComponentInParent<Enemy>();
            if (otherEnemy != null && otherEnemy != this)
            {
                otherEnemy.TakeDamage(fallDamage, collision.relativeVelocity.normalized);
                hasDealtFallDamage = true;
            }
        }
    }

    // Chuyển Layer cho toàn bộ GameObject con và cháu
    private void SetLayerRecursively(Transform obj, int layer)
    {
        obj.gameObject.layer = layer;

        foreach (Transform child in obj)
        {
            SetLayerRecursively(child, layer);
        }
    }
    // Hàm phụ trợ giúp tăng trọng lực sau một khoảng thời gian bay
    private IEnumerator IncreaseGravityAfterDelay(Rigidbody2D rb, float delay)
    {
        yield return new WaitForSeconds(delay);

        // Kiểm tra xem Rigidbody còn tồn tại không trước khi đổi trọng lực
        if (rb != null)
        {
            rb.gravityScale = 2.5f; // Tăng trọng lực lên để quái lao xuống nặng tay, tạo lực va chạm lớn
        }
    }
}
