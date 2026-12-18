using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cutscene : CutsceneBase
{
    [Header("References")]
    [SerializeField] private PlayerCutsceneController playerCutscene;

    [Header("Cutscene Actions")]
    [SerializeReference] private List<CutsceneAction> actions = new();

    private CutsceneContext context;

    private readonly List<Coroutine> runningActions = new();

    private int activeActionCount;
    private int blockingActionCount;

    protected override IEnumerator PlaySequence()
    {
        if (playerCutscene == null)
        {
            Debug.LogError("No player controller assigned!");
            StopCutscene();
            yield break;
        }

        context = new CutsceneContext(playerCutscene);

        for (int i = 0; i < actions.Count; i++)
        {
            if (context.HasFailed) break;

            CutsceneAction action = actions[i];

            if (action == null) continue;

            bool isBlocking = action.WaitForCompletion;

            activeActionCount++;

            if (isBlocking)
            {
                blockingActionCount++;
            }

            Coroutine routine = StartCoroutine(ExecuteAction(action, isBlocking));

            runningActions.Add(routine);

            if (!action.RunWithNextAction)
            {
                yield return WaitForBlockingActions();
            }
        }

        yield return WaitForAllActions();

        if (context.HasFailed)
        {
            StopCutscene();
            yield break;
        }
    }

    private IEnumerator ExecuteAction(CutsceneAction action, bool isBlocking)
    {
        yield return action.Execute(context);

        activeActionCount--;

        if (isBlocking)
        {
            blockingActionCount--;
        }
    }

    private IEnumerator WaitForBlockingActions()
    {
        while (blockingActionCount > 0 && !context.HasFailed)
        {
            yield return null;
        }
    }

    private IEnumerator WaitForAllActions()
    {
        while (activeActionCount > 0 && !context.HasFailed)
        {
            yield return null;
        }
    }

    protected override void OnCutsceneEnded()
    {
        foreach (Coroutine routine in runningActions)
        {
            if (routine != null)
            {
                StopCoroutine(routine);
            }
        }

        runningActions.Clear();

        activeActionCount = 0;
        blockingActionCount = 0;

        context?.Cleanup();
        context = null;

        if (playerCutscene != null)
        {
            playerCutscene.StopAllActions();
        }
    }
}