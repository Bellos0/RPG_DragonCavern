using UnityEngine;

public class ItemScript : MonoBehaviour
{
    PlayerScript player;
    //GameObject itemObject;
    public int itemPoint;
    public enum ItemType
    {
        Chest = 1,
        ChestRed = 2,
        Coin = 3
    }
    public ItemType itemtype;
    private void Awake()
    {
        player = GameObject.FindAnyObjectByType<PlayerScript>();
    }
}
