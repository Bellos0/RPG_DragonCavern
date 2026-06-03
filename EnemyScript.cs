using UnityEngine;

public class EnemyScript : Common
{
    [SerializeField] Item[] itemDrop;
    [SerializeField] GameObject[] itemPickup;
    bool playerDetected;
    [SerializeField] protected float startX;
    float MaxDistance;

    [Space]
    [SerializeField] protected LifeIndexFloat_HP healbarEnemy;
    protected int CreatureFactor; // he so nhan diem kinh nghiem khi tieu diet quai vat

    protected override void Awake()
    {
        base.Awake();
        healbarEnemy = GetComponentInChildren<LifeIndexFloat_HP>();
        MaxDistance = 2f;
    }
    // Start is called before the first frame update
    // protected virtual void Start() => startX = transform.position.x;

    protected override void Start()
    {
        base.Start();
        startX = transform.position.x;
        healbarEnemy.UpdateHealBar(currentHP, maxHP);


    }

    // Update is called once per frame
    protected override void Update()
    {
        healbarEnemy.UpdateHealBar(currentHP, maxHP);
        HandleCollision();
        HandleAnimator();
        HandleFlip();
        Motion(0);
        HandleAttack();
    }

    public float GetMaxDistance() => MaxDistance;

    protected override void HandleCollision()
    {
        base.HandleCollision();
        playerDetected = Physics2D.OverlapCircle(transform.position, attackRadius, whatisTarget);
    }

    protected override void Enemy_TakeDamage()
    {
        base.Enemy_TakeDamage();
        healbarEnemy.UpdateHealBar(currentHP, maxHP);
        if (currentHP <= 0)
        {
            Destroy(healbarEnemy.gameObject, 0);
        }
    }

    protected override void HandleAttack()
    {
        if (playerDetected)
            anim.SetTrigger("attacked");
    }

    protected override void Motion(float movespeed)
    {
        rb.velocity = new Vector2(EfaceR * movespeed, rb.velocity.y);
        float distance = Mathf.Abs(transform.position.x - startX);
        if (distance >= MaxDistance)
        {
            rb.velocity *= -1;
            startX = transform.position.x;
        }
    }

    protected override void HandleFlip()
    {
        if (rb.velocity.x > 0 && EfaceR < 0)
            Flip();
        if (rb.velocity.x < 0 && EfaceR > 0)
            Flip();
    }


    [ContextMenu("Die Trigger")]
    protected override void Die()
    {
        DropItem();
        base.Die();
        ReturnExp();
        logicalScript.DeathSignal = 1;
        Debug.Log(gameObject.name + " Exp Point: " + ReturnExp());

    }


    /// <summary>
    /// su dung de drop item sau khi monter chet.
    /// 
    /// </summary>
    void DropItem()
    {
        int index = Random.Range(0, itemDrop.Length);

        //if (index != 0 || index != 1 || index != 2 || index != 3 || index != 4)
        //{
        //    return;
        //}
        //else
        GameObject _itempickup = Instantiate(itemPickup[index], new Vector3(transform.position.x, transform.position.y + 3f, transform.position.z), Quaternion.identity);
        _itempickup.GetComponent<ItemPickUp>().Initialized(itemDrop[index]);
    }

    public float GetCurrentEnemyHP()
    {
        return currentHP;
    }
    public float GetMaxEnemyHP()
    {
        return maxHP;
    }


    public float ReturnExp()
    {

        float expPoint = strength * logicalScript.levelIndex * CreatureFactor;
        return expPoint;

    }

}
