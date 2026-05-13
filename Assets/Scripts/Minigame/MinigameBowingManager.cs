using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.Events;

public class MinigameBowingManager : MonoBehaviour
{
    [Header("UI Elements")]
    public RectTransform handImage; 
    public Slider rhythmSlider; 
    public RectTransform targetZone; 
    
    [Header("Color Feedback")]
    public Image targetZoneImage; // Kéo TargetZone vào đây
    public Image cursorImage; // Kéo cục Handle (con chạy) vào đây
    public Color normalZoneColor = Color.green;
    public Color successZoneColor = Color.white; // Màu chớp lên khi trúng
    public Color normalCursorColor = Color.yellow;
    public Color failCursorColor = Color.red; // Màu chớp lên khi trượt

    [Header("Settings")]
    public float cursorSpeed = 1.5f; 
    [Range(0.1f, 0.5f)] public float targetZoneWidthPercent = 0.2f; 
    public float bowDistance = 150f; 
    public float bowDuration = 0.2f; 
    public int requiredHits = 3; 

    [Header("Events")]
    public UnityEvent onMinigame2Complete;

    private bool movingRight = true;
    private bool isBowing = false;
    private bool isGameActive = false;
    private int currentHits = 0;

    private Vector2 originalHandPos;
    public GameObject instructionText;
    public Image backgroundImage; // Kéo chính cái Minigame2_Panel vào đây
    public Sprite completedBackground; // Kéo tấm ảnh "đã cắm nhang" vào đây

    void OnEnable()
    {
        if (handImage != null) {
            handImage.gameObject.SetActive(true); 
            originalHandPos = handImage.anchoredPosition;
        }

        if (rhythmSlider != null) rhythmSlider.gameObject.SetActive(true);

        currentHits = 0;
        
        rhythmSlider.minValue = 0f;
        rhythmSlider.maxValue = 1f;
        rhythmSlider.value = 0f;
        
        movingRight = true;
        isGameActive = true;
        
        // Reset màu sắc mặc định
        if (targetZoneImage != null) targetZoneImage.color = normalZoneColor;
        if (cursorImage != null) cursorImage.color = normalCursorColor;

        if (instructionText != null) instructionText.SetActive(true);
        
        RespawnTargetZone();
    }

    void Update()
    {
        if (!isGameActive) return;

        // BÍ KÍP: Chỉ cho thanh chạy di chuyển khi KHÔNG PHẢI đang lạy
        // Điều này tạo ra "Freeze frame" giúp player nhìn rõ kết quả đúng/sai
        if (!isBowing)
        {
            if (movingRight)
            {
                rhythmSlider.value += Time.deltaTime * cursorSpeed;
                if (rhythmSlider.value >= 1f)
                {
                    movingRight = false;
                    RespawnTargetZone(); 
                }
            }
            else
            {
                rhythmSlider.value -= Time.deltaTime * cursorSpeed;
                if (rhythmSlider.value <= 0f)
                {
                    movingRight = true;
                    RespawnTargetZone(); 
                }
            }
        }

        bool isSpacePressed = false;
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) isSpacePressed = true;

        if (isSpacePressed && !isBowing)
        {
            CheckHit();
        }
    }

    private void RespawnTargetZone()
    {
        float randomStart = Random.Range(0f, 1f - targetZoneWidthPercent);
        
        targetZone.anchorMin = new Vector2(randomStart, 0);
        targetZone.anchorMax = new Vector2(randomStart + targetZoneWidthPercent, 1);
        targetZone.offsetMin = Vector2.zero; 
        targetZone.offsetMax = Vector2.zero;
    }

    private void CheckHit()
    {
        float targetMin = targetZone.anchorMin.x;
        float targetMax = targetZone.anchorMax.x;

        if (rhythmSlider.value >= targetMin && rhythmSlider.value <= targetMax)
        {
            StartCoroutine(BowRoutine(true));
        }
        else
        {
            StartCoroutine(BowRoutine(false));
        }
    }

    private IEnumerator BowRoutine(bool isHit)
    {
        isBowing = true; 

        // 1. ĐỔI MÀU BÁO HIỆU NGAY LẬP TỨC
        if (isHit)
        {
            if (targetZoneImage != null) targetZoneImage.color = successZoneColor;
        }
        else
        {
            if (cursorImage != null) cursorImage.color = failCursorColor;
        }

        // 2. DIỄN HOẠT VÁI LẠY (CHỈ KHI BẤM TRÚNG)
        if (isHit)
        {
            Vector2 targetPos = originalHandPos + new Vector2(0, -bowDistance);
            float timer = 0f;
            
            // Tay chúi xuống
            while (timer < bowDuration)
            {
                timer += Time.deltaTime;
                handImage.anchoredPosition = Vector2.Lerp(originalHandPos, targetPos, timer / bowDuration);
                yield return null;
            }

            timer = 0f;
            
            // Tay đưa lên
            while (timer < bowDuration)
            {
                timer += Time.deltaTime;
                handImage.anchoredPosition = Vector2.Lerp(targetPos, originalHandPos, timer / bowDuration);
                yield return null;
            }

            handImage.anchoredPosition = originalHandPos; 
        }
        else
        {
            // NẾU BẤM TRƯỢT: Không lạy, chỉ đứng yên chớp đỏ 0.2 giây (bằng thời gian lạy) để phạt nhịp
            yield return new WaitForSeconds(bowDuration);
        }

        // 3. TRẢ LẠI MÀU MẶC ĐỊNH
        if (targetZoneImage != null) targetZoneImage.color = normalZoneColor;
        if (cursorImage != null) cursorImage.color = normalCursorColor;

        // 4. KIỂM TRA ĐIỀU KIỆN THẮNG
        if (isHit)
        {
            if (instructionText != null && instructionText.activeSelf)
            {
                instructionText.SetActive(false);
            }

            currentHits++;
            Debug.Log("Lạy thành công: " + currentHits + "/" + requiredHits);
            
            if (currentHits >= requiredHits)
            {
                isGameActive = false;
                if (backgroundImage != null && completedBackground != null)
                {
                    backgroundImage.sprite = completedBackground;
                }

                if (handImage != null)
                {
                    handImage.gameObject.SetActive(false);
                }

                if (rhythmSlider != null)
                {
                    rhythmSlider.gameObject.SetActive(false);
                }

                // Đợi một chút để người chơi thấy ảnh đã đổi rồi mới chạy Event kết thúc
                yield return new WaitForSeconds(1f);

                if (onMinigame2Complete != null) onMinigame2Complete.Invoke();
            }
        }

        isBowing = false; // Mở khóa cho nhịp tiếp theo
    }
}