using UnityEngine;
using UnityEngine.UI;
using static GameStateManager;

public class StressBar : MonoBehaviour
{
    [SerializeField] private float stressMult = 0.00333f;
    [SerializeField] private float currentStress;
    [SerializeField] private float maxStress = 1f;

    [SerializeField] private Image fill;

    [SerializeField] private CutsceneBase endingCutscene;

    private bool isMaxStress;

    private void Awake()
    {
        currentStress = maxStress;
        isMaxStress = false;
    }
    private void Update()
    {
        if (GameStateManager.Instance.CurrentState != GameState.Playing)
            return;
        if (isMaxStress == false)
        {
            currentStress -= Time.deltaTime * stressMult;
            GetCurrentFill();
        }

        if (currentStress <= 0)
        {
            isMaxStress = true;
            CutsceneManager.Instance.PlayCutscene(endingCutscene);
        }
    }
    public void AddStress(float stressToAdd)
    {
        currentStress -= stressToAdd;
        Debug.Log($"Added stress: {stressToAdd}");
    }

    public void GetCurrentFill()
    {
        fill.fillAmount = currentStress / maxStress;
    }
}
