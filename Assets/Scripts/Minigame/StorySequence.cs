using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class StorySequence : MonoBehaviour
{
    [Header("Thoại chuyển cảnh của Thầy Cúng")]
    public DialogueLine[] transitionDialogues;

    [Header("Sự kiện bật Minigame 2")]
    public UnityEvent openMinigame2Event;

    // Hàm này sẽ được gọi sau khi Minigame 1 tắt
    public void PlayTransitionStory()
    {
        if (DialogueManager.Instance != null)
        {
            // Truyền mảng thoại, và dặn DialogueManager: "Nói xong thì chạy cái openMinigame2Event nhé!"
            DialogueManager.Instance.StartDialogue(transitionDialogues, openMinigame2Event);
        }
        else
        {
            Debug.LogWarning("Không tìm thấy DialogueManager!");
        }
    }
    public void StartMinigame3Flow()
    {
        StartCoroutine(Minigame3Routine());
    }

    private IEnumerator Minigame3Routine()
    {
        // 1. Khoảng nghỉ 2 giây
        yield return new WaitForSecondsRealtime(2f);

        // 2. Bắt đầu chuỗi thoại khấn của Thầy
        // Lưu ý: Trong Inspector, hãy thiết lập sự kiện onEndEvent của chuỗi thoại này 
        // là gọi hàm MinigameRitualManager.Instance.EnableInput
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.StartDialogue(transitionDialogues, openMinigame2Event); 
            // Bạn hãy tạo một UnityEvent riêng để gọi EnableInput ở đây
        }
    }
}