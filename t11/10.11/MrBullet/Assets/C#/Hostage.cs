using UnityEngine;
using System.Collections;

public class Hostage : MonoBehaviour
{
    [Header("Hostage Settings")]
    [SerializeField] private int health = 1;
    [SerializeField] private float ragdollForce = 3f;

    [Header("Head Settings")]
    [SerializeField] private SpriteRenderer headRenderer;
    [SerializeField] private Sprite deadHead;

    [Header("Ragdoll Impact & TNT Settings")]
    [SerializeField] private float minVelocityToDamage = 8f;
    [SerializeField] private float damageMultiplier = 2f;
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

        // BẮN TRÚNG HOSTAGE -> BÁO CHO LEVELMANAGER HIỆN PANEL THUA
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.GameOver();
        }

        // 1. Đổi hình ảnh đầu chết
        if (headRenderer != null && deadHead != null)
        {
            headRenderer.sprite = deadHead;
        }

        // 2. Chuyển Layer sang DeadEnemy (hoặc tạo Layer DeadHostage tùy bạn)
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

        // 4. Lấy Rigidbody và Collider của các bộ phận ragdoll
        Rigidbody2D[] childRbs = GetComponentsInChildren<Rigidbody2D>();
        Collider2D[] childCols = GetComponentsInChildren<Collider2D>();

        foreach (Collider2D col in childCols)
        {
            if (col.transform == transform) continue;

            col.enabled = true;
            col.isTrigger = false;
        }

        PhysicsMaterial2D slipMat = new PhysicsMaterial2D("NoSlipMaterial");
        slipMat.friction = 1f;
        slipMat.bounciness = 0f;

        foreach (Collider2D col in childCols)
        {
            if (col.transform == transform) continue;

            col.sharedMaterial = slipMat;
        }

        foreach (Rigidbody2D rb in childRbs)
        {
            if (rb.gameObject == gameObject) continue;

            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.simulated = true;
            rb.gravityScale = 0.2f;
            rb.constraints = RigidbodyConstraints2D.None;
            rb.drag = 0.1f;

            rb.AddForce(
                hitDirection.normalized * ragdollForce,
                ForceMode2D.Impulse
            );

            rb.AddTorque(
                Random.Range(-2f, 2f),
                ForceMode2D.Impulse
            );

            StartCoroutine(IncreaseGravityAfterDelay(rb, 1f));
        }

        Debug.Log("Hostage đã bị bắn trúng - Game Over!");
    }

    public void HandleRagdollCollision(Collision2D collision)
    {
        if (!isDead) return;

        TNTBarrel tnt = collision.gameObject.GetComponent<TNTBarrel>();
        if (tnt != null)
        {
            tnt.Explode();
            return;
        }

        if (collision.gameObject.CompareTag("Crate"))
        {
            Destroy(collision.gameObject);
            return;
        }

        if (hasDealtFallDamage) return;

        float impactVelocity = collision.relativeVelocity.magnitude;
        if (impactVelocity >= minVelocityToDamage)
        {
            int fallDamage = Mathf.RoundToInt(impactVelocity * damageMultiplier);
            Hostage otherHostage = collision.gameObject.GetComponentInParent<Hostage>();
            if (otherHostage != null && otherHostage != this)
            {
                otherHostage.TakeDamage(fallDamage, collision.relativeVelocity.normalized);
                hasDealtFallDamage = true;
            }
        }
    }

    private void SetLayerRecursively(Transform obj, int layer)
    {
        obj.gameObject.layer = layer;

        foreach (Transform child in obj)
        {
            SetLayerRecursively(child, layer);
        }
    }

    private IEnumerator IncreaseGravityAfterDelay(Rigidbody2D rb, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (rb != null)
        {
            rb.gravityScale = 2.5f;
        }
    }
}