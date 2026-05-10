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

    // --- THÊM BIẾN NÀY ĐỂ LIÊN KẾT VỚI SCRIPT CHỮ ---
    [Header("Quản lý cốt truyện")]
    [SerializeField] private StorySequenceManager storyManager; 

    private bool isWaitingForName = false; 

    void Start()
    {
        if (nameInputPanel != null) nameInputPanel.SetActive(false);
        StartCoroutine(WaitAndShowInput());
    }

    IEnumerator WaitAndShowInput()
    {
        yield return new WaitForSeconds(introDuration);
        
        // Nếu chạy hết giờ mà không skip, cũng phải tắt chữ đi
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

            // --- BÁO CHO SCRIPT CHỮ BIẾT ĐỂ TẮT NGAY LẬP TỨC ---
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

        SceneManager.LoadScene(nextSceneName);
    }
}