using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class Player : MonoBehaviour
{
    // Hitbox parameters
    [Range(0f, 10f)]
    [SerializeField] private float missboxOffset;
    [Range(0f, 10f)]
    [SerializeField] private float missboxSize;
    [Range(0f, 1f)]
    [SerializeField] private float hitboxPercentage;

    // Additional parameters
    private bool isDamageable = true;
    private const int playerHitpoints = 1;
    private int playerHealth;

    // Internal references
    private BoxCollider2D hurtbox;
    [SerializeField] private Animator spriteAnimtor;
    private string beatTriggerName = "Beat";
    [SerializeField] private Animator rightArmAnimator;
    [SerializeField] private Animator leftArmAnimator;
    private string armDownBoolName = "ArmDown";

    // External references
    [SerializeField] EnemySpawner enemySpawner;
    // TODO: Remove these and do it right
    [SerializeField] private Transform leftMarker;
    [SerializeField] private Transform rightMarker;

    // Exposed properties
    //public float LeftBound { get { return hurtbox.bounds.min.x; } }
    //public float RightBound { get { return hurtbox.bounds.max.x; } }

    [Header("Debug Options")]
    [SerializeField] private bool enablePerfectHits = false;
    [SerializeField] private bool enableHitpointMarkers = false;

    public float GetLeftHitPoint()
    {
        var hitbox = GetLeftHitbox();
        return (hitbox.x + hitbox.y) / 2f;
    }

    public float GetRightHitPoint()
    {
        var hitbox = GetRightHitbox();
        return (hitbox.x + hitbox.y) / 2f;
    }

    private void Awake()
    {
        hurtbox = GetComponent<BoxCollider2D>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerHealth = playerHitpoints;
        isDamageable = true;
        var leftBox = GetLeftHitbox();
        var rightBox = GetRightHitbox();
        if (enableHitpointMarkers)
        {
            leftMarker.gameObject.SetActive(true);
            rightMarker.gameObject.SetActive(true);
            leftMarker.position = new Vector2((leftBox.x + leftBox.y) / 2, leftMarker.position.y);
            rightMarker.position = new Vector2((rightBox.x + rightBox.y) / 2, rightMarker.position.y);
        }
        if (enablePerfectHits)
        {
            Metronome.OnGameBeat += (r) => AttackDirection(false, AttackType.Hit);
            Metronome.OnGameBeat += (r) => AttackDirection(true, AttackType.Hit);
        }
    }

    private void OnEnable()
    {
        Metronome.OnGameBeat += HandleGameBeat;
    }

    private void OnDisable()
    {
        Metronome.OnGameBeat -= HandleGameBeat;
    }

    private void HandleGameBeat(GameBeat gameBeat)
    {
        spriteAnimtor.ResetTrigger(beatTriggerName);
        spriteAnimtor.SetTrigger(beatTriggerName);
    }

    // Update is called once per frame
    void Update()
    {
        if (!GameManager.Instance.CurrentState.isInputAllowed) return;
        //DrawBoxes();
        // TODO: Using new input system (or at least future-proofing for mobile) should be top priority
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.A))
        {
            // Hit left
            AttackDirection(false, AttackType.Hit);
            leftArmAnimator.SetBool(armDownBoolName, true);
        } else if (Input.GetMouseButtonUp(0) || Input.GetKeyUp(KeyCode.A))
        {
            // Flip left
            AttackDirection(false, AttackType.Flip);
            leftArmAnimator.SetBool(armDownBoolName, false);
        }
        if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.D))
        {
            // Hit right
            AttackDirection(true, AttackType.Hit);
            rightArmAnimator.SetBool(armDownBoolName, true);
        } else if (Input.GetMouseButtonUp(1) || Input.GetKeyUp(KeyCode.D))
        {
            // Flip right
            AttackDirection(true, AttackType.Flip);
            rightArmAnimator.SetBool(armDownBoolName, false);

        }
    }

    private void AttackDirection(bool isRightAttack, AttackType type)
    {
        Enemy enemy = enemySpawner.GetClosestEnemy(isRightAttack ? EnemyDirection.FromRight : EnemyDirection.FromLeft);
        if (enemy != null)
        {
            if (IsInHitbox(enemy.XPos, isRightAttack))
            {
                //Debug.Log($"Enemy was {Mathf.Abs(enemy.XPos - (isRightAttack ? GetRightHitPoint() : GetLeftHitPoint()))} from perfect hit point");
                enemy.Attack(type);
            }
            else if (IsInMissbox(enemy.XPos, isRightAttack))
            {
                //Debug.Log($"Missed enemy was {Mathf.Abs(enemy.XPos - (isRightAttack ? GetRightHitPoint() : GetLeftHitPoint()))} from perfect hit point");
                enemy.Miss(type);
            }
        }
    }

    // [start, end] where start is closer to the player
    private Vector2 GetLeftHitbox()
    {
        return GetHitbox(false);
    }

    // [start, end] where start is closer to the player
    private Vector2 GetRightHitbox()
    {
        return GetHitbox(true);
    }

    // [start, end] where start is closer to the player
    private Vector2 GetHitbox(bool isRight)
    {
        var missbox = GetMissbox(isRight);
        float closeBoundT = 0.5f - hitboxPercentage / 2f;
        float farBoundT = 0.5f + hitboxPercentage / 2f;
        return new Vector2(Mathf.Lerp(missbox.x, missbox.y, closeBoundT), Mathf.Lerp(missbox.x, missbox.y, farBoundT));
    }

    // [start, end] where start is closer to the player
    private Vector2 GetLeftMissbox()
    {
        return new Vector2(transform.position.x - missboxOffset, transform.position.x - (missboxOffset + missboxSize));
    }

    // [start, end] where start is closer to the player
    private Vector2 GetRightMissbox()
    {
        return new Vector2(transform.position.x + missboxOffset, transform.position.x + missboxOffset + missboxSize);
    }

    private Vector2 GetMissbox(bool isRight)
    {
        return isRight ? GetRightMissbox() : GetLeftMissbox();
    }

    private bool IsInHitbox(float xPos, bool isRightHitbox)
    {
        return IsInBox(xPos, isRightHitbox, GetHitbox(isRightHitbox));
    }

    private bool IsInMissbox(float xPos, bool isRightMissbox)
    {
        return IsInBox(xPos, isRightMissbox, GetMissbox(isRightMissbox));
    }

    private bool IsInBox(float xPos, bool isRightSide, Vector2 box)
    {
        if (isRightSide)
        {
            // Right box, x is lower, y is higher
            return xPos <= box.y && xPos >= box.x;
        }
        else
        {
            // Left box, y is lower, x is higher
            return xPos <= box.x && xPos >= box.y;
        }
    }

    public void Damage()
    {
        if (!isDamageable) return;
        //Debug.Log("Player damaged!");
        playerHealth -= 1;
        if (playerHealth <= 0)
        {
            isDamageable = false;
            GameManager.Instance.GameOver();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 dir = Vector3.up * 10;
        float yval = transform.position.y;
        var leftHitbox = GetLeftHitbox();
        var rightHitbox = GetRightHitbox();
        var leftMissbox = GetLeftMissbox();
        var rightMissbox = GetRightMissbox();

        Gizmos.color = Color.blue;
        Gizmos.DrawRay(new Vector3(leftMissbox.x, yval, 0), dir);
        Gizmos.DrawRay(new Vector3(leftMissbox.y, yval, 0), dir);
        Gizmos.color = Color.red;
        Gizmos.DrawRay(new Vector3(rightMissbox.x, yval, 0), dir);
        Gizmos.DrawRay(new Vector3(rightMissbox.y, yval, 0), dir);
        Gizmos.color = Color.green;
        Gizmos.DrawRay(new Vector3(leftHitbox.x, yval, 0), dir);
        Gizmos.DrawRay(new Vector3(leftHitbox.y, yval, 0), dir);
        Gizmos.DrawRay(new Vector3(rightHitbox.x, yval, 0), dir);
        Gizmos.DrawRay(new Vector3(rightHitbox.y, yval, 0), dir);
    }

    private void DrawBoxes()
    {
        Vector3 dir = Vector3.up * 10;
        float yval = transform.position.y;
        var leftHitbox = GetLeftHitbox();
        var rightHitbox = GetRightHitbox();
        var leftMissbox = GetLeftMissbox();
        var rightMissbox = GetRightMissbox();

        //Gizmos.color = Color.blue;
        Debug.DrawRay(new Vector3(leftMissbox.x, yval, 0), dir);
        Debug.DrawRay(new Vector3(leftMissbox.y, yval, 0), dir);
        //Gizmos.color = Color.red;
        Debug.DrawRay(new Vector3(rightMissbox.x, yval, 0), dir);
        Debug.DrawRay(new Vector3(rightMissbox.y, yval, 0), dir);
        //Gizmos.color = Color.green;
        Debug.DrawRay(new Vector3(leftHitbox.x, yval, 0), dir);
        Debug.DrawRay(new Vector3(leftHitbox.y, yval, 0), dir);
        Debug.DrawRay(new Vector3(rightHitbox.x, yval, 0), dir);
        Debug.DrawRay(new Vector3(rightHitbox.y, yval, 0), dir);
    }

    public bool IsPointInHurtbox(Vector2 point)
    {
        return hurtbox.bounds.Contains(point);
    }
}

public enum AttackType
{
    Hit,
    Flip
}
