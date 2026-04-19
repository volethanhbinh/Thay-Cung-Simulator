using UnityEngine;
using UnityEngine.SceneManagement; // Bắt buộc phải có thư viện này để chuyển cảnh

public class StartManager : MonoBehaviour
{
    [Header("Intro")]
    public string storySceneName; // Bạn sẽ gõ tên scene Story vào Inspector

    // LƯU Ý QUAN TRỌNG: Hàm này BẮT BUỘC phải có chữ "public" ở đầu
    // Nếu không có "public", nút bấm trong Unity sẽ không nhìn thấy hàm này để gọi.
    public void ChuyenSangStory()
    {
        Debug.Log("Bắt đầu chuyển cảnh sang: " + storySceneName);
        SceneManager.LoadScene(storySceneName);
    }
}