using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Adds and starts a temporary chapter for testing flow click and wait steps.</summary>
public sealed class TutorialFlowTestChapter : MonoBehaviour
{
    private const string NeutrophilTargetName = "UnitIcon_1";
    private const string NeutrophilChildName = "UnitIcon";
    private const string FastForwardTargetName = "FastForwardButton";

    private TutorialFlowManager tutorialFlowManager;

    private IEnumerator Start()
    {
        tutorialFlowManager = FindFirstObjectByType<TutorialFlowManager>();
        if (tutorialFlowManager == null)
        {
            Debug.LogWarning("TutorialFlowTestChapter could not find TutorialFlowManager.", this);
            yield break;
        }

        yield return null;

        TutorialFlowChapter testChapter = new TutorialFlowChapter("Test", new List<TutorialFlowStep>
        {
            new TutorialFlowMessageStep("Test start"),
            new TutorialFlowClickStep("Click the Neutrophil icon", new TutorialFlowTargetResolver(
                null, NeutrophilTargetName, 0, NeutrophilChildName), blinkTarget: true),
            new TutorialFlowClickStep("Click the Fast Forward button", new TutorialFlowTargetResolver(
                null, FastForwardTargetName, 0, null)),
            new TutorialFlowWaitStep("Press Space to continue", () => Input.GetKeyDown(KeyCode.Space)),
            new TutorialFlowMessageStep("Test done")
        });

        int chapterIndex = tutorialFlowManager.AddChapter(testChapter);
        tutorialFlowManager.PlayFromChapter(chapterIndex);
    }
}