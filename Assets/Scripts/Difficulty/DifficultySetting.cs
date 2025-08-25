using UnityEngine;

[System.Serializable]
public class DifficultySetting
{
    [SerializeField] private string name = "Difficulty";
    [Range(40, 180)]
    [SerializeField] private int bpm = 120;
    [Range(0f, 1f)]
    [SerializeField] private float spawnChance = 0.6f;
    [Range(2f, 10f)]
    [SerializeField] private float enemySpeed = 5f;
    [Range(5, 50)]
    [SerializeField] private int pointsToComplete = 30;

    public int Bpm { get { return bpm; } }
    public float SpawnChance { get { return spawnChance; } }
    public float EnemySpeed { get { return enemySpeed; } }

    public int PointsToComplete { get { return pointsToComplete; } }

    public DifficultySetting(int bpm, float spawnChance, float enemySpeed, int pointsToComplete)
    {
        this.bpm = bpm;
        this.spawnChance = spawnChance;
        this.enemySpeed = enemySpeed;
        this.pointsToComplete = pointsToComplete;
    }

    // 1 unit per beat
    public DifficultySetting(int bpm, float spawnChance) : this(bpm, spawnChance, bpm / 60f, 30) { }

    public static DifficultySetting Easy()
    {
        return new DifficultySetting(80, 0.4f, 4, 20);
    }
    public static DifficultySetting Medium()
    {
        return new DifficultySetting(100, 0.3f, 4, 30);
    }
    public static DifficultySetting Hard()
    {
        return new DifficultySetting(120, 0.4f, 5, 30);
    }
    public static DifficultySetting Impossible()
    {
        return new DifficultySetting(140, 0.6f, 6, 40);
    }
    public static DifficultySetting Epic()
    {
        return new DifficultySetting(180, 0.6f, 10, 50);
    }

    public override string ToString()
    {
        return $"{name}: (tempo = {bpm}bpm, spawnChance = {spawnChance}, speed = {enemySpeed}, pointsToComplete = {pointsToComplete})";
    }
}
