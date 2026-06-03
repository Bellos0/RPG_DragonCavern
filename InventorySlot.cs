using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IDropHandler
{
    public InventoryItem currentItem;
    public Transform Visual_Slot_transform;


    /// <summary>
    /// method quyêts định vị trí thả ở đâu, xóa bỏ dữ liệu ở các slot cũ để thực hiện quy trình drag and drop không bị lỗi.
    /// </summary>
    /// <param name="eventData"></param>
    public virtual void OnDrop(PointerEventData eventData)
    {
        Debug.Log("Dropped item: " + eventData.pointerDrag.name + " into slot: " + gameObject.name);
        // kiểm tra điêu kiện chăc chắn là chuột đang tương tác với object 
        if (eventData.pointerDrag != null)
        {
            // item này là item mà user đang kéo thả bằng chuột 
            InventoryItem item = eventData.pointerDrag.GetComponent<InventoryItem>();
            if (item != null && currentItem == null)
            {
                // tìm slot cũ của item thông qua biến originalparent, mục tiêu là khai báo thông tin slot cũ đã không còn item, cái này tránh lỗi event sýstem khi mà cái endrag lại có trước ondrop làm cho bị lỗi logic 
                if (item.OriginalParent != null)
                {
                    InventorySlot oldSlot = item.OriginalParent.GetComponentInParent<InventorySlot>();
                    if (oldSlot != null && oldSlot != this)
                    {
                        oldSlot.currentItem = null; // xóa item khỏi dữ liệu của slot cũ 
                    }
                }

                // nếu slot trống thì nhận item
                //cập nhậtlại giá trị originalparent mới 
                item.OriginalParent = Visual_Slot_transform; // thay thế vị trí mới của item để nó có thể drop vào 
                item.transform.SetParent(Visual_Slot_transform);
                item.transform.localPosition = Vector3.zero;
                item.transform.localScale = Vector3.one;
                currentItem = item;
            }

            // danh cho swap item trong inventory
            // goi currentitem dang co o slot la target
            // item keo vao tha slot la source
            if (item != null && currentItem != null)
            {
                // khai bao toa do originalparent cho currentitem
                currentItem.OriginalParent = Visual_Slot_transform.transform;
                InventoryItem targetItem = currentItem;

                // khai bao vi tri slot chua item source 
                InventorySlot sourceSlot = item.OriginalParent.GetComponentInParent<InventorySlot>();

                // luu toa do parent tam toi cua tung item 
                Transform tempSource = item.OriginalParent;
                Transform tempTarget = currentItem.OriginalParent;


                item.OriginalParent = tempTarget;
                item.transform.SetParent(Visual_Slot_transform);
                item.transform.localPosition = Vector3.zero;
                item.transform.localScale = Vector3.one;

                currentItem.OriginalParent = tempSource;
                currentItem.transform.SetParent(sourceSlot.Visual_Slot_transform);
                currentItem.transform.localPosition = Vector3.zero;
                item.transform.localScale = Vector3.one;

                // cap nhat lai current item cho slot swap va slot cu.
                // neu khong cap nhat gap hien tuong bi dinh item vao khi thuc hien thao tac keo tha
                currentItem = item;
                sourceSlot.currentItem = targetItem;
            }

            // truong hop stack item lai voi nhau
            // goi currentitem dang co o slot la target
            // item keo vao tha slot la source
            if (currentItem != null && item.itemData.stackable && currentItem == item)
            {
                // toa do parent cua item hien tai
                currentItem.OriginalParent = this.Visual_Slot_transform;

                // toa do parent cua item source
                Transform tempSource = item.OriginalParent;
                Transform tempTarget = currentItem.OriginalParent;
                InventorySlot sourceSlot = item.OriginalParent.GetComponentInParent<InventorySlot>();
                item.transform.SetParent(tempTarget);
                item.transform.localPosition = Vector3.zero;
                item.transform.localScale = Vector3.one;
                currentItem = item;

                item.quantity++;
                item.RefreshQuanity();
                sourceSlot.currentItem = null;


            }


        }

    }

}