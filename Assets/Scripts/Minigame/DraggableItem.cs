using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DraggableItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [HideInInspector] public Transform parentAfterDrag; 
    public bool isLocked = false;
    public float scaleOnTable = 1f; 
    
    private GameObject myClone; 
    private Transform originalParent; // THÊM: Ghi nhớ chính xác ô Slot lúc vừa nhấc lên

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
        originalParent = parentAfterDrag; // Chốt ngay "địa chỉ nhà" trước khi kéo đi

        // Nếu bốc từ túi đồ ra -> Tạo Bản Sao
        if (parentAfterDrag.parent != null && parentAfterDrag.parent.name.Contains("Content"))
        {
            myClone = Instantiate(gameObject, parentAfterDrag);
            myClone.name = gameObject.name; 
            myClone.transform.SetAsFirstSibling(); 
        }
        else
        {
            myClone = null;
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
        // --- CƠ CHẾ TRẢ ĐỒ: KIỂM TRA ĐÚNG "ĐỊA CHỈ NHÀ" ---
        if (parentAfterDrag.parent != null && parentAfterDrag.parent.name.Contains("Content"))
        {
            if (myClone != null)
            {
                // Dù kéo thả vào ô cũ hay ô mới trong túi đồ, ta đều BẢO VỆ BẢN CHÍNH.
                // Bắt Bản Chính quay xe về đúng cái hộ khẩu ban đầu:
                parentAfterDrag = originalParent; 
                
                // Giết Bản Sao đi để lấy chỗ cho Bản Chính chui vào:
                Destroy(myClone);
            }
            else
            {
                // Kéo từ bàn ném vào túi -> Lúc này myClone = null, Bản Chính đành phải tự hủy
                Destroy(gameObject);
                return; 
            }
        }

        // Nhập hộ khẩu vào nhà mới
        transform.SetParent(parentAfterDrag);
        
        RectTransform myRect = GetComponent<RectTransform>();
        myRect.anchoredPosition = Vector2.zero; 
        
        RectTransform parentRect = parentAfterDrag.GetComponent<RectTransform>();

        // Xử lý kích thước
        if (parentAfterDrag.parent != null && parentAfterDrag.parent.name.Contains("Grid_Slots_Table"))
        {
            myRect.sizeDelta = parentRect.rect.size * scaleOnTable; 
        }
        else if (parentAfterDrag.parent != null && parentAfterDrag.parent.name.Contains("Content"))
        {
            myRect.sizeDelta = parentRect.rect.size * 0.78125f; 
        }

        // Xử lý khóa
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