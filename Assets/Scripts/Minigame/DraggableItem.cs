using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DraggableItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [HideInInspector] public Transform parentAfterDrag; 
    public bool isLocked = false;
    public float scaleOnTable = 1f; // Hệ số tỉ lệ khi đặt lên bàn (1 = giữ nguyên kích thước gốc, <1 = nhỏ lại, >1 = phóng to)
    private Image image;
    private CanvasGroup canvasGroup;

    void Start()
    {
        image = GetComponent<Image>();
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (isLocked) return; 

        parentAfterDrag = transform.parent;

        // --- CƠ CHẾ VÔ HẠN (PHÂN THÂN) ---
        // Nếu đang nằm trong túi đồ (Tên của ông nội chứa chữ "Content")
        if (parentAfterDrag.parent != null && parentAfterDrag.parent.name.Contains("Content"))
        {
            // Tạo ra 1 bản sao y hệt để lại vị trí cũ
            GameObject clone = Instantiate(gameObject, parentAfterDrag);
            clone.name = gameObject.name; // Xóa chữ "(Clone)" mặc định để so sánh không bị lỗi
            clone.transform.SetAsFirstSibling(); 
        }

        transform.SetParent(transform.root);
        transform.SetAsLastSibling(); 

        GetComponent<Image>().raycastTarget = false;
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isLocked) return; 
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // --- CƠ CHẾ TRẢ ĐỒ (TỰ HỦY) ---
        // Nếu điểm đến cuối cùng lại là túi đồ -> Xóa luôn vật phẩm đang cầm (vì túi đồ đã có bản phân thân)
        if (parentAfterDrag.parent != null && parentAfterDrag.parent.name.Contains("Content"))
        {
            Destroy(gameObject);
            return; // Dừng chạy code bên dưới
        }

        // Nhập hộ khẩu vào nhà mới
        transform.SetParent(parentAfterDrag);
        
        RectTransform myRect = GetComponent<RectTransform>();
        myRect.anchoredPosition = Vector2.zero; 
        
        RectTransform parentRect = parentAfterDrag.GetComponent<RectTransform>();

        // Chỉ kiểm tra kích thước khi đặt lên bàn
        if (parentAfterDrag.parent != null && parentAfterDrag.parent.name.Contains("Grid_Slots_Table"))
        {
            // Vẫn dùng logic cũ là lấy size của ô Slot
            // Nhưng NHÂN THÊM cái hệ số tỉ lệ mà bạn tự chỉnh
            myRect.sizeDelta = parentRect.rect.size * scaleOnTable; 
        }
        else
        {
            // Trong Inventory vẫn bóp nhỏ lại như cũ
            myRect.sizeDelta = parentRect.rect.size * 0.78125f; 
        }

        // --- SỬA LỖI KHÓA CHUỘT TRIỆT ĐỂ ---
        if (isLocked)
        {
            canvasGroup.blocksRaycasts = false;
            image.raycastTarget = false;
            this.enabled = false; 
        }
        else
        {
            canvasGroup.blocksRaycasts = true;
            image.raycastTarget = true;
        }
    }
}