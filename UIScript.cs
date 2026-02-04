using System;
using TMPro;
using UnityEngine;

public class UIScript : MonoBehaviour
{
    GameObject overScene;

    [SerializeField] TextMeshProUGUI playerHPIndex;
    float PlayerHP;
    public static UIScript service;

    [SerializeField] PlayerScript playerScript;

    private void Awake() => service = this;
    private void Start()
    {

    }


    private void Update() => PlayerHP_UI();


    public void gameover() => overScene.SetActive(true);
    public void startgame()
    {
        // level1Scene.SetActive(true);
    }

    public void endgame()
    {
        Application.Quit();
    }

    public void PlayerHP_UI() => playerHPIndex.text = getPlayerHP();

    public string getPlayerHP()
    {
        int currentHP = Convert.ToInt32(playerScript.GetHP());
        PlayerHP = playerScript.GetHP();
        return $"{currentHP} ";
    }
}
