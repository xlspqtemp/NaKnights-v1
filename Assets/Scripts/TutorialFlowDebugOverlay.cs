using UnityEngine;

/// <summary>Routes the player-facing tutorial panel buttons to the flow manager.</summary>
public sealed class TutorialFlowDebugOverlay : MonoBehaviour
{
    [SerializeField] private TutorialFlowManager tutorialFlowManager;

    private void Awake()
    {
        if (tutorialFlowManager == null)
            tutorialFlowManager = GetComponent<TutorialFlowManager>();
    }

    /// <summary>Advances a message-only tutorial step.</summary>
    public void RequestNext()
    {
        tutorialFlowManager?.Next();
    }

    /// <summary>Restarts the current tutorial chapter.</summary>
    public void RequestBack()
    {
        tutorialFlowManager?.Back();
    }

    /// <summary>Skips the current chapter.</summary>
    public void RequestSkipChapter()
    {
        tutorialFlowManager?.SkipChapter();
    }

    /// <summary>Finishes the tutorial and loads the game scene.</summary>
    public void RequestSkipAll()
    {
        tutorialFlowManager?.SkipAll();
    }
}