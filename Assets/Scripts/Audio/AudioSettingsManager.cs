using UnityEngine;
using UnityEngine.UI; // Dùng cho Slider
using UnityEngine.Audio; // Dùng cho Audio Mixer

public class AudioSettingsManager : MonoBehaviour
{
    [Header("Mixer Tổng")]
    public AudioMixer mainMixer;

    [Header("Các thanh trượt UI")]
    public Slider masterSlider;
    public Slider bgmSlider;
    public Slider sfxSlider;

    void Start()
    {
        // Kiểm tra xem hệ thống đã lưu mức âm lượng cũ chưa, chưa có thì mặc định là 1 (to nhất)
        masterSlider.value = PlayerPrefs.GetFloat("MasterVolume", 1f);
        bgmSlider.value = PlayerPrefs.GetFloat("BGMVolume", 1f);
        sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 1f);

        // Gắn sự kiện: Bất cứ khi nào người chơi kéo thanh trượt, tự động gọi hàm SetVolume
        masterSlider.onValueChanged.AddListener(SetMasterVolume);
        bgmSlider.onValueChanged.AddListener(SetBGMVolume);
        sfxSlider.onValueChanged.AddListener(SetSFXVolume);
    }

    // --- CÁC HÀM XỬ LÝ ÂM THANH ---
    
    // Bí quyết: Âm thanh trong game tính theo đơn vị Decibel (hàm logarit), 
    // nên ta dùng công thức Mathf.Log10(value) * 20 để âm lượng tăng giảm thuận tai nhất.
    
    public void SetMasterVolume(float value)
    {
        mainMixer.SetFloat("MasterVol", Mathf.Log10(value) * 20);
        PlayerPrefs.SetFloat("MasterVolume", value); // Lưu lại luôn để lần sau mở game không bị mất
    }

    public void SetBGMVolume(float value)
    {
        mainMixer.SetFloat("BGMVol", Mathf.Log10(value) * 20);
        PlayerPrefs.SetFloat("BGMVolume", value);
    }

    public void SetSFXVolume(float value)
    {
        mainMixer.SetFloat("SFXVol", Mathf.Log10(value) * 20);
        PlayerPrefs.SetFloat("SFXVolume", value);
    }
}