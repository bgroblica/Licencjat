
using UnityEngine;
using static GameStateManager;

public class HerbertTutorial : TutorialBase
{
    public enum HerbertStep
    {
        Introduction,
        Movement,
        PickUpDish,
        PutDownDish,
        AvoidWaiters,
        Finished
    }

    [Header("References")]
    [SerializeField] private TutorialUI tutorialUI;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private DishHolder dishHolder;
    [SerializeField] private PlayerCollision playerCol;
    [SerializeField] private TableTimerManager tableManager;
    [SerializeField] private WaiterAI[] waiters;

    [Header("Settings")]
    [SerializeField] private float requiredMoveDistance = 5f;
    [SerializeField] private float avoidWaitTime = 10f;

     private float currentAvoidTime;

    [Header("Tutorial Texts")]
    [SerializeField, TextArea(3, 8)]
    private string introductionMessage;

    [SerializeField, TextArea(3, 8)]
    private string movementMessage;

    [SerializeField, TextArea(3, 8)]
    private string pickupMessage;

    [SerializeField, TextArea(3, 8)]
    private string putdownMessage;

    [SerializeField, TextArea(3, 8)]
    private string avoidMessage;

    [SerializeField, TextArea(3, 8)]
    private string finishedMessage;

    [Header("Objective Texts")]
    [SerializeField, TextArea(2, 4)]
    private string movementObjective;

    [SerializeField, TextArea(2, 4)]
    private string pickupObjective;

    [SerializeField, TextArea(2, 4)]
    private string putdownObjective;

    [SerializeField, TextArea(2, 4)]
    private string avoidObjective;

    [SerializeField, TextArea(2, 4)]
    private string finishedObjective;

    private Vector3 movementStartPosition;

    protected override int StepCount => System.Enum.GetValues(typeof(HerbertStep)).Length;

    public HerbertStep CurrentStep => (HerbertStep)CurrentStepIndex;

    protected override void EnterStep(int step)
    {
        Debug.Log($"Entering tutorial step: {(HerbertStep)step}");
        switch ((HerbertStep)step)
        {
            case HerbertStep.Introduction:

                playerMovement.SetTutorialMovement(false);
                playerCol.SetTutorialCollision(false);

                tutorialUI.ShowMessage(introductionMessage);
                tutorialUI.ShowNextButton();

                SetWaiterMovement(false);

                tutorialUI.OnNextPressed += NextPressed;

                break;

            case HerbertStep.Movement:

                playerMovement.SetTutorialMovement(true);

                movementStartPosition = playerMovement.transform.position;

                tutorialUI.ShowMessage(movementMessage);
                tutorialUI.ShowObjective(movementObjective);
                tutorialUI.HideNextButton();

                break;

            case HerbertStep.PickUpDish:

                tutorialUI.ShowMessage(pickupMessage);
                tutorialUI.ShowObjective(pickupObjective);

                dishHolder.OnDishPickedUp += DishPickedUp;

                break;

            case HerbertStep.PutDownDish:

                tutorialUI.ShowMessage(putdownMessage);
                tutorialUI.ShowObjective(putdownObjective);

                tableManager.ChooseInitialTables(1);

                dishHolder.OnDishPutDown += DishPutDown;

                break;

            case HerbertStep.AvoidWaiters:

                playerCol.SetTutorialCollision(true);

                currentAvoidTime = avoidWaitTime;

                tutorialUI.ShowMessage(avoidMessage);
                UpdateAvoidObjective();

                SetWaiterMovement(true);

                playerCol.OnPlayerCollided += PlayerCollided;

                break;

            case HerbertStep.Finished:

                playerMovement.SetTutorialMovement(false);

                tutorialUI.ShowMessage(finishedMessage);
                tutorialUI.ShowObjective(finishedObjective);
                tutorialUI.ShowNextButton("Start");

                tutorialUI.OnNextPressed += NextPressed;

                break;
        }
    }

    protected override void ExitStep(int step)
    {
        switch ((HerbertStep)step)
        {
            case HerbertStep.Introduction:

                tutorialUI.OnNextPressed -= NextPressed;

                break;

            case HerbertStep.PickUpDish:

                dishHolder.OnDishPickedUp -= DishPickedUp;

                break;

            case HerbertStep.PutDownDish:

                dishHolder.OnDishPutDown -= DishPutDown;

                break;

            case HerbertStep.AvoidWaiters:

                playerCol.OnPlayerCollided -= PlayerCollided;

                playerCol.SetTutorialCollision(false);

                SetWaiterMovement(false);

                break;

            case HerbertStep.Finished:

                tutorialUI.OnNextPressed -= NextPressed;

                break;
        }

        tutorialUI.HideAll();
    }

    private void Update()
    {
        if (IsStepActive(HerbertStep.Movement))
        {
            CheckMovementObjective();
        }
        else if (IsStepActive(HerbertStep.AvoidWaiters))
        {
            currentAvoidTime = Mathf.Max(0f, currentAvoidTime - Time.deltaTime);

            UpdateAvoidObjective();

            if (currentAvoidTime <= 0f)
            {
                NextStep();
            }
        }
    }

    private void CheckMovementObjective()
    {
        Vector3 difference = playerMovement.transform.position - movementStartPosition;

        difference.y = 0f;

        if (difference.magnitude >= requiredMoveDistance)
        {
            NextStep();
        }
    }

    private void NextPressed()
    {
        if (IsStepActive(HerbertStep.Introduction) || IsStepActive(HerbertStep.Finished))
        {
            NextStep();
        }
    }

    private void DishPickedUp()
    {
        if (IsStepActive(HerbertStep.PickUpDish))
            NextStep();
    }

    private void DishPutDown()
    {
        if (IsStepActive(HerbertStep.PutDownDish))
            NextStep();
    }

    private void SetWaiterMovement(bool allowed)
    {
        foreach (WaiterAI waiter in waiters)
        {
            if (waiter != null)
                waiter.SetTutorialMovement(allowed);
        }
    }
    private void UpdateAvoidObjective()
    {
        int remainingSeconds = Mathf.CeilToInt(currentAvoidTime);

        tutorialUI.ShowObjective(string.Format(avoidObjective, remainingSeconds));
    }
    private void PlayerCollided()
    {
        if (IsStepActive(HerbertStep.AvoidWaiters))
        {
            currentAvoidTime = avoidWaitTime;

            UpdateAvoidObjective();
        }
    }

    private bool IsStepActive(HerbertStep step)
    {
        return IsActive && CurrentStep == step && GameStateManager.Instance.CurrentState == GameState.Tutorial;
    }
}
