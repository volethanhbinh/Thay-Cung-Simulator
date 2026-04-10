using UnityEngine;

public class SettingManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject settingPanel; // Kéo GameObject chứa giao diện Setting của bạn vào đây

    private void Start()
    {
        // Đảm bảo khi mới vào game, bảng Setting luôn bị ẩn
        if (settingPanel != null)
        {
            settingPanel.SetActive(false);
        }
    }

    // Hàm này sẽ được gọi khi bấm nút Setting
    public void OpenSettingPanel()
    {
        if (settingPanel != null)
        {
            settingPanel.SetActive(true); // Bật bảng Setting lên
        }
    }

    // Bạn có thể dùng hàm này cho nút "X" (Đóng) ở trong bảng Setting
    public void CloseSettingPanel()
    {
        if (settingPanel != null)
        {
            settingPanel.SetActive(false); // Tắt bảng Setting đi
        }
    }
}