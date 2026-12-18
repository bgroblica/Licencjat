using UnityEngine;
using static GameStateManager;

public class Table : MonoBehaviour, IInteractable
{
    private foodType requiredFoodType;
    private foodType foodOnTable;

    [Header("Dish visuals")]
    [SerializeField] private GameObject foodSoupVis;
    [SerializeField] private GameObject foodMeatVis;
    [SerializeField] private GameObject foodShrimpVis;

    [Header("Timers")]
    [SerializeField] private float minEatTime = 10f;
    [SerializeField] private float maxEatTime = 20f;
    [SerializeField] private float waitTime = 20f;

    [Header("Stress damage")]
    [SerializeField] private float noDishStress = 0.05f;
    [SerializeField] private float wrongDishStress = 0.01f;

    [Header("References")]
    [SerializeField] private TableIndicator tableIndicator;

    private float timeToEatRemaining;

    private float timeWaitingRemaining;

    private bool isEating;
    private bool isWaiting;
    private bool isReceivingDish;

    public bool IsEating => isEating;
    public bool IsWaiting => isWaiting;
    public bool IsReceivingDish => isReceivingDish;

    public bool IsAvailable => !IsEating && !IsWaiting && !IsReceivingDish;

    private DishHolder dishHolder;

    private StressBar stressBar;

    private readonly foodType[] possibleFoods =
    {
        foodType.foodSoup,
        foodType.foodMeat,
        foodType.foodShrimp
    };

    private void OnDisable()
    {
        if (dishHolder != null)
        {
            dishHolder.OnDishReleased -= DishReleased;
        }

        isReceivingDish = false;
    }

    private void Awake()
    {
        foodOnTable = foodType.nothing;

        UpdateVisual();

        dishHolder = FindFirstObjectByType<DishHolder>();
        stressBar = FindAnyObjectByType<StressBar>();
        tableIndicator = GetComponentInChildren<TableIndicator>();
    }

    private void Update()
    {
        if (GameStateManager.Instance == null)
            return;

        if (GameStateManager.Instance.CurrentState != GameState.Playing)
            return;

        if (isEating)
        {
            timeToEatRemaining -= Time.deltaTime;

            if (timeToEatRemaining <= 0f)
            {
                timeToEatRemaining = 0f;
                isEating = false;

                foodOnTable = foodType.nothing;

                UpdateVisual();
            }
        }
        else if (isWaiting)
        {
            timeWaitingRemaining -= Time.deltaTime;

            if (timeWaitingRemaining <= 0f)
            {
                timeWaitingRemaining = 0f;
                isWaiting = false;

                NoDish();
            }
        }
    }

    public bool CanInteract()
    {
        return dishHolder != null && dishHolder.CanPutDown && IsWaiting && !IsReceivingDish;
    }

    public bool Interact(Interactor interactor)
    {
        if (!CanInteract())
            return false;

        return DishCheck();
    }

    private bool DishCheck()
    {
        if (dishHolder.dishTypeInHand != requiredFoodType)
        {
            WrongDish();
            return false;
        }

        isWaiting = false;
        isReceivingDish = true;

        tableIndicator.Hide();

        dishHolder.OnDishReleased += DishReleased;

        dishHolder.PutDown();

        return true;
    }

    private void DishReleased(foodType deliveredFood)
    {
        dishHolder.OnDishReleased -= DishReleased;

        foodOnTable = deliveredFood;

        requiredFoodType = foodType.nothing;

        UpdateVisual();

        EatTimer();

        isReceivingDish = false;

        Debug.Log("Correct dish delivered!");
    }

    private void EatTimer()
    {
        timeToEatRemaining = Random.Range(minEatTime, maxEatTime);
        isEating = true;
    }

    public void ChooseDish()
    {
        if (!IsAvailable)
            return;

        int randomIndex = Random.Range(0, possibleFoods.Length);

        requiredFoodType = possibleFoods[randomIndex];

        tableIndicator.Show(requiredFoodType);

        WaitTimer();
    }

    private void WaitTimer()
    {
        timeWaitingRemaining = waitTime;
        isWaiting = true;
    }

    private void NoDish()
    {
        requiredFoodType = foodType.nothing;
        tableIndicator.Hide();
        UpdateVisual();

        if (stressBar != null)
            stressBar.AddStress(noDishStress);
        Debug.Log($"No Dish in: {this}");
    }

    private void WrongDish()
    {
        if (GameStateManager.Instance != null && GameStateManager.Instance.CurrentState == GameState.Playing)
        {
            if (stressBar != null)
                stressBar.AddStress(wrongDishStress);
        }

        Debug.Log("Wrong Dish");
    }

    private void UpdateVisual()
    {
        foodSoupVis.SetActive(foodOnTable == foodType.foodSoup);
        foodMeatVis.SetActive(foodOnTable == foodType.foodMeat);
        foodShrimpVis.SetActive(foodOnTable == foodType.foodShrimp);
    }
}
