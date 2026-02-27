using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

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
    [Header("Object Index")]
    [SerializeField] protected float maxHP;
    [SerializeField] protected int strenght = 6;
    [SerializeField] protected float currentHP;
    protected bool faceRight = true;
    [SerializeField] protected int EfaceR = 1;
    protected bool isMove = true;

    [Space]
    [Header("Ground Check")]
    [SerializeField] protected LayerMask whatisGround;
    protected bool isGrounded;
    protected enum AttackType { None, Soft, Heavy }
    protected AttackType currentAttack;

    public float CurrentHP { get => currentHP; set => currentHP = value; }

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
        maxHP = strenght * logicalScript.levelIndex * 5f;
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

    protected virtual void HeavyAttack() => TakeDamage(Convert.ToInt32(logicalScript.levelIndex * 1.5f));

    protected virtual void SoftAttack() => TakeDamage(logicalScript.levelIndex * 1);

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



    protected virtual void TakeDamage(int damage)
    {
        CurrentHP = (int)(CurrentHP - damage * logicalScript.levelIndex * 0.8f);
        
        if (CurrentHP <= 0)
            Die();
    }

    protected virtual void Die()
    {
        //throw new NotImplementedException();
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
                    common.SoftAttack();
                    // Debug.Log(gameObject.name + "soft attacked");
                }
                if (currentAttack == AttackType.Heavy)
                {
                    common.HeavyAttack();
                    // Debug.Log(gameObject.name + "heavy attacked");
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
                common.TakeDamage(a);
            }
            if (common != null && enemyCol.Count() > 3)
            {
                common.TakeDamage(a + 1);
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
                common.TakeDamage(damage);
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
