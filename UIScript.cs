using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIScript : MonoBehaviour
{
    // [SerializeField] GameObject overScene;

    [SerializeField] TextMeshProUGUI playerHPIndex;
    [SerializeField] TextMeshProUGUI playerMaxHP;
    [SerializeField] TextMeshProUGUI playerLevel;
    [SerializeField] TextMeshProUGUI playerStr;
    [SerializeField] TextMeshProUGUI playerAgi;
    [SerializeField] TextMeshProUGUI playerVit;
    [SerializeField] TextMeshProUGUI playerEng;
    float PlayerHP;

    public static string sceneCurrent;
    public static UIScript service;
    [Space]
    [Space]
    [Space]
    [SerializeField] GameObject MenuPanel;
    [SerializeField] GameObject Main_Inventory_Group;
    [SerializeField] GameObject BTN_show_MainInventory;
    [SerializeField] GameObject StatementPanel;
    [SerializeField] PlayerScript playerScript;
    // [SerializeField] GameObject Equipment_Inventory;
    EnemyScript enemyScript;
    public ExitScript exitScript;
    public LogicalScript logicalScript;

    [Space]
    [Space]
    [Space]
    [SerializeField] Slider playerHP;
    [SerializeField] Slider playerMP;
    [SerializeField] protected Slider sliderExp; // slider bar Mana tren screen, dang nhu HUD trong dota
    [SerializeField]
    TextMeshProUGUI LevelMonitor
       ;
    private int signal;

    private void Awake()
    {
        service = this;
        exitScript = ExitScript.service;
        logicalScript = LogicalScript.instance;
        enemyScript = GameObject.FindAnyObjectByType<EnemyScript>();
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

        if (Input.GetKeyDown(KeyCode.C))
        {
            StatementPanel.SetActive(true);
        }
        //ShowInventory();
        //CloseInventory();
    }

    public void CloseInventory()
    {
        if (signal == 1)
        {

            Main_Inventory_Group.SetActive(false);
            BTN_show_MainInventory.SetActive(true);
            signal = 0;
        }
    }


    public void ShowInventory()
    {
        signal = 0;
        //if (Input.GetKeyDown(KeyCode.I))
        {
            Main_Inventory_Group.SetActive(true);
            BTN_show_MainInventory.SetActive(false);
            signal = 1;
        }
    }

    private void Handle_EnemyHPIndex()
    {
        int CurrentEnemyHP = Convert.ToInt32(enemyScript.GetCurrentEnemyHP());
        //EnemyHP = CurrentEnemyHP;
        //EnemyHPIndex.text = EnemyHP.ToString();
        //EnemyMaxHP.text = "/" + enemyScript.GetMaxEnemyHP().ToString();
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

    public void CloseMenuPanel() => MenuPanel.SetActive(false);
    public void CloseStatementPanel() => StatementPanel.SetActive(false);


    public void PlayerHP_UI()
    {
        playerHPIndex.text = getCurrentPlayerHP();
        playerMaxHP.text = getMaxPlayerHP();
        playerHP.value = playerScript.GetCurrentPlayerHP();
        playerHP.maxValue = playerScript.GetMaxPlayerHP();
        playerMP.value = playerScript.GetCurrentPlayerMP();
        playerMP.maxValue = playerScript.GetMaxPlayerMP();
        sliderExp.maxValue = playerScript.MaxExp;
        playerStr.text = playerScript.GetStrIndex().ToString();
        playerAgi.text = playerScript.Agility.ToString();
        playerVit.text = playerScript.Vitality.ToString();
        playerEng.text = playerScript.Energy.ToString();
        playerLevel.text = playerScript.Level.ToString();
        AddExperiencePoint();
        LevelMonitor.text = playerScript.Level.ToString();
    }

    private void AddExperiencePoint()
    {
        if (logicalScript.DeathSignal != 0)
        {
            playerScript.CurrentExp += enemyScript.ReturnExp();
            sliderExp.value = playerScript.CurrentExp;
            if (playerScript.CurrentExp >= playerScript.MaxExp)
            {
                playerScript.LevelUp();
                playerScript.CurrentExp = 0;
                sliderExp.value = 0;
            }
            logicalScript.DeathSignal = 0;
        }
    }

    public string getCurrentPlayerHP()
    {
        int CurrentPlayerHP = Convert.ToInt32(playerScript.GetCurrentPlayerHP());
        // PlayerHP = playerScript.GetHP();
        return $"{CurrentPlayerHP} ";
    }

    public string getMaxPlayerHP()
    {
        int maxPlayerHP = Convert.ToInt32(playerScript.GetMaxPlayerHP());
        return $"/{maxPlayerHP} ";
    }



}
