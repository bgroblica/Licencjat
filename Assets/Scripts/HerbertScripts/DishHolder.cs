
using System;
using UnityEngine;

public class DishHolder : MonoBehaviour
{
    [Header("Dish visuals")]
    [SerializeField] private GameObject foodSoupVis;
    [SerializeField] private GameObject foodMeatVis;
    [SerializeField] private GameObject foodShrimpVis;

    [Header("References")]
    [SerializeField] private Animator animator;

    public foodType dishTypeInHand { get; private set; }

    public bool HasFood => dishTypeInHand != foodType.nothing;

    public event Action<foodType> OnDishPickedUp;
    public event Action OnDishPutDown;

    private void Awake()
    {
        dishTypeInHand = foodType.nothing;

        UpdateVisual();
    }

    private void UpdateVisual()
    {
        foodSoupVis.SetActive( dishTypeInHand == foodType.foodSoup);

        foodMeatVis.SetActive( dishTypeInHand == foodType.foodMeat);

        foodShrimpVis.SetActive( dishTypeInHand == foodType.foodShrimp);

        if (animator != null)
        {
            animator.SetBool("HasFood", HasFood);
        }
    }

    public void PickUp(foodType type)
    {
        if (type == foodType.nothing)
            return;

        dishTypeInHand = type;

        UpdateVisual();

        OnDishPickedUp?.Invoke(type);
    }

    public void PutDown()
    {
        if (!HasFood)
            return;

        dishTypeInHand = foodType.nothing;

        UpdateVisual();

        OnDishPutDown?.Invoke();
    }
}
