using UnityEngine;

public class BasicEnemy : Enemy
{
    public override void Flip()
    {
        // Do nothing for basic enemy
        // TODO: Should this be a miss?
    }

    public override void Hit()
    {
        if (!WasMissed) Kill();
    }
}
