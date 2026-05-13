using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class EndingManager : MonoBehaviour
{
    public static EndingManager Instance;

    [Header("UI Lựa chọn")]
    public GameObject choicePanel; // Kéo Choice_Panel vào đây

    [Header("Kịch bản thoại")]
    public DialogueLine[] praiseLines;  // Thoại thầy khen sau khi xong Minigame 3
    public DialogueLine[] acceptLines;  // Thoại thầy vui vẻ khi mình đồng ý
    public DialogueLine[] refuseLines;  // Thoại thầy buồn/tiếc khi mình từ chối

    void Awake()
    {
        if (Instance == null) Instance = this;
        if (choicePanel != null) choicePanel.SetActive(false);
    }

    // 1. Hàm này sẽ được gọi ngay khi Minigame 3 hoàn thành
    public void StartEndingFlow()
    {
        if (DialogueManager.Instance != null)
        {
            // Tạo một sự kiện: Sau khi thầy khen xong thì hiện bảng lựa chọn
            UnityEvent showChoiceEvent = new UnityEvent();
            showChoiceEvent.AddListener(ShowChoiceUI);

            DialogueManager.Instance.StartDialogue(praiseLines, showChoiceEvent);
        }
    }

    private void ShowChoiceUI()
    {
        choicePanel.SetActive(true);
        // Có thể phát tiếng chuông nhẹ ở đây cho tâm linh
    }

    // 2. Gắn cho nút [Đồng Ý]
    public void OnSelectAccept()
    {
        choicePanel.SetActive(false);
        UnityEvent goToEnding1 = new UnityEvent();
        goToEnding1.AddListener(() => SceneManager.LoadScene("Ending_Disciple")); // Chuyển sang scene kết 1

        DialogueManager.Instance.StartDialogue(acceptLines, goToEnding1);
    }

    // 3. Gắn cho nút [Từ Chối]
    public void OnSelectRefuse()
    {
        choicePanel.SetActive(false);
        UnityEvent goToEnding2 = new UnityEvent();
        goToEnding2.AddListener(() => SceneManager.LoadScene("Ending_NormalLife")); // Chuyển sang scene kết 2

        DialogueManager.Instance.StartDialogue(refuseLines, goToEnding2);
    }
}