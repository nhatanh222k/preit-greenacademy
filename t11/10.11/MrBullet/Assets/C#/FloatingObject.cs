using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloatingObject : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float speed = 5f;      // Tốc độ dao động (tần số)
    [SerializeField] private float height = 0.5f;   // Biên độ (độ cao tối đa vật dịch chuyển lên/xuống so với gốc)

    private Vector3 startPosition;

    void Start()
    {
        // Lưu lại vị trí ban đầu của vật khi bắt đầu game
        startPosition = transform.position;
    }

    void Update()
    {
        // Tính toán vị trí mới theo trục Y sử dụng hàm Mathf.Sin
        float newY = startPosition.y + Mathf.Sin(Time.time * speed) * height;

        // Cập nhật vị trí mới cho vật (giữ nguyên trục X và Z ban đầu)
        transform.position = new Vector3(startPosition.x, newY, startPosition.z);
    }
}
