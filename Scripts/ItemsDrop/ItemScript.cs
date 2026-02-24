using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemScript : MonoBehaviour
{

    PlayerScript player;
    //GameObject itemObject;
   public int itemPoint;
    public enum ItemType
    {
        Chest =1,
        ChestRed=2,
        Coin=3
    }
    public ItemType itemtype;
    private void Awake()
    {
        player = GameObject.FindAnyObjectByType<PlayerScript>();
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


}
