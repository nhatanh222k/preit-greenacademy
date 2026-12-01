using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RagdollPartRelay : MonoBehaviour
{
    private Enemy enemyScript;

    void Start()
    {
        // Tự động tìm script Enemy ở đối tượng gốc (cha)
        enemyScript = GetComponentInParent<Enemy>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (enemyScript != null)
        {
            // Gửi thông tin va chạm về script Enemy chính
            enemyScript.HandleRagdollCollision(collision);
        }
    }
}
