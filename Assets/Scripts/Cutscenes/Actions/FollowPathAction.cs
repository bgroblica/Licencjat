using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class FollowPathAction : CutsceneAction
{
    [SerializeField, Min(0.1f)]
    private float speed = 8f;

    public override IEnumerator Execute(CutsceneContext context)
    {
        if (context.CalculatedPath == null)
        {
            Debug.LogError("No calculated path!");
            context.Fail();
            yield break;
        }

        yield return context.Player.FollowPath(context.CalculatedPath, speed);

        if (!context.Player.ReachedDestination)
        {
            Debug.LogError("Failed to follow path!");
            context.Fail();
        }
    }
}