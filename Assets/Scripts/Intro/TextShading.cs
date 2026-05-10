using System.Collections;
using UnityEngine;
using TMPro;

public class StorySequenceManager : MonoBehaviour
{
    public enum TextEffect { Fade, Typewriter }

    [System.Serializable]
    public class StoryLine
    {
        [TextArea(3, 5)] public string content;
        public TextEffect effect;
        public float durationAfterShown = 2.0f; // Thời gian dừng lại để người chơi đọc
    }

    [Header("UI References")]
    public TextMeshProUGUI storyText;

    [Header("Settings")]
    public StoryLine[] storyLines;
    public float fadeSpeed = 1.0f;
    public float typeSpeed = 0.05f;

    void Start()
    {
        if (storyText == null)
        {
            Debug.LogError("LỖI: Bạn chưa kéo thả TextMeshPro vào ô Story Text trong Inspector!");
            return;
        }

        SetAlpha(0);

        StartCoroutine(PlayStory());
    }

    IEnumerator PlayStory()
    {
        yield return new WaitForSeconds(1.0f);
        
        foreach (StoryLine line in storyLines)
        {
            storyText.text = "";
            
            // 1. HIỆN CHỮ
            if (line.effect == TextEffect.Fade)
            {
                storyText.text = line.content;
                yield return StartCoroutine(FadeAlpha(0, 1));
            }
            else if (line.effect == TextEffect.Typewriter)
            {
                // Đảm bảo chữ hiện rõ (Alpha = 1) khi gõ
                SetAlpha(1); 
                yield return StartCoroutine(TypeText(line.content));
            }

            // 2. CHỜ NGƯỜI CHƠI ĐỌC
            yield return new WaitForSeconds(line.durationAfterShown);

            // 3. BIẾN MẤT (FADE OUT)
            yield return StartCoroutine(FadeAlpha(1, 0));
            
            // Nghỉ một chút trước khi sang câu tiếp theo
            yield return new WaitForSeconds(0.5f);
        }
        
        Debug.Log("Kết thúc dẫn truyện!");
    }

    IEnumerator FadeAlpha(float start, float end)
    {
        float timer = 0;
        while (timer < fadeSpeed)
        {
            timer += Time.deltaTime;
            SetAlpha(Mathf.Lerp(start, end, timer / fadeSpeed));
            yield return null;
        }
        SetAlpha(end);
    }

    IEnumerator TypeText(string content)
    {
        // Cập nhật tốc độ chữ
        typeSpeed = PlayerPrefs.GetFloat("TextSpeed", 0.04f);
        storyText.text = "";
        foreach (char c in content.ToCharArray())
        {
            storyText.text += c;
            yield return new WaitForSeconds(typeSpeed);
        }
    }

    void SetAlpha(float alpha)
    {
        Color c = storyText.color;
        c.a = alpha;
        storyText.color = c;
    }
    public void StopStory()
    {
        StopAllCoroutines(); // Dừng ngay mọi tiến trình chạy chữ/fade đang diễn ra
        SetAlpha(0); // Ép dòng chữ đang hiện dở trở nên trong suốt (tàng hình)
        storyText.text = ""; // Xóa sạch nội dung cho chắc ăn
    }
}