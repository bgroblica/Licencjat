using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[Serializable]
public class CalculatePathAction : CutsceneAction
{
    [SerializeField] private Transform destination;

    public override IEnumerator Execute(
        CutsceneContext context)
    {
        context.CalculatedPath = null;

        if (destination == null)
        {
            Debug.LogError("No path destination assigned!");
            context.Fail();
            yield break;
        }

        if (!context.Player.TryCalculatePath(
            destination.position, out NavMeshPath path))
        {
            Debug.LogError("Path calculation failed!");
            context.Fail();
            yield break;
        }

        context.CalculatedPath = path;


        Vector3[] corners = path.corners;

        for (int i = 0; i < corners.Length - 1; i++)
        {
            Debug.DrawLine(corners[i], corners[i + 1], Color.green, 20f);
        }

        yield break;
    }
}