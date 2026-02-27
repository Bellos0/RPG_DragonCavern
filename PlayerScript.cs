using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerScript : Common
{
    Vector2 playerVel;
    private string sceneCurrent;
    public static PlayerScript Instance;
    public HealBarFloat healBarFloat;
    [SerializeField] public UIScript UIScript;
    int bonusDamage = 0;
    [Space]
    [SerializeField] protected Slider sliderHeal; // slider bar Heal tren screen, dang nhu HUD trong dota

    public string SceneCurrent { get => sceneCurrent; set => sceneCurrent = value; }

    protected override void Awake()
    {
        base.Awake();

        Instance = this;
        strenght = 6;

    }

    protected override void Start()
    {
        base.Start();
        sceneCurrent = SceneManager.GetActiveScene().name;
        sliderHeal.maxValue = maxHP;
        sliderHeal.value = CurrentHP;
        healBarFloat.UpdateHealBar(CurrentHP, maxHP);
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
    }


    

    public float GetMaxPlayerHP() => maxHP;
    public float GetCurrentPlayerHP() => CurrentHP;


    protected override void TakeDamage(int damage)
    {
        base.TakeDamage(damage);
        sliderHeal.value = CurrentHP;
        healBarFloat.UpdateHealBar(CurrentHP, maxHP);
        
    }

    protected override void HandleAttack()
    {
        // base.HandleAttack();
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            anim.SetTrigger("softAttack");
            currentAttack = AttackType.Soft;
            // Debug.Log("Soft Attack");
        }
        if (Input.GetKeyDown(KeyCode.Mouse1))
        {
            anim.SetTrigger("heavyAttack");
            currentAttack = AttackType.Heavy;
            // Debug.Log("Heavy Attack");
        }
    }

    public void SoftAttack()
    {
        TakeDamage(2 + bonusDamage);
        Debug.Log(2 + " " + bonusDamage);
    }

    public void HeavyAttack()
    {
        TakeDamage(4 + bonusDamage);
        Debug.Log(4 + " " + bonusDamage);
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

    /// <summary>
    /// dung de trigger chest, reward khi player cham vao 1 cai gi do
    /// don gian nhat la hoi mau
    /// dung ontrigger o player khong phai o item, vi khi item drop xuong no cung se va cham voi map, cung tinhs la ontrigger vs map, nen se khong kich hoat duoc ontrigger neu de o item
    /// </summary>
    /// <param name="collision"></param>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //CurrentHP += 2 * logicalScript.levelIndex;
        //if (CurrentHP > maxHP)
        //    CurrentHP = maxHP;
        //Destroy(collision.gameObject, 2f);


        /*
         * hien tai thu nghiem debug.log tra ra ket qua: Chest  player, chestRed Player.
         * set thu dieu kien if de xem tuong ung cac chest drop, thi co hien thi.
         * trang thai dang test la trang thai so 2
         */

        ItemScript item = collision.gameObject.GetComponent<ItemScript>();

        if (item != null)
        {
            switch (item.itemtype)
            {
                case ItemScript.ItemType.Chest:
                    CurrentHP += item.itemPoint;
                    if (CurrentHP > maxHP)
                        CurrentHP = maxHP;
                    Debug.Log("Chest actived " + item.itemPoint);
                    Destroy(collision.gameObject, 0.1f);
                    break;
                case ItemScript.ItemType.ChestRed:
                    CurrentHP += item.itemPoint;
                    if (CurrentHP > maxHP)
                        CurrentHP = maxHP;
                    Debug.Log("ChestRed actived " + item.itemPoint);
                    Destroy(collision.gameObject, 0.1f);
                    break;
                case ItemScript.ItemType.Coin:
                    bonusDamage += item.itemPoint;
                    Debug.Log("Treasure actived " + item.itemPoint);
                    Destroy(collision.gameObject, 0.1f);
                    break;
            }
        }


    }

}
