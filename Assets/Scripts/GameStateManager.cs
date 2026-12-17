using System;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

[DefaultExecutionOrder(-100)]
public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance { get; private set; }
    public enum GameState
    {
        Menu,
        Loading,
        Tutorial,
        Cutscene,
        Playing,
        Paused
    }
    public enum GameLevel
    {
        MenuLevel,
        Herbert,
        Mildred,
        Raymond
    }
    public GameState CurrentState { get; private set; } = GameState.Menu;

    public GameLevel CurrentLevel { get; private set; } = GameLevel.MenuLevel;

    public event Action<GameState> OnGameStateChanged;
    public event Action<GameLevel> OnGameLevelChanged;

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
    public void ChangeGameState(GameState state)
    {
        Debug.Log($"GameState: {CurrentState} -> {state}");

        if (CurrentState == state)
            return;

        CurrentState = state;
        OnGameStateChanged?.Invoke(CurrentState);
    }

    public void ChangeGameLevel(GameLevel level)
    {
        if (CurrentLevel == level)
            return;

        CurrentLevel = level;
        OnGameLevelChanged?.Invoke(CurrentLevel);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
