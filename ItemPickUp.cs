using UnityEngine;

public class ItemPickUp : MonoBehaviour
{
    [SerializeField] PlayerScript player;
    [SerializeField] InventoryManager inventoryManager;
    public int itemPoint;
    Item itemData;

    private void Awake()
    {
        player = GameObject.FindAnyObjectByType<PlayerScript>();
        inventoryManager = GameObject.FindAnyObjectByType<InventoryManager>();
    }


    /// <summary>
    /// tham chieu item duoc clone voi item data da duoc setup trong progect
    /// </summary>
    /// <param name="item"></param>
    public void Initialized(Item item)
    {
        itemData = item;
        GetComponent<SpriteRenderer>().sprite = itemData.Sprite_image;

        //Debug.Log("item pickup initialized with item: " + itemData.name);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer != LayerMask.NameToLayer("Player"))
            return;
        Debug.Log("va cham voi player");

        if (itemData != null && inventoryManager != null)
        {

            inventoryManager.AddItem(itemData);
            Destroy(gameObject);
        }

    }

}
