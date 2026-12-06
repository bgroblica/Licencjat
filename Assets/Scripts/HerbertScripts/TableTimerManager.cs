
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GameStateManager;

public class TableTimerManager : MonoBehaviour
{
    [SerializeField] private List<Table> tableList;

    [Header("Timer Settings")]
    [SerializeField] private float timerDuration = 20f;
    [SerializeField] private float timerDecreaseAmount = 2f;
    [SerializeField] private float minimumTimerDuration = 5f;

    [Header("Difficulty Settings")]
    [SerializeField] private int roundsBeforeDecrease = 5;
    [SerializeField] private int tablesAtStart = 3;

    private int roundCounter = 0;

    private bool isDecreasing = true;

    private bool hasStarted;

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
        if (state != GameState.Playing || hasStarted)
            return;

        hasStarted = true;

        ChooseInitialTables();
        StartCoroutine(TimerRoutine());
    }
    IEnumerator TimerRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(timerDuration);

            AffectRandomTable();

            if (isDecreasing == true)
            {
                roundCounter++;

                if (roundCounter >= roundsBeforeDecrease)
                {
                    roundCounter = 0;
    
                    timerDuration = Mathf.Max(timerDuration - timerDecreaseAmount,minimumTimerDuration);
                }

                if (timerDuration <= minimumTimerDuration)
                {
                    isDecreasing = false;
                }
            }
        }
    }

    void AffectRandomTable()
    {
        List<Table> availableTables = new List<Table>();

        foreach (Table table in tableList)
        {
            if (table != null && !table.IsEating && !table.IsWaiting)
            {
                availableTables.Add(table);
            }
        }

        if (availableTables.Count == 0)
        {
            Debug.Log("No available tables!");
            return;
        }

        int randomIndex = Random.Range(0, availableTables.Count);

        Table selectedTable = availableTables[randomIndex];

        selectedTable.ChooseDish();
    }
    void ChooseInitialTables()
    {
        List<Table> availableTables = new List<Table>(tableList);
    
        availableTables.RemoveAll(table => table == null);
    
        int count = Mathf.Min(tablesAtStart, availableTables.Count);
    
        for (int i = 0; i < count; i++)
        {
            int randomIndex = Random.Range(0, availableTables.Count);
    
            Table selectedTable = availableTables[randomIndex];
    
            selectedTable.ChooseDish();
    
            availableTables.RemoveAt(randomIndex);
        }
    }
}
