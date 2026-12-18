using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class FacePathAction : CutsceneAction
{
    [SerializeField, Min(0f)]
    private float duration = 1f;

    public override IEnumerator Execute(CutsceneContext context)
    {
        if (context.CalculatedPath == null)
        {
            Debug.LogError("No calculated path!");
            context.Fail();
            yield break;
        }

        foreach (Vector3 corner in context.CalculatedPath.corners)
        {
            Vector3 direction = corner - context.Player.transform.position;

            direction.y = 0f;

            if (direction.sqrMagnitude <= 0.01f)
                continue;

            yield return context.Player.FaceDirection(direction, duration);

            yield break;
        }
    }
}