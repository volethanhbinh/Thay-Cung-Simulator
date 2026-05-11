using UnityEngine;

public class AutoYSorting : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    [Header("Cài đặt")]
    [Tooltip("Tích vào đây nếu vật thể đứng im vĩnh viễn (như cái cây, bàn thờ) để đỡ lag game")]
    public bool isStatic = false;

    [Tooltip("Tinh chỉnh điểm dưới gót chân (nếu trục trặc thì tăng/giảm số này một xíu)")]
    public float yOffset = 0f;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        // Chạy ngay 1 lần khi vừa vào game
        UpdateOrder();
    }

    void LateUpdate()
    {
        // Nếu là nhân vật di chuyển (không đánh dấu isStatic) thì ép cập nhật liên tục mỗi frame
        if (!isStatic)
        {
            UpdateOrder();
        }
    }

    private void UpdateOrder()
    {
        if (spriteRenderer != null)
        {
            // Công thức tối thượng: Ép tọa độ Y thành Order in Layer
            spriteRenderer.sortingOrder = Mathf.RoundToInt((transform.position.y + yOffset) * -100f);
        }
    }
}