using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerScript : Common
{
    Vector2 playerVel;
    float Current_Exp;
    float maxExp;
    float level;
    private string sceneCurrent;
    public LifeIndexFloat_HP healBarFloat;
    public LifeIndexFloat_MP manaBarFloat;

    float timer = 0f;
    float timeDelay = 3f;
    float currentTime = 0f;

    [Space]
    [Header("Player Index Appdex")]
    [SerializeField] private float agility;
    [SerializeField] private float vitality;
    [SerializeField] private float energy;

    [Space]
    [Header("UI component")]
    [SerializeField] protected Slider sliderHeal; // slider bar Heal tren screen, dang nhu HUD trong dota
    [SerializeField] protected Slider sliderMana; // slider bar Mana tren screen, dang nhu HUD trong dota





    [Space]
    [Header("Script comunication")]
    [SerializeField] public UIScript UIScript;
    public static PlayerScript Instance;
    private int lvup_Condition = 0;

    public string SceneCurrent { get => sceneCurrent; set => sceneCurrent = value; }
    public float CurrentExp { get => Current_Exp; set => Current_Exp = value; }
    public float MaxExp { get => maxExp; set => maxExp = value; }
    public float Level { get => level; set => level = value; }
    public float Agility { get => agility; set => agility = value; }
    public float Vitality { get => vitality; set => vitality = value; }
    public float Energy { get => energy; set => energy = value; }



    // TODO: - dinh rawdamage ban dau o ham start de no co gia tri khoi dau khi bat dau, nhung khi len level thi trang thai rawdamage se duoc cap nhat lai khi ay se can 1 ham tra ve gia tri de rawdamage co the duoc tinh lai.
    // trong common thi player_takedamage la ham co virtual roi, thi sang day overide lai no cap nhat rawdamage theo cong thuc moi de co the thuc hien lai damage 1 cach cu the nhat.


    protected override void Awake()
    {
        base.Awake();

        Instance = this;
        strength = 6f;
        agility = 4f;
        vitality = 5f;
        energy = 3f;
        MaxExp = logicalScript.levelIndex * 1000;
        CurrentExp = 0;
    }

    protected override void Start()
    {

        rawDamage = (int)(strength * 1.2f + agility * 0.5f);

        maxHP = (strength * .6f + vitality * .8f) * logicalScript.levelIndex * 3f;
        CurrentHP = maxHP;

        maxMP = energy * logicalScript.levelIndex * 4;
        currentMP = maxMP;

        sceneCurrent = SceneManager.GetActiveScene().name;
        sliderHeal.maxValue = maxHP;
        sliderHeal.value = CurrentHP;
        healBarFloat.UpdateHealBar(CurrentHP, maxHP);
        manaBarFloat.UpdateManaBar(CurrentMP, maxMP);
        timer = 0;
        currentTime = timer;
        level = 1;
    }



    // Update is called once per frame
    protected override void Update()
    {
        HandleCollision();
        HandleAnimator();
        HandleFlip();
        HandleAttack();
        Motion(5f);
        Jump(isGrounded);
        playerVel = rb.velocity;
        GetCurrentPlayerHP();
        healBarFloat.UpdateHealBar(CurrentHP, maxHP);
        manaBarFloat.UpdateManaBar(CurrentMP, maxMP);
        getCurrentTime();
        RestoreMP_HP();
        GetStrIndex();

    }
    /// <summary>   
    /// tra gia gia tri strength, khong can cho cac thong so khac vi da co property de return gia tri roi,
    /// strength xuat hien o common class nen moi can phai capture no sau do return ra ngoai de doc duoc tri


    public float GetStrIndex() => strength;

    private void RestoreMP_HP()
    {
        currentTime += timer + Time.deltaTime;
        if (currentTime > timeDelay)
        {
            CurrentMP += 2f;
            currentHP += 2f;
            if (CurrentHP > maxHP)
                CurrentHP = maxHP;
            if (CurrentMP > maxMP)
                CurrentMP = maxMP;
            currentTime = 0;
        }

    }

    public float getCurrentTime() => currentTime;

    public float GetMaxPlayerHP() => maxHP;
    public float GetCurrentPlayerHP() => CurrentHP;
    public float GetCurrentPlayerMP() => CurrentMP;
    public float GetMaxPlayerMP() => maxMP;

    public void LevelUp()
    {
        level++;
        UpdateState();
    }

    private void UpdateState()
    {
        strength += 2f;
        agility += 1f;
        vitality += 1f;
        energy += 1f;
    }

    protected override void HandleAttack()
    {
        // base.HandleAttack();
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            //if (currentMP <= 0)
            {
                anim.SetTrigger("softAttack");
                currentAttack = AttackType.Soft;

                // Debug.Log("Soft Attack");
            }

        }
        if (CurrentMP <= 0)
        {
            return;
        }
        if (Input.GetKeyDown(KeyCode.Mouse1))
        {
            anim.SetTrigger("heavyAttack");
            currentAttack = AttackType.Heavy;
            CurrentMP -= 4;
            // Debug.Log("Heavy Attack");
        }




    }

    /// <summary>
    /// method nay dung de tra ra gia tri van toc cua player
    /// dung no de di chuyen map, luc nay player dung yen tai giua man hinh
    /// y tuong nhu trong flapy bird, nhung thuc the la khong nen lam nhu the, khi map qua rong lon se gay lag giat khi choi.
    /// tot nhat la di chuyen player va camera cung luc khi ay se toi uu hon.
    /// </summary>
    /// <returns></returns>
    public Vector2 PlayerVelocity() => playerVel;


    protected override void Motion(float movespeed) => base.Motion(movespeed);

    private void Jump(bool ground)
    {
        if (ground)
        {
            if (Input.GetKeyDown(KeyCode.W))
            {
                float jumpF = 8f;
                rb.velocity = Vector2.up * jumpF;
            }
        }
        else
            return;
    }






    #region Old Collision 
    /// <summary>
    /// dung de trigger chest, reward khi player cham vao 1 cai gi do
    /// don gian nhat la hoi mau
    /// dung ontrigger o player khong phai o item, vi khi item drop xuong no cung se va cham voi map, cung tinhs la ontrigger vs map, nen se khong kich hoat duoc ontrigger neu de o item
    /// </summary>
    /// <param name="collision"></param>
    //private void OnTriggerEnter2D(Collider2D collision)
    //{
    //    //CurrentHP += 2 * logicalScript.levelIndex;
    //    //if (CurrentHP > maxHP)
    //    //    CurrentHP = maxHP;
    //    //Destroy(collision.gameObject, 2f);


    //    /*
    //     * hien tai thu nghiem debug.log tra ra ket qua: Chest  player, chestRed Player.
    //     * set thu dieu kien if de xem tuong ung cac chest drop, thi co hien thi.
    //     * trang thai dang test la trang thai so 2
    //     */

    //    ItemPickUp item = collision.gameObject.GetComponent<ItemPickUp>();

    //    if (item != null)
    //    {
    //        switch (item.itemtype)
    //        {
    //            case ItemPickUp.ItemType.Chest:
    //                CurrentHP += item.itemPoint;
    //                if (CurrentHP > maxHP)
    //                    CurrentHP = maxHP;
    //                Debug.Log("Chest actived " + item.itemPoint);
    //                Destroy(collision.gameObject, 0.1f);
    //                break;
    //            case ItemPickUp.ItemType.ChestRed:
    //                CurrentHP += item.itemPoint;
    //                if (CurrentHP > maxHP)
    //                    CurrentHP = maxHP;
    //                Debug.Log("ChestRed actived " + item.itemPoint);
    //                Destroy(collision.gameObject, 0.1f);
    //                break;
    //            case ItemPickUp.ItemType.Coin:
    //                bonusDamage += item.itemPoint;
    //                Debug.Log("Treasure actived " + item.itemPoint);
    //                Destroy(collision.gameObject, 0.1f);
    //                break;
    //        }
    //}
    #endregion

}


