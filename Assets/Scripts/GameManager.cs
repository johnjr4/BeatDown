using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private static GameManager instance;
    public static GameManager Instance { get { return instance; } }

    private int score;

    private GameState currentState;

    public GameState CurrentState { get { return currentState; } }

    public static event System.Action<DifficultySetting> OnDifficultyChange;
    public static event System.Action OnGameStart;
    public static event System.Action OnGameOver;
    public static event System.Action<int> OnSetScore;
    public static event System.Action<bool> OnPauseToggle;

    private const int numStartupBeats = 4;
    private int startupBeatsRemaining;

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
        StartCoroutine(StartGameSequence());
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

    private void SetScore(int score)
    {
        this.score = score;
        OnSetScore?.Invoke(score);
    }

    public void Score()
    {
        SetScore(score + 1);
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
        SetDifficulty(DifficultySetting.Medium());
        startupBeatsRemaining = numStartupBeats;
        Metronome.OnGameBeat += HandleStartupBeat;
        Metronome.Instance.StartMetronome();
        while (startupBeatsRemaining > 0)
        {
            yield return null;
        }
        Metronome.OnGameBeat -= HandleStartupBeat;
        Debug.Log("Go!");
        OnGameStart?.Invoke();
    }

    private void HandleStartupBeat(GameBeat gameBeat)
    {
        Debug.Log($"Starting in {startupBeatsRemaining}...");
        startupBeatsRemaining--;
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
