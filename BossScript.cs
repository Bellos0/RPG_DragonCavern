using UnityEngine;

public class BossScript : EnemyScript
{
    EnemyScript enemyScript;
    //float startY;
    // Start is called before the first frame update
    protected override void Awake()
    {
        enemyScript = GameObject.FindObjectOfType<EnemyScript>();
        base.Awake();

    }

    protected override void Start()
    {
        strength = 10;
        base.Start();
        CreatureFactor = 30;
        rawDamage = (int)(strength * 2f);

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

        if (distanceX >= enemyScript.GetMaxDistance())
        {
            rb.velocity *= -1;
            startX = transform.position.x;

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
