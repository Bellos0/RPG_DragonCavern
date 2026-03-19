public class SkeletonScript : EnemyScript
{

    protected override void Start()
    {
        strength = 3;
        base.Start();
        CreatureFactor = 20;
        rawDamage = (int)(strength * 1.2f);
    }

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
