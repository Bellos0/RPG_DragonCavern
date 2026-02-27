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

    public static string sceneCurrent;
    public static UIScript service;
    [Space]
    [Space]
    [Space]
    [SerializeField] GameObject MenuPanel;
    [SerializeField] PlayerScript playerScript;
    EnemyScript enemyScript;
    public ExitScript exitScript;
    public LogicalScript logicalScript;

    [Space]
    [Space]
    [Space]
    [SerializeField] TextMeshProUGUI EnemyHPIndex;
    [SerializeField] TextMeshProUGUI EnemyMaxHP;
    float EnemyHP;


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

        //Handle_EnemyHPIndex();
    }

    private void Handle_EnemyHPIndex()
    {
        int CurrentEnemyHP = Convert.ToInt32(enemyScript.GetCurrentEnemyHP());
        EnemyHP = CurrentEnemyHP;
        EnemyHPIndex.text = EnemyHP.ToString();
        EnemyMaxHP.text ="/"+ enemyScript.GetMaxEnemyHP().ToString();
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
        playerHPIndex.text = getCurrentPlayerHP();
        playerMaxHP.text = getMaxPlayerHP();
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
