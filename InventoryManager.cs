using UnityEngine;


/// <summary>
/// Class nay su dung de kiem soat toan bo logic cua inventory.
/// them item, tao moi item, kiem tra item co the stack hay khong, kiem tra inventory con slot trong hay khong, lay item da duoc chon tren toolbar, etc.
/// 
/// </summary>
public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    public Item[] startItem;

    public InventorySlot[] inventorySlots; // khai bao tong so luong slot inventory, nem toan bo cac inventory slot vao day thi se ra so luong
    public GameObject inventoryItemPrefab; // khai bao inventoryitem de clone nhu mong muon.
    private int maxStackable = 5;

    int selectedSlot = -1;
    float timercooldown = 2f;
    float lastInputtime = 0;

    public int SelectedSlot { get => selectedSlot; set => selectedSlot = value; }

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        foreach (Item item in startItem)
        {
            AddItem(item);
        }
    }

    private void Update()
    {
        InpunKBToSelectedItemToolbar();


    }

    /// <summary>
    /// cach moi thay vi duyet tuan tu tung truong hop cua getkeydown, 
    /// minh su dung dang inputstring va tien hanh ep kieu no de chuyen doi so.
    /// con khong binh thung thi cu dung if else if de duyet tung keycode 1 2 3 cho tung phim cu the
    /// </summary>
    private void InpunKBToSelectedItemToolbar()
    {
        if (Time.time - lastInputtime < timercooldown)
        {
            return;
        }
        if (Input.inputString != null)
        {
            bool isNumber = int.TryParse(Input.inputString, out int number);
            if (isNumber && number > 0 && number < 10)
            {

                ChangeSelectedSlot(number - 1);
                lastInputtime = Time.time;
            }
        }
    }

    void ChangeSelectedSlot(int newValue) // newValue tuc la vi tri nao se duoc thay doi trang thai mau
    {
        if (SelectedSlot >= 0)
        {
            inventorySlots[SelectedSlot].DeSelect();
        }
        inventorySlots[newValue].Select();
        SelectedSlot = newValue;
    }

    /// <summary>
    /// them moi mot item vao trong inventory, thong qua duyet thu muc con,
    /// de xac nhan vi tri do con trong hay khong.
    /// </summary>
    /// <param name="item"></param>
    /// <returns></returns>
    public bool AddItem(Item item)
    {
        // stack item in inventory
        /*
         * y tuong la tao 1 slot la 1 trong so cac slot cua inventory tong.
         * trong slot do co 1 item, kiem tra co hay khong bang cach getcompo in children, boi cach tao item trong slot no nhu cay thu muc, item la con cua slot. do vay khi getcomp in childrent, co item thi se != null va nguoc lai.
         * kiem tra cac dieu kien, co item trong slot, item trong slot = item them vao, so luong nho hon gia tri lon nhat cho phep, item co the stack voi nhau
         */
        for (int j = 0; j < inventorySlots.Length; j++)
        {
            InventorySlot slotStack = inventorySlots[j];
            InventoryItem itemstack = slotStack.GetComponentInChildren<InventoryItem>();
            if (itemstack != null && itemstack.item == item && itemstack.count < maxStackable && itemstack.item.stackable)

            {
                itemstack.count++;
                itemstack.RefreshCountItem();
                return true;
            }
        }



        // find empty slot in inventory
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


    /// <summary>
    /// method nay su dung de them moi item vao trong inventory,
    /// thong tuong se su dung khi them item mac dinh.
    /// </summary>
    /// <param name="item"></param>
    /// <param name="slot"></param>
    void SpawnNewItem(Item item, InventorySlot slot)
    {
        GameObject newItemGo = Instantiate(inventoryItemPrefab, slot.transform);
        InventoryItem inventoryItem = newItemGo.GetComponent<InventoryItem>();
        inventoryItem.InitialiseItem(item);
    }


    public Item GetSelectedItem(bool use)
    {
        if (SelectedSlot < 0)
        {
            return null;
        }
        InventorySlot invenSlot = inventorySlots[SelectedSlot];
        InventoryItem itemInSlot = invenSlot.GetComponentInChildren<InventoryItem>();
        if (itemInSlot != null)
        {
            Item _item = itemInSlot.item;
            if (use)
            {
                itemInSlot.count--;
                if (itemInSlot.count <= 0)
                {
                    Destroy(itemInSlot.gameObject);
                }
                else
                {

                    itemInSlot.RefreshCountItem();
                }
            }
            return _item;
        }
        return null;
    }

}
