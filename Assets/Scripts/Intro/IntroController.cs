using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro; 

public class IntroController : MonoBehaviour
{
    [SerializeField] private float introDuration = 5f; 
    [SerializeField] private string nextSceneName = "GameScene"; 

    [Header("UI Nhập Tên")]
    [SerializeField] private GameObject nameInputPanel; 
    [SerializeField] private TMP_InputField nameInputField; 

    [Header("Quản lý cốt truyện")]
    [SerializeField] private StorySequenceManager storyManager; 

    // --- THÊM PHẦN ÂM THANH INTRO ---
    [Header("Âm thanh Intro")]
    [SerializeField] private AudioClip templeBellSound; // Kéo file tiếng chuông vào đây

    private bool isWaitingForName = false; 

    void Start()
    {
        // 1. GỌI TIẾNG CHUÔNG NGAY KHI VÀO INTRO
        if (AudioManager.Instance != null && templeBellSound != null)
        {
            AudioManager.Instance.PlaySFX(templeBellSound);
            
            // Ép nhạc nền (đang chạy từ Menu) nhỏ xuống 40% để tiếng chuông nổi lên
            if(AudioManager.Instance.bgmSource != null)
            {
                AudioManager.Instance.bgmSource.volume = PlayerPrefs.GetFloat("BGMVolume", 1f) * 0.4f; 
            }
        }

        if (nameInputPanel != null) nameInputPanel.SetActive(false);
        StartCoroutine(WaitAndShowInput());
    }

    IEnumerator WaitAndShowInput()
    {
        yield return new WaitForSeconds(introDuration);
        
        if (storyManager != null) storyManager.StopStory(); 
        
        ShowNameInput();
    }

    void Update()
    {
        if (isWaitingForName) return;

        bool isSkipPressed = false;

        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
        {
            isSkipPressed = true;
        }
        
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            isSkipPressed = true;
        }

        if (isSkipPressed)
        {
            StopAllCoroutines(); 

            if (storyManager != null)
            {
                storyManager.StopStory();
            }

            ShowNameInput(); 
        }
    }

    private void ShowNameInput()
    {
        isWaitingForName = true;
        nameInputPanel.SetActive(true);
        nameInputField.Select();
        nameInputField.ActivateInputField();
    }

    public void SaveNameAndPlay()
    {
        string playerName = nameInputField.text.Trim();
        if (string.IsNullOrEmpty(playerName)) playerName = "Vô Danh"; 

        PlayerPrefs.SetString("PlayerName", playerName);
        PlayerPrefs.Save(); 

        // 2. KHÔI PHỤC LẠI ÂM LƯỢNG NHẠC TRƯỚC KHI VÀO GAME SCENE
        if (AudioManager.Instance != null && AudioManager.Instance.bgmSource != null)
        {
            // Trả lại đúng mức âm lượng mà người chơi đã cài đặt trong Setting
            AudioManager.Instance.bgmSource.volume = PlayerPrefs.GetFloat("BGMVolume", 1f);
        }

        SceneManager.LoadScene(nextSceneName);
    }
}