using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Builds and starts the playable tutorial chapter flows in TutorialScene.</summary>
public sealed class TutorialFlowLayerTestChapter : MonoBehaviour
{
    private const string ChapterName = "Train and Deploy!";
    private const string LymphaticLayerName = "Lymphatic";
    private const string CirculatoryLayerName = "Circulatory";
    private const string RespiratoryLayerName = "Respiratory";
    private const string DigestiveLayerName = "Digestive";
    private const string RespiratoryBarrierPath = "/Layers/Respiratory";
    private const string DigestiveBarrierPath = "/Layers/Digestive";
    private const string CoughButtonName = "CoughButton";
    private const string VomitButtonName = "VomitButton";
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
        bool hasZoomedIn = false;
        bool hasZoomedOut = false;
        Vector3 previousMousePosition = Input.mousePosition;
        bool circulatorySwitchRequested = false;
        float nextSpawnAttemptTime = 0f;
        WoundRepairPoint tutorialWound = null;
        LungInfectionResponse tutorialLung = null;

        TutorialFlowChapter chapter = new TutorialFlowChapter(ChapterName, new List<TutorialFlowStep>
        {
            new TutorialFlowMessageStep(
                "Welcome, player! This is your first day of\n" +
                "training. Let's get you briefed on the basics.\n" +
                "In this tutorial, you'll learn to train, deploy,\n" +
                "and keep the body healthy.",
                TutorialFlowMessagePosition.Center),
            new TutorialFlowWaitStep(
                "Use the right mouse button to pan the camera, then scroll up to zoom in and down to zoom out.",
                () =>
                {
                    Vector3 currentMousePosition = Input.mousePosition;
                    if (Input.GetMouseButton(1) &&
                        Vector3.Distance(currentMousePosition, previousMousePosition) >= MousePanMovementThreshold)
                    {
                        hasPannedCamera = true;
                    }

                    float scrollDelta = Input.mouseScrollDelta.y;
                    if (scrollDelta > 0.01f)
                        hasZoomedIn = true;
                    else if (scrollDelta < -0.01f)
                        hasZoomedOut = true;

                    previousMousePosition = currentMousePosition;
                    return hasPannedCamera && hasZoomedIn && hasZoomedOut;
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

        TutorialFlowChapter barriersChapter = new TutorialFlowChapter("Maintaining Barriers!", new List<TutorialFlowStep>
        {
            new TutorialFlowMessageStep(
                "The body's barriers are taking damage! You can restore them before they reach zero. Let's practice maintaining both barriers."),
            new TutorialFlowWaitStep(
                "Setting both tutorial barriers to 50%...",
                () =>
                {
                    GameObject respiratoryRoot = GameObject.Find(RespiratoryBarrierPath);
                    GameObject digestiveRoot = GameObject.Find(DigestiveBarrierPath);
                    BarrierHealth respiratoryBarrier = respiratoryRoot != null
                        ? respiratoryRoot.GetComponent<BarrierHealth>()
                        : null;
                    BarrierHealth digestiveBarrier = digestiveRoot != null
                        ? digestiveRoot.GetComponent<BarrierHealth>()
                        : null;
                    if (respiratoryBarrier == null || digestiveBarrier == null)
                        return false;

                    GameplaySpeed.SetMode(0);
                    respiratoryBarrier.CurrentBarrier = 50f;
                    digestiveBarrier.CurrentBarrier = 50f;
                    return true;
                }),
            new TutorialFlowSwitchLayerStep(
                "Open the layer selector and choose Respiratory.", RespiratoryLayerName),
            new TutorialFlowClickStep(
                "The Respiratory barrier is at 50%. Click Cough once to restore it.",
                new TutorialFlowTargetResolver(null, CoughButtonName, 0, null)),
            new TutorialFlowSwitchLayerStep(
                "Now open the layer selector and choose Digestive.", DigestiveLayerName),
            new TutorialFlowWaitStep(
                "The Digestive barrier is at 50%. Click and hold Vomit, or hold Space, until the barrier rises.",
                () =>
                {
                    GameObject digestiveRoot = GameObject.Find(DigestiveBarrierPath);
                    BarrierHealth digestiveBarrier = digestiveRoot != null
                        ? digestiveRoot.GetComponent<BarrierHealth>()
                        : null;
                    return digestiveBarrier != null && digestiveBarrier.CurrentBarrier > 50.05f;
                },
                new TutorialFlowTargetResolver(null, VomitButtonName, 0, null)),
            new TutorialFlowMessageStep(
                "Congratulations! You have learned the basics of maintaining the body's barriers.")
        });

        TutorialFlowChapter qteChapter = new TutorialFlowChapter("Fixing QTEs!", new List<TutorialFlowStep>
        {
            new TutorialFlowMessageStep(
                "You'll learn how to respond to wound and lung infections, then unlock two useful perks.",
                TutorialFlowMessagePosition.Bottom),
            new TutorialFlowWaitStep(
                "A wound QTE is being forced so you can practice responding to a breach.",
                () =>
                {
                    tutorialWound = WoundRepairPoint.ForceTutorialQte();
                    return tutorialWound != null && tutorialWound.IsBreached;
                }),
            new TutorialFlowWaitStep(
                "The breach alert offers FOCUS or SKIP. Choose FOCUS to center the camera on the wound.",
                () =>
                {
                    if (tutorialWound == null || !tutorialWound.IsBreached)
                        return false;

                    if (WoundBreachQtePopupUI.WasFocusedFor(tutorialWound))
                        return true;

                    if (!WoundBreachQtePopupUI.IsVisibleFor(tutorialWound))
                        WoundBreachQtePopupUI.ShowFor(tutorialWound);

                    return false;
                },
                () => WoundBreachQtePopupUI.GetFocusButtonFor(tutorialWound)),
            new TutorialFlowWaitStep(
                "Now repair the wound. Click its Repair button to begin.",
                () => tutorialWound != null && tutorialWound.IsRepairing,
                () => tutorialWound != null ? tutorialWound.RepairButtonObject : null),
            new TutorialFlowWaitForFastForwardStep(
                "Wound repair takes time. Use Fast Forward to make the repair finish sooner.",
                new TutorialFlowTargetResolver(null, FastForwardButtonName, 0, null),
                resetSpeedBeforeWaiting: true),
            new TutorialFlowWaitStep(
                "Your wound is being repaired. The step will continue when the repair is complete.",
                () =>
                {
                    if (tutorialWound == null || tutorialWound.IsBreached)
                        return false;

                    GameplaySpeed.SetMode(0);
                    return true;
                }),
            new TutorialFlowMessageStep(
                "You've unlocked the Shield Perk! A successful wound repair activates it for 15 seconds. " +
                "While active, it protects the Wellness bar from pathogen damage."),
            new TutorialFlowSwitchLayerStep(
                "Open the layer selector and switch to Respiratory.", RespiratoryLayerName),
            new TutorialFlowWaitStep(
                "A lung infection QTE is being forced. Watch for the infected lung's Repair prompt.",
                () =>
                {
                    if (tutorialLung == null)
                        tutorialLung = FindFirstObjectByType<LungInfectionResponse>();
                    if (tutorialLung == null)
                        return false;

                    if (!tutorialLung.ForceTutorialInfiltrationQte())
                        return false;

                    return true;
                }),
            new TutorialFlowWaitStep(
                "The lung is infected. Click Repair to send immune cells and clear the contamination.",
                () => tutorialLung != null && tutorialLung.IsResponseInProgress,
                () => tutorialLung != null ? tutorialLung.RepairButtonObject : null),
            new TutorialFlowWaitStep(
                "Your immune cells are responding to the infection.",
                () => tutorialLung != null && tutorialLung.InfiltrationCount == 0 &&
                      !tutorialLung.IsResponseInProgress),
            new TutorialFlowMessageStep(
                "The Oxygen Boost Perk is now active! For 15 seconds, your immune units move twice as fast."),
            new TutorialFlowMessageStep(
                "Congratulations! You've completed the basics of fixing QTEs.")
        });

        TutorialFlowChapter realTrainingChapter = new TutorialFlowChapter("The real training!", new List<TutorialFlowStep>
        {
            new TutorialFlowMessageStep(
                "Chapter 4: The Real Training!\n\n" +
                "Random events can appear without warning. Some can trigger QTEs; in a real run, unresolved threats can cost Wellness, so watch for alerts and respond quickly."),
            new TutorialFlowSwitchLayerStep(
                "Open the layer selector, then follow the arrow to choose Digestive.", DigestiveLayerName),
            new TutorialFlowRandomEventSequenceStep(
                "Watch each random event alert as it appears. Events can trigger QTEs, and unresolved threats may cost Wellness. Click Next after all three alerts have appeared."),
            new TutorialFlowMessageStep(
                "You have completed the tutorial!\n\nCongratulations, rookie!",
                TutorialFlowMessagePosition.Center)
        });

        int chapterIndex = tutorialFlowManager.AddChapter(chapter);
        tutorialFlowManager.AddChapter(barriersChapter);
        tutorialFlowManager.AddChapter(qteChapter);
        tutorialFlowManager.AddChapter(realTrainingChapter);
        tutorialFlowManager.PlayFromChapter(chapterIndex);
    }


    [Serializable]
    private sealed class TutorialFlowRandomEventSequenceStep : TutorialFlowStep, ITutorialFlowTickableStep
    {
        private const int TutorialEventCount = 3;
        private const float EventSpacingDuration = 3f;
        private static readonly RandomEventId[] TutorialEventIds =
        {
            RandomEventId.JunkFoodBinge,
            RandomEventId.ContaminatedWater,
            RandomEventId.AccidentallyAteSpoiledFood
        };

        [SerializeField, TextArea(2, 5)] private string messageText;
        [NonSerialized] private TutorialFlowRuntime tutorialFlowRuntime;
        [NonSerialized] private TutorialFlowStepMessageOverlay messageOverlay;
        [NonSerialized] private TutorialPointer tutorialPointer;
        private int triggeredEventCount;
        private float nextEventTriggerTime;
        private RectTransform pointedEventIcon;
        private RandomEventId[] eventSequence;

        /// <summary>Gets whether all tutorial events have appeared and Next can be used.</summary>
        public override bool CanAdvanceWithNext => triggeredEventCount >= TutorialEventCount;

        public TutorialFlowRandomEventSequenceStep(string messageText)
        {
            this.messageText = messageText;
        }

        public TutorialFlowRandomEventSequenceStep()
        {
            messageText = string.Empty;
        }

        protected override void OnEnter()
        {
            triggeredEventCount = 0;
            nextEventTriggerTime = 0f;
            pointedEventIcon = null;
            eventSequence = (RandomEventId[])TutorialEventIds.Clone();
            for (int index = eventSequence.Length - 1; index > 0; index--)
            {
                int swapIndex = UnityEngine.Random.Range(0, index + 1);
                RandomEventId eventId = eventSequence[index];
                eventSequence[index] = eventSequence[swapIndex];
                eventSequence[swapIndex] = eventId;
            }

            tutorialPointer = UnityEngine.Object.FindFirstObjectByType<TutorialPointer>();
            tutorialPointer?.Hide();
            tutorialFlowRuntime = UnityEngine.Object.FindFirstObjectByType<TutorialFlowRuntime>();
            tutorialFlowRuntime?.Register(this);
            messageOverlay = UnityEngine.Object.FindFirstObjectByType<TutorialFlowStepMessageOverlay>();
            messageOverlay?.ShowMessage(messageText);
            TryTriggerNextTutorialEvent();
        }

        public void TickFlowStep()
        {
            if (triggeredEventCount > 0)
                PointAtLatestEventIcon();

            if (CanAdvanceWithNext || Time.unscaledTime < nextEventTriggerTime)
                return;

            TryTriggerNextTutorialEvent();
        }

        protected override void OnExit()
        {
            tutorialFlowRuntime?.Unregister(this);
            tutorialPointer?.Hide();
            messageOverlay?.ClearMessage();
            tutorialFlowRuntime = null;
            tutorialPointer = null;
            messageOverlay = null;
            pointedEventIcon = null;
        }

        private void TryTriggerNextTutorialEvent()
        {
            RandomEventSystem randomEventSystem = RandomEventSystem.Instance;
            if (randomEventSystem == null)
                randomEventSystem = UnityEngine.Object.FindFirstObjectByType<RandomEventSystem>();
            if (randomEventSystem == null || !randomEventSystem.TryForceTriggerTutorialEvent(eventSequence[triggeredEventCount]))
                return;

            triggeredEventCount++;
            PointAtLatestEventIcon();

            if (!CanAdvanceWithNext)
                nextEventTriggerTime = Time.unscaledTime + EventSpacingDuration;
        }

        private void PointAtLatestEventIcon()
        {
            RandomEventIconHistoryUI eventHistory = UnityEngine.Object.FindFirstObjectByType<RandomEventIconHistoryUI>();
            RectTransform eventIconTransform = eventHistory != null ? eventHistory.LatestEventIconTransform : null;
            if (eventIconTransform == pointedEventIcon)
                return;

            pointedEventIcon = eventIconTransform;
            if (pointedEventIcon != null && tutorialPointer != null)
                tutorialPointer.PointAt(pointedEventIcon);
            else
                tutorialPointer?.Hide();
        }
    }

}
