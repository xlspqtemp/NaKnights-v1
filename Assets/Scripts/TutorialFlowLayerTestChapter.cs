using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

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
    private const string DesktopNavigationInstruction =
        "Use the right mouse button to pan the camera, then scroll up to zoom in and down to zoom out.";
    private const string MobileNavigationInstruction =
        "Swipe with one finger to pan the camera. Pinch out to zoom in and pinch in to zoom out.";
    private const float MousePanMovementThreshold = 1.5f;
    private const float TouchPanMovementThreshold = 24f;
    private const float TouchPinchMovementThreshold = 20f;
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

        TutorialFlowLayerChapterRuntimeState chapterRuntimeState =
            new TutorialFlowLayerChapterRuntimeState(Input.mousePosition);
        Action resetChapterRuntimeState = () =>
        {
            chapterRuntimeState.Reset(Input.mousePosition);
            tutorialMarker = FindActiveTutorialMarker();
        };
        WoundRepairPoint tutorialWound = null;
        LungInfectionResponse tutorialLung = null;
        Func<InfectionSpawner.InfectionMarker> getTutorialMarkerForClick = () =>
        {
            CameraScript cameraScript = FindFirstObjectByType<CameraScript>();
            if (cameraScript == null)
                return null;

            if (!chapterRuntimeState.CirculatorySwitchRequested)
            {
                chapterRuntimeState.CirculatorySwitchRequested = true;
                cameraScript.SelectLayer(2);
            }

            if (cameraScript.SelectedLayer != 2)
                return null;

            if (tutorialMarker == null || !infectionSpawner.IsInfectionActive(tutorialMarker))
            {
                if (Time.unscaledTime < chapterRuntimeState.NextSpawnAttemptTime)
                    return null;

                chapterRuntimeState.NextSpawnAttemptTime = Time.unscaledTime + SpawnRetryInterval;
                tutorialMarker = infectionSpawner.SpawnTutorialBacterialInfection(InfectionProfileName);
                if (tutorialMarker == null || !infectionSpawner.IsInfectionActive(tutorialMarker))
                    return null;
            }

            if (!chapterRuntimeState.TutorialInfectionFocusRequested)
            {
                cameraScript.FocusOnWorldPosition(tutorialMarker.worldPosition);
                chapterRuntimeState.TutorialInfectionFocusRequested = true;
            }

            return tutorialMarker;
        };

        bool useTouchNavigation = Application.isMobilePlatform;
        string navigationInstruction = useTouchNavigation
            ? MobileNavigationInstruction
            : DesktopNavigationInstruction;
        Func<bool> navigationCondition = useTouchNavigation
            ? () => HasCompletedTouchNavigation(chapterRuntimeState)
            : () => HasCompletedDesktopNavigation(chapterRuntimeState);

        TutorialFlowChapter chapter = new TutorialFlowChapter(ChapterName, new List<TutorialFlowStep>
        {
            new TutorialFlowMessageStep(
                "Welcome, player! This is your first day of\n" +
                "training. Let's get you briefed on the basics.\n" +
                "In this tutorial, you'll learn to train, deploy,\n" +
                "and keep the body healthy.",
                TutorialFlowMessagePosition.Center),
            new TutorialFlowWaitStep(navigationInstruction, navigationCondition),
            new TutorialFlowWaitForInfectionClickStep(
                "Click the infection icon to inspect the pathogen.",
                getTutorialMarkerForClick,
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
        }, resetChapterRuntimeState);

        TutorialFlowChapter barriersChapter = new TutorialFlowChapter("Maintaining Barriers!", new List<TutorialFlowStep>
        {
            new TutorialFlowMessageStep(
                "The body's barriers are taking damage! You can restore them before they reach zero. Let's practice maintaining both barriers."),
            new TutorialFlowSwitchLayerStep(
                "Open the layer selector and choose Respiratory.", RespiratoryLayerName,
                onEnterCondition: PrepareTutorialBarrierSetup),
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
                "The breach alert offers FOCUS or SKIP. Choose FOCUS to center the camera on the wound.",
                () =>
                {
                    if (tutorialWound == null || !tutorialWound.IsBreached)
                        tutorialWound = WoundRepairPoint.ForceTutorialQte();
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
                "The lung is infected. Click Repair to send immune cells and clear the contamination.",
                () =>
                {
                    if (tutorialLung == null)
                        tutorialLung = FindFirstObjectByType<LungInfectionResponse>();
                    return tutorialLung != null && tutorialLung.ForceTutorialInfiltrationQte() &&
                           tutorialLung.IsResponseInProgress;
                },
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

    private InfectionSpawner.InfectionMarker FindActiveTutorialMarker()
    {
        if (infectionSpawner == null)
            return null;

        IReadOnlyList<InfectionSpawner.InfectionMarker> activeMarkers = infectionSpawner.ActiveInfections;
        for (int index = 0; index < activeMarkers.Count; index++)
        {
            InfectionSpawner.InfectionMarker marker = activeMarkers[index];
            if (marker == null || !marker.isTutorialMarker || !infectionSpawner.IsInfectionActive(marker) ||
                marker.infection == null || marker.infection.pathogenType != InfectionPathogenType.Bacterial)
            {
                continue;
            }

            string profileName = string.IsNullOrWhiteSpace(marker.infection.pathogenDatabaseName)
                ? marker.infection.displayName
                : marker.infection.pathogenDatabaseName;
            bool isMatchingTutorialProfile =
                string.Equals(profileName, InfectionProfileName, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(marker.infection.displayName, InfectionProfileName, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(profileName, "Strep", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(marker.infection.displayName, "Strep", StringComparison.OrdinalIgnoreCase);
            if (isMatchingTutorialProfile)
                return marker;
        }

        return null;
    }

    private static bool HasCompletedDesktopNavigation(TutorialFlowLayerChapterRuntimeState state)
    {
        Vector3 currentMousePosition = Input.mousePosition;
        if (Input.GetMouseButton(1) &&
            Vector3.Distance(currentMousePosition, state.PreviousMousePosition) >= MousePanMovementThreshold)
        {
            state.HasPannedCamera = true;
        }

        float scrollDelta = Input.mouseScrollDelta.y;
        if (scrollDelta > 0.01f)
            state.HasZoomedIn = true;
        else if (scrollDelta < -0.01f)
            state.HasZoomedOut = true;

        state.PreviousMousePosition = currentMousePosition;
        return HasCompletedAllNavigationInputs(state);
    }

    private static bool HasCompletedTouchNavigation(TutorialFlowLayerChapterRuntimeState state)
    {
        UpdateTouchPanProgress(state);
        UpdateTouchPinchProgress(state);
        return HasCompletedAllNavigationInputs(state);
    }

    private static void UpdateTouchPanProgress(TutorialFlowLayerChapterRuntimeState state)
    {
        if (Input.touchCount != 1)
        {
            state.TouchPanFingerId = -1;
            state.TouchPanStartedOverWorld = false;
            return;
        }

        Touch touch = Input.GetTouch(0);
        if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
        {
            state.TouchPanFingerId = -1;
            state.TouchPanStartedOverWorld = false;
            return;
        }

        if (touch.phase == TouchPhase.Began || state.TouchPanFingerId != touch.fingerId)
        {
            state.TouchPanFingerId = touch.fingerId;
            state.TouchPanStartedOverWorld = !IsTouchOverUi(touch);
            state.TouchPanStartPosition = touch.position;
        }

        if (state.TouchPanStartedOverWorld && touch.phase == TouchPhase.Moved &&
            Vector2.Distance(state.TouchPanStartPosition, touch.position) >= TouchPanMovementThreshold)
        {
            state.HasPannedCamera = true;
        }
    }

    private static void UpdateTouchPinchProgress(TutorialFlowLayerChapterRuntimeState state)
    {
        if (Input.touchCount < 2)
        {
            state.IsTouchPinching = false;
            state.TouchPinchStartedOverWorld = false;
            state.AccumulatedPinchDistanceDelta = 0f;
            return;
        }

        Touch firstTouch = Input.GetTouch(0);
        Touch secondTouch = Input.GetTouch(1);
        if (firstTouch.phase == TouchPhase.Ended || firstTouch.phase == TouchPhase.Canceled ||
            secondTouch.phase == TouchPhase.Ended || secondTouch.phase == TouchPhase.Canceled)
        {
            state.IsTouchPinching = false;
            state.TouchPinchStartedOverWorld = false;
            state.AccumulatedPinchDistanceDelta = 0f;
            return;
        }

        float pinchDistance = Vector2.Distance(firstTouch.position, secondTouch.position);
        bool pinchStartedThisFrame = !state.IsTouchPinching ||
            firstTouch.phase == TouchPhase.Began || secondTouch.phase == TouchPhase.Began;
        if (pinchStartedThisFrame)
        {
            state.IsTouchPinching = true;
            state.PreviousPinchDistance = pinchDistance;
            state.AccumulatedPinchDistanceDelta = 0f;
            state.TouchPinchStartedOverWorld = !IsTouchOverUi(firstTouch) && !IsTouchOverUi(secondTouch);
            return;
        }

        float pinchDistanceDelta = pinchDistance - state.PreviousPinchDistance;
        state.PreviousPinchDistance = pinchDistance;
        if (!state.TouchPinchStartedOverWorld)
            return;

        state.AccumulatedPinchDistanceDelta += pinchDistanceDelta;
        if (state.AccumulatedPinchDistanceDelta >= TouchPinchMovementThreshold)
        {
            state.HasZoomedIn = true;
            state.AccumulatedPinchDistanceDelta = 0f;
        }
        else if (state.AccumulatedPinchDistanceDelta <= -TouchPinchMovementThreshold)
        {
            state.HasZoomedOut = true;
            state.AccumulatedPinchDistanceDelta = 0f;
        }
    }

    private static bool IsTouchOverUi(Touch touch)
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.fingerId);
    }

    private static bool HasCompletedAllNavigationInputs(TutorialFlowLayerChapterRuntimeState state)
    {
        return state.HasPannedCamera && state.HasZoomedIn && state.HasZoomedOut;
    }


    private sealed class TutorialFlowLayerChapterRuntimeState
    {
        public bool HasPannedCamera;
        public bool HasZoomedIn;
        public bool HasZoomedOut;
        public Vector3 PreviousMousePosition;
        public int TouchPanFingerId;
        public bool TouchPanStartedOverWorld;
        public Vector2 TouchPanStartPosition;
        public bool IsTouchPinching;
        public bool TouchPinchStartedOverWorld;
        public float PreviousPinchDistance;
        public float AccumulatedPinchDistanceDelta;
        public bool CirculatorySwitchRequested;
        public bool TutorialInfectionFocusRequested;
        public float NextSpawnAttemptTime;

        public TutorialFlowLayerChapterRuntimeState(Vector3 initialMousePosition)
        {
            Reset(initialMousePosition);
        }

        public void Reset(Vector3 currentMousePosition)
        {
            HasPannedCamera = false;
            HasZoomedIn = false;
            HasZoomedOut = false;
            PreviousMousePosition = currentMousePosition;
            TouchPanFingerId = -1;
            TouchPanStartedOverWorld = false;
            TouchPanStartPosition = Vector2.zero;
            IsTouchPinching = false;
            TouchPinchStartedOverWorld = false;
            PreviousPinchDistance = 0f;
            AccumulatedPinchDistanceDelta = 0f;
            CirculatorySwitchRequested = false;
            TutorialInfectionFocusRequested = false;
            NextSpawnAttemptTime = 0f;
        }
    }

    private bool PrepareTutorialBarrierSetup()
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
            triggeredEventCount = 0;
            nextEventTriggerTime = 0f;
            eventSequence = null;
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
