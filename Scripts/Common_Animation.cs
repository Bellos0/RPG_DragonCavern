using UnityEngine;

public class Common_Animation : MonoBehaviour
{
    Common com;
    PlayerScript playerScript;
   
    private void Awake()
    {
        if (com == null)
            com = GetComponentInParent<Common>();
        if (com == null)
            com = GetComponentInChildren<Common>();
        if (playerScript == null)
            playerScript = GetComponentInParent<PlayerScript>();
    }
    public void Vampire_TakeDamage() => com.Enemy_DamageTarget(1);
    public void Skeleton_TakeDamage() => com.Enemy_DamageTarget(2);


    public void Player_DamageTarget() => com.Player_DamageTarget();

    public void Boss_DamageTarget() => com.Boss_TakeDamage(5);

    void EnableMotion() => com.EnableMotion(true);
    void DisableMotion() => com.EnableMotion(false);

}
