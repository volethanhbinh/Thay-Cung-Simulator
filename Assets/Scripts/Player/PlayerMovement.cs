using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f; 

    [Header("Boundary Limits (Khung di chuyển)")]
    [SerializeField] private float minX;
    [SerializeField] private float maxX;
    [SerializeField] private float minY;
    [SerializeField] private float maxY;

    private Rigidbody2D rb;
    private Vector2 movement;
    private Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        float moveX = 0f;
        float moveY = 0f;

        if (Keyboard.current.dKey.isPressed) moveX += 1f;
        if (Keyboard.current.aKey.isPressed) moveX -= 1f;
        if (Keyboard.current.wKey.isPressed) moveY += 1f;
        if (Keyboard.current.sKey.isPressed) moveY -= 1f;

        movement = new Vector2(moveX, moveY).normalized;

        if (movement != Vector2.zero)
        {
            // Báo cho Animator biết mình đang đi hướng nào
            animator.SetFloat("MoveX", movement.x);
            animator.SetFloat("MoveY", movement.y);
        }
        
        // Báo cho Animator biết mình có đang di chuyển hay không (để nó chuyển từ Idle sang Walk)
        animator.SetFloat("Speed", movement.sqrMagnitude);
    }

    void FixedUpdate()
    {
        // 1. Tính toán vị trí tiếp theo mà nhân vật sắp bước tới
        Vector2 nextPosition = rb.position + movement * moveSpeed * Time.fixedDeltaTime;

        // 2. Dùng Mathf.Clamp để "ép" vị trí đó không được vượt quá cái khung bạn đã đo
        nextPosition.x = Mathf.Clamp(nextPosition.x, minX, maxX);
        nextPosition.y = Mathf.Clamp(nextPosition.y, minY, maxY);

        // 3. Di chuyển nhân vật đến vị trí hợp lệ
        rb.MovePosition(nextPosition);
    }
}