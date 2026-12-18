using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class WaitAction : CutsceneAction
{
    [SerializeField, Min(0f)]
    private float duration = 1f;

    public override IEnumerator Execute(CutsceneContext context)
    {
        yield return new WaitForSeconds(duration);
    }
}