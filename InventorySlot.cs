using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {

        if (transform.childCount == 0) // tranh truong hop tha 2 item khac nhau vao 1 slot
        {
            Debug.Log("OnDrop"); // in ra console khi co event drop xay ra
            GameObject dropped = eventData.pointerDrag; // lay object dang duoc keo tha
            InventoryItem draggableitem = dropped.GetComponent<InventoryItem>(); // lay component InventoryItem cua object do, thuc chat la lay cac thuoc tinh cua item duoc luu trong trong tung slot cua inventory. no  chinh la inventoryitem. boi the cau duoi no moi co the truy xuat duoc vao bien parentAfterDrag

            draggableitem.parentAfterDrag = transform; // set parent sau khi keo tha cua object do la transform cua inventory slot hien tai
        }
    }


}
