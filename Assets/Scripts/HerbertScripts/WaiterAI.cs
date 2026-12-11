using UnityEngine;
using UnityEngine.AI;
using static GameStateManager;

public class WaiterAI : MonoBehaviour
{
    [SerializeField] private float minWaitTime = 1f;
    [SerializeField] private float maxWaitTime = 5f;

    private NavMeshAgent agent;
    private Table[] tables;

    private float timer;

    private float waitingTimer;

    private bool hasStartedMoving;

    private void Start()
    {
        HandleGameStateChanged(GameStateManager.Instance.CurrentState);
    }
    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        tables = FindObjectsByType<Table>(FindObjectsSortMode.None);
    }

    private void OnEnable()
    {
        if (GameStateManager.Instance != null)
        {
            GameStateManager.Instance.OnGameStateChanged += HandleGameStateChanged;
        }
    }
    private void OnDisable()
    {
        if (GameStateManager.Instance != null)
        {
            GameStateManager.Instance.OnGameStateChanged -= HandleGameStateChanged;
        }
    }

    private void HandleGameStateChanged(GameState state)
    {
        if (!agent.isOnNavMesh)
            return;

        agent.isStopped = state != GameState.Playing;

        if (state == GameState.Playing && !hasStartedMoving)
        {
            hasStartedMoving = true;

            ChooseDestination();
            RandomTimer();
        }
    }

    private void Update()
    {
        if (GameStateManager.Instance.CurrentState != GameState.Playing)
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

        Table randomTable = tables[Random.Range(0, tables.Length)];

        agent.SetDestination(randomTable.transform.position);
    }
}