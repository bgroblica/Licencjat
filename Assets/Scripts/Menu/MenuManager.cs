using UnityEngine;
using static GameStateManager;

public class MenuManager : MonoBehaviour
{
    [Header("Menu Panels")]
    [SerializeField] private GameObject mainButtonsPanel;
    [SerializeField] private GameObject levelButtonsPanel;
    [SerializeField] private GameObject tutorialPanel;

    private GameLevel selectedLevel = GameLevel.MenuLevel;

    private void Awake()
    {
        mainButtonsPanel.SetActive(true);
        levelButtonsPanel.SetActive(false);
        tutorialPanel.SetActive(false);
    }
    public void PlayGame()
    {
        mainButtonsPanel.SetActive(false);
        levelButtonsPanel.SetActive(true);
    }

    public void Back()
    {
        levelButtonsPanel.SetActive(false);
        mainButtonsPanel.SetActive(true);
    }
    public void SelectLevel(int level)
    {
        selectedLevel = (GameLevel)level;

        levelButtonsPanel.SetActive(false);
        tutorialPanel.SetActive(true);
    }

    public void PlayTutorial()
    {
        StartSelectedLevel(true);
    }

    public void SkipTutorial()
    {
        StartSelectedLevel(false);
    }

    private void StartSelectedLevel(bool playTutorial)
    {
        if (selectedLevel == GameLevel.MenuLevel)
            return;

        GameManager.Instance.StartGame(selectedLevel, playTutorial);
    }

    public void CloseTutorialPanel()
    {
        tutorialPanel.SetActive(false);
        levelButtonsPanel.SetActive(true);

        selectedLevel = GameLevel.MenuLevel;
    }

    public void Options()
    {
        Debug.Log("Options not implemented yet");
    }

    public void Credits()
    {
        Debug.Log("Credits not implemented yet");
    }

    public void Quit()
    {
        GameManager.Instance.QuitGame();
    }
}
