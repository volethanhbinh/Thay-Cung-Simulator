using UnityEngine;
using UnityEngine.UI; // Cần thư viện này để thao tác với UI

public class SoundToggle : MonoBehaviour
{
    [Header("UI References")]
    public Image soundButtonImage; // Kéo component Image của nút âm thanh vào đây

    [Header("Sprites")]
    public Sprite soundOnSprite;   // Kéo hình ảnh trạng thái BẬT vào đây
    public Sprite soundOffSprite;  // Kéo hình ảnh trạng thái TẮT vào đây

    private bool isSoundOn = true; // Biến lưu trạng thái hiện tại

    // Hàm này sẽ được gọi khi bạn bấm nút
    public void ToggleSound()
    {
        isSoundOn = !isSoundOn; // Đảo ngược trạng thái (True thành False, False thành True)

        if (isSoundOn)
        {
            soundButtonImage.sprite = soundOnSprite;
            // TODO: Thêm code bật âm thanh game ở đây
            Debug.Log("Sound is ON");
        }
        else
        {
            soundButtonImage.sprite = soundOffSprite;
            // TODO: Thêm code tắt âm thanh game ở đây
            Debug.Log("Sound is OFF");
        }
    }
}