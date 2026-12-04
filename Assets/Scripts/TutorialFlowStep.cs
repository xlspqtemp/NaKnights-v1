using System;
using UnityEngine;

/// <summary>Controls the screen position of a tutorial step's message.</summary>
public enum TutorialFlowMessagePosition
{
    Top,
    Bottom,
    Center
}

/// <summary>Represents one step in a tutorial flow chapter.</summary>
[Serializable]
public abstract class TutorialFlowStep
{
    [SerializeField] private TutorialFlowMessagePosition messagePosition = TutorialFlowMessagePosition.Top;

    /// <summary>Gets or sets where this step's message is displayed.</summary>
    public TutorialFlowMessagePosition MessagePosition
    {
        get => messagePosition;
        set => messagePosition = value;
    }

    public bool IsComplete { get; private set; }

    /// <summary>Gets whether this step should expose the Next button.</summary>
    public virtual bool CanAdvanceWithNext => false;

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