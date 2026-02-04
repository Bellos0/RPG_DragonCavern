using UnityEngine;

public class PlayerScript : Common
{
    Vector2 playerVel;
    public static PlayerScript Instance;
    [SerializeField] public UIScript UIScript;
    protected override void Awake()
    {
        base.Awake();
        maxHP = 30f;
        Instance = this;
        currentHP = maxHP;
        //rb = GetComponent<Rigidbody2D>();
    }
    // Start is called before the first frame update
    void Start() => Instance = this;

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
      //UIScript.getPlayerHP();
    }

    public float GetMaxHP() => maxHP;
    public float GetHP() => currentHP;


    protected override void TakeDamage(int damage) => base.TakeDamage(damage);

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

    public void SoftAttack() => TakeDamage(2);

    public void HeavyAttack() => TakeDamage(4);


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
                float jumpF = 5f;
                rb.velocity = Vector2.up * jumpF;
            }
        }
        else
            return;
    }
}
