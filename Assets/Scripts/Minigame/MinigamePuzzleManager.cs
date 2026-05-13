using UnityEngine;
using TMPro; 
using System.Collections;
using UnityEngine.Events;

[System.Serializable]
public class PuzzleStep
{
    public string stepName; 
    public DraggableItem correctItem; 
    
    // THAY ĐỔI: Chuyển từ 1 ô duy nhất thành một danh sách (Mảng) các ô
    public ItemSlot[] correctSlots; 

    [TextArea] public string hintDialogue; 
    [TextArea] public string successDialogue; 
    [TextArea] public string failDialogue; 

    // Bộ nhớ đệm để tránh lỗi Missing
    [HideInInspector] public string cachedItemName; 
}

public class MinigamePuzzleManager : MonoBehaviour
{
    public static MinigamePuzzleManager Instance;

    [Header("Giao diện Thoại")]
    public TextMeshProUGUI dialogueText;

    [Header("Kịch bản Giải đố")]
    public PuzzleStep[] steps; 
    private int currentStepIndex = 0; 
    private bool isWaitingForNextStep = false; 
    private Coroutine failCoroutine; 
    [Header("Sự kiện Chiến thắng")]
    public UnityEvent onMinigameComplete;

    void Awake()
    {
        if (Instance == null) Instance = this;

        // BƯỚC QUAN TRỌNG: Học thuộc lòng tên các món đồ ngay khi game vừa load
        // Để dù món đồ gốc có bị xóa, Thầy vẫn nhớ tên nó để so sánh
        foreach (var step in steps)
        {
            if (step.correctItem != null)
            {
                step.cachedItemName = step.correctItem.name; 
            }
        }
    }

    void OnEnable()
    {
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

    public void CheckPlacement(DraggableItem droppedItem, ItemSlot targetSlot)
    {
        if (currentStepIndex >= steps.Length || isWaitingForNextStep) return;

        PuzzleStep currentStep = steps[currentStepIndex];

        // 1. Kiểm tra nếu thả vào mặt bàn
        if (targetSlot.transform.parent.name.Contains("Table") || targetSlot.transform.parent.name.Contains("Grid_Slots_Table"))
        {
            // KIỂM TRA SLOT: Xem cái ô người chơi vừa thả có nằm trong danh sách "Các ô đúng" không?
            bool isCorrectSlot = false;
            foreach (var slot in currentStep.correctSlots)
            {
                if (targetSlot == slot)
                {
                    isCorrectSlot = true;
                    break;
                }
            }

            // SO SÁNH: Đúng Tên (đã lưu) + Đúng Slot (nằm trong mảng)
            if (droppedItem.name == currentStep.cachedItemName && isCorrectSlot)
            {
                if (failCoroutine != null) StopCoroutine(failCoroutine);

                UpdateDialogue(currentStep.successDialogue);
                droppedItem.isLocked = true; // Khóa món đồ lại
                
                StartCoroutine(GoToNextStepRoutine());
            }
            else
            {
                if (failCoroutine != null) StopCoroutine(failCoroutine); 
                failCoroutine = StartCoroutine(ShowFailAndRevert(currentStep.failDialogue, currentStep.hintDialogue));
            }
        }
        else if (targetSlot.transform.parent.name == "InventoryPanel" || targetSlot.transform.parent.name.Contains("Content"))
        {
            if (failCoroutine != null) StopCoroutine(failCoroutine); 
            UpdateDialogue(currentStep.hintDialogue);
        }
    }

    private IEnumerator ShowFailAndRevert(string failMsg, string hintMsg)
    {
        UpdateDialogue(failMsg);
        yield return new WaitForSecondsRealtime(0.5f);
        if (!isWaitingForNextStep)
        {
            UpdateDialogue(hintMsg);
        }
    }

    private IEnumerator GoToNextStepRoutine()
    {
        isWaitingForNextStep = true;
        yield return new WaitForSecondsRealtime(0.5f);

        currentStepIndex++;

        if (currentStepIndex < steps.Length)
        {
            UpdateDialogue(steps[currentStepIndex].hintDialogue);
            isWaitingForNextStep = false;
        }
        else
        {
            // ĐÃ HOÀN THÀNH TẤT CẢ CÁC BƯỚC!
            UpdateDialogue("Tốt lắm! Mâm cúng đã hoàn tất. Tiếp theo hãy thắp hương đi nào!");

            // Đợi 1.5 giây cho người chơi kịp đọc câu khen ngợi
            yield return new WaitForSecondsRealtime(1.5f); 

            // 1. Tự động đóng bảng Minigame 1 lại bằng hiệu ứng thu nhỏ
            MinigameManager minigameManager = FindObjectOfType<MinigameManager>();
            if (minigameManager != null) minigameManager.CloseMinigame();

            // Đợi thêm 0.3s cho hiệu ứng đóng chạy xong rồi mới kích hoạt thoại ngoài game
            yield return new WaitForSecondsRealtime(0.3f);

            // 2. Kích hoạt sự kiện nối kịch bản
            if (onMinigameComplete != null) onMinigameComplete.Invoke();
        }
    }
}