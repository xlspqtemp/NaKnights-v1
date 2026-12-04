using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Builds and starts the playable Chapter 1 tutorial flow in TutorialScene.</summary>
public sealed class TutorialFlowLayerTestChapter : MonoBehaviour
{
    private const string ChapterName = "Train and Deploy!";
    private const string LymphaticLayerName = "Lymphatic";
    private const string CirculatoryLayerName = "Circulatory";
    private const string FastForwardButtonName = "FastForwardButton";
    private const string InfectionProfileName = "Staph";
    private const string InfectionIntelCloseButtonName = "Infection Intel Close Button";
    private const float MousePanMovementThreshold = 1.5f;
    private const float SpawnRetryInterval = 2f;

    private TutorialFlowManager tutorialFlowManager;
    private InfectionSpawner infectionSpawner;
    private InfectionSpawner.InfectionMarker tutorialMarker;
    private string selectedTrainingUnitType;

    private IEnumerator Start()
    {
        tutorialFlowManager = FindFirstObjectByType<TutorialFlowManager>();
        if (tutorialFlowManager == null)
        {
            Debug.LogWarning("TutorialFlowLayerTestChapter could not find TutorialFlowManager.", this);
            yield break;
        }

        yield return null;

        infectionSpawner = FindFirstObjectByType<InfectionSpawner>();
        if (infectionSpawner == null)
        {
            Debug.LogWarning("TutorialFlowLayerTestChapter could not find InfectionSpawner.", this);
            yield break;
        }

        bool hasPannedCamera = false;
        bool hasZoomedCamera = false;
        Vector3 previousMousePosition = Input.mousePosition;
        bool circulatorySwitchRequested = false;
        float nextSpawnAttemptTime = 0f;

        TutorialFlowChapter chapter = new TutorialFlowChapter(ChapterName, new List<TutorialFlowStep>
        {
            new TutorialFlowMessageStep(
                "Welcome player! This is your first day of training!\n\n" +
                "Lets get you briefed with the basics shall we??\n\n" +
                "In this tutorial, you will learn how to train, deploy\n" +
                "and keep the body healthy!\n\n" +
                "Lets get started!",
                TutorialFlowMessagePosition.Center),
            new TutorialFlowWaitStep(
                "Use the right mouse button to pan the camera, then scroll to zoom in and out.",
                () =>
                {
                    Vector3 currentMousePosition = Input.mousePosition;
                    if (Input.GetMouseButton(1) &&
                        Vector3.Distance(currentMousePosition, previousMousePosition) >= MousePanMovementThreshold)
                    {
                        hasPannedCamera = true;
                    }

                    if (Mathf.Abs(Input.mouseScrollDelta.y) > 0.01f)
                        hasZoomedCamera = true;

                    previousMousePosition = currentMousePosition;
                    return hasPannedCamera && hasZoomedCamera;
                }),
            new TutorialFlowWaitStep(
                "Switching to Circulatory and spawning a bacterial infection...",
                () =>
                {
                    CameraScript cameraScript = FindFirstObjectByType<CameraScript>();
                    if (cameraScript == null)
                        return false;

                    if (!circulatorySwitchRequested)
                    {
                        circulatorySwitchRequested = true;
                        cameraScript.SelectLayer(2);
                    }

                    if (cameraScript.SelectedLayer != 2)
                        return false;

                    if (tutorialMarker != null && infectionSpawner.IsInfectionActive(tutorialMarker))
                        return true;

                    if (Time.unscaledTime < nextSpawnAttemptTime)
                        return false;

                    nextSpawnAttemptTime = Time.unscaledTime + SpawnRetryInterval;
                    tutorialMarker = infectionSpawner.SpawnTutorialBacterialInfection(InfectionProfileName);
                    return tutorialMarker != null && infectionSpawner.IsInfectionActive(tutorialMarker);
                }),
            new TutorialFlowFocusInfectionStep(
                "A bacterial infection has spawned! The camera will focus on it now.",
                () => tutorialMarker),
            new TutorialFlowWaitForInfectionClickStep(
                "Click the infection icon to inspect the pathogen.",
                () => tutorialMarker,
                waitForIntelOpened: true),
            new TutorialFlowClickStep(
                "Close the infection details, then use the layer selector to choose Lymphatic.",
                new TutorialFlowTargetResolver(null, InfectionIntelCloseButtonName, 0, null)),
            new TutorialFlowSwitchLayerStep(
                "Open the layer selector and select Lymphatic.", LymphaticLayerName),
            new TutorialFlowClickTrainingUnitStep(
                "Click either the Neutrophil or Macrophage icon to train a unit.",
                unitType => selectedTrainingUnitType = unitType),
            new TutorialFlowWaitForFastForwardStep(
                "Training has started. Use Fast Forward to speed it up.",
                new TutorialFlowTargetResolver(null, FastForwardButtonName, 0, null),
                resetSpeedBeforeWaiting: true),
            new TutorialFlowWaitForTrainingStep(
                "Your unit is training. This step will continue when the batch is ready."),
            new TutorialFlowSwitchLayerStep(
                "Training is complete. Open the layer selector and choose Circulatory.", CirculatoryLayerName),
            new TutorialFlowFocusInfectionStep(
                "Return to the infection. Your trained unit is ready to deploy.",
                () => tutorialMarker),
            new TutorialFlowClickTrainedBatchStep(
                "Click your newly trained unit in the squad bar.",
                () => selectedTrainingUnitType),
            new TutorialFlowWaitForInfectionClickStep(
                "Now click the bacterial infection icon to send your squad there.",
                () => tutorialMarker),
            new TutorialFlowWaitForDeployStep(
                "Your squad is deploying to the infection.",
                () => tutorialMarker),
            new TutorialFlowWaitForFastForwardStep(
                "Use Fast Forward to speed up your squad's travel and the fight.",
                new TutorialFlowTargetResolver(null, FastForwardButtonName, 0, null),
                resetSpeedBeforeWaiting: true),
            new TutorialFlowWaitForInfectionClearedStep(
                "Keep fighting until every wave is cleared and the infection is removed.",
                () => tutorialMarker),
            new TutorialFlowMessageStep(
                "Congratulations! You have learned the basics of training and deployment.",
                TutorialFlowMessagePosition.Bottom)
        });

        int chapterIndex = tutorialFlowManager.AddChapter(chapter);
        tutorialFlowManager.PlayFromChapter(chapterIndex);
    }
}
