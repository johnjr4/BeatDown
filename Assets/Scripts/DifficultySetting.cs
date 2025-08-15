using UnityEngine;

public class DifficultySetting
{
    public int Bpm { get; private set; }
    public float SpawnChance { get; private set; }
    public float EnemySpeed { get; private set; }

    public DifficultySetting(int bpm, float spawnChance, float enemySpeed)
    {
        Bpm = bpm;
        SpawnChance = spawnChance;
        EnemySpeed = enemySpeed;
    }

    // 1 unit per beat
    public DifficultySetting(int bpm, float spawnChance) : this(bpm, spawnChance, bpm / 60f) { }

    public static DifficultySetting Easy()
    {
        return new DifficultySetting(80, 0.4f, 4);
    }
    public static DifficultySetting Medium()
    {
        return new DifficultySetting(100, 0.3f, 4);
    }
    public static DifficultySetting Hard()
    {
        return new DifficultySetting(120, 0.4f, 5);
    }
    public static DifficultySetting Impossible()
    {
        return new DifficultySetting(140, 0.6f, 6);
    }
    public static DifficultySetting Epic()
    {
        return new DifficultySetting(180, 0.6f, 10);
    }
}
