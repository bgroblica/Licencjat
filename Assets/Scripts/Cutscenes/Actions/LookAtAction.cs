using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class LookAtAction : CutsceneAction
{
    [SerializeField] private Transform target;

    [SerializeField, Min(0f)]
    private float duration = 1f;

    public override IEnumerator Execute(CutsceneContext context)
    {
        if (target == null)
        {
            Debug.LogError("LookAtAction has no target!");
            context.Fail();
            yield break;
        }

        yield return context.Player.LookAt(target.position, duration);
    }
}