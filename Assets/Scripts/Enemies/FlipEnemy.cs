using UnityEngine;

public class FlipEnemy : Enemy
{
    public override void Flip()
    {
        if (!WasMissed) Kill();
        // TODO: Fun flip animation (different from basic)
    }

    public override void Hit()
    {
        // Nothing for flip enemy
        // TODO: should this be a miss?
    }
}
