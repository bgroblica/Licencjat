
using System;
using TMPro;
using UnityEngine;
using static GameStateManager;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance { get; private set; }

    public enum TutorialStep
    {
        Introduction,
        Movement,
        PickUpDish,
        ServeDish,
        AvoidWaiters,
        ExplainStress,
        Finished
    }

    [Header("UI References")]
    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private GameObject objectivePanel;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private TMP_Text goalText;
    [SerializeField] private TMP_Text buttonText;
    [SerializeField] private string buttonLastText = "Finish";

    [Header("Tutorial Object References")]
    [SerializeField] private Transform player;
    [SerializeField] private Table tutorialTable;
    [SerializeField] private DishHolder dishHolder;
    [SerializeField] private GameObject tutorialWaiter;
    [SerializeField] private GameObject stressBar;

    [Header("Tutorial Settings")]
    [SerializeField] private float requiredMoveDistance = 3f;
    [SerializeField] private float requiredAvoidDistance = 5f;

    [Header("Tutorial Texts")]
    [SerializeField, TextArea(3, 8)]
    private string[] tutorialMessages;

    [SerializeField, TextArea(3, 8)]
    private string[] tutorialGoals;

    private bool isTutorialActive;
    private Vector3 movementStartPosition;

    public event Action OnTutorialCompleted;
    public event Action<TutorialStep> OnTutorialStepChanged;

    public TutorialStep CurrentStep { get; private set; }

    public bool CanMove { get; private set; }
    public bool CanInteract { get; private set; }
    public bool CanWaitersMove { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        tutorialPanel.SetActive(false);
        objectivePanel.SetActive(false);
    }

    private void OnEnable()
    {
        if (Instance != this || dishHolder == null)
            return;

        dishHolder.OnDishPickedUp += HandleDishPickedUp;
        dishHolder.OnDishPutDown += HandleDishPutDown;
    }

    private void OnDisable()
    {
        if (dishHolder != null)
        {
            dishHolder.OnDishPickedUp -= HandleDishPickedUp;
            dishHolder.OnDishPutDown -= HandleDishPutDown;
        }
    }

    public void StartTutorial()
    {
        isTutorialActive = true;

        tutorialWaiter.SetActive(false);
        stressBar.SetActive(false);

        ChangeTutorialStep(TutorialStep.Introduction);
    }

    private void Update()
    {
        if (!isTutorialActive)
            return;

        if (GameStateManager.Instance.CurrentState != GameState.Tutorial)
            return;

        switch (CurrentStep)
        {
            case TutorialStep.Movement:

                if (GetMovementDistance() >= requiredMoveDistance)
                {
                    ChangeTutorialStep(TutorialStep.PickUpDish);
                }

                break;

            case TutorialStep.AvoidWaiters:

                if (GetMovementDistance() >= requiredAvoidDistance)
                {
                    ChangeTutorialStep(TutorialStep.ExplainStress);
                }

                break;
        }
    }

    private float GetMovementDistance()
    {
        Vector3 difference = player.position - movementStartPosition;

        difference.y = 0f;

        return difference.magnitude;
    }

    public void NextMessage()
    {
        if (!isTutorialActive)
            return;

        if (GameStateManager.Instance.CurrentState != GameState.Tutorial)
            return;

        switch (CurrentStep)
        {
            case TutorialStep.Introduction:
                ChangeTutorialStep(TutorialStep.Movement);
                break;

            case TutorialStep.ExplainStress:
                CompleteTutorial();
                break;
        }
    }

    private void HandleDishPickedUp(foodType type)
    {
        if (!isTutorialActive ||
            CurrentStep != TutorialStep.PickUpDish)
            return;

        if (GameStateManager.Instance.CurrentState != GameState.Tutorial)
            return;

        if (type == foodType.nothing)
            return;

        ChangeTutorialStep(TutorialStep.ServeDish);
    }

    private void HandleDishPutDown()
    {
        if (!isTutorialActive ||
            CurrentStep != TutorialStep.ServeDish)
            return;

        if (GameStateManager.Instance.CurrentState != GameState.Tutorial)
            return;

        ChangeTutorialStep(TutorialStep.AvoidWaiters);
    }

    private void ChangeTutorialStep(TutorialStep step)
    {
        CurrentStep = step;

        CanMove = false;
        CanInteract = false;
        CanWaitersMove = false;

        tutorialPanel.SetActive(false);
        objectivePanel.SetActive(false);

        switch (step)
        {
            case TutorialStep.Introduction:

                tutorialPanel.SetActive(true);
                buttonText.text = "Next";

                break;

            case TutorialStep.Movement:

                CanMove = true;

                objectivePanel.SetActive(true);

                movementStartPosition = player.position;

                break;

            case TutorialStep.PickUpDish:

                CanMove = true;
                CanInteract = true;

                objectivePanel.SetActive(true);

                if (tutorialTable != null)
                {
                    tutorialTable.ChooseDish();
                }

                break;

            case TutorialStep.ServeDish:

                CanMove = true;
                CanInteract = true;

                objectivePanel.SetActive(true);

                break;

            case TutorialStep.AvoidWaiters:

                CanMove = true;
                CanWaitersMove = true;

                objectivePanel.SetActive(true);

                movementStartPosition = player.position;

                tutorialWaiter.SetActive(true);

                break;

            case TutorialStep.ExplainStress:

                tutorialPanel.SetActive(true);
                stressBar.SetActive(true);

                buttonText.text = buttonLastText;

                break;

            case TutorialStep.Finished:

                tutorialWaiter.SetActive(false);
                stressBar.SetActive(true);

                break;
        }

        if (step != TutorialStep.Finished)
        {
            UpdateTutorialText();
        }

        OnTutorialStepChanged?.Invoke(step);
    }

    private void UpdateTutorialText()
    {
        int index = (int)CurrentStep;

        messageText.text = tutorialMessages != null && index < tutorialMessages.Length ? tutorialMessages[index] : "";

        goalText.text = tutorialGoals != null && index < tutorialGoals.Length ? tutorialGoals[index] : "";
    }

    private void CompleteTutorial()
    {
        isTutorialActive = false;

        ChangeTutorialStep(TutorialStep.Finished);

        OnTutorialCompleted?.Invoke();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
