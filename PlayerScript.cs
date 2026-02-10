using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerScript : Common
{
    Vector2 playerVel;
    private string sceneCurrent;
    public static PlayerScript Instance;
    [SerializeField] public UIScript UIScript;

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
    }

    public float GetMaxHP() => maxHP;
    public float GetHP() => CurrentHP;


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
                float jumpF = 6f;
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
        CurrentHP += 2 * logicalScript.levelIndex;
        if (CurrentHP > maxHP)
            CurrentHP = maxHP;
        Destroy(collision.gameObject, 2f);


    }

}
