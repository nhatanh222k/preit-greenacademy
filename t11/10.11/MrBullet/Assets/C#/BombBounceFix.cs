using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombBounceFix : MonoBehaviour
{
    private Rigidbody2D rb;
    private bool hasHitGround = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Kiểm tra nếu va chạm với sàn/tường (hoặc mọi thứ)
        if (!hasHitGround)
        {
            // Triệt tiêu một phần hoặc toàn bộ vận tốc nảy lên theo trục Y
            if (rb != null && rb.velocity.y > 0)
            {
                Vector2 vel = rb.velocity;
                vel.y = 0f; // Triệt tiêu hoàn toàn lực nảy hướng lên, biến bom thành rơi xuống và nằm im
                rb.velocity = vel;
            }
            hasHitGround = true;
        }
    }
}
