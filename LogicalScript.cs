using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LogicalScript : MonoBehaviour
{
    public int respawnCondition;
    public static LogicalScript instance;
    public int levelIndex;
    public int DeathSignal;
    public PlayerScript playerScript;

    private void Awake()
    {
        instance = this;
        // respawnCondition = 0;
        DeathSignal = 0;
    }


    private void Update()
    {
        //if (InventoryManager.Instance.SelectedSlot >= 0)
        //        ConsumeSelectItem();
        // Item item = InventoryManager.Instance.GetSelectedItem(false); // lua chon item trong inventory toolbar
        /*
         * trong doan nay can 1 doan code de co the su dung su dung item da duoc chon,
         * kieu la co item name roi, thi se co dang itemtype and item action, tu day dua ra cac doan su dung hop ly
         */

    }

    //public void ConsumeSelectItem()
    //{
    //    Debug.Log("consume item begin");
    //    Item item = InventoryManager.instance.GetSelectedItem(true); // lua chon item trong inventory toolbar va xoa item do khoi inventory
    //    if (item != null)
    //        item.Use(playerScript); // su dung item da duoc chon, truyen player vao de su dung item do len player

    //    Debug.Log("consume item end");
    //}



    //void ApplyItemEffect(Item item)
    //{
    //    if (item != null)
    //        switch (item.type)
    //        {
    //            case Item.ItemType.rsHeal:
    //                playerScript.CurrentHP += 5;
    //                if (playerScript.CurrentHP == playerScript.MaxHP)
    //                    playerScript.CurrentHP = playerScript.MaxHP;
    //                Debug.Log("Heal item used, current HP: " + playerScript.CurrentHP);
    //                break;
    //            case Item.ItemType.rsMana:
    //                playerScript.CurrentMP += 5;
    //                if (playerScript.CurrentMP == playerScript.MaxMP)
    //                    playerScript.CurrentMP = playerScript.MaxMP;
    //                Debug.Log("Mana item used, current MP: " + playerScript.CurrentMP);
    //                break;
    //            default:
    //                Debug.Log("item has no effect");
    //                break;
    //        }
    //}

    [System.Serializable]
    public class SaveData
    {
        public int respawnCodition;
        public int levelIndex;
        public string sceneName;
        public float posX, posY, posZ, HP;

    }


    /// <summary>
    /// Doan nay dung de luu trang thai cua player, bao gom HP, toa do xyz, level scene hien tai
    /// tat ca duoc luu vao file json, vi tri se do Application.persistentDataPath cua Unity generated ra.
    /// </summary>
    /// <param name="player"></param>
    public void Save(PlayerScript player)
    {
        SaveData data = new SaveData();
        data.HP = player.GetCurrentPlayerHP();
        data.posX = player.transform.position.x;
        data.posY = player.transform.position.y;
        data.posZ = player.transform.position.z;
        data.levelIndex = levelIndex;
        data.sceneName = player.SceneCurrent;

        string jsonSave = JsonUtility.ToJson(data);
        File.WriteAllText(Application.persistentDataPath + "/savefile.json", jsonSave);
        Debug.Log(Application.persistentDataPath);

    }


    /// <summary>
    /// Load file save tu Application.persistentDataPath, 
    /// neu file ton tai thi se doc du lieu tu file va set lai trang thai cho player, 
    /// bao gom HP, toa do xyz, level scene hien tai
    /// </summary>
    /// <param name="player"></param>
    public void LoadSave(PlayerScript player)
    {
        string path = Application.persistentDataPath + "savefile.json";
        if (File.Exists(path))
        {
            string jsonSave = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(jsonSave);
            player.CurrentHP = data.HP;
            player.transform.position = new Vector3(data.posX, data.posY, data.posZ);
            levelIndex = data.levelIndex;
            respawnCondition = data.respawnCodition;
            player.SceneCurrent = data.sceneName;


            if (!string.IsNullOrEmpty(player.SceneCurrent))
            {
                SceneManager.LoadScene(player.SceneCurrent);
            }
        }
    }
}


