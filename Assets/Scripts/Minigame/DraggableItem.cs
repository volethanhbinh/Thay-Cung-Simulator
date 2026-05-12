using UnityEngine;
using UnityEngine.EventSystems; // Bắt buộc phải có để dùng Drag & Drop
using UnityEngine.UI;

public class DraggableItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [HideInInspector] public Transform parentAfterDrag; // Nhớ nhà cũ để nhỡ kéo trượt thì bay về
    public bool isLocked = false;
    private Image image;
    private CanvasGroup canvasGroup;

    void Start()
    {
        image = GetComponent<Image>();
        
        // Thêm CanvasGroup nếu bạn quên chưa gắn ở Inspector
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (isLocked) return; // Nếu món đồ này bị khóa, không cho phép kéo
        // Ghi nhớ cái Slot đang chứa item này
        parentAfterDrag = transform.parent;
        
        // Nhấc Item ra ngoài cùng của Canvas để nó nổi lên trên tất cả mọi thứ, không bị che khuất
        transform.SetParent(transform.root);
        transform.SetAsLastSibling(); // Ép vẽ trên cùng

        // Xuyên thấu tia chuột: Quan trọng nhất! Tắt để chuột có thể nhìn xuyên qua Item và chạm vào cái Slot bên dưới
        canvasGroup.blocksRaycasts = false;
        image.raycastTarget = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isLocked) return; // Nếu món đồ này bị khóa, không cho phép kéo
        // Gắn vị trí Item đi theo con trỏ chuột
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // 1. Nhập hộ khẩu vào nhà mới
        transform.SetParent(parentAfterDrag);
        
        RectTransform myRect = GetComponent<RectTransform>();
        // Ép nó hút thẳng vào chính giữa cái ô
        myRect.anchoredPosition = Vector2.zero; 
        
        RectTransform parentRect = parentAfterDrag.GetComponent<RectTransform>();

        if (isLocked)
        {
            // --- BƯỚC KHÓA VỊ TRÍ TRIỆT ĐỂ ---
            
            // Tắt khả năng nhận tia click chuột. Món đồ giờ đã "chìm" vào mặt bàn, 
            // vĩnh viễn không thể cản trở các thao tác chuột khác nữa.
            GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
            
            // Xong xuôi, vị trí đã chuẩn, giờ mới tắt script này đi để giải phóng bộ nhớ
            this.enabled = false; 
        }
        else
        {
            // Nếu đặt sai (trả về giỏ), mở lại raycast để người chơi còn nắm kéo tiếp được
            GetComponent<UnityEngine.UI.Image>().raycastTarget = true;
        }

        // 2. KIỂM TRA VỊ TRÍ ĐỂ CÀI KÍCH THƯỚC
        if (parentAfterDrag.parent != null && parentAfterDrag.parent.name.Contains("Grid_Slots_Table"))
        {
            // Nếu ở trên Bàn: Phóng to bằng đúng kích thước ô để che lấp (100% size)
            myRect.sizeDelta = parentRect.rect.size;
        }
        else
        {
            // Nếu ở trong Inventory: Nhỏ lại để nằm gọn bên trong (Ví dụ: 80% size)
            // Bạn có thể chỉnh số 0.8f thành 0.7f hoặc 0.9f tùy vào độ nhỏ bạn muốn
            myRect.sizeDelta = parentRect.rect.size * 0.78125f; 
        }
        
        // 3. Bật lại khối cản chuột
        canvasGroup.blocksRaycasts = true;
        image.raycastTarget = true;
    }
}