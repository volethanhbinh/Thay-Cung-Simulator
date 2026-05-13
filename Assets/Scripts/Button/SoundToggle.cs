using UnityEngine;
using UnityEngine.UI;

public class SoundToggle : MonoBehaviour
{
    [Header("UI References")]
    public Image soundButtonImage; 

    [Header("Sprites")]
    public Sprite soundOnSprite;   
    public Sprite soundOffSprite;  

    private bool isSoundOn = true; 

    void Start()
    {
        // Khi mở game, lấy lại trạng thái tắt/bật cũ (mặc định là 0 - đang bật)
        isSoundOn = PlayerPrefs.GetInt("IsMuted", 0) == 0;
        UpdateUIAndSound();
    }

    // Gắn hàm này vào sự kiện OnClick của nút
    public void ToggleSound()
    {
        isSoundOn = !isSoundOn; 
        
        // Lưu lại trạng thái để lần sau mở game vẫn nhớ
        PlayerPrefs.SetInt("IsMuted", isSoundOn ? 0 : 1);
        
        UpdateUIAndSound();
    }

    private void UpdateUIAndSound()
    {
        if (isSoundOn)
        {
            if (soundButtonImage != null) soundButtonImage.sprite = soundOnSprite;
            AudioListener.pause = false; // BẬT loa tổng
            Debug.Log("Sound is ON");
        }
        else
        {
            if (soundButtonImage != null) soundButtonImage.sprite = soundOffSprite;
            AudioListener.pause = true; // TẮT loa tổng
            Debug.Log("Sound is OFF");
        }
    }
}