using UnityEngine;

public class BasicEnemy : Enemy
{
    protected override bool IsVulnerableToAttackType(AttackType type)
    {
        return type == AttackType.Hit;
    }
}
