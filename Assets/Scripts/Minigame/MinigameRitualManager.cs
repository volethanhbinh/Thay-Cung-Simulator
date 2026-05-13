using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEngine.Events;

public enum RitualAction { Vai, Lay }

public class MinigameRitualManager : MonoBehaviour
{
    public static MinigameRitualManager Instance;

    [Header("Animation & Cooldown")]
    public Animator playerAnimator; 
    public string vaiTrigger = "Vai"; 
    public string layTrigger = "Lay"; 
    public float actionCooldown = 1.2f; 
    private float lastActionTime = 0f;

    [Header("Cấu hình kịch bản")]
    // Kịch bản chuẩn: Q, Q, Q, E, E, E, E (3 Vái, 4 Lạy)
    private List<RitualAction> targetSequence = new List<RitualAction> {
        RitualAction.Vai, RitualAction.Vai, RitualAction.Vai,
        RitualAction.Lay, RitualAction.Lay, RitualAction.Lay, RitualAction.Lay
    };

    private List<RitualAction> playerSequence = new List<RitualAction>();
    
    [Header("Trạng thái")]
    public bool isInputEnabled = false;
    private int maxInputs = 7;

    [Header("Thoại và Sự kiện")]
    public DialogueLine[] failThought; 
    public UnityEvent onComplete;

    void Awake() 
    {
        if (Instance == null) Instance = this;
    }

    void Update()
    {
        if (!isInputEnabled) return;

        // Khóa phím nếu chưa hết thời gian chờ (Cooldown)
        if (Time.time - lastActionTime < actionCooldown) return;

        // Nhấn Q để Vái
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            lastActionTime = Time.time; 
            if (playerAnimator != null) playerAnimator.SetTrigger(vaiTrigger); 
            AddAction(RitualAction.Vai);
        }
        // Nhấn E để Lạy
        else if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            lastActionTime = Time.time; 
            if (playerAnimator != null) playerAnimator.SetTrigger(layTrigger); 
            AddAction(RitualAction.Lay);
        }
    }

    void AddAction(RitualAction action)
    {
        playerSequence.Add(action);
        Debug.Log("Thao tác: " + action + " (Tổng: " + playerSequence.Count + "/7)");
        
        if (playerSequence.Count >= maxInputs)
        {
            // VÁ LỖI 1: Tạm khóa phím ngay lập tức để người chơi không spam dư phím thứ 8
            isInputEnabled = false; 
            
            // Đợi Animation cuối cùng kịp chạy xong rồi mới check kết quả
            Invoke(nameof(CheckResult), actionCooldown);
        }
    }

    void CheckResult()
    {
        bool isCorrect = true;
        for (int i = 0; i < targetSequence.Count; i++)
        {
            if (playerSequence[i] != targetSequence[i])
            {
                isCorrect = false;
                break;
            }
        }

        if (isCorrect)
        {
            // Nếu đúng, phím vẫn đang khóa, kích hoạt sự kiện Win
            Debug.Log("Vượt qua Minigame 3!");
            onComplete.Invoke();
        }
        else
        {
            // Thất bại: Xóa danh sách cũ
            playerSequence.Clear();
            
            if (DialogueManager.Instance != null)
            {
                // VÁ LỖI 2: Tự động gài số (UnityEvent) để khi nào tắt thoại thất bại, phím mới được mở lại
                UnityEvent onFailEnd = new UnityEvent();
                onFailEnd.AddListener(EnableInput);
                
                DialogueManager.Instance.StartDialogue(failThought, onFailEnd);
            }
            else
            {
                EnableInput(); 
            }
        }
    }

    public void EnableInput()
    {
        isInputEnabled = true;
        playerSequence.Clear();
        lastActionTime = 0f; // Reset thời gian chờ để sau khi tắt thoại là bấm được ngay
    }
}