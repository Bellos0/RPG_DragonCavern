using System.Linq;
using UnityEngine;

public class Common : MonoBehaviour
{
    protected Rigidbody2D rb;
    protected Collider2D cd;
    protected Animator anim;




    private static Common instance;
    public LogicalScript logicalScript;

    [Space]
    [Header("Attack Settings")]
    [SerializeField] protected LayerMask whatisTarget;
    [SerializeField] protected float attackRadius = 0;
    [SerializeField] protected float groundDistance;
    [SerializeField] protected Transform attackPoint;

    [Space]
    [Header("Common Object Index")]
    [SerializeField] protected float maxHP;
    [SerializeField] protected float strength = 6;
    [SerializeField] protected float currentHP;
    protected bool faceRight = true;
    [SerializeField] protected int EfaceR = 1;
    protected bool isMove = true;


    [Space]
    [Header("Mana Player Index")]
    [SerializeField] protected float currentMP;
    [SerializeField] protected float maxMP;


    [Space]
    [Header("Ground Check")]
    [SerializeField] protected LayerMask whatisGround;
    protected bool isGrounded;
    protected enum AttackType { None, Soft, Heavy }
    protected AttackType currentAttack;
    protected int bonusDamage = 0;
    protected int _damaged = 0;
    protected int rawDamage = 1;

    public float CurrentHP { get => currentHP; set => currentHP = value; }
    public float CurrentMP { get => currentMP; set => currentMP = value; }

    //protected float CurrentMP { get => currentMP; set => currentMP = value; }
    public float MaxMP { get => maxMP; set => maxMP = value; }
    public float MaxHP { get => maxHP; set => maxHP = value; }

    //------------------------

    protected virtual void Awake()
    {
        instance = this;
        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
        }
        if (cd == null)
            cd = GetComponent<Collider2D>();
        anim = GetComponentInChildren<Animator>();
        logicalScript = GameObject.FindAnyObjectByType<LogicalScript>();
    }
    // Start is called before the first frame update
    protected virtual void Start()
    {
        maxHP = strength * logicalScript.levelIndex * 5f;
        CurrentHP = maxHP;



    }

    // Update is called once per frame
    protected virtual void Update()
    {
        HandleCollision();
        HandleAnimator();
        HandleFlip();
        HandleAttack();
    }


    protected virtual void HandleAttack()
    {
        //if (Input.GetKeyDown(KeyCode.Mouse0))
        //{
        //    anim.SetTrigger("softAttack");
        //    SoftAttack();
        //   // Debug.Log("Soft Attack");
        //}
        //if (Input.GetKeyDown(KeyCode.Mouse1))
        //{
        //    anim.SetTrigger("heavyAttack");
        //    HeavyAttack();
        //   // Debug.Log("Heavy Attack");
        //}
    }


    public void EnableMotion(bool enable) => isMove = enable;

    protected virtual void HeavyAttack(AttackType signal)
    {
        Player_TakeDamage(signal);
    }

    protected virtual void SoftAttack(AttackType signal)
    {
        Player_TakeDamage(signal);
    }

    protected virtual void HandleAnimator()
    {
        anim.SetFloat("xVel", rb.velocity.x);
        anim.SetFloat("yVel", rb.velocity.y);
        anim.SetBool("isGrounded", isGrounded);
    }

    protected virtual void HandleCollision()
    {
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundDistance, whatisGround);
    }


    /// <summary>
    /// player gay damage cho ke dich, method nay se duoc goi trong animation de ghi nhan khung hinh gay damage len muc tieu
    /// them nua method nay cung su dung de player gay sat thuong len ke dich.
    /// dua swwich case de phan biet dang tan cong soft hay heavy.
    /// </summary>
    /// <param name="signalAtack"></param>
    /// 

    //todo: radamage se duoc tinh lai de dua them tham so str, agi vao cong thuc tinh luong sat thuong gay ra. noi bay gio player se co 4 thong so nhu trong MU.
    protected virtual void Player_TakeDamage(AttackType attacktypeSignal)
    {
        switch (attacktypeSignal)
        {
            case AttackType.Soft:
                CurrentHP = (int)(CurrentHP - rawDamage - logicalScript.levelIndex * 0.8f);

                break;
            case AttackType.Heavy:
                CurrentHP = (int)(CurrentHP - rawDamage * 1.5 - logicalScript.levelIndex * 0.8f);

                break;

        }
        Debug.Log(gameObject.name + " take damage " + rawDamage + " " + logicalScript.levelIndex);
        if (CurrentHP <= 0)
            Die();
    }
    protected virtual void Enemy_TakeDamage()
    {
        CurrentHP = (int)(CurrentHP - rawDamage * logicalScript.levelIndex * 0.8f);
        Debug.Log(gameObject.name + " take damage " + bonusDamage + " " + rawDamage + " " + logicalScript.levelIndex + " Enemy_TakeDamage");
        if (CurrentHP <= 0)
            Die();
    }

    protected virtual void Die()
    {
        anim.enabled = false;
        cd.enabled = false;
        rb.gravityScale = 20;
        Destroy(gameObject, .2f);
    }


    /// <summary>
    /// cai nay dung de nhan dien ke dich trong pham vi tan cong cho player.
    /// method nay se duoc goi trong anination de tac dong gay damage len ke dich.
    /// trong dieu kien gay damage su dung trang thai currentAttack de biet duoc dang tan cong la gi. ban dau thi dung getkeydown nhung thuc te, khung hinh khi bam chuot va animation se khac nhau. nen animation se khong the su dung trang thai bam chuot de gay damage duoc.
    /// bat buoc phai su dung 1 bien luu trang thai de co the kich hoat duoc gay dame trong animation.
    /// </summary>
    public void Player_DamageTarget()
    {
        Collider2D[] enemyCol = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, whatisTarget);

        foreach (Collider2D enemy in enemyCol)
        {
            Common common = enemy.GetComponent<Common>();
            if (common != null)
            {
                if (currentAttack == AttackType.Soft) // dung bien trang thai de kich hoat tan cong, dung bien keydown la khong the do frame khi bam chuot va trong animation la khac nhau
                {
                    common.SoftAttack(AttackType.Soft);
                    Debug.Log(gameObject.name + " common soft attacked" + " " + bonusDamage + " " + rawDamage + " " + logicalScript.levelIndex);
                }
                if (currentAttack == AttackType.Heavy)
                {
                    common.HeavyAttack(AttackType.Heavy);
                    Debug.Log(gameObject.name + "common  heavy attacked " + " " + bonusDamage + " " + rawDamage + " " + logicalScript.levelIndex);
                }

            }
            currentAttack = AttackType.None;
        }
    }

    public void Enemy_DamageTarget(int a)
    {
        Collider2D[] enemyCol = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, whatisTarget);
        foreach (Collider2D enemy in enemyCol)
        {
            Common common = enemy.GetComponent<Common>();
            if (common != null)
            {
                common.Enemy_TakeDamage();
            }
            if (common != null && enemyCol.Count() > 3)
            {
                common.Enemy_TakeDamage();
            }
        }

    }

    public void Boss_TakeDamage(int damage)
    {
        Collider2D[] hitPlayer = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, whatisTarget);
        foreach (Collider2D item in hitPlayer)
        {
            Common common = item.GetComponent<Common>();
            if (common != null)
            {
                common.Enemy_TakeDamage();
            }
        }
    }

    private void Jump(bool ground)
    {
        if (ground)
        {
            if (Input.GetKeyDown(KeyCode.W))
            {
                float jumpF = 20f;
                rb.velocity = Vector2.up * jumpF;
            }
        }
        else
            return;

    }

    protected virtual void Motion(float movespeed)
    {
        if (isMove)
        {

            float moveSpeed = 5f;
            float xInput = Input.GetAxis("Horizontal");
            rb.velocity = new Vector2(xInput * moveSpeed, rb.velocity.y);
        }
        else
        {
            rb.velocity = new Vector2(0, 0);
        }

    }


    protected virtual void HandleFlip()
    {
        if (rb.velocity.x > 0 && !faceRight)
            Flip();
        if (rb.velocity.x < 0 && faceRight)
            Flip();
    }


    protected virtual void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawLine(transform.position, transform.position + new Vector3(0, -groundDistance, 0));
        if (attackPoint != null)
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius);

        // Gizmos.DrawWireCube(attackPoint.position, new Vector3(attackRadius, attackRadius, 1));

    }


    protected virtual void Flip()
    {
        faceRight = !faceRight;
        transform.Rotate(0f, 180f, 0f);
        EfaceR = (-1) * EfaceR;
    }
}
