using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; 
using UnityEngine.InputSystem;
using UnityEngine.Events; // THÊM THƯ VIỆN NÀY ĐỂ DÙNG SỰ KIỆN

[System.Serializable]
public class DialogueLine
{
    public string speakerName;
    [TextArea(3, 5)] 
    public string sentence;
    [Header("Âm thanh đặc biệt (Tùy chọn)")]
    public AudioClip lineSFX; // Để trống nếu không muốn phát ra tiếng gì
}

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    [Header("UI Elements")]
    [SerializeField] private GameObject dialoguePanel; 
    [SerializeField] private TextMeshProUGUI nameText; 
    [SerializeField] private TextMeshProUGUI dialogueText; 

    [Header("Settings")]
    [SerializeField] private float typingSpeed = 0.04f; 

    private Queue<DialogueLine> linesQueue; 
    private bool isDialogueActive = false;
    private bool isTyping = false; 
    private string currentSentence = ""; 
    private Coroutine typingCoroutine; 
    
    // BIẾN MỚI: Lưu lại sự kiện cần làm sau khi nói xong
    private UnityEvent currentEndEvent; 

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        linesQueue = new Queue<DialogueLine>();
        dialoguePanel.SetActive(false); 
    }

    // Cập nhật hàm này để nhận thêm sự kiện
    public void StartDialogue(DialogueLine[] dialogueLines, UnityEvent onEndEvent = null)
    {
        isDialogueActive = true;
        dialoguePanel.SetActive(true);
        linesQueue.Clear();
        currentEndEvent = onEndEvent; // Lưu sự kiện lại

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
        string playerName = PlayerPrefs.GetString("PlayerName", "Bạn");
        // Đọc tốc độ từ hệ thống, mặc định là 0.04f nếu người chơi chưa chỉnh gì
        typingSpeed = PlayerPrefs.GetFloat("TextSpeed", 0.04f);

        nameText.text = currentLine.speakerName.Replace("[name]", playerName);
        currentSentence = currentLine.sentence.Replace("[name]", playerName);

        if (AudioManager.Instance != null)
        {
            // Bắt buộc tắt tiếng của câu cũ trước (nếu có)
            AudioManager.Instance.StopDialogueSFX();

            // Nếu câu mới có tiếng thì phát lên cái loa chuyên dụng
            if (currentLine.lineSFX != null)
            {
                AudioManager.Instance.PlayDialogueSFX(currentLine.lineSFX);
            }
        }

        if (typingCoroutine != null) StopCoroutine(typingCoroutine);
        typingCoroutine = StartCoroutine(TypeSentence(currentSentence));
    }

    private IEnumerator TypeSentence(string sentence)
    {
        isTyping = true;
        dialogueText.text = ""; 

        foreach (char letter in sentence.ToCharArray())
        {
            dialogueText.text += letter; 
            yield return new WaitForSeconds(typingSpeed); 
        }
        isTyping = false; 
    }

    private void EndDialogue()
    {
        isDialogueActive = false;
        dialoguePanel.SetActive(false);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopDialogueSFX();
        }
        
        // NẾU CÓ SỰ KIỆN NÀO ĐƯỢC GIAO TỪ TRƯỚC, BẤM NÚT KÍCH HOẠT NÓ NGAY!
        if (currentEndEvent != null)
        {
            currentEndEvent.Invoke();
            currentEndEvent = null; // Xóa đi để không bị gọi lặp lại
        }
    }

    private void Update()
    {
        if (!isDialogueActive) return;

        bool isAdvancePressed = false;
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) isAdvancePressed = true;
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) isAdvancePressed = true;

        if (isAdvancePressed)
        {
            if (isTyping)
            {
                StopCoroutine(typingCoroutine);
                dialogueText.text = currentSentence; 
                isTyping = false;
            }
            else
            {
                DisplayNextLine();
            }
        }
    }
}