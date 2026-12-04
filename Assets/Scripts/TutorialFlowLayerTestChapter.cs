using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Adds and starts a temporary chapter for testing layer-switch steps.</summary>
public sealed class TutorialFlowLayerTestChapter : MonoBehaviour
{
    private const string TargetLayerName = "Respiratory";

    private TutorialFlowManager tutorialFlowManager;

    private IEnumerator Start()
    {
        tutorialFlowManager = FindFirstObjectByType<TutorialFlowManager>();
        if (tutorialFlowManager == null)
        {
            Debug.LogWarning("TutorialFlowLayerTestChapter could not find TutorialFlowManager.", this);
            yield break;
        }

        yield return null;

        TutorialFlowChapter testChapter = new TutorialFlowChapter("Layer Test", new List<TutorialFlowStep>
        {
            new TutorialFlowMessageStep("Layer-switch test: press Next to begin."),
            new TutorialFlowSwitchLayerStep(
                "Open the layer selector, then choose the Respiratory layer.", TargetLayerName),
            new TutorialFlowMessageStep("Layer switch complete.")
        });

        int chapterIndex = tutorialFlowManager.AddChapter(testChapter);
        tutorialFlowManager.PlayFromChapter(chapterIndex);
    }
}
