using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Adds and starts a temporary chapter for testing training and deployment flow steps.</summary>
public sealed class TutorialFlowLayerTestChapter : MonoBehaviour
{
    private const string LymphaticLayerName = "Lymphatic";
    private const string CirculatoryLayerName = "Circulatory";

    private TutorialFlowManager tutorialFlowManager;
    private TutorialSpawnDebug tutorialSpawnDebug;
    private InfectionSpawner infectionSpawner;

    private IEnumerator Start()
    {
        tutorialFlowManager = FindFirstObjectByType<TutorialFlowManager>();
        if (tutorialFlowManager == null)
        {
            Debug.LogWarning("TutorialFlowLayerTestChapter could not find TutorialFlowManager.", this);
            yield break;
        }

        yield return null;

        tutorialSpawnDebug = FindFirstObjectByType<TutorialSpawnDebug>();
        infectionSpawner = FindFirstObjectByType<InfectionSpawner>();
        if (tutorialSpawnDebug == null || infectionSpawner == null)
        {
            Debug.LogWarning("TutorialFlowLayerTestChapter requires TutorialSpawnDebug and InfectionSpawner.", this);
            yield break;
        }

        TutorialFlowChapter testChapter = new TutorialFlowChapter("Training and Deploy Test", new List<TutorialFlowStep>
        {
            new TutorialFlowMessageStep("Training and deployment test: press Next to begin."),
            new TutorialFlowWaitStep(
                "Press F9 to spawn the test bacterial infection.",
                () => infectionSpawner.IsInfectionActive(tutorialSpawnDebug.LastSpawnedMarker)),
            new TutorialFlowFocusInfectionStep(
                "An infection appeared! The camera is focusing on its floating icon.",
                () => tutorialSpawnDebug.LastSpawnedMarker),
            new TutorialFlowSwitchLayerStep(
                "Open the layer selector, then choose the Lymphatic layer.", LymphaticLayerName),
            new TutorialFlowWaitForFastForwardStep(
                "Activate Fast Forward to speed up training.",
                new TutorialFlowTargetResolver(null, "FastForwardButton", 0, null)),
            new TutorialFlowWaitForTrainingStep(
                "Train a Macrophage or Neutrophil. Speed up time if you want; this step waits for training to finish."),
            new TutorialFlowSwitchLayerStep(
                "Open the layer selector, then choose the Circulatory layer.", CirculatoryLayerName),
            new TutorialFlowMessageStep(
                "Select the trained batch, then click the test infection icon to deploy it."),
            new TutorialFlowWaitForDeployStep(
                "Choose the test infection as the target. This step completes when deployment is accepted.",
                () => tutorialSpawnDebug.LastSpawnedMarker),
            new TutorialFlowMessageStep("Deployment accepted. Now clear all infection waves."),
            new TutorialFlowWaitForInfectionClearedStep(
                "Keep fighting until all waves are cleared and the infection marker is removed.",
                () => tutorialSpawnDebug.LastSpawnedMarker),
            new TutorialFlowMessageStep("The tutorial infection has been completely cleared.")
        });

        int chapterIndex = tutorialFlowManager.AddChapter(testChapter);
        tutorialFlowManager.PlayFromChapter(chapterIndex);
    }
}
