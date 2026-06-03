using UnityEngine;
using UnityEngine.EventSystems;

public class EquipmentSlotScript : InventorySlot
{
    [SerializeField] public bool isWearable;
    [SerializeField] public Item.ItemType itemType;


    void Awake()
    {
        // base.Awake();
    }
    public override void OnDrop(PointerEventData eventData)
    {
        //  base.OnDrop(eventData);

        InventoryItem item = eventData.pointerDrag.GetComponent<InventoryItem>();
        InventorySlot _sourceSlot = item.OriginalParent.GetComponentInParent<InventorySlot>();
        // truong hop ondrop item vao eq slot
        if (item != null && currentItem == null && item.itemData.type == itemType && item.itemData.isWearable)
        {
            item.OriginalParent = Visual_Slot_transform;
            item.transform.SetParent(this.Visual_Slot_transform);
            item.transform.localPosition = Vector3.zero;
            item.transform.localScale = new Vector3(2f, 2f, 2f);
            currentItem = item;
            _sourceSlot.currentItem = null;
        }
        else
        {
            item.transform.SetParent(_sourceSlot.Visual_Slot_transform);
            item.transform.localScale = Vector3.one;
        }
    }

}
