using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonScript : EnemyScript
{

    protected override void Start()
    {
        strenght = 3;
        base.Start();
    }

    protected override void Update()
    {
        HandleCollision();
        HandleAnimator();
        HandleFlip();
        Motion(1f);
        HandleAttack();
    }
}
