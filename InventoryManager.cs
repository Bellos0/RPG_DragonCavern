using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public InventorySlot[] inventorySlots; // khai bao tong so luong slot cua inventory
    public GameObject inventoryItemPrefab; // khia bao inventoryitem

    public bool AddItem(Item item)
    {
        for (int i = 0; i < inventorySlots.Length; i++)
        {
            InventorySlot slot = inventorySlots[i]; // khai bao cac vi tri cu the tung slot
            InventoryItem itemInSlot = slot.GetComponentInChildren<InventoryItem>();
            // khai bao cac item trong tung slot, cac item nay lay het cac method, thuoc tinh cua inventoryitem.
            // boi vi la getcomponentinchildren boi vi slot |-> item, theo thu tu do, hien tai dang la slot, muon lay thuoc tinh cua script thi ta phai dung getcominchild moi truy xuat duoc den item, con chi getcom thi chi co the truy xuat den inventoryslot, ngay lap tuc bao null ngay
            // truong hop iteminslot = null, tuc la no k co item nao trong do thi ta the them moi, con co item tra khong cho them moi
            // su dung cho bai toan kiem tra inventory con cho trong hay khong
            if (itemInSlot == null)
            {
                SpawnNewItem(item, slot);
                return true;
            }

        }
        return false;
    }

    void SpawnNewItem(Item item, InventorySlot slot)
    {
        GameObject newItemGo = Instantiate(inventoryItemPrefab, slot.transform);
        InventoryItem inventoryItem = newItemGo.GetComponent<InventoryItem>();
        inventoryItem.InitialiseItem(item);
    }
}
