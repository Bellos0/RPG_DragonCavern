using UnityEngine;

public class demoSpawn : MonoBehaviour
{
    /*
     * script nay dung de test cac chuc nang add item trong inventory thong qua cac nut bam button 1 2 tren man hinh.
     */


    public InventoryManager inventoryManager;
    public Item[] itemspickup;

    // done
    public void PickupItem(int id)
    {
        bool rerult = inventoryManager.AddItem(itemspickup[id]);
        if (rerult)
            Debug.Log(itemspickup[id].name + " added");
        else
            Debug.Log("item wasn't added");
    }


    // them item khong stack, item them == current item
    //public void addItem_existSlot_NoneStackable(int id)
    //{
    //    bool result = inventoryManager.Additem_ExistSlot_NoneStack(itemspickup[id]);
    //    if (result)
    //    {
    //        Debug.Log(itemspickup[id].name + " added");
    //    }
    //    else
    //        Debug.Log("addItem_existSlot_NoneStackable false");
    //}

    //// cai nay dnag chay OK
    //public void addItem_existSlot_stackable(int id)
    //{
    //    bool result = inventoryManager.AddItem_existSlotStackable(itemspickup[id]);
    //    if (result)
    //    {
    //        Debug.Log(itemspickup[id].name + " added");
    //    }
    //    else
    //        Debug.Log("addItem_existSlot_stackable false");
    //}

    //public void GetItemInSlot_BTN()
    //{
    //    Item isItem = inventoryManager.GetSelectedItem(false);
    //    if (isItem != null)
    //    {
    //        Debug.Log("item exist");
    //    }
    //    else
    //    {
    //        Debug.Log("slot is null");
    //    }
    //}


    //public void UseItemInSlot_BTN()
    //{
    //    Item useItem = inventoryManager.GetSelectedItem(true);
    //    if (useItem != null) { Debug.Log("used " + useItem.name); }
    //    else { Debug.Log("not use item"); }
    //}
}
