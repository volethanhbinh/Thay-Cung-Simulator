using UnityEngine;

public class GameSceneManager : MonoBehaviour
{
    [Header("Âm thanh môi trường")]
    public AudioClip birdSound;

    void Start()
    {
        if (AudioManager.Instance != null)
        {
            // 1. Tắt nhạc nền từ Intro/Menu mang sang
            AudioManager.Instance.StopBGM();

            // 2. Bật tiếng chim/côn trùng
            // Nếu bạn muốn phát nhiều âm thanh cùng lúc, bạn có thể tạo thêm loa 
            // hoặc gọi PlayOneShot nếu đó là các tiếng lẻ tẻ
            AudioManager.Instance.PlayAmbience(birdSound);
            
        }
    }
}