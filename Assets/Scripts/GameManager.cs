using System.Runtime.ConstrainedExecution;
using UnityEngine;
using UnityEngine.SceneManagement;
using static GameStateManager;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private string menuScene;
    [SerializeField] private string herbertScene;
    [SerializeField] private string mildredScene;
    [SerializeField] private string raymondScene;

    [SerializeField] private GameObject loadingPanel;

    private GameState stateBeforePause;

    private TutorialManager currentTutorial;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    private void OnEnable()
    {
        if (Instance != this)
            return;

        SceneManager.sceneLoaded += OnSceneLoaded;

        var manager = GameStateManager.Instance;

        if (manager != null)
        {
            manager.OnGameStateChanged += HandleGameStateChanged;
            HandleGameStateChanged(manager.CurrentState);
        }
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;

        if (GameStateManager.Instance != null)
        {
            GameStateManager.Instance.OnGameStateChanged -= HandleGameStateChanged;
        }
    }



    #region Public Scene Loaders
    public void StartGame(GameLevel level)
    {
        LoadLevel(level);
    }

    public void ReturnToMainMenu()
    {
        LoadLevel(GameLevel.MenuLevel);
    }

    private void HandleGameStateChanged(GameState state)
    {
        loadingPanel.SetActive(state == GameState.Loading);
    }

    #endregion


    #region Scene Loading

    private void LoadLevel(GameLevel level)
    {
        if (GameStateManager.Instance.CurrentState == GameState.Loading)
            return;

        string sceneName = level switch
        {
            GameLevel.Herbert => herbertScene,
            GameLevel.Mildred => mildredScene,
            GameLevel.Raymond => raymondScene,
            GameLevel.MenuLevel => menuScene,
            _ => null
        };

        if (string.IsNullOrEmpty(sceneName) || !Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"Cannot load scene for level: {level}");
            return;
        }

        Time.timeScale = 1f;

        GameStateManager.Instance.ChangeGameState(GameState.Loading);

        SceneManager.LoadSceneAsync(sceneName);
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        var manager = GameStateManager.Instance;

        switch (scene.name)
        {
            case var name when name == menuScene:
                manager.ChangeGameLevel(GameLevel.MenuLevel);
                manager.ChangeGameState(GameState.Menu);
                break;

            case var name when name == herbertScene:
                manager.ChangeGameLevel(GameLevel.Herbert);
                InitializeGameplay();
                break;

            case var name when name == mildredScene:
                manager.ChangeGameLevel(GameLevel.Mildred);
                InitializeGameplay();
                break;

            case var name when name == raymondScene:
                manager.ChangeGameLevel(GameLevel.Raymond);
                InitializeGameplay();
                break;
        }
    }

    private void InitializeGameplay()
    {
        currentTutorial = TutorialManager.Instance;

        if (currentTutorial == null)
        {
            GameStateManager.Instance.ChangeGameState(GameState.Playing);
            return;
        }

        currentTutorial.OnTutorialCompleted += HandleTutorialCompleted;

        GameStateManager.Instance.ChangeGameState(GameState.Tutorial);

        currentTutorial.StartTutorial();
    }

    private void HandleTutorialCompleted()
    {
        ClearTutorialSubscription();

        GameStateManager.Instance.ChangeGameState(GameState.Playing);
    }
    private void ClearTutorialSubscription()
    {
        if (currentTutorial != null)
        {
            currentTutorial.OnTutorialCompleted -= HandleTutorialCompleted;
        }

        currentTutorial = null;
    }

    #endregion


    #region Pausing and Resuming Game

    public void PauseGame()
    {
        var manager = GameStateManager.Instance;

        if (manager == null)
            return;

        if (manager.CurrentState != GameState.Playing && manager.CurrentState != GameState.Tutorial)
            return;

        stateBeforePause = manager.CurrentState;

        Time.timeScale = 0f;
        manager.ChangeGameState(GameState.Paused);
    }
    public void ResumeGame()
    {
        var manager = GameStateManager.Instance;

        if (manager == null || manager.CurrentState != GameState.Paused)
            return;

        Time.timeScale = 1f;
        manager.ChangeGameState(stateBeforePause);
    }

    #endregion


    #region Quiting and Instance destroy

    public void QuitGame()
    {
        Application.Quit();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    #endregion
}
