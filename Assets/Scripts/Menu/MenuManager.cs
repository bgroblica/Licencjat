using UnityEngine;
using static GameStateManager;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private GameObject mainButtonsPanel;
    [SerializeField] private GameObject levelButtonsPanel;

    private void Awake()
    {
        mainButtonsPanel.SetActive(true);
        levelButtonsPanel.SetActive(false);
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

    public void HerbertLevel()
    {
        GameManager.Instance.StartGame(GameLevel.Herbert);
    }

    public void MildredLevel()
    {
        GameManager.Instance.StartGame(GameLevel.Mildred);
    }

    public void RaymondLevel()
    {
        GameManager.Instance.StartGame(GameLevel.Raymond);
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
