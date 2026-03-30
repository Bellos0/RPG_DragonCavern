using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour, IDropHandler
{
    public Image image;
    public Color selectColor, notSelectColor;

    private void Awake()
    {
        DeSelect();
    }
    /// <summary>
    /// marking doi mau slot khi ta lua chon o trong trong inventory.
    /// </summary>
    public void Select()
    {
        image.color = selectColor;
    }


    /// <summary>
    /// chuyen mau de marking khi lua chon vao cac slot trong inventory
    /// </summary>
    public void DeSelect()
    {
        image.color = notSelectColor;
    }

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
