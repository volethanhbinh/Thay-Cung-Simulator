using UnityEngine;

public class NPCMoveToPoint : MonoBehaviour
{
    [Header("Cài đặt di chuyển")]
    public Transform targetPoint; // Điểm đích đến
    public float moveSpeed = 3f; // Tốc độ đi bộ

    private bool isMoving = false;

    // Hàm này sẽ được gọi từ cái "cầu dao" của NPC 1
    public void StartEnteringScene()
    {
        isMoving = true;
    }

    void Update()
    {
        // Nếu đã được gọi chạy ra
        if (isMoving && targetPoint != null)
        {
            // Vector2.MoveTowards giúp di chuyển từ điểm A đến điểm B rất mượt
            transform.position = Vector2.MoveTowards(transform.position, targetPoint.position, moveSpeed * Time.deltaTime);

            // Kiểm tra xem đã đến đích chưa (Khoảng cách < 0.01)
            if (Vector2.Distance(transform.position, targetPoint.position) < 0.01f)
            {
                isMoving = false; // Đến nơi thì dừng lại
            }
        }
    }
}