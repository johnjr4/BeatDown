using UnityEngine;

public class GameManager : MonoBehaviour
{
    private static GameManager instance;
    public static GameManager Instance { get { return instance; } }

    private int score;

    public static event System.Action<DifficultySetting> OnDifficultyChange;
    public static event System.Action<int> OnScore;

    private void Awake()
    {
        // Establish singleton pattern
        if (instance == null)
        {
            instance = this;
        } else if (instance != this)
        {
            Destroy(this.gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        score = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetDifficulty(DifficultySetting difficulty)
    {
        OnDifficultyChange?.Invoke(difficulty);
    }

    public void SetDifficulty(int difficultyLevel)
    {
        switch (difficultyLevel)
        {
            case 0:
                SetDifficulty(DifficultySetting.Easy());
                break;
            case 1:
                SetDifficulty(DifficultySetting.Medium());
                break;
            case 2:
                SetDifficulty(DifficultySetting.Hard());
                break;
            case 3:
                SetDifficulty(DifficultySetting.Impossible());
                break;
            default:
                SetDifficulty(DifficultySetting.Epic());
                break;
        }
    }

    public void Score()
    {
        score++;
        OnScore?.Invoke(score);
    }
}
