using System;
using UnityEngine;

public class DishHolder : MonoBehaviour
{
    private enum DishAction
    {
        None,
        PickingUp,
        PuttingDown
    }

    [Header("Dish visuals")]
    [SerializeField] private GameObject foodSoupVis;
    [SerializeField] private GameObject foodMeatVis;
    [SerializeField] private GameObject foodShrimpVis;

    [Header("References")]
    [SerializeField] private Animator animator;

    private DishAction currentAction = DishAction.None;

    private foodType pendingDish = foodType.nothing;
    public foodType dishTypeInHand { get; private set; }

    private bool dishReleased;

    public bool HasFood => dishTypeInHand != foodType.nothing;
    public bool IsBusy => currentAction != DishAction.None;

    public bool CanPickUp => !IsBusy && (IsInAnimationState("A_H_IdleNoFood") || IsInAnimationState("A_H_IdleHoldingFood"));
    public bool CanPutDown => !IsBusy && HasFood && IsInAnimationState("A_H_IdleHoldingFood");

    public event Action OnDishPickedUp;
    public event Action OnDishPutDown;
    public event Action<foodType> OnDishReleased;

    private void Awake()
    {
        dishTypeInHand = foodType.nothing;

        HideDish();

        if (animator != null)
        {
            animator.ResetTrigger("PickUp");
            animator.ResetTrigger("PutDown");
            animator.ResetTrigger("Crashed");
        }
    }

    public void PickUp(foodType type)
    {
        if (!CanPickUp || type == foodType.nothing)
            return;

        if (dishTypeInHand == type)
            return;

        currentAction = DishAction.PickingUp;

        pendingDish = type;

        animator.SetTrigger("PickUp");
    }

    public void PutDown()
    {
        if (!CanPutDown)
            return;

        currentAction = DishAction.PuttingDown;

        dishReleased = false;

        animator.SetTrigger("PutDown");
    }

    public void ReleaseDish()
    {
        if (currentAction != DishAction.PuttingDown)
            return;

        if (dishReleased)
            return;

        dishReleased = true;

        HideDish();

        OnDishReleased?.Invoke(dishTypeInHand);
    }

    public void ShowDish()
    {
        if (currentAction != DishAction.PickingUp)
            return;

        if (pendingDish != foodType.nothing)
        {
            dishTypeInHand = pendingDish;
            pendingDish = foodType.nothing;
        }

        foodSoupVis.SetActive( dishTypeInHand == foodType.foodSoup);

        foodMeatVis.SetActive( dishTypeInHand == foodType.foodMeat);

        foodShrimpVis.SetActive(
            dishTypeInHand == foodType.foodShrimp);
    }

    public void HideDish()
    {
        foodSoupVis.SetActive(false);
        foodMeatVis.SetActive(false);
        foodShrimpVis.SetActive(false);
    }

    public void FinishAction()
    {
        switch (currentAction)
        {
            case DishAction.PickingUp:

                ShowDish();

                currentAction = DishAction.None;

                OnDishPickedUp?.Invoke();

                break;

            case DishAction.PuttingDown:

                ReleaseDish();

                dishTypeInHand = foodType.nothing;

                currentAction = DishAction.None;

                OnDishPutDown?.Invoke();

                break;
        }
    }

    private bool IsInAnimationState(string stateName)
    {
        if (animator == null)
            return false;

        if (animator.IsInTransition(0))
            return false;

        return animator.GetCurrentAnimatorStateInfo(0).IsName(stateName);
    }
}