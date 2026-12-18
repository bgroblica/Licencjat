using UnityEngine;

public class HandAnimationEvents : MonoBehaviour
{
    [SerializeField] private DishHolder dishHolder;

    public void ShowDish()
    {
        dishHolder.ShowDish();
    }

    public void HideDish()
    {
        dishHolder.ReleaseDish();
    }

    public void FinishAction()
    {
        dishHolder.FinishAction();
    }
}