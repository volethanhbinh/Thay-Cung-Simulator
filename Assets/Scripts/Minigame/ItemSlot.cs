using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemSlot : MonoBehaviour, IDropHandler
{
    private Image slotImage;
    private Color originalColor;

    void Start()
    {
        slotImage = GetComponent<Image>();
        // Ghi nhớ lại màu sắc ban đầu của cái ô (để lát nữa gọi nó hiện lại)
        if (slotImage != null)
        {
            originalColor = slotImage.color;
        }
    }

    void Update()
    {
        // CHỈ áp dụng tàng hình nếu ô này nằm trên mặt bàn
        if (transform.parent != null && transform.parent.name == "Grid_Slots_Table")
        {
            // Kiểm tra số lượng "con" (vật phẩm) đang nằm trong ô
            if (transform.childCount > 0)
            {
                // Có đồ -> Chỉnh Alpha về 0 (Tàng hình)
                slotImage.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0f);
            }
            else
            {
                // Trống không -> Trả lại màu như cũ (Hiện hình)
                slotImage.color = originalColor;
            }
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        GameObject droppedObj = eventData.pointerDrag;
        
        if (droppedObj != null)
        {
            DraggableItem item = droppedObj.GetComponent<DraggableItem>();
            
            // Nếu ô đang trống thì mới cho phép rơi vào
            if (item != null && transform.childCount == 0)
            {
                item.parentAfterDrag = transform;

                if (MinigamePuzzleManager.Instance != null)
                {
                    MinigamePuzzleManager.Instance.CheckPlacement(item, this);
                }
            }
        }
    }
}