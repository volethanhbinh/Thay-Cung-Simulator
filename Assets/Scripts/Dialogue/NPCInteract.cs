using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events; // Bắt buộc thêm

public class NPCInteract : MonoBehaviour
{
    [Header("Nội dung hội thoại")]
    public DialogueLine[] dialogues; 

    [Header("Sự kiện sau hội thoại")]
    public UnityEvent onDialogueFinished; // Tạo một "cầu dao" hiển thị ra ngoài Inspector

    private bool isPlayerInRange = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) isPlayerInRange = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) isPlayerInRange = false;
    }

    private void Update()
    {
        if (isPlayerInRange && Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
        {
            // Truyền thoại VÀ truyền luôn cả cái "cầu dao" sang cho GameManager
            DialogueManager.Instance.StartDialogue(dialogues, onDialogueFinished);
        }
    }
}