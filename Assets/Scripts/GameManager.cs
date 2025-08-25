using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(DifficultyManager))]
public class GameManager : MonoBehaviour
{
    private static GameManager instance;
    public static GameManager Instance { get { return instance; } }

    private int score;

    private GameState currentState;

    public GameState CurrentState { get { return currentState; } }

    private DifficultyManager difficultyManager;
    private DifficultySetting currentDifficulty;
    private int pointsLeftForDifficulty;

    public static event System.Action<DifficultySetting> OnDifficultyChange;
    public static event System.Action OnGameStart;
    public static event System.Action OnGameOver;
    public static event System.Action<int> OnSetScore;
    public static event System.Action<bool> OnPauseToggle;

    private float startupDelay = 2f;
    private const int numStartupBeats = 4;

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
        difficultyManager = GetComponent<DifficultyManager>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(StartGameSequence());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetDifficulty(DifficultySetting difficulty)
    {
        Debug.Log($"Difficulty set to {difficulty}");
        currentDifficulty = difficulty;
        pointsLeftForDifficulty = difficulty.PointsToComplete;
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

    private void SetScore(int score)
    {
        this.score = score;
        OnSetScore?.Invoke(score);
    }

    public void Score()
    {
        SetScore(score + 1);
        pointsLeftForDifficulty--;
        if (pointsLeftForDifficulty == 0)
        {
            IncreaseDifficultyMidgame();
        }
    }

    private void IncreaseDifficultyMidgame()
    {
        if (difficultyManager.IsFinalDifficulty(currentDifficulty))
        {
            Debug.Log("Already final difficulty, not increasing");
            return;
        }
        // Change to next difficulty
        System.Action callback = () =>
        {
            SetDifficulty(difficultyManager.GetNextDifficulty());
            Metronome.Instance.CountdownStartMetronome(numStartupBeats, () => { }, 2f);
        };
        Metronome.Instance.CountdownStopMetronome(numStartupBeats, callback);
    }

    public void GameOver()
    {
        currentState.isInputAllowed = false;
        SetGamePaused(true);
        Metronome.Instance.StopMetronome();
        OnGameOver?.Invoke();
    }

    public void SetGamePaused(bool isPaused)
    {
        currentState.isPaused = isPaused;
        currentState.isInputAllowed = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
    }

    public void ToggleGamePause()
    {
        SetGamePaused(!currentState.isPaused);
        OnPauseToggle?.Invoke(currentState.isPaused);
    }

    private IEnumerator StartGameSequence()
    {
        Debug.Log("Beginning start game sequence...");
        SetScore(0);
        currentState = new GameState();
        SetGamePaused(currentState.isPaused);
        SetDifficulty(difficultyManager.GetNextDifficulty());

        // For some reason the sync gets totally out of whack when starting metronome immediately
        // I am hoping to god this an in-editor problem, but this is a quick fix for now
        while (startupDelay > 0)
        {
            startupDelay -= Time.deltaTime;
            yield return null;
        }

        Metronome.Instance.CountdownStartMetronome(numStartupBeats, () => { OnGameStart?.Invoke(); });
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
