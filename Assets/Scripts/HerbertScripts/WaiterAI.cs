using UnityEngine;
using UnityEngine.AI;
using static GameStateManager;

[RequireComponent(typeof(NavMeshAgent))]
public class WaiterAI : MonoBehaviour
{
    [SerializeField] private float minWaitTime = 1f;
    [SerializeField] private float maxWaitTime = 5f;

    private NavMeshAgent agent;
    private Table[] tables;

    private float timer;
    private float waitingTimer;

    private bool hasStartedMoving;
    private bool tutorialAllowsMovement;

    public bool CanMove { get; private set; }

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        tables = FindObjectsByType<Table>(FindObjectsSortMode.None);
    }

    private void Start()
    {
        RefreshMovementPermission();
    }

    private void OnEnable()
    {
        if (GameStateManager.Instance != null)
        {
            GameStateManager.Instance.OnGameStateChanged += GameStateChanged;
        }
    }

    private void OnDisable()
    {
        if (GameStateManager.Instance != null)
        {
            GameStateManager.Instance.OnGameStateChanged -= GameStateChanged;
        }

        CanMove = false;

        if (agent != null && agent.isOnNavMesh)
            agent.isStopped = true;
    }

    private void GameStateChanged(GameState state)
    {
        RefreshMovementPermission();
    }

    public void SetTutorialMovement(bool allowed)
    {
        tutorialAllowsMovement = allowed;

        RefreshMovementPermission();
    }

    private void RefreshMovementPermission()
    {
        var manager = GameStateManager.Instance;

        CanMove = manager != null && (manager.CurrentState == GameState.Playing || (manager.CurrentState == GameState.Tutorial && tutorialAllowsMovement));

        if (!agent.isOnNavMesh)
            return;

        agent.isStopped = !CanMove;

        if (CanMove && !hasStartedMoving)
        {
            hasStartedMoving = true;

            ChooseDestination();
            RandomTimer();
        }
    }

    private void Update()
    {
        if (!CanMove || !agent.isOnNavMesh)
            return;

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            timer += Time.deltaTime;

            if (timer >= waitingTimer)
            {
                timer = 0f;

                ChooseDestination();
                RandomTimer();
            }
        }
    }

    private void RandomTimer()
    {
        waitingTimer = Random.Range(minWaitTime, maxWaitTime);
    }

    private void ChooseDestination()
    {
        if (tables.Length == 0)
            return;

        Table randomTable =
            tables[Random.Range(0, tables.Length)];

        agent.SetDestination(randomTable.transform.position);
    }
}