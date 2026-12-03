using System;
using UnityEngine;

/// <summary>Represents one step in a tutorial flow chapter.</summary>
[Serializable]
public abstract class TutorialFlowStep
{
    public bool IsComplete { get; private set; }

    public event Action<TutorialFlowStep> OnCompleted;

    /// <summary>Enters the step and resets its completion state.</summary>
    public void Enter()
    {
        IsComplete = false;
        OnEnter();
    }

    /// <summary>Exits the step.</summary>
    public void Exit()
    {
        OnExit();
    }

    /// <summary>Marks the step complete and notifies its flow manager.</summary>
    public void Complete()
    {
        if (IsComplete)
            return;

        IsComplete = true;
        OnCompleted?.Invoke(this);
    }

    protected virtual void OnEnter() { }

    protected virtual void OnExit() { }
}