using System;
using System.Collections;
using UnityEngine;

public abstract class CutsceneBase : MonoBehaviour
{
    [Header("Gameplay Permissions")]
    [SerializeField] private bool allowPlayerMovement;
    [SerializeField] private bool allowPlayerLooking;
    [SerializeField] private bool allowInteraction;
    [SerializeField] private bool allowCollisions;
    [SerializeField] private bool allowNPCMovement;
    [SerializeField] private bool allowGameplayTimers;

    public bool AllowPlayerMovement => allowPlayerMovement;
    public bool AllowPlayerLooking => allowPlayerLooking;
    public bool AllowInteraction => allowInteraction;
    public bool AllowCollisions => allowCollisions;
    public bool AllowNPCMovement => allowNPCMovement;
    public bool AllowGameplayTimers => allowGameplayTimers;

    public bool IsActive { get; private set; }

    private Coroutine cutsceneCoroutine;

    public event Action OnCompleted;
    public event Action OnCancelled;

    public void StartCutscene()
    {
        if (IsActive || !isActiveAndEnabled)
            return;

        IsActive = true;

        cutsceneCoroutine = StartCoroutine(CutsceneRoutine());
    }

    private IEnumerator CutsceneRoutine()
    {
        yield return PlaySequence();

        cutsceneCoroutine = null;

        IsActive = false;

        OnCutsceneEnded();

        OnCompleted?.Invoke();
    }

    public void StopCutscene()
    {
        if (!IsActive)
            return;

        if (cutsceneCoroutine != null)
        {
            StopCoroutine(cutsceneCoroutine);
            cutsceneCoroutine = null;
        }

        IsActive = false;

        OnCutsceneEnded();

        OnCancelled?.Invoke();
    }

    protected abstract IEnumerator PlaySequence();

    protected virtual void OnCutsceneEnded()
    {
    }

    protected virtual void OnDisable()
    {
        StopCutscene();
    }
}