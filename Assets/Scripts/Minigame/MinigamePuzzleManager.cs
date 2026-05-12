using UnityEngine;
using TMPro; // Dùng cho TextMeshPro
using System.Collections;

// Class này dùng để lưu thông tin của TỪNG BƯỚC giải đố
[System.Serializable]
public class PuzzleStep
{
    public string stepName; // Tên bước (để bạn dễ nhìn trên Unity)
    public DraggableItem correctItem; // Món đồ đúng
    public ItemSlot correctSlot; // Vị trí ô đúng trên bàn

    [TextArea] public string hintDialogue; // Thoại hướng dẫn ("Đặt bát hương ở giữa nhé")
    [TextArea] public string successDialogue; // Thoại khen ("Chuẩn rồi con trai!")
    [TextArea] public string failDialogue; // Thoại chê ("Sai bét, đặt lại đi")
}

public class MinigamePuzzleManager : MonoBehaviour
{
    public static MinigamePuzzleManager Instance; // Cầu nối để các file khác gọi

    [Header("Giao diện Thoại")]
    public TextMeshProUGUI dialogueText; // Kéo Text của NPC vào đây

    [Header("Kịch bản Giải đố")]
    public PuzzleStep[] steps; // Danh sách các bước
    private int currentStepIndex = 0; // Đang ở bước mấy

    private bool isWaitingForNextStep = false; // Khóa không cho kéo thả khi đang chạy thoại khen

    void Awake()
    {
        // Khởi tạo Singleton
        if (Instance == null) Instance = this;
    }

    void OnEnable()
    {
        // Khi Minigame bật lên, bắt đầu từ bước 0 và đọc thoại hướng dẫn
        currentStepIndex = 0;
        isWaitingForNextStep = false;
        if (steps.Length > 0)
        {
            UpdateDialogue(steps[currentStepIndex].hintDialogue);
        }
    }

    private void UpdateDialogue(string text)
    {
        if (dialogueText != null) dialogueText.text = text;
    }

    // Hàm này sẽ được gọi mỗi khi bạn THẢ một món đồ vào 1 ô bất kỳ
    public void CheckPlacement(DraggableItem droppedItem, ItemSlot targetSlot)
    {
        if (currentStepIndex >= steps.Length || isWaitingForNextStep) return;

        PuzzleStep currentStep = steps[currentStepIndex];

        // 1. Nếu thả vào mặt bàn (Table)
        if (targetSlot.transform.parent.name.Contains("Table") || targetSlot.transform.parent.name.Contains("Grid_Slots_Table")) // Chú ý: Tên object chứa các ô trên bàn phải đúng là "Table"
        {
            // Kiểm tra xem ĐÚNG ĐỒ và ĐÚNG VỊ TRÍ không?
            if (droppedItem.name == currentStep.correctItem.name && targetSlot == currentStep.correctSlot)
            {
                // ĐÚNG RỒI!
                UpdateDialogue(currentStep.successDialogue);
                
                // Khóa chết món đồ, không cho kéo đi nữa
                droppedItem.isLocked = true;
                
                // Chuyển sang bước tiếp theo sau 2 giây (để người chơi kịp đọc thoại khen)
                StartCoroutine(GoToNextStepRoutine());
            }
            else
            {
                // SAI RỒI! (Sai đồ HOẶC sai vị trí)
                UpdateDialogue(currentStep.failDialogue);
            }
        }
        // 2. Nếu trả đồ lại vào Inventory
        else if (targetSlot.transform.parent.name == "InventoryPanel")
        {
            // Nhắc lại câu thoại hướng dẫn ban đầu
            UpdateDialogue(currentStep.hintDialogue);
        }
    }

    private IEnumerator GoToNextStepRoutine()
    {
        isWaitingForNextStep = true;
        yield return new WaitForSecondsRealtime(2f); // Đợi 2 giây (dùng Realtime vì timeScale đang = 0)

        currentStepIndex++; // Tăng bước lên 1

        if (currentStepIndex < steps.Length)
        {
            // Đọc hướng dẫn của bước mới
            UpdateDialogue(steps[currentStepIndex].hintDialogue);
            isWaitingForNextStep = false;
        }
        else
        {
            // ĐÃ HOÀN THÀNH TẤT CẢ CÁC BƯỚC!
            UpdateDialogue("Tốt lắm! Mâm cúng đã hoàn tất.");
            // Bạn có thể gọi hàm kết thúc minigame, tắt bảng, thưởng tiền... ở đây
        }
    }
}