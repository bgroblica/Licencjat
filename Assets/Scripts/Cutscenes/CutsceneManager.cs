using System;
using UnityEngine;
using static GameStateManager;

public class CutsceneManager : MonoBehaviour
{
    public static CutsceneManager Instance { get; private set; }

    public CutsceneBase CurrentCutscene { get; private set; }

    public bool IsCutsceneActive => CurrentCutscene != null;

    public event Action<CutsceneBase> OnCutsceneStarted;
    public event Action<CutsceneBase> OnCutsceneCompleted;
    public event Action<CutsceneBase> OnCutsceneCancelled;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void PlayCutscene(CutsceneBase cutscene)
    {
        if (IsCutsceneActive)
            return;

        if (cutscene == null || !cutscene.isActiveAndEnabled)
            return;

        if (cutscene.IsActive)
            return;

        if (GameStateManager.Instance == null)
            return;

        CurrentCutscene = cutscene;

        CurrentCutscene.OnCompleted += CutsceneCompleted;
        CurrentCutscene.OnCancelled += CutsceneCancelled;

        GameStateManager.Instance.ChangeGameState(GameState.Cutscene);

        OnCutsceneStarted?.Invoke(cutscene);

        if (CurrentCutscene == cutscene)
            cutscene.StartCutscene();
    }

    public void StopCutscene()
    {
        if (!IsCutsceneActive)
            return;

        if (CurrentCutscene.IsActive)
            CurrentCutscene.StopCutscene();
        else
            CutsceneCancelled();
    }

    private void CutsceneCompleted()
    {
        CutsceneBase completedCutscene = CurrentCutscene;

        ClearCurrentCutscene();

        OnCutsceneCompleted?.Invoke(completedCutscene);
    }

    private void CutsceneCancelled()
    {
        CutsceneBase cancelledCutscene = CurrentCutscene;

        ClearCurrentCutscene();

        OnCutsceneCancelled?.Invoke(cancelledCutscene);
    }

    private void ClearCurrentCutscene()
    {
        if (CurrentCutscene == null)
            return;

        CurrentCutscene.OnCompleted -= CutsceneCompleted;
        CurrentCutscene.OnCancelled -= CutsceneCancelled;

        CurrentCutscene = null;
    }

    private void OnDestroy()
    {
        if (Instance != this)
            return;

        CutsceneBase cutscene = CurrentCutscene;

        ClearCurrentCutscene();

        if (cutscene != null)
            cutscene.StopCutscene();

        Instance = null;
    }
}