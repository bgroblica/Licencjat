using System;
using UnityEngine;
using TMPro;
using static GameStateManager;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance { get; private set; }

    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private GameObject tutWaiter;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private TMP_Text buttonText;
    [SerializeField] private string buttonLastText;

    [SerializeField, TextArea(3, 8)]
    private string[] tutorialMessages;

    private int currentMessageIndex;
    private bool isTutorialActive = false;

    public event Action OnTutorialCompleted;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        tutorialPanel.SetActive(false);
    }
    public void StartTutorial()
    {
        currentMessageIndex = 0;

        if (tutorialMessages == null || tutorialMessages.Length == 0)
        {
            CompleteTutorial();
            return;
        }

        isTutorialActive = true;
        tutorialPanel.SetActive(true);

        ShowMessage();
    }
    public void NextMessage()
    {
        if (!isTutorialActive)
            return;

        currentMessageIndex++;

        if (currentMessageIndex >= tutorialMessages.Length)
        {
            CompleteTutorial();
            return;
        }

        ShowMessage();
    }
    private void ShowMessage()
    {
        messageText.text = tutorialMessages[currentMessageIndex];

        buttonText.text = currentMessageIndex == tutorialMessages.Length - 1 ? buttonLastText : "Next";
    }

    private void CompleteTutorial()
    {
        isTutorialActive = false;
        tutorialPanel.SetActive(false);
        tutWaiter.SetActive(false);

        OnTutorialCompleted?.Invoke();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
