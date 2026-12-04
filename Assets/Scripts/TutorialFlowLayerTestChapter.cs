using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Adds and starts a temporary chapter for testing training-completion steps.</summary>
public sealed class TutorialFlowLayerTestChapter : MonoBehaviour
{
    private const string TargetLayerName = "Lymphatic";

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

        TutorialFlowChapter testChapter = new TutorialFlowChapter("Training Test", new List<TutorialFlowStep>
        {
            new TutorialFlowMessageStep("Training test: press Next to begin."),
            new TutorialFlowSwitchLayerStep(
                "Open the layer selector, then choose the Lymphatic layer.", TargetLayerName),
            new TutorialFlowWaitForTrainingStep(
                "Train a Macrophage or Neutrophil. Speed up time if you want; this step waits for training to finish."),
            new TutorialFlowMessageStep("Training complete.")
        });

        int chapterIndex = tutorialFlowManager.AddChapter(testChapter);
        tutorialFlowManager.PlayFromChapter(chapterIndex);
    }
}
