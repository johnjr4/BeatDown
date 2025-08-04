using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    // Spawning parameters
    [Header("Spawning Parameters")]
    [Range(0.05f, 2f)]
    [SerializeField] private float timeBetweenSpawns = 1f;
    [Range(0f, 1f)]
    [SerializeField] private float spawnChance = 0.5f;
    [Range(2f, 30f)]
    [SerializeField] private float spawnDistanceFromOrigin = 10f;
    [Range(0f, 1f)]
    [SerializeField] private float percentFlipEnemies = 0f;
    [SerializeField] private float enemySpeed = 2f;
    [SerializeField] private GameObject basicEnemyPrefab;
    [SerializeField] private GameObject flipEnemyPrefab;

    private float timeUntilNextSpawn;
    // Keeps track of all enemies currently "alive"
    private Queue<Enemy> leftEnemies = new Queue<Enemy>();
    private Queue<Enemy> rightEnemies = new Queue<Enemy>();

    // References
    [Header("References")]
    [SerializeField] private Player player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timeUntilNextSpawn = timeBetweenSpawns;
    }

    // Update is called once per frame
    void Update()
    {
        timeUntilNextSpawn -= Time.deltaTime;
        if (timeUntilNextSpawn <= 0)
        {
            // TODO: Use enemy pooling for performance?
            bool leftSpawn = Random.Range(0, 1f) <= spawnChance;
            bool rightSpawn = Random.Range(0, 1f) <= spawnChance;
            if (leftSpawn)
            {
                AddNewEnemy(EnemyDirection.FromLeft);
            }
            if (rightSpawn)
            {
                AddNewEnemy(EnemyDirection.FromRight);
            }
            timeUntilNextSpawn = timeBetweenSpawns;
        }
    }

    private void AddNewEnemy(EnemyDirection direction)
    {
        bool isFromRight = (direction == EnemyDirection.FromRight);
        Enemy newEnemy = SpawnEnemy(isFromRight);
        if (newEnemy == null)
        {
            Debug.LogWarning("newEnemy is null, aborting addition to queue");
        }
        // TODO: calculate the actual correct speed
        newEnemy.Initialize(this, player, direction, enemySpeed);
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
        float xPos = (!isFromRight ? -spawnDistanceFromOrigin : spawnDistanceFromOrigin);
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

    public void DestroyEnemy(Enemy toDestroy)
    {
        // TODO: enemy pooling
        if (GetClosestEnemy(EnemyDirection.FromLeft) == toDestroy)
        {
            // Destroy closest on left
            leftEnemies.Dequeue();
            Destroy(toDestroy.gameObject);
        } else if (GetClosestEnemy(EnemyDirection.FromRight) == toDestroy)
        {
            // Destroy closest on right
            rightEnemies.Dequeue();
            Destroy(toDestroy.gameObject);
        } else
        {
            // Did not match closest on left nor right, something is wrong
            Debug.LogError("Attempted to destroy non-closest enemy");
        }
    }
}
