using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIScript : MonoBehaviour
{
    // [SerializeField] GameObject overScene;

    [SerializeField] TextMeshProUGUI playerHPIndex;
    [SerializeField] TextMeshProUGUI playerMaxHP;
    float PlayerHP;
    public static UIScript service;
   public static string sceneCurrent;
    [SerializeField] GameObject MenuPanel;
    [SerializeField] PlayerScript playerScript;
    public ExitScript exitScript;
    public LogicalScript logicalScript;

    private void Awake()
    {
        service = this;
        exitScript = ExitScript.service;
        logicalScript = LogicalScript.instance;
    }

    private void Start()
    {

    }


    private void Update()
    {
        PlayerHP_UI();
        HandleExit();
        if (Input.GetKeyDown(KeyCode.P))
        {
            MenuPanel.SetActive(true);
        }
    }

    /// <summary>
    /// link den method save trong logicalScript
    /// </summary>
    public void SaveGame()
    {
        logicalScript.Save(playerScript);
    }


    /// <summary>
    /// link den load game trong logicalScript  
    /// </summary>
    public void LoadGame()
    {
        logicalScript.LoadSave(playerScript);
    }

    private void HandleExit()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            gameover();
        }
    }


    public void gameover()
    {
        sceneCurrent = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(2);
    }
    

   

    public void PlayerHP_UI()
    {
        playerHPIndex.text = getPlayerHP();
        playerMaxHP.text = getMaxHP();
    }

    public string getPlayerHP()
    {
        int currentHP = Convert.ToInt32(playerScript.GetHP());
        PlayerHP = playerScript.GetHP();
        return $"{currentHP} ";
    }

    public string getMaxHP()
    {
        int maxHP = Convert.ToInt32(playerScript.GetMaxHP());
        return $"/{maxHP} ";
    }

}
