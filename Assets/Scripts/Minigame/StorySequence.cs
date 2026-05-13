using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class StorySequence : MonoBehaviour
{
    [Header("Chuyển đổi Panel (Dành cho Minigame 2 -> 3)")]
    public GameObject minigame2Panel; 
    public GameObject minigame3Panel; 

    [Header("Thoại chuyển cảnh")]
    public DialogueLine[] transitionDialogues;

    [Header("Sự kiện kích hoạt (Dành cho đoạn khác nếu cần)")]
    public UnityEvent onDialogueEndEvent;

    // --- DÙNG CHO MINIGAME 1 SANG 2 ---
    public void PlayTransitionStory()
    {
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.transform.SetAsLastSibling();
            DialogueManager.Instance.StartDialogue(transitionDialogues, onDialogueEndEvent);
        }
    }

    // --- DÙNG CHO MINIGAME 2 SANG 3 ---
    public void StartMinigame3Flow()
    {
        StartCoroutine(Minigame3Routine());
    }

    private IEnumerator Minigame3Routine()
    {
        // 1. Khoảng nghỉ 2 giây ngắm thành quả cắm nhang
        yield return new WaitForSecondsRealtime(2f);

        // 2. CHUYỂN CẢNH: Tắt Minigame 2, bật Minigame 3
        if (minigame2Panel != null) minigame2Panel.SetActive(false);
        if (minigame3Panel != null) minigame3Panel.SetActive(true);

        // 3. Bắt đầu chuỗi thoại khấn của Thầy
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.transform.SetAsLastSibling();
            
            // --- CÁCH FIX TUYỆT ĐỐI ---
            // Tự động đóng gói lệnh mở khóa phím thành một Sự Kiện (UnityEvent) ngay trong code
            UnityEvent autoUnlockEvent = new UnityEvent();
            autoUnlockEvent.AddListener(() => 
            {
                if (MinigameRitualManager.Instance != null)
                {
                    MinigameRitualManager.Instance.EnableInput();
                    Debug.Log("Đã mở khóa phím Q/E thành công!"); // Báo log để check
                }
            });

            // Nhét thẳng sự kiện này vào mồm DialogueManager. 
            // Khi nó chạy lệnh EndDialogue(), nó sẽ tự động kích hoạt cái Event này!
            DialogueManager.Instance.StartDialogue(transitionDialogues, autoUnlockEvent); 
        }
    }
}