using UnityEngine;

public class FlipEnemy : Enemy
{
    protected override bool IsVulnerableToAttackType(AttackType type)
    {
        return type == AttackType.Flip;
    }
}
