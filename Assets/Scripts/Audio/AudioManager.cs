using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Nguồn phát âm thanh (Audio Sources)")]
    public AudioSource bgmSource; // Loa phát nhạc nền
    public AudioSource sfxSource; // Loa phát hiệu ứng (bùm, chéo, click...)
    public AudioSource ambienceSource; // Loa phát âm thanh môi trường (gió, nước chảy, tiếng bước chân...)
    public AudioSource dialogueSfxSource; // Loa phát hiệu ứng đặc biệt của câu thoại (nếu có)
    void Awake()
    {
        // Kỹ thuật Singleton: Đảm bảo chỉ có 1 AudioManager tồn tại xuyên suốt game
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Không bị hủy khi chuyển Scene
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void StopBGM()
    {
        bgmSource.Stop();
        bgmSource.clip = null;
    }

    // 1. Hàm phát Nhạc Nền (Chạy lặp đi lặp lại)
    public void PlayBGM(AudioClip bgmClip)
    {
        if (bgmClip == null) return;
        
        // Nếu nhạc này đang bật rồi thì không bật lại để tránh bị giật từ đầu
        if (bgmSource.clip == bgmClip) return; 

        bgmSource.clip = bgmClip;
        bgmSource.Play();
    }

    // 2. Hàm phát Hiệu Ứng (Chạy 1 lần rồi tắt)
    public void PlaySFX(AudioClip sfxClip)
    {
        if (sfxClip == null) return;
        sfxSource.PlayOneShot(sfxClip); // PlayOneShot cho phép âm thanh đè lên nhau (ví dụ: bấm phím liên tục)
    }

    public void PlayAmbience(AudioClip ambienceClip)
    {
        if (ambienceClip == null) return;
        
        // Thường ambience sẽ chạy lặp lại
        ambienceSource.clip = ambienceClip;
        ambienceSource.loop = true; 
        ambienceSource.Play();
    }

    public void PlayDialogueSFX(AudioClip clip)
    {
        if (clip == null) return;
        dialogueSfxSource.clip = clip;
        dialogueSfxSource.Play(); // Dùng Play() thường để có thể Stop() được
    }

    public void StopDialogueSFX()
    {
        if (dialogueSfxSource != null)
        {
            dialogueSfxSource.Stop();
        }
    }
}