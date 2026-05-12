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
        if (slotImage != null) originalColor = slotImage.color;
    }

    void Update()
    {
        if (transform.parent != null && transform.parent.name == "Grid_Slots_Table")
        {
            if (transform.childCount > 0)
                slotImage.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0f);
            else
                slotImage.color = originalColor;
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        GameObject droppedObj = eventData.pointerDrag;
        if (droppedObj == null) return;

        DraggableItem incomingItem = droppedObj.GetComponent<DraggableItem>();
        if (incomingItem == null) return;

        // 1. NẾU THẢ VÀO TÚI ĐỒ (Túi đồ từ chối nhận đồ ngoài, chỉ xác nhận trả đồ)
        if (transform.parent != null && transform.parent.name.Contains("Content"))
        {
            incomingItem.parentAfterDrag = transform; // Lát nữa OnEndDrag sẽ tự hủy nó
            
            // Gọi thoại gợi ý "Nhắc lại"
            if (MinigamePuzzleManager.Instance != null) MinigamePuzzleManager.Instance.CheckPlacement(incomingItem, this);
            return;
        }

        // 2. NẾU THẢ LÊN BÀN VÀ Ô ĐÓ ĐÃ CÓ ĐỒ -> TRÁO ĐỔI (SWAP)
        if (transform.childCount > 0)
        {
            DraggableItem existingItem = transform.GetChild(0).GetComponent<DraggableItem>();

            if (existingItem != null)
            {
                // Nếu đồ cũ đã đặt đúng (bị khóa) -> Từ chối tráo, bật đồ mới ra
                if (existingItem.isLocked) return; 

                // Nếu đồ cũ chưa khóa -> Đẩy đồ cũ sang nhà cũ của đồ mới
                Transform oldHomeOfIncoming = incomingItem.parentAfterDrag;
                
                existingItem.transform.SetParent(oldHomeOfIncoming);
                existingItem.parentAfterDrag = oldHomeOfIncoming;
                existingItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

                // Lưu ý: Nếu đồ mới lấy thẳng từ túi ra đè lên, thì đồ cũ bị đẩy về túi -> Tự hủy luôn
                if (oldHomeOfIncoming.parent != null && oldHomeOfIncoming.parent.name.Contains("Content"))
                {
                    Destroy(existingItem.gameObject);
                }
            }
        }

        // Chấp nhận đồ mới vào ô này
        incomingItem.parentAfterDrag = transform;

        // Kiểm tra đúng/sai với kịch bản
        if (MinigamePuzzleManager.Instance != null)
        {
            MinigamePuzzleManager.Instance.CheckPlacement(incomingItem, this);
        }
    }
}