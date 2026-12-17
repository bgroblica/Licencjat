using System;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance { get; private set; }

    [SerializeField] private TutorialBase tutorial;

    public event Action OnTutorialCompleted;

    public bool IsTutorialActive => tutorial != null && tutorial.IsActive;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnEnable()
    {
        if (Instance != this || tutorial == null)
            return;

        tutorial.OnCompleted += TutorialCompleted;
    }

    private void OnDisable()
    {
        if (Instance != this || tutorial == null)
            return;

        tutorial.OnCompleted -= TutorialCompleted;
        tutorial.StopTutorial();
    }

    public void StartTutorial()
    {
        if (tutorial == null)
        {
            Debug.LogError("No tutorial assigned!");

            OnTutorialCompleted?.Invoke();

            return;
        }

        tutorial.StartTutorial();
    }

    private void TutorialCompleted()
    {
        OnTutorialCompleted?.Invoke();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}