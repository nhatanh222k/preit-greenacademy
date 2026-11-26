using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameProgressManager : MonoBehaviour
{
    public void PlayNextLevel()
    {
        // Lấy số thứ tự màn chơi đã được lưu gần nhất (Mặc định là màn 1 nếu chưa chơi bao giờ)
        int nextLevelIndex = PlayerPrefs.GetInt("NextLevelIndex", 1);

        // Tạo tên scene tương ứng (Ví dụ: "Stage1", "Stage2", "Stage3"...)
        string sceneName = "Stage" + nextLevelIndex;

        // Kiểm tra xem Scene đó có tồn tại trong Build Settings không rồi tải
        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            // Nếu lỡ chơi hết các màn hiện có, quay về màn 1 hoặc màn cuối cùng
            Debug.LogWarning("Không tìm thấy scene " + sceneName + ", quay về Stage1.");
            SceneManager.LoadScene("Stage1");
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
