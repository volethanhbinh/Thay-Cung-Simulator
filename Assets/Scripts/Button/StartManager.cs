using UnityEngine;
using UnityEngine.SceneManagement; 

public class StartManager : MonoBehaviour
{
    [Header("Cài đặt Scene")]
    public string storySceneName; // Bạn gõ tên scene Intro vào đây
    public string gameSceneName = "GameScene"; // Nhập tên scene ván game chính vào đây

    [Header("Giao diện Nút bấm")]
    [SerializeField] private GameObject btnStart;
    [SerializeField] private GameObject btnContinue;
    [SerializeField] private GameObject btnNewGame;

    void Start()
    {
        // Kiểm tra xem hệ thống đã từng lưu cái tên nào chưa
        if (PlayerPrefs.HasKey("PlayerName"))
        {
            // NẾU CÓ: Hiện nút Chơi tiếp & Chơi lại, Ẩn nút Start ban đầu
            btnStart.SetActive(false);
            btnContinue.SetActive(true);
            btnNewGame.SetActive(true);
        }
        else
        {
            // NẾU KHÔNG CÓ: Người mới tinh -> Chỉ hiện nút Start
            btnStart.SetActive(true);
            btnContinue.SetActive(false);
            btnNewGame.SetActive(false);
        }
    }

    // Hàm này gắn cho nút "Start" (người mới) VÀ nút "Chơi lại" (người cũ)
    public void ChuyenSangStory()
    {
        Debug.Log("Xóa dữ liệu cũ (nếu có) và bắt đầu mới: " + storySceneName);
        
        // Xóa toàn bộ dữ liệu (tên, tiền bạc, level...) để làm ván mới
        PlayerPrefs.DeleteAll(); 
        
        // Chuyển sang scene Intro/Story
        SceneManager.LoadScene(storySceneName);
    }

    // Hàm này gắn cho nút "Chơi tiếp"
    public void OnClickContinue()
    {
        Debug.Log("Tải lại dữ liệu cũ, bay thẳng vào game: " + gameSceneName);
        
        // Bỏ qua Intro, nhảy thẳng vào ván game chính
        SceneManager.LoadScene(gameSceneName);
    }
}