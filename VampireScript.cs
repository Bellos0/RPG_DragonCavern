public class VampireScript : EnemyScript
{
    // Start is called before the first frame update
    protected override void Start()
    {
        strength = 4;
        base.Start();
        CreatureFactor = 20;
        rawDamage = (int)(strength * 1.5f);
    }

    // Update is called once per frame
    protected override void Update()
    {
        HandleCollision();
        HandleAnimator();
        HandleFlip();
        Motion(1f);
        HandleAttack();
        healbarEnemy.UpdateHealBar(currentHP, maxHP);
    }
}
