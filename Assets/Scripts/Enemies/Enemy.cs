using System.Collections;
using UnityEngine;

public enum EnemyDirection
{
    FromLeft,
    FromRight
}

abstract public class Enemy : MonoBehaviour
{
    // TODO: this needs to be affected by EnemySpawner, because it has to change with the tempo or they'll overlap
    //private float speed;
    private EnemyDirection direction;
    private bool wasMissed = false;
    private float spawnPoint;
    private float spawnTime;
    private float targetHitPoint;
    private float targetTime;
    private float timeToTravel;
    private bool isMoving = true;
    private bool isAttackable = true;

    private EnemySpawner enemySpawner;
    private Player player;

    // Visuals
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private ParticleSystem deathParticles;

    public float XPos { get { return transform.position.x; } }
    protected bool WasMissed { get { return wasMissed; } }

    private bool reachedTarget = false;

    public void Initialize(EnemySpawner enemySpawner, Player player, EnemyDirection direction, float spawnTime, float numBeatsToTravel)
    {
        this.enemySpawner = enemySpawner;
        this.player = player;
        this.direction = direction;
        this.spawnTime = spawnTime;
        //this.speed = speed;
        spawnPoint = transform.position.x;
        targetHitPoint = direction == EnemyDirection.FromLeft ? player.GetLeftHitPoint() : player.GetRightHitPoint();
        targetTime = spawnTime + numBeatsToTravel * (float) Metronome.Instance.SecondsPerBeat;
        //Debug.Log($"Initialized targetTime {targetTime}");
        //timeToTravel = numBeatsToTravel * (float) Metronome.Instance.SecondsPerBeat;
    }

    //private float GetVelocity()
    //{
    //    return (direction == EnemyDirection.FromLeft ? 1 : -1) * speed * Time.deltaTime;
    //}

    public float UnclampedLerp(float a, float b, float t, bool isClamped = false)
    {
        t = isClamped ? Mathf.Min(t, 1) : t;
        return t * b + (1 - t) * a;
    }

    private float GetXPosition()
    {
        // x = (1 - t) * a + t * b
        float t = (Time.time - spawnTime) / (targetTime - spawnTime);
        if (!reachedTarget && t >= 1) 
        {
            //Debug.Log($"Reached target time {targetTime} at actual time {Time.time}");
            reachedTarget = true;
        }
        return UnclampedLerp(spawnPoint, targetHitPoint, t);
    }

    // Update is called once per frame
    void Update()
    {
        //transform.Translate(GetVelocity(), 0, 0);
        if (isMoving)
        {
            transform.position = new Vector2(GetXPosition(), transform.position.y);
            if (player.IsPointInHurtbox(transform.position))
            {
                player.Damage();
                this.Kill();
            }
        }
    }

    // Return true if this enemy is vulnerable to this AttackType, false otherwise
    abstract protected bool IsVulnerableToAttackType(AttackType type);

    public void Attack(AttackType type)
    {
        if (!isAttackable) return;
        if (!wasMissed) 
        {
            if (IsVulnerableToAttackType(type))
            {
                // TODO: Move to Kill method
                GameManager.Instance.Score();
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
        isMoving = false;
        isAttackable = false;
        enemySpawner.DequeueEnemy(this);
        // TODO: animate cool death that looks different for different enemies
        //Debug.Log($"Destroyed at time {Time.time}, difference of {Time.time - targetTime} from target");
        StartCoroutine(AnimateDeath());
    }

    private IEnumerator AnimateDeath()
    {
        sprite.enabled = false;
        deathParticles.Play();
        while (deathParticles.isPlaying)
        {
            yield return null;
        }
        Destroy(this.gameObject);
    }

    public void Miss(AttackType type)
    {
        if (!isAttackable) return;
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
       sprite.color = Color.red;
    }
}
