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
    public bool stackable = true; // item co de stack len nhau hay khong, cai nay chi de hien thi tren inventory, khong lien quan den gameplay


    [Header("Both Gameplay and Inventory")]
    public Sprite image; // show item on inventory
    public enum ItemType
    {
        rsHeal, rsMana
    }

    public enum ActionType
    {
        swallow
    }
}
