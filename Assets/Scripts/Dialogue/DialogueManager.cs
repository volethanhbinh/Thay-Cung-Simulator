using System.Collections; // Bắt buộc thêm để dùng Coroutine
using System.Collections.Generic;
using UnityEngine;
using TMPro; 
using UnityEngine.InputSystem;

[System.Serializable]
public class DialogueLine
{
    public string speakerName;
    [TextArea(3, 5)] 
    public string sentence;
}

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    [Header("UI Elements")]
    [SerializeField] private GameObject dialoguePanel; 
    [SerializeField] private TextMeshProUGUI nameText; 
    [SerializeField] private TextMeshProUGUI dialogueText; 

    [Header("Settings")]
    [SerializeField] private float typingSpeed = 0.04f; // Tốc độ xuất hiện từng chữ (giây)

    private Queue<DialogueLine> linesQueue; 
    private bool isDialogueActive = false;
    
    // --- CÁC BIẾN MỚI CHO HIỆU ỨNG MÁY CHỮ ---
    private bool isTyping = false; // Biến kiểm tra xem chữ có đang chạy không
    private string currentSentence = ""; // Lưu tạm câu đang nói
    private Coroutine typingCoroutine; // Quản lý tiến trình chạy chữ

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        linesQueue = new Queue<DialogueLine>();
        dialoguePanel.SetActive(false); 
    }

    public void StartDialogue(DialogueLine[] dialogueLines)
    {
        isDialogueActive = true;
        dialoguePanel.SetActive(true);
        linesQueue.Clear();

        foreach (DialogueLine line in dialogueLines)
        {
            linesQueue.Enqueue(line);
        }

        DisplayNextLine(); 
    }

    public void DisplayNextLine()
    {
        if (linesQueue.Count == 0)
        {
            EndDialogue();
            return;
        }

        DialogueLine currentLine = linesQueue.Dequeue();
        nameText.text = currentLine.speakerName;
        currentSentence = currentLine.sentence; // Lưu lại nguyên gốc câu thoại

        // Nếu có một tiến trình chữ đang chạy trước đó, dừng nó lại
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        // Kích hoạt tiến trình chạy chữ cho câu mới
        typingCoroutine = StartCoroutine(TypeSentence(currentSentence));
    }

    // --- TIẾN TRÌNH CHẠY CHỮ TỪNG KÝ TỰ ---
    private IEnumerator TypeSentence(string sentence)
    {
        isTyping = true;
        dialogueText.text = ""; // Xóa trắng khung nội dung

        // Duyệt qua từng chữ cái (char) trong câu
        foreach (char letter in sentence.ToCharArray())
        {
            dialogueText.text += letter; // Thêm 1 chữ cái vào khung
            yield return new WaitForSeconds(typingSpeed); // Đợi 1 khoảnh khắc rồi mới chạy tiếp vòng lặp
        }

        isTyping = false; // Đã in xong toàn bộ câu
    }

    private void EndDialogue()
    {
        isDialogueActive = false;
        dialoguePanel.SetActive(false);
    }

    private void Update()
    {
        if (!isDialogueActive) return;

        bool isAdvancePressed = false;

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            isAdvancePressed = true;
        }
        
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            isAdvancePressed = true;
        }

        // --- LÔ-GÍC KHI NGƯỜI CHƠI BẤM QUA THOẠI ---
        if (isAdvancePressed)
        {
            if (isTyping)
            {
                // TRƯỜNG HỢP 1: Chữ ĐANG CHẠY -> Bấm để bắt chữ hiện ra toàn bộ ngay lập tức
                StopCoroutine(typingCoroutine);
                dialogueText.text = currentSentence; // Gán toàn bộ câu vào
                isTyping = false;
            }
            else
            {
                // TRƯỜNG HỢP 2: Chữ ĐÃ HIỆN XONG -> Bấm để sang câu tiếp theo của NPC
                DisplayNextLine();
            }
        }
    }
}