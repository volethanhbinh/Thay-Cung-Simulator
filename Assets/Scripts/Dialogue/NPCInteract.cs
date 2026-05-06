using UnityEngine;
using UnityEngine.InputSystem;

public class NPCInteract : MonoBehaviour
{
    [Header("Nội dung hội thoại")]
    // Mảng chứa các câu thoại, bạn có thể thêm bao nhiêu câu tùy thích trong Inspector
    public DialogueLine[] dialogues; 

    private bool isPlayerInRange = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = true;
            // (Tùy chọn) Có thể bật 1 cái icon dấu chấm hỏi trên đầu NPC ở đây
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = false;
        }
    }

    private void Update()
    {
        // Nếu Player đang đứng gần và bấm phím 'F' để tương tác
        if (isPlayerInRange && Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
        {
            // Gửi mảng thoại sang cho GameManager xử lý
            DialogueManager.Instance.StartDialogue(dialogues);
        }
    }
}