using System;
using UnityEngine;

/// <summary>A tutorial message that waits for the player to request Next.</summary>
[Serializable]
public sealed class TutorialFlowMessageStep : TutorialFlowStep
{
    [SerializeField, TextArea(2, 8)] private string text;
    [NonSerialized] private TutorialFlowStepMessageOverlay messageOverlay;

    /// <summary>Gets the message text displayed for this step.</summary>
    public string Text => text;

    /// <summary>Creates an empty message step for Unity serialization.</summary>
    public TutorialFlowMessageStep()
    {
        text = string.Empty;
    }

    /// <summary>Creates a message step with the provided text.</summary>

    public TutorialFlowMessageStep(string text, TutorialFlowMessagePosition messagePosition = TutorialFlowMessagePosition.Top)
    {
        this.text = text;
        MessagePosition = messagePosition;
    }

    protected override void OnEnter()
    {
        messageOverlay = UnityEngine.Object.FindFirstObjectByType<TutorialFlowStepMessageOverlay>();
        messageOverlay?.ShowMessage(text);
    }

    protected override void OnExit()
    {
        messageOverlay?.ClearMessage();
        messageOverlay = null;
    }
}