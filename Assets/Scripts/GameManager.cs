using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private static GameManager instance;
    public static GameManager Instance { get { return instance; } }

    private int score;

    private GameState currentState;

    public static event System.Action<DifficultySetting> OnDifficultyChange;
    public static event System.Action<int> OnScore;
    public static event System.Action<bool> OnPauseToggle;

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
        currentState = new GameState();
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

    public void ToggleGamePause()
    {
        if (!currentState.isPaused)
        {
            // Pause game
            currentState.isPaused = true;
            currentState.isInputAllowed = false;
            Time.timeScale = 0f;
        } else
        {
            // Unpause game
            currentState.isPaused = false;
            currentState.isInputAllowed = true;
            Time.timeScale = 1f;
        }
        OnPauseToggle?.Invoke(currentState.isPaused);
    }

    public void RestartGame()
    {
        // TODO: Don't do this with scene loading, there is no need and it will be slow and you'll have to have a loading bar
        SceneManager.LoadScene(SceneNames.gameplay);
    }

    public void ExitToMenu()
    {
        SceneManager.LoadScene(SceneNames.mainMenu);
    }
}
