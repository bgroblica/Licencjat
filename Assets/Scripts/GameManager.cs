using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using static GameStateManager;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Menu Scene")]
    [SerializeField] private string menuScene;

    [Header("Tutorial Scenes")]
    [SerializeField] private string herbertTutorialScene;
    [SerializeField] private string mildredTutorialScene;
    [SerializeField] private string raymondTutorialScene;

    [Header("Gameplay Scenes")]
    [SerializeField] private string herbertScene;
    [SerializeField] private string mildredScene;
    [SerializeField] private string raymondScene;

    [Header("Loading Screen")]
    [SerializeField] private LoadingScreenManager loadingScreen;
    [SerializeField] private float minimumLoadingDuration = 2f;

    private GameState stateBeforePause;
    private TutorialManager currentTutorial;

    private bool isLoading;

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

    #region Public Scene Loaders

    public void StartGame(GameLevel level)
    {
        LoadLevel(level, true);
    }

    public void ReturnToMainMenu()
    {
        LoadLevel(GameLevel.MenuLevel);
    }

    #endregion

    #region Scene Loading

    private void LoadLevel(GameLevel level, bool loadTutorial = false)
    {
        if (isLoading)
            return;

        string sceneName = level switch
        {
            GameLevel.Herbert => loadTutorial ? herbertTutorialScene : herbertScene,

            GameLevel.Mildred => loadTutorial ? mildredTutorialScene : mildredScene,

            GameLevel.Raymond => loadTutorial ? raymondTutorialScene : raymondScene,

            GameLevel.MenuLevel => menuScene,

            _ => null
        };

        if (string.IsNullOrEmpty(sceneName) ||
            !Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"Cannot load scene for level: {level}");
            return;
        }

        if (loadingScreen == null)
        {
            Debug.LogError("LoadingScreen is not assigned!");
            return;
        }

        StartCoroutine(LoadSceneRoutine(sceneName, level));
    }

    private IEnumerator LoadSceneRoutine( string sceneName, GameLevel level)
    {
        isLoading = true;

        ClearTutorialSubscription();

        Time.timeScale = 1f;

        GameStateManager.Instance.ChangeGameState(GameState.Loading);

        yield return loadingScreen.FadeToBlack();

        yield return loadingScreen.ShowLoadingScreen();

        float loadingStartTime = Time.realtimeSinceStartup;

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

        while (!operation.isDone)
        {
            yield return null;
        }

        float elapsedTime = Time.realtimeSinceStartup - loadingStartTime;

        float remainingTime = minimumLoadingDuration - elapsedTime;

        if (remainingTime > 0f)
        {
            yield return new WaitForSecondsRealtime(
                remainingTime);
        }

        GameStateManager.Instance.ChangeGameLevel(level);

        yield return loadingScreen.HideLoadingScreen();

        yield return loadingScreen.FadeFromBlack();

        isLoading = false;

        if (level == GameLevel.MenuLevel)
        {
            GameStateManager.Instance.ChangeGameState(
                GameState.Menu);
        }
        else
        {
            InitializeGameplay();
        }
    }

    #endregion

    #region Gameplay and Tutorial

    private void InitializeGameplay()
    {
        currentTutorial = TutorialManager.Instance;

        if (currentTutorial == null)
        {
            GameStateManager.Instance.ChangeGameState(
                GameState.Playing);

            return;
        }

        currentTutorial.OnTutorialCompleted +=
            HandleTutorialCompleted;

        GameStateManager.Instance.ChangeGameState(
            GameState.Tutorial);

        currentTutorial.StartTutorial();
    }

    private void HandleTutorialCompleted()
    {
        ClearTutorialSubscription();

        GameLevel currentLevel = GameStateManager.Instance.CurrentLevel;

        LoadLevel(currentLevel, false);
    }

    private void ClearTutorialSubscription()
    {
        if (currentTutorial != null)
        {
            currentTutorial.OnTutorialCompleted -=
                HandleTutorialCompleted;
        }

        currentTutorial = null;
    }

    #endregion

    #region Pausing and Resuming Game

    public void PauseGame()
    {
        var manager = GameStateManager.Instance;

        if (manager == null || isLoading)
            return;

        if (manager.CurrentState != GameState.Playing &&
            manager.CurrentState != GameState.Tutorial)
            return;

        stateBeforePause = manager.CurrentState;

        Time.timeScale = 0f;

        manager.ChangeGameState(GameState.Paused);
    }

    public void ResumeGame()
    {
        var manager = GameStateManager.Instance;

        if (manager == null ||
            manager.CurrentState != GameState.Paused)
            return;

        Time.timeScale = 1f;

        manager.ChangeGameState(stateBeforePause);
    }

    #endregion

    #region Quitting and Cleanup

    public void QuitGame()
    {
        Application.Quit();
    }

    private void OnDestroy()
    {
        if (Instance != this)
            return;

        ClearTutorialSubscription();

        Instance = null;
    }

    #endregion
}