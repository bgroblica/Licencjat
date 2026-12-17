using System;
using TMPro;
using UnityEngine;

public class TutorialUI : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject messagePanel;
    [SerializeField] private GameObject objectivePanel;
    [SerializeField] private GameObject nextButton;

    [Header("Text References")]
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private TMP_Text objectiveText;
    [SerializeField] private TMP_Text buttonText;

    public event Action OnNextPressed;

    private void Awake()
    {
        HideAll();
    }

    public void ShowMessage(string message)
    {
        messageText.text = message;

        messagePanel.SetActive(true);
    }

    public void ShowObjective(string objective)
    {
        objectiveText.text = objective;

        objectivePanel.SetActive(true);
    }

    public void ShowNextButton(string button = "Next")
    {
        buttonText.text = button;

        nextButton.SetActive(true);
    }

    public void HideMessage()
    {
        messagePanel.SetActive(false);
    }

    public void HideObjective()
    {
        objectivePanel.SetActive(false);
    }

    public void HideNextButton()
    {
        nextButton.SetActive(false);
    }

    public void HideAll()
    {
        HideMessage();
        HideObjective();
        HideNextButton();
    }

    public void NextPressed()
    {
        OnNextPressed?.Invoke();
    }
}