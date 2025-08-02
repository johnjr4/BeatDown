using UnityEngine;

public class Player : MonoBehaviour
{
    // Hitbox parameters
    [Range(0f, 10f)]
    [SerializeField] private float hitboxOffset;
    [Range(0f, 10f)]
    [SerializeField] private float hitboxSize;

    // Internal references
    private BoxCollider2D hurtbox;

    // External references
    [SerializeField] EnemySpawner enemySpawner;

    // Exposed properties
    public float LeftBound { get { return hurtbox.bounds.min.x; } }
    public float RightBound { get { return hurtbox.bounds.max.x; } }

    private void Awake()
    {
        hurtbox = GetComponent<BoxCollider2D>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // TODO: Using new input system (or at least future-proofing for mobile) should be top priority
        if (Input.GetMouseButtonDown(0))
        {
            // Attack left
            Enemy leftEnemy = enemySpawner.GetClosestEnemy(EnemyDirection.FromLeft);
            if (leftEnemy != null && IsInHitbox(leftEnemy.XPos, false)) 
            {
                leftEnemy.Damage();
            }
        }
        if (Input.GetMouseButtonDown(1))
        {
            // Attack right
            Enemy rightEnemy = enemySpawner.GetClosestEnemy(EnemyDirection.FromRight);
            if (rightEnemy != null && IsInHitbox(rightEnemy.XPos, true))
            {
                rightEnemy.Damage();
            }
        }
    }

    // [start, end] where start is closer to the player
    private Vector2 GetLeftHitbox()
    {
        return new Vector2(transform.position.x - hitboxOffset, transform.position.x - (hitboxOffset + hitboxSize));
    }

    // [start, end] where start is closer to the player
    private Vector2 GetRightHitbox()
    {
        return new Vector2(transform.position.x + hitboxOffset, transform.position.x + hitboxOffset + hitboxSize);
    }

    private Vector2 GetHitbox(bool isRight)
    {
        return isRight ? GetRightHitbox() : GetLeftHitbox();
    }

    private bool IsInHitbox(float xPos, bool isRightHitbox)
    {
        Vector2 hitbox = GetHitbox(isRightHitbox);
        if (isRightHitbox)
        {
            // Right hitbox, x is lower, y is higher
            return xPos <= hitbox.y && xPos >= hitbox.x;
        } else
        {
            // Left hitbox, y is lower, x is higher
            return xPos <= hitbox.x && xPos >= hitbox.y;
        }
    }

    public void Damage()
    {
        Debug.Log("Player damaged!");
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 dir = Vector3.up * 10;
        float yval = transform.position.y;
        Gizmos.color = Color.blue;
        var leftHitbox = GetLeftHitbox();
        var rightHitbox = GetRightHitbox();
        Gizmos.DrawRay(new Vector3(leftHitbox.x, yval, 0), dir);
        Gizmos.DrawRay(new Vector3(leftHitbox.y, yval, 0), dir);
        Gizmos.color = Color.red;
        Gizmos.DrawRay(new Vector3(rightHitbox.x, yval, 0), dir);
        Gizmos.DrawRay(new Vector3(rightHitbox.y, yval, 0), dir);
    }

    public bool IsPointInHurtbox(Vector2 point)
    {
        return hurtbox.bounds.Contains(point);
    }
}
