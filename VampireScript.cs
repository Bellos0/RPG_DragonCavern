using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VampireScript : EnemyScript
{
    // Start is called before the first frame update
    protected override void Start()
    {
        strenght = 4;
        base.Start();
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
}
