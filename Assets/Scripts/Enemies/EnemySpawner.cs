using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    // Spawning parameters
    [Header("Spawning Parameters")]
    [Range(0f, 1f)]
    [SerializeField] private float spawnChance = 0.5f;
    [Range(0f, 1f)]
    [SerializeField] private float percentFlipEnemies = 0f;
    [Range(0.5f, 20f)]
    [SerializeField] private float enemySpeed = 2f;
    [Range(1, 20)]
    [SerializeField] private int beatsForEnemyTravel = 1;
    [SerializeField] private GameObject basicEnemyPrefab;
    [SerializeField] private GameObject flipEnemyPrefab;
    // x values only
    private float leftSpawnPoint;
    private float rightSpawnPoint;

    private bool isSpawning = false;
    // Keeps track of all enemies currently "alive"
    private Queue<Enemy> leftEnemies = new Queue<Enemy>();
    private Queue<Enemy> rightEnemies = new Queue<Enemy>();

    // References
    [Header("References")]
    [SerializeField] private Player player;

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(new Vector3(leftSpawnPoint, 0, 0), Vector3.up * 5);
        Gizmos.DrawRay(new Vector3(player.GetLeftHitPoint(), 0, 0), Vector3.up * 2);
        Gizmos.color = Color.red;
        Gizmos.DrawRay(new Vector3(rightSpawnPoint, 0, 0), Vector3.up * 5);
        Gizmos.DrawRay(new Vector3(player.GetRightHitPoint(), 0, 0), Vector3.up * 2);
    }

    private void OnEnable()
    {
        Metronome.OnGameBeat += HandleBeat;
        Metronome.OnMetronomeStart += HandleMetronomeStart;
        GameManager.OnGameStart += HandleGameStart;
        GameManager.OnDifficultyChange += HandleSetDifficulty;
    }

    private void OnDisable()
    {
        Metronome.OnGameBeat -= HandleBeat;
        Metronome.OnMetronomeStart -= HandleMetronomeStart;
        GameManager.OnGameStart -= HandleGameStart;
        GameManager.OnDifficultyChange -= HandleSetDifficulty;
    }

    private void HandleGameStart()
    {
        isSpawning = true;
    }

    private void HandleMetronomeStart()
    {
        SetSpawnpointsFromBpm(Metronome.Instance.Bpm);
    }

    private void HandleSetDifficulty(DifficultySetting difficultySetting)
    {
        spawnChance = difficultySetting.SpawnChance;
        enemySpeed = difficultySetting.EnemySpeed;
        SetSpawnpointsFromBpm(difficultySetting.Bpm);
    }

    private void SetSpawnpointsFromBpm(int newBpm)
    {
        // Cover exactly beatsForEnemyTravel beat for enemies to get there
        float secondsPerBeat = (1.0f / newBpm) * 60.0f;
        double distanceToTravel = beatsForEnemyTravel * secondsPerBeat * enemySpeed;
        leftSpawnPoint = (float)(player.GetLeftHitPoint() - distanceToTravel);
        rightSpawnPoint = (float)(distanceToTravel + player.GetRightHitPoint());
    }

    private void HandleBeat(GameBeat gameBeat)
    {
        if (!isSpawning || gameBeat.isCosmeticBeat) return;
        // TODO: Use enemy pooling for performance?
        bool leftSpawn = Random.Range(0, 1f) <= spawnChance;
        bool rightSpawn = Random.Range(0, 1f) <= spawnChance;
        if (leftSpawn)
        {
            AddNewEnemy(EnemyDirection.FromLeft, gameBeat);
        }
        if (rightSpawn)
        {
            AddNewEnemy(EnemyDirection.FromRight, gameBeat);
        }
    }

    private void AddNewEnemy(EnemyDirection direction, GameBeat gameBeat)
    {
        bool isFromRight = (direction == EnemyDirection.FromRight);
        Enemy newEnemy = SpawnEnemy(isFromRight);
        if (newEnemy == null)
        {
            Debug.LogWarning("newEnemy is null, aborting addition to queue");
        }
        // TODO: calculate the actual correct speed
        newEnemy.Initialize(this, player, direction, gameBeat.gameTime, beatsForEnemyTravel);
        var relevantQueue = (isFromRight ? rightEnemies : leftEnemies);
        relevantQueue.Enqueue(newEnemy);
    }

    private GameObject GetRandomEnemyPrefab()
    {
        float randomNum = Random.Range(0f, 1f);
        return (randomNum <= percentFlipEnemies) ? flipEnemyPrefab : basicEnemyPrefab;
    }

    private Enemy SpawnEnemy(bool isFromRight)
    {
        // TODO: What a hideous function this is
        float xPos = (!isFromRight ? leftSpawnPoint : rightSpawnPoint);
        Vector3 spawnLocation = new Vector3(xPos, transform.position.y, 0);
        var newEnemyGameObject = Instantiate(GetRandomEnemyPrefab(), spawnLocation, Quaternion.identity, transform);
        Enemy newEnemy = newEnemyGameObject.GetComponent<Enemy>();

        if (newEnemy == null)
        {
            Debug.LogWarning("Spawned enemy doesn't have Enemy component. Did something go wrong with the prefab?");
        }
        return newEnemy;
    }

    public Enemy GetClosestEnemy(EnemyDirection direciton)
    {
        var relevantQueue = (direciton == EnemyDirection.FromRight ? rightEnemies : leftEnemies);
        if (relevantQueue.Count == 0) return null;
        return relevantQueue.Peek();
    }

    // TODO: The "get closest" thing is jank. Just make it a list of enemies
    public void DequeueEnemy(Enemy toDestroy)
    {
        // TODO: enemy pooling
        if (GetClosestEnemy(EnemyDirection.FromLeft) == toDestroy)
        {
            // Destroy closest on left
            leftEnemies.Dequeue();
            //Destroy(toDestroy.gameObject);
            //Debug.Log("Dequeued enemy on left");
        } else if (GetClosestEnemy(EnemyDirection.FromRight) == toDestroy)
        {
            // Destroy closest on right
            rightEnemies.Dequeue();
            //Destroy(toDestroy.gameObject);
            //Debug.Log("Dequeued enemy on right");
        } else
        {
            // Did not match closest on left nor right, something is wrong
            Debug.LogError("Attempted to destroy non-closest enemy");
        }
    }
}
