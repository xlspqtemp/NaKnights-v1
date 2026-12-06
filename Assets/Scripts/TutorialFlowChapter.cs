using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Contains an ordered collection of tutorial flow steps.</summary>
[Serializable]
public sealed class TutorialFlowChapter
{
    [SerializeField] private string chapterName;
    [SerializeReference] private List<TutorialFlowStep> steps = new List<TutorialFlowStep>();
    [NonSerialized] private Action restartRuntimeState;

    public string Name => chapterName;
    public IReadOnlyList<TutorialFlowStep> Steps => steps;

    /// <summary>Creates an empty chapter for Unity serialization.</summary>
    public TutorialFlowChapter()
    {
        chapterName = string.Empty;
        steps = new List<TutorialFlowStep>();
    }

    /// <summary>Creates a named chapter with its ordered steps and an optional runtime-state reset callback.</summary>
    public TutorialFlowChapter(string chapterName, List<TutorialFlowStep> steps, Action restartRuntimeState = null)
    {
        this.chapterName = chapterName;
        this.steps = steps ?? new List<TutorialFlowStep>();
        this.restartRuntimeState = restartRuntimeState;
    }

    internal void ResetRuntimeStateForRestart()
    {
        restartRuntimeState?.Invoke();
    }
}