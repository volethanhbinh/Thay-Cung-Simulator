using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance;
    private Image fadeImage;

    void Awake() {
        Instance = this;
        fadeImage = GetComponent<Image>();
        // Bắt đầu game thì màn đen biến mất
        fadeImage.canvasRenderer.SetAlpha(0f);
    }

    public IEnumerator FadeOut(float duration) {
        // Màn đen hiện lên từ từ
        fadeImage.CrossFadeAlpha(1f, duration, false);
        yield return new WaitForSeconds(duration);
    }

    public IEnumerator FadeIn(float duration) {
        // Màn đen biến mất từ từ
        fadeImage.CrossFadeAlpha(0f, duration, false);
        yield return new WaitForSeconds(duration);
    }
}