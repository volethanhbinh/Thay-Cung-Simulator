using UnityEngine;
using UnityEngine.UI; 

public class AudioSettingsManager : MonoBehaviour
{
    [Header("Các thanh trượt UI")]
    public Slider masterSlider;
    public Slider bgmSlider;
    public Slider sfxSlider;

    void Start()
    {
        // 1. Kéo thanh trượt về đúng vị trí đã lưu
        if (masterSlider != null) masterSlider.value = PlayerPrefs.GetFloat("MasterVolume", 1f);
        if (bgmSlider != null) bgmSlider.value = PlayerPrefs.GetFloat("BGMVolume", 1f);
        if (sfxSlider != null) sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 1f);

        // 2. Gắn sự kiện: Hễ kéo trượt là đổi Volume
        if (masterSlider != null) masterSlider.onValueChanged.AddListener(SetMasterVolume);
        if (bgmSlider != null) bgmSlider.onValueChanged.AddListener(SetBGMVolume);
        if (sfxSlider != null) sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        
        // 3. Áp dụng ngay âm lượng lúc vừa mở game
        ApplySavedVolumes();
    }

    private void ApplySavedVolumes()
    {
        SetMasterVolume(PlayerPrefs.GetFloat("MasterVolume", 1f));
        SetBGMVolume(PlayerPrefs.GetFloat("BGMVolume", 1f));
        SetSFXVolume(PlayerPrefs.GetFloat("SFXVolume", 1f));
    }

    // --- CÁC HÀM VẶN VOLUME TRỰC TIẾP ---
    
    public void SetMasterVolume(float value)
    {
        AudioListener.volume = value; // Chỉnh âm lượng Master toàn game
        PlayerPrefs.SetFloat("MasterVolume", value); 
    }

    public void SetBGMVolume(float value)
    {
        // Vặn trực tiếp cái AudioSource BGM của ông trùm
        if (AudioManager.Instance != null && AudioManager.Instance.bgmSource != null)
        {
            AudioManager.Instance.bgmSource.volume = value;
        }
        PlayerPrefs.SetFloat("BGMVolume", value);
    }

    public void SetSFXVolume(float value)
    {
        // Vặn trực tiếp cái AudioSource SFX của ông trùm
        if (AudioManager.Instance != null && AudioManager.Instance.sfxSource != null)
        {
            AudioManager.Instance.sfxSource.volume = value;
        }
        PlayerPrefs.SetFloat("SFXVolume", value);
    }
}