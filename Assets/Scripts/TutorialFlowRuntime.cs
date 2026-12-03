using System.Collections.Generic;
using UnityEngine;

/// <summary>Ticks active TutorialFlow steps that need per-frame condition or target checks.</summary>
public sealed class TutorialFlowRuntime : MonoBehaviour
{
    private readonly List<ITutorialFlowTickableStep> activeSteps = new List<ITutorialFlowTickableStep>();

    /// <summary>Registers a step for per-frame ticking.</summary>
    public void Register(ITutorialFlowTickableStep step)
    {
        if (step != null && !activeSteps.Contains(step))
            activeSteps.Add(step);
    }

    /// <summary>Unregisters a step from per-frame ticking.</summary>
    public void Unregister(ITutorialFlowTickableStep step)
    {
        if (step != null)
            activeSteps.Remove(step);
    }

    private void Update()
    {
        ITutorialFlowTickableStep[] stepSnapshot = activeSteps.ToArray();
        for (int index = 0; index < stepSnapshot.Length; index++)
        {
            ITutorialFlowTickableStep step = stepSnapshot[index];
            if (activeSteps.Contains(step))
                step.TickFlowStep();
        }
    }
}

/// <summary>Implemented by active steps that need to inspect runtime state each frame.</summary>
public interface ITutorialFlowTickableStep
{
    void TickFlowStep();
}