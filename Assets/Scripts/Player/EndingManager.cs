using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using System.Collections; 

public class EndingManager : MonoBehaviour
{
    public static EndingManager Instance;

    [Header("UI Lựa chọn")]
    public GameObject choicePanel; 

    [Header("Kịch bản thoại")]
    public DialogueLine[] praiseLines;  
    public DialogueLine[] acceptLines;  
    public DialogueLine[] refuseLines;  

    [Header("UI Kết Thúc")]
    public GameObject minigame3Panel; 
    public GameObject disciplePanel;  
    public GameObject normalPanel;    
    public GameObject creditPanel;    

    void Awake()
    {
        if (Instance == null) Instance = this;
        
        if (choicePanel != null) choicePanel.SetActive(false);
        if (disciplePanel != null) disciplePanel.SetActive(false);
        if (normalPanel != null) normalPanel.SetActive(false);
        if (creditPanel != null) creditPanel.SetActive(false); 
    }

    public void StartEndingFlow()
    {
        if (DialogueManager.Instance != null)
        {
            UnityEvent showChoiceEvent = new UnityEvent();
            showChoiceEvent.AddListener(ShowChoiceUI);
            DialogueManager.Instance.StartDialogue(praiseLines, showChoiceEvent);
        }
    }

    private void ShowChoiceUI()
    {
        choicePanel.SetActive(true);
    }

    public void OnSelectAccept()
    {
        choicePanel.SetActive(false);
        StartCoroutine(TransitionToEnding(acceptLines, disciplePanel));
    }

    public void OnSelectRefuse()
    {
        choicePanel.SetActive(false);
        StartCoroutine(TransitionToEnding(refuseLines, normalPanel));
    }

    // --- HÀM TỰ ĐỘNG CHUYỂN CẢNH: THOẠI -> ENDING -> CHỜ 2S -> CREDIT ---
    private IEnumerator TransitionToEnding(DialogueLine[] finalDialogue, GameObject targetPanel)
    {
        // 1. Chạy thoại cuối và chờ xong
        bool isDialogueDone = false;
        UnityEvent onDialogueDone = new UnityEvent();
        onDialogueDone.AddListener(() => isDialogueDone = true);
        
        if (DialogueManager.Instance != null)
            DialogueManager.Instance.StartDialogue(finalDialogue, onDialogueDone);
        else 
            isDialogueDone = true; 

        yield return new WaitUntil(() => isDialogueDone);

        // 2. Mờ dần sang đen và hiện bức tranh Ending
        if (ScreenFader.Instance != null) yield return StartCoroutine(ScreenFader.Instance.FadeOut(1.5f));

        if(minigame3Panel != null) minigame3Panel.SetActive(false); 
        if(targetPanel != null) targetPanel.SetActive(true);

        if (ScreenFader.Instance != null) yield return StartCoroutine(ScreenFader.Instance.FadeIn(1.5f));

        // 3. ĐOẠN MỚI: CHỜ 2 GIÂY ĐỂ NGƯỜI CHƠI NGẮM TRANH KẾT
        yield return new WaitForSeconds(2.0f);

        // 4. Mờ dần lần nữa để chuyển sang màn hình Credit
        if (ScreenFader.Instance != null) yield return StartCoroutine(ScreenFader.Instance.FadeOut(1.5f));

        // Tắt bức tranh Ending, bật màn hình Credit đen xì lên
        if(targetPanel != null) targetPanel.SetActive(false);
        if(creditPanel != null) creditPanel.SetActive(true);

        // Sáng màn hình trở lại để thấy chữ bắt đầu trôi
        if (ScreenFader.Instance != null) yield return StartCoroutine(ScreenFader.Instance.FadeIn(1.0f));
    }

    // Hàm này giờ không cần nút bấm nữa, nhưng cứ giữ lại nếu bạn muốn dùng ở chỗ khác
    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu"); 
    }
}