using UnityEngine;

public class RedDragonScript : EnemyScript
{
    EnemyScript enemyScript;
    //float startY;
    // Start is called before the first frame update
    protected override void Awake()
    {
        enemyScript = GameObject.FindObjectOfType<EnemyScript>();
        base.Awake();
        maxHP = 50f;
        currentHP = maxHP;
    }

    protected override void Start()
    {
        base.Start();
        //startY = transform.position.y;
    }

    // Update is called once per frame
    protected override void Update()
    {
        HandleCollision();
        HandleAnimator();
        HandleFlip();
        Motion(1f);
        HandleAttack();
    }

    protected override void Motion(float movespeed)
    {
        rb.velocity = new Vector2(EfaceR * movespeed, rb.velocity.y);
        float distanceX = Mathf.Abs(transform.position.x - startX);
       // float distanceY = Mathf.Abs(transform.position.y - startY);
        if (distanceX >= enemyScript.GetMaxDistance() )
        {
            rb.velocity *= -1;
            startX = transform.position.x;
            //startY = transform.position.y;
        }
    }



    protected override void HandleAnimator()
    {
        base.HandleAnimator();
    }
    protected override void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawLine(transform.position, transform.position + new Vector3(0, -groundDistance, 0));
        if (attackPoint != null)
            Gizmos.DrawWireCube(attackPoint.position, new Vector3(attackRadius, attackRadius * 1.5f, 1));
    }
}
