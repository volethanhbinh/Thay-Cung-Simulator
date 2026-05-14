using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem; // BẮT BUỘC THÊM THƯ VIỆN NÀY

public class CreditScroller : MonoBehaviour
{
    [Header("Cấu hình chữ chạy")]
    public RectTransform textToScroll; 
    public float scrollSpeed = 60f;    
    public float endYPosition = 1500f; 

    void Update()
    {
        // 1. Đẩy chữ đi lên đều đặn mỗi khung hình
        if (textToScroll != null)
        {
            textToScroll.anchoredPosition += Vector2.up * scrollSpeed * Time.deltaTime;

            // 2. Nếu chữ đã trôi qua khỏi giới hạn, tự động về Menu
            if (textToScroll.anchoredPosition.y > endYPosition)
            {
                GoToMainMenu();
            }
        }

        // 3. Đường tắt: Nhấn Chuột hoặc phím Space để Skip credit nhanh (DÙNG INPUT SYSTEM MỚI)
        bool isSkipPressed = false;

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            isSkipPressed = true;
        }
        
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            isSkipPressed = true;
        }

        if (isSkipPressed)
        {
            GoToMainMenu();
        }
    }

    public void GoToMainMenu()
    {
        // Nhớ đổi tên "MainMenu" thành tên Scene bắt đầu của bạn
        SceneManager.LoadScene("MainMenu"); 
    }
}