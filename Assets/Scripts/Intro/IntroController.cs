using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro; // Thêm thư viện này để dùng Input Field

public class IntroController : MonoBehaviour
{
    [SerializeField] private float introDuration = 5f; 
    [SerializeField] private string nextSceneName = "GameScene"; 

    [Header("UI Nhập Tên")]
    [SerializeField] private GameObject nameInputPanel; // Kéo NameInputPanel vào đây
    [SerializeField] private TMP_InputField nameInputField; // Kéo NameInputField vào đây

    private bool isWaitingForName = false; // Biến khóa skip khi đang gõ tên

    void Start()
    {
        // Chắc chắn rằng khung nhập tên bị ẩn lúc bắt đầu
        if (nameInputPanel != null) nameInputPanel.SetActive(false);

        StartCoroutine(WaitAndShowInput());
    }

    IEnumerator WaitAndShowInput()
    {
        yield return new WaitForSeconds(introDuration);
        ShowNameInput();
    }

    void Update()
    {
        // Nếu bảng tên đã hiện lên thì tắt chức năng Skip đi, tránh lỗi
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
            ShowNameInput(); // Thay vì LoadScene, giờ mình hiện bảng tên
        }
    }

    // Hàm gọi bảng nhập tên
    private void ShowNameInput()
    {
        isWaitingForName = true;
        nameInputPanel.SetActive(true);
        
        // Tự động focus vào ô gõ chữ, người chơi không cần dùng chuột click vào nữa
        nameInputField.Select();
        nameInputField.ActivateInputField();
    }

    // Hàm này sẽ được gọi khi người chơi bấm nút "Xác nhận"
    public void SaveNameAndPlay()
    {
        // Lấy chữ người chơi vừa gõ và xóa khoảng trắng ở 2 đầu (nếu có)
        string playerName = nameInputField.text.Trim();

        // Xử lý chống bug: Nếu người chơi lười không gõ gì mà bấm Xác nhận luôn
        if (string.IsNullOrEmpty(playerName))
        {
            playerName = "Vô Danh"; // Đặt một cái tên mặc định
        }

        // Lưu tên vào hệ thống bằng PlayerPrefs
        PlayerPrefs.SetString("PlayerName", playerName);
        PlayerPrefs.Save(); // Chốt lưu

        // Bây giờ mới chính thức vào game
        SceneManager.LoadScene(nextSceneName);
    }
}