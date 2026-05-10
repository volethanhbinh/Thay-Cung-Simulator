using UnityEngine;
using UnityEngine.InputSystem; 
using System.Collections; 

public class MinigameManager : MonoBehaviour
{
    public static bool isPlayingMinigame = false; 

    [Header("Giao diện Minigame")]
    public GameObject minigamePanel; 
    public Transform minigameContent; 

    [Header("Hiệu ứng Pop-up")]
    public float popUpDuration = 0.25f; 
    public AnimationCurve popUpCurve; 

    private Vector3 originalScale; 
    
    // Thêm biến này để khóa nút bấm khi đang chạy Animation, chống bug spam nút
    private bool isAnimating = false; 

    void Start()
    {
        if (minigameContent != null)
        {
            originalScale = minigameContent.localScale;
        }

        if (minigamePanel != null)
        {
            minigamePanel.SetActive(false);
        }
        isPlayingMinigame = false; 
    }

    void Update()
    {
        // Chỉ nhận nút ESC nếu đang mở bảng VÀ KHÔNG PHẢI ĐANG CHẠY ANIMATION
        if (isPlayingMinigame && !isAnimating && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseMinigame(); 
        }
    }

    public void StartMinigame()
    {
        if (minigamePanel != null && !isAnimating)
        {
            minigamePanel.SetActive(true); 
            Time.timeScale = 0f; 
            isPlayingMinigame = true; 
            
            StartCoroutine(PopUpAnimation());
        }
    }

    private IEnumerator PopUpAnimation()
    {
        isAnimating = true; // Khóa không cho bấm phím khác
        float timer = 0f;
        minigameContent.localScale = Vector3.zero; 

        while (timer < popUpDuration)
        {
            timer += Time.unscaledDeltaTime; 
            float progress = timer / popUpDuration; 
            float curveValue = popUpCurve.Evaluate(progress); 

            minigameContent.localScale = originalScale * curveValue;
            yield return null; 
        }

        minigameContent.localScale = originalScale; 
        isAnimating = false; // Mở khóa
    }

    public void CloseMinigame()
    {
        if (minigamePanel != null && !isAnimating)
        {
            // Thay vì tắt luôn, ta gọi Coroutine thu nhỏ
            StartCoroutine(PopOutAnimation());
        }
    }

    // --- HÀM ANIMATION TẮT MỚI THÊM ---
    private IEnumerator PopOutAnimation()
    {
        isAnimating = true; // Khóa nút
        float timer = 0f;
        
        // Trả lại thời gian cho game chạy tiếp luôn cho cảm giác mượt mà không bị khựng
        Time.timeScale = 1f; 

        while (timer < popUpDuration)
        {
            timer += Time.unscaledDeltaTime; 
            float progress = timer / popUpDuration; 

            // Dùng Vector3.Lerp để thu nhỏ trơn tru theo đường thẳng (từ To về 0)
            // (Không dùng Curve ở đây vì nếu xài Curve dội ngược nhìn nó sẽ bị phình to ra rồi mới teo lại, rất kỳ)
            minigameContent.localScale = Vector3.Lerp(originalScale, Vector3.zero, progress);
            
            yield return null; 
        }

        // Đợi thu nhỏ xong (về 0) rồi mới chính thức tắt phông nền đen
        minigamePanel.SetActive(false); 
        
        isPlayingMinigame = false; // Hạ cờ
        isAnimating = false; // Mở khóa
    }
}