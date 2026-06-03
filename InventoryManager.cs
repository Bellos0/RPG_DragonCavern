using UnityEngine;


public class InventoryManager : MonoBehaviour
{
    [Header("References")]
    public InventorySlot[] slots; // khai báo toàn bộ các slot trong inventory 
    public static InventoryManager instance;
    public GameObject itemPrefab;
    int selectedSlot = -1; // slot đang được chọn, mặc định là -1 (không có slot nào được chọn)
    public Item[] startItem; // mảng item khởi đầu, có thể setup trong inspector để thêm item vào inventory khi bắt đầu game

    public PlayerScript player;

    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        for (int i = 0; i < startItem.Length && i < slots.Length; i++)
        {
            SpawnItem(startItem[i], slots[i]);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            selectedSlot = 1;
            UseItem(selectedSlot - 1);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            selectedSlot = 2;
            UseItem(selectedSlot - 1);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            selectedSlot = 3;
            UseItem(selectedSlot - 1);
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            selectedSlot = 4;
            UseItem(selectedSlot - 1);
        }
        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            selectedSlot = 5;
            UseItem(selectedSlot - 1);
        }
    }


    /// <summary>
    /// add item vao empty slot
    /// da xu ly duoc viec item bi ket lai 1 slot,
    /// hoan thanh truong hop nay
    /// </summary>
    /// <param name="item"></param>
    /// <param name="quantity"></param>
    /// <returns></returns>
    public bool AddItem(Item item, int quantity = 1)
    {
        UnityEngine.Debug.Log("AddItem_emptySlot");
        for (int i = 0; i < slots.Length; i++)
        {
            // nếu slot còn trống thì thêm item mới vào slot đó 
            if (slots[i].currentItem == null)
            {
                GameObject newItemObj = Instantiate(itemPrefab, slots[i].Visual_Slot_transform);
                newItemObj.transform.localPosition = Vector3.zero;
                InventoryItem newItem = newItemObj.GetComponent<InventoryItem>();
                newItem.itemData = item;
                newItem.quantity = quantity;
                newItem.imange.sprite = item.Sprite_image;
                slots[i].currentItem = newItem;
                return true;
            }

            // truong hop slot da co item
            // item do khong the stack duoc
            if (slots[i].currentItem != null)
            {
                InventoryItem non_StackItem_current = slots[i].currentItem;
                if (slots[i].currentItem.itemData == item && !item.stackable)
                {
                    for (int j = 0; j < slots.Length; j++)
                    {
                        if (slots[j].currentItem == null & j != i)
                        {
                            GameObject newStackItemGo = Instantiate(itemPrefab, slots[j].Visual_Slot_transform);
                            newStackItemGo.transform.localPosition = Vector3.zero;
                            InventoryItem new_noStack_ItemAdded = newStackItemGo.GetComponent<InventoryItem>();
                            new_noStack_ItemAdded.itemData = item;
                            new_noStack_ItemAdded.quantity = quantity;
                            new_noStack_ItemAdded.imange.sprite = item.Sprite_image;
                            slots[j].currentItem = new_noStack_ItemAdded;
                            return true;
                        }

                    }
                }
            }



            // truong hop slot da co item
            // item do co the stack duoc
            if (slots[i].currentItem != null)
            {
                InventoryItem stackItem = slots[i].Visual_Slot_transform.GetComponentInChildren<InventoryItem>();
                if (item.stackable && stackItem.itemData == item)
                {
                    stackItem.quantity++;
                    stackItem.RefreshQuanity();
                    return true;
                }
            }

        }
        UnityEngine.Debug.Log("AddItem_emptySlot false");
        return false;
    }

    #region Sample additem voi 2 truong hop 
    //public bool Additem_ExistSlot_NoneStack(Item item, int quantity = 1)
    //{
    //    UnityEngine.Debug.Log("Additem_ExistSlot_NoneStack");
    //    for (int i = 0; i < slots.Length; i++)
    //        // truong hop slot da co item
    //        // item do khong the stack duoc
    //        if (slots[i].currentItem != null)
    //        {
    //            InventoryItem non_StackItem_current = slots[i].currentItem;
    //            if (slots[i].currentItem.itemData == item && item.stackable == false)
    //            {
    //                for (int j = 0; j < slots.Length; j++)
    //                {
    //                    if (slots[j].currentItem == null & j != i)
    //                    {
    //                        GameObject newStackItemGo = Instantiate(itemPrefab, slots[j].Visual_Slot_transform);
    //                        newStackItemGo.transform.localPosition = Vector3.zero;
    //                        InventoryItem new_noStack_ItemAdded = newStackItemGo.GetComponent<InventoryItem>();
    //                        new_noStack_ItemAdded.itemData = item;
    //                        new_noStack_ItemAdded.quantity = quantity;
    //                        new_noStack_ItemAdded.imange.sprite = item.Sprite_image;
    //                        slots[j].currentItem = new_noStack_ItemAdded;
    //                        return true;
    //                    }

    //                }
    //            }
    //        }

    //    return false;
    //}

    //public bool AddItem_existSlotStackable(Item item, int quanlity = 1)
    //{
    //    UnityEngine.Debug.Log("AddItem_existSlotStackable");
    //    for (int i = 0; i < slots.Length; i++)
    //        // truong hop slot da co item
    //        // item do co the stack duoc
    //        if (slots[i].currentItem != null)
    //        {
    //            InventoryItem stackItem = slots[i].Visual_Slot_transform.GetComponentInChildren<InventoryItem>();
    //            if (item.stackable && stackItem.itemData == item)
    //            {
    //                stackItem.quantity++;
    //                stackItem.RefreshQuanity();
    //                return true;
    //            }
    //        }

    //    return false;
    //}
    #endregion
    public void RemoveItem(InventoryItem item)
    {
        foreach (InventorySlot slot in slots)
        {
            if (slot.currentItem == item)
            {
                Destroy(item.gameObject);
                slot.currentItem = null;
                return;
            }
        }
    }

    void SpawnItem(Item item, InventorySlot slot)
    {
        // đoạn này spawn tạo item hiện thị ra trên màn hình UI 
        GameObject newItemSpawn = Instantiate(itemPrefab, slot.Visual_Slot_transform);
        newItemSpawn.transform.localPosition += Vector3.zero;

        // tạo liên kết data cho object được tạo ra với file itemdata.
        InventoryItem newItem = newItemSpawn.GetComponent<InventoryItem>();
        newItem.itemData = item;
        newItem.imange.sprite = item.Sprite_image;
        slot.currentItem = newItem;
    }


    public void UseItem(int slotIndex)
    {
        if (slotIndex < 0)
        {
            return;
        }


        // doe ben duoi su dung de su dung item cho player.
        // mac dinh no se su dung item dang non stackable, tuc la dung xong la xoa,
        // truong hop ma item stackable thi tu nhay vao if ben trong

        // dieu kien if co dien 
        //if (slots[slotIndex].currentItem != null && slots[slotIndex].currentItem.itemData.actionType == Item.ActionType.swallow)

        // dieu kien if dang hien da cua c#
        if (slots[slotIndex].currentItem?.itemData?.actionType == Item.ActionType.swallow)
        {
            // dong nay goi method su dung item trong item.cs
            slots[slotIndex].currentItem.itemData.Use(player);

            // doan nay chi xu ly UI tuong tac voi nguoi dung
            InventoryItem itemInSlot = slots[slotIndex].currentItem;
            if (itemInSlot.itemData.stackable)
            {
                Debug.LogWarning("stackable item has used");
                itemInSlot.quantity--;
                if (itemInSlot.quantity > 0)
                {

                    itemInSlot.RefreshQuanity();
                    return;
                }

            }

            Debug.Log("None Stackable item has used");
            EliminateItem(slotIndex, itemInSlot);

        }
        else
        {
            Debug.Log("truong hop current item null or actiontype # swallow");
            return;
        }


    }


    /// <summary>
    /// xoa bo item sau khi su dung
    /// </summary>
    /// <param name="slotIndex"></param>
    /// <param name="itemInSlot"></param>
    private void EliminateItem(int slotIndex, InventoryItem itemInSlot)
    {
        Destroy(itemInSlot.gameObject);
        slots[slotIndex].currentItem = null;
    }
}