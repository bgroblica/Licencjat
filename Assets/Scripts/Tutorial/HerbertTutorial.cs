
using UnityEngine;
using static GameStateManager;

public class HerbertTutorial : TutorialBase
{
    public enum HerbertStep
    {
        Cutscene,
        Introduction,
        Movement,
        PickUpDish,
        PutDownDish,
        StressBarExplanation,
        AvoidWaiters,
        Finished
    }

    [Header("References")]
    [SerializeField] private CutsceneBase tutorialCutscene;
    [SerializeField] private TutorialUI tutorialUI;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private DishHolder dishHolder;
    [SerializeField] private PlayerCollision playerCol;
    [SerializeField] private TableTimerManager tableManager;
    [SerializeField] private GameObject stressBar;
    [SerializeField] private WaiterAI[] waiters;

    [Header("Settings")]
    [SerializeField] private float requiredMoveDistance = 10f;
    [SerializeField] private float avoidWaitTime = 10f;

    private Vector3 lastPlayerPosition;
    private float totalDistanceWalked;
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
    private string stressBarMessage;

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

    protected override int StepCount => System.Enum.GetValues(typeof(HerbertStep)).Length;

    public HerbertStep CurrentStep => (HerbertStep)CurrentStepIndex;

    protected override void EnterStep(int step)
    {
        Debug.Log($"Entering tutorial step: {(HerbertStep)step}");
        switch ((HerbertStep)step)
        {
            case HerbertStep.Cutscene:

                playerMovement.SetTutorialMovement(false);
                playerCol.SetTutorialCollision(false);

                SetWaiterMovement(false);

                stressBar.SetActive(false);

                tutorialUI.HideAll();

                CutsceneManager.Instance.OnCutsceneCompleted  += CutsceneEnded;

                CutsceneManager.Instance.PlayCutscene(tutorialCutscene);

                break;

            case HerbertStep.Introduction:

                tutorialUI.ShowMessage(introductionMessage);
                tutorialUI.ShowNextButton();


                tutorialUI.OnNextPressed += NextPressed;

                break;

            case HerbertStep.Movement:

                playerMovement.SetTutorialMovement(true);

                lastPlayerPosition = playerMovement.transform.position;
                totalDistanceWalked = 0f;

                tutorialUI.ShowMessage(movementMessage);
                UpdateMovementObjective();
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

            case HerbertStep.StressBarExplanation:

                playerMovement.SetTutorialMovement(false);

                stressBar.SetActive(true);

                tutorialUI.ShowMessage(stressBarMessage);
                tutorialUI.ShowNextButton();

                tutorialUI.OnNextPressed += NextPressed;

                break;

            case HerbertStep.AvoidWaiters:

                playerMovement.SetTutorialMovement(true);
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
            case HerbertStep.Cutscene:

                if (CutsceneManager.Instance != null)
                {
                    CutsceneManager.Instance.OnCutsceneCompleted -= CutsceneEnded;
                }

                break;

            case HerbertStep.Introduction:

                tutorialUI.OnNextPressed -= NextPressed;

                break;

            case HerbertStep.PickUpDish:

                dishHolder.OnDishPickedUp -= DishPickedUp;

                break;

            case HerbertStep.PutDownDish:

                dishHolder.OnDishPutDown -= DishPutDown;

                break;

            case HerbertStep.StressBarExplanation:

                tutorialUI.OnNextPressed -= NextPressed;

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
        Vector3 currentPosition = playerMovement.transform.position;

        Vector3 difference = currentPosition - lastPlayerPosition;

        difference.y = 0f;

        totalDistanceWalked += difference.magnitude;

        lastPlayerPosition = currentPosition;

        UpdateMovementObjective();

        if (totalDistanceWalked >= requiredMoveDistance)
        {
            NextStep();
        }
    }

    private void UpdateMovementObjective()
    {
        float remainingDistance = Mathf.Max(
            0f, requiredMoveDistance - totalDistanceWalked);

        int remainingMeters = Mathf.CeilToInt(remainingDistance);

        tutorialUI.ShowObjective(
            string.Format(movementObjective, remainingMeters));
    }

    private void CutsceneEnded(CutsceneBase cutscene)
    {
        if (!IsActive)
            return;

        if (CurrentStep != HerbertStep.Cutscene)
            return;

        if (cutscene != tutorialCutscene)
            return;

        GameStateManager.Instance.ChangeGameState(GameState.Tutorial);

        NextStep();
    }
    private void NextPressed()
    {
        if (IsStepActive(HerbertStep.Introduction) || IsStepActive(HerbertStep.StressBarExplanation) || IsStepActive(HerbertStep.Finished))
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
