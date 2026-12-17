using System;
using UnityEngine;

public abstract class TutorialBase : MonoBehaviour
{
    public bool IsActive { get; private set; }

    public int CurrentStepIndex { get; private set; }

    protected abstract int StepCount { get; }

    public event Action OnCompleted;
    public event Action<int> OnStepChanged;

    public void StartTutorial()
    {
        if (IsActive || StepCount <= 0)
            return;

        CurrentStepIndex = 0;
        IsActive = true;

        EnterCurrentStep();
    }

    protected void NextStep()
    {
        if (!IsActive)
            return;

        ExitStep(CurrentStepIndex);

        if (CurrentStepIndex + 1 >= StepCount)
        {
            IsActive = false;
            OnCompleted?.Invoke();
            return;
        }

        CurrentStepIndex++;

        EnterCurrentStep();
    }

    private void EnterCurrentStep()
    {
        EnterStep(CurrentStepIndex);

        OnStepChanged?.Invoke(CurrentStepIndex);
    }

    public void StopTutorial()
    {
        if (!IsActive)
            return;

        IsActive = false;

        ExitStep(CurrentStepIndex);
    }

    protected abstract void EnterStep(int step);

    protected virtual void ExitStep(int step)
    {
    }

    protected virtual void OnDisable()
    {
        StopTutorial();
    }
}