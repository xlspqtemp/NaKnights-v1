using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Contains an ordered collection of tutorial flow steps.</summary>
[Serializable]
public sealed class TutorialFlowChapter
{
    [SerializeField] private string chapterName;
    [SerializeReference] private List<TutorialFlowStep> steps = new List<TutorialFlowStep>();

    public string Name => chapterName;
    public IReadOnlyList<TutorialFlowStep> Steps => steps;

    /// <summary>Creates an empty chapter for Unity serialization.</summary>
    public TutorialFlowChapter()
    {
        chapterName = string.Empty;
        steps = new List<TutorialFlowStep>();
    }

    /// <summary>Creates a named chapter with its ordered steps.</summary>

    public TutorialFlowChapter(string chapterName, List<TutorialFlowStep> steps)
    {
        this.chapterName = chapterName;
        this.steps = steps ?? new List<TutorialFlowStep>();
    }
}