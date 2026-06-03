using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(menuName = "ScriptableObjects/Item")] // dong nay tao cai menu tao moi item nhanh khi bam trong phan project. string co the doi, nhung cu de the di.
public class Item : ScriptableObject
{

    [Header("Only Gameplay")]
    public TileBase tile; // show graphic on the map, not use in inventory
    public ItemType type; // itemtype, action, range khong su dung. cai nay co the dung cho nhung item khac nhu tool, weapon, food, etc. de phan biet item. con trong inventory thi k can den no
    public ActionType actionType;
    public Vector2Int range = new Vector2Int(1, 1);

    [Header("Only UI")]
    public string nameItem;
    public float HP;
    public float MP;
    public float str;
    public float agi;
    public float vit;
    public float eng;
    public bool stackable = true; // item co de stack len nhau hay khong, cai nay chi de hien thi tren inventory, khong lien quan den gameplay

    public bool isWearable = true;


    [Header("Both Gameplay and Inventory")]
    public Sprite Sprite_image; // show item on inventory
    public enum ItemType
    {
        Heal, Mana, Armor, Weapon, Asseccory, Chest, ChestRed, Coin, Head, Pant, Boots, Gloves
    }

    public enum ActionType
    {
        swallow, wearable, notWearable
    }



    public void Use(PlayerScript player)
    {

        switch (type)
        {
            case Item.ItemType.Heal:
                player.CurrentHP += 5;
                if (player.CurrentHP == player.MaxHP)
                    player.CurrentHP = player.MaxHP;
                Debug.Log("Heal item used, current HP: " + player.CurrentHP);
                break;
            case Item.ItemType.Mana:
                player.CurrentMP += 5;
                if (player.CurrentMP == player.MaxMP)
                    player.CurrentMP = player.MaxMP;
                Debug.Log("Mana item used, current MP: " + player.CurrentMP);
                break;
            default:
                Debug.Log("item has no effect");
                break;
        }
    }
}
