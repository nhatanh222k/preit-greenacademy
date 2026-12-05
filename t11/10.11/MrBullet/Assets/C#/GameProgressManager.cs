using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameProgressManager : MonoBehaviour
{
    // Hàm chung xử lý load scene dựa trên modeKey và tiền tố tên scene tương ứng
    private void PlayModeScene(string modeKey, string scenePrefix)
    {
        // Lấy số thứ tự màn chơi đã lưu của mode này (Mặc định là 1 nếu chơi lần đầu)
        int nextLevelIndex = PlayerPrefs.GetInt(modeKey + "_NextLevelIndex", 1);

        // Ghép tên scene theo đúng định dạng bạn yêu cầu (Ví dụ: Stage1, G-Stage1, H-Stage1)
        string sceneName = scenePrefix + nextLevelIndex;

        // Kiểm tra xem Scene có tồn tại trong Build Settings hay không
        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            // Nếu không tìm thấy (ví dụ vượt quá số màn hiện có), quay về màn 1 của mode đó
            Debug.LogWarning("Không tìm thấy scene " + sceneName + ", quay về " + scenePrefix + "1.");
            SceneManager.LoadScene(scenePrefix + "1");
        }
    }

    // Nút Play Mode 1 (Tiền tố scene là "Stage")
    public void PlayMode1()
    {
        PlayModeScene("Mode1", "Stage");
    }

    // Nút Play Mode 2 (Tiền tố scene là "G-Stage")
    public void PlayMode2()
    {
        PlayModeScene("Mode2", "G-Stage");
    }

    // Nút Play Mode 3 (Tiền tố scene là "H-Stage")
    public void PlayMode3()
    {
        PlayModeScene("Mode3", "H-Stage");
    }
}