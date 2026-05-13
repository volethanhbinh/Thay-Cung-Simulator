using UnityEngine;
using UnityEngine.Events;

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
}