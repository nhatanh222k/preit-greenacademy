using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyAfterAnimation : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Animator animator = GetComponent<Animator>();
        if (animator != null)
        {
            // Lấy chính xác thời lượng (tính bằng giây) của animation nổ hiện tại
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            float clipLength = stateInfo.length;

            // Tự hủy đối tượng hiệu ứng nổ sau khi animation chạy xong đúng 1 lần
            Destroy(gameObject, clipLength);
        }
        else
        {
            // Dự phòng: Nếu quên gắn Animator thì tự hủy sau 1 giây
            Destroy(gameObject, 1f);
        }
    }
}
