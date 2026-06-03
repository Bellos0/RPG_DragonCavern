using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Item Data")]
    public Item itemData;   // Tham chiếu đến ScriptableObject Item
    public int quantity = 1;

    [Header("UI")]
    public Image imange;
    private Transform originalParent;
    private CanvasGroup canvasGroup;
    [SerializeField] Text countShow;


    public Transform OriginalParent { get => originalParent; set => originalParent = value; }

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (itemData != null && imange != null)
        {
            imange.sprite = itemData.Sprite_image; // hiển thị icon từ ScriptableObject
        }

        RefreshQuanity();
    }


    /// <summary>
    /// Hàm đầu tiền trong quy trình drag and drop 
    /// tuần tự begin -> ondrag -> ondrop -> enddrag 
    /// </summary>
    /// <param name="eventData"></param>
    public void OnBeginDrag(PointerEventData eventData)
    {
        Debug.Log("Begin dragging item: " + itemData.name);
        OriginalParent = transform.parent; // lưu lại giá trị ban đầu của object phòng khi có thể quay lại đúng vị tri.
        transform.SetParent(transform.root);
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        Debug.Log("Dragging item: " + itemData.name);
        transform.position = eventData.position;
    }


    /// <summary>
    /// phụ trách việc thả item vào dúng vị trí không, nó phụ thuộc vào originalparent được thay đổi trong ondrop.
    /// method này chỉ thả item vào ô theo tọa độ, còn tọa độ như nào thì do ondrop quyêt dịnh.
    /// </summary>
    /// <param name="eventData"></param>
    public void OnEndDrag(PointerEventData eventData)
    {
        Debug.Log("End dragging item: " + itemData.name);
        transform.SetParent(OriginalParent);
        canvasGroup.blocksRaycasts = true;
        transform.localPosition = Vector3.zero;
    }


    public void RefreshQuanity()
    {
        countShow.text = quantity.ToString();
        if (quantity <= 1)
            countShow.gameObject.SetActive(false);
        else
            countShow.gameObject.SetActive(true);
    }


    public void UseItem(PlayerScript player)
    {
        if (itemData != null)
        {
            itemData.Use(player); // gọi hàm Use trong ScriptableObject
            if (itemData.stackable)
            {
                quantity--;
                if (quantity <= 0)
                {
                    Destroy(gameObject); // hết số lượng thì xóa khỏi inventory
                }
            }
            else
            {
                Destroy(gameObject); // item không stack thì dùng xong xóa luôn
            }
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {

        Debug.Log("OnPointerEnter   ");
        string detail = itemData.nameItem + "," + itemData.HP.ToString() + "," + itemData.MP.ToString() + "," + itemData.str.ToString() + "," + itemData.agi.ToString() + "," + itemData.vit.ToString() + "," + itemData.eng.ToString();
        Tooltip.Instance.ShowDetailItem(detail);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Debug.Log("OnPointerExit");
        Tooltip.Instance.HideTooltip();
    }
}