using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections;

public class ESCManager : MonoBehaviour
{
    [Header("Cài đặt Chức năng")]
    public bool isMainMenu = false;
    public string mainMenuSceneName = "MainMenu"; 

    [Header("Giao diện UI")]
    public GameObject darkBackgroundPanel; 
    public Transform popUpBox; 

    [Header("Hiệu ứng Pop-up")]
    public float popUpDuration = 0.25f; 
    public AnimationCurve popUpCurve; 

    private bool isPanelOpen = false;
    
    // Thêm biến này để "nhớ" kích thước gốc của bảng
    private Vector3 originalScale; 

    void Start()
    {
        // Ghi nhớ tỷ lệ gốc của hộp nội dung ngay khi game vừa bật
        if (popUpBox != null)
        {
            originalScale = popUpBox.localScale;
        }

        if (darkBackgroundPanel != null)
        {
            darkBackgroundPanel.SetActive(false);
        }
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (!isPanelOpen) OpenPanel(); 
            else ClosePanel(); 
        }
    }

    public void OpenPanel()
    {
        isPanelOpen = true;
        darkBackgroundPanel.SetActive(true);
        Time.timeScale = 0f; 
        
        StartCoroutine(PopUpAnimation());
    }

    private IEnumerator PopUpAnimation()
    {
        float timer = 0f;
        popUpBox.localScale = Vector3.zero; 

        while (timer < popUpDuration)
        {
            timer += Time.unscaledDeltaTime; 
            float progress = timer / popUpDuration; 
            float curveValue = popUpCurve.Evaluate(progress); 

            // Nhân độ nảy của đường cong với TỶ LỆ GỐC của bạn
            popUpBox.localScale = originalScale * curveValue;
            
            yield return null; 
        }

        // Trả bảng về đúng kích thước ban đầu bạn đã cài đặt
        popUpBox.localScale = originalScale; 
    }

    public void ClosePanel()
    {
        isPanelOpen = false;
        darkBackgroundPanel.SetActive(false);
        Time.timeScale = 1f; 
    }

    public void ConfirmAction()
    {
        Time.timeScale = 1f; 
        if (isMainMenu) Application.Quit(); 
        else SceneManager.LoadScene(mainMenuSceneName);
    }
}