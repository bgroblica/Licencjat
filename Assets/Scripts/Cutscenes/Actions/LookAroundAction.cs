using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class LookAroundAction : CutsceneAction
{
    [SerializeField] private float yawOffset;

    [SerializeField, Range(-90f, 90f)]
    private float targetPitch;

    [SerializeField, Min(0f)]
    private float duration = 1f;

    public override IEnumerator Execute(CutsceneContext context)
    {
        yield return context.Player.LookAround(yawOffset, targetPitch, duration);
    }
}