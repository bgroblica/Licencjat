using System;
using System.Collections;
using UnityEngine;

[Serializable]
public abstract class CutsceneAction
{
    [SerializeField] private bool runWithNextAction;
    [SerializeField] private bool waitForCompletion = true;

    public bool RunWithNextAction => runWithNextAction;
    public bool WaitForCompletion => !runWithNextAction || waitForCompletion;

    public abstract IEnumerator Execute(CutsceneContext context);
}