using UnityEngine;

public class DifficultyManager : MonoBehaviour
{
    [SerializeField] private DifficultySettingRamp difficultyRamp;

    private int currentDifficulty;

    public int NumDifficulties { get { return difficultyRamp.Count; } }

    private void Awake()
    {
        currentDifficulty = -1;
    }

    public DifficultySetting GetNextDifficulty()
    {
        if (currentDifficulty >= difficultyRamp.Count - 1)
        {
            Debug.LogWarning("GetNextDifficulty called, but already on final difficulty");
        } else
        {
            currentDifficulty++;
        }
        return difficultyRamp.GetDifficulty(currentDifficulty);
    }

    public bool IsFinalDifficulty(DifficultySetting difficulty)
    {
        return difficulty == difficultyRamp.GetDifficulty(difficultyRamp.Count - 1);
    }
}
