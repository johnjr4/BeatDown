using UnityEngine;

public enum EnemyDirection
{
    FromLeft,
    FromRight
}

abstract public class Enemy : MonoBehaviour
{
    // TODO: this needs to be affected by EnemySpawner, because it has to change with the tempo or they'll overlap
    private float speed;
    private EnemyDirection direction;
    private bool wasMissed = false;

    private EnemySpawner enemySpawner;
    private Player player;

    public float XPos { get { return transform.position.x; } }
    protected bool WasMissed { get { return wasMissed; } }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void Initialize(EnemySpawner enemySpawner, Player player, EnemyDirection direction, float speed)
    {
        this.enemySpawner = enemySpawner;
        this.player = player;
        this.direction = direction;
        this.speed = speed;
    }

    private float GetVelocity()
    {
        return (direction == EnemyDirection.FromLeft ? 1 : -1) * speed * Time.deltaTime;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(GetVelocity(), 0, 0);
        if (player.IsPointInHurtbox(transform.position))
        {
            player.Damage();
            this.Kill();
        }
    }

    // Return true if this enemy is vulnerable to this AttackType, false otherwise
    abstract protected bool IsVulnerableToAttackType(AttackType type);

    public void Attack(AttackType type)
    {
        if (!wasMissed) 
        {
            if (IsVulnerableToAttackType(type))
            {
                // TODO: revise if multiple hits
                Kill();
            } else
            {
                TrueMiss();
            }
        };
    }

    protected void Kill()
    {
        enemySpawner.DestroyEnemy(this);
        // TODO: animate cool death that looks different for different enemies
    }

    public void Miss(AttackType type)
    {
        if (IsVulnerableToAttackType(type))
        {
            // Right attack, wrong time == true miss
            TrueMiss();
        }
        // Else it was an irrelevant attack type, not a real miss
    }

    private void TrueMiss()
    {
        wasMissed = true;
        GetComponent<SpriteRenderer>().color = Color.red;
    }
}
