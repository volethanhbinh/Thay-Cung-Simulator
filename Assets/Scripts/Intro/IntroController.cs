using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement; // Bắt buộc phải có cái này để chuyển cảnh
using UnityEngine.InputSystem;     // Bắt buộc có cái này để nhận diện phím mới

public class IntroController : MonoBehaviour
{
    [SerializeField] private float introDuration = 5f; 
    [SerializeField] private string nextSceneName = "GameScene"; 

    void Start()
    {
        StartCoroutine(WaitAndLoadScene());
    }

    IEnumerator WaitAndLoadScene()
    {
        yield return new WaitForSeconds(introDuration);
        
        // Chuyển cảnh theo cách cơ bản
        SceneManager.LoadScene(nextSceneName);
    }

    void Update()
    {
        bool isSkipPressed = false;

        // Quét xem người chơi có bấm phím bất kỳ trên bàn phím không
        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
        {
            isSkipPressed = true;
        }
        
        // Quét xem người chơi có click chuột trái không
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            isSkipPressed = true;
        }

        // Nếu có bấm thì skip intro
        if (isSkipPressed)
        {
            StopAllCoroutines(); // Dừng bộ đếm thời gian lại
            
            // Chuyển thẳng vào game
            SceneManager.LoadScene(nextSceneName);
        }
    }
}