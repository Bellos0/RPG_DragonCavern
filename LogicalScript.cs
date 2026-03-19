using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LogicalScript : MonoBehaviour
{
    public int respawnCodition;
    public static LogicalScript instance;
    public int levelIndex;
    public int DeathSignal;

    private void Awake()
    {
        instance = this;
        respawnCodition = 0;
        DeathSignal = 0;
    }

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
            respawnCodition = data.respawnCodition;
            player.SceneCurrent = data.sceneName;


            if (!string.IsNullOrEmpty(player.SceneCurrent))
            {
                SceneManager.LoadScene(player.SceneCurrent);
            }
        }
    }
}
