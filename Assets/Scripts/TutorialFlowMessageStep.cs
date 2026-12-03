using System;
using UnityEngine;

/// <summary>A tutorial message that waits for the player to request Next.</summary>
[Serializable]
public sealed class TutorialFlowMessageStep : TutorialFlowStep
{
    [SerializeField, TextArea(2, 5)] private string text;

    public string Text => text;

    /// <summary>Creates an empty message step for Unity serialization.</summary>
    public TutorialFlowMessageStep()
    {
        text = string.Empty;
    }

    /// <summary>Creates a message step with the provided text.</summary>

    public TutorialFlowMessageStep(string text)
    {
        this.text = text;
    }
}