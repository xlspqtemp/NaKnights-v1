using System;
using UnityEngine;

/// <summary>Waits for the player to click a specific infection notification without intercepting the click.</summary>
[Serializable]
public sealed class TutorialFlowWaitForInfectionClickStep : TutorialFlowStep, ITutorialFlowTickableStep
{
    private const float PollInterval = 0.2f;

    [SerializeField, TextArea(2, 5)] private string messageText;
    [SerializeField] private bool waitForIntelOpened;
    [NonSerialized] private Func<InfectionSpawner.InfectionMarker> infectionMarkerGetter;
    [NonSerialized] private InfectionSpawner infectionSpawner;
    [NonSerialized] private InfectionNotificationManager notificationManager;
    [NonSerialized] private bool isSubscribedToIntelOpened;
    [NonSerialized] private bool isSubscribedToIconClick;
    [NonSerialized] private bool expectedIconClicked;
    [NonSerialized] private bool pointerTargetResolved;
    [NonSerialized] private InfectionIntelPopup infectionIntelPopup;
    [NonSerialized] private TutorialPointer tutorialPointer;
    [NonSerialized] private TutorialFlowRuntime tutorialFlowRuntime;
    [NonSerialized] private TutorialFlowStepMessageOverlay messageOverlay;
    [NonSerialized] private float nextPollTime;
    [NonSerialized] private InfectionSpawner.InfectionMarker pointedMarker;

    /// <summary>Creates an empty infection-click step for Unity serialization.</summary>
    public TutorialFlowWaitForInfectionClickStep()
    {
        messageText = string.Empty;
    }

    /// <summary>Creates a step that waits for a click on the supplied infection marker.</summary>
    public TutorialFlowWaitForInfectionClickStep(string messageText,
        Func<InfectionSpawner.InfectionMarker> infectionMarkerGetter,
        bool waitForIntelOpened = false)
    {
        this.messageText = messageText ?? string.Empty;
        this.infectionMarkerGetter = infectionMarkerGetter ??
            throw new ArgumentNullException(nameof(infectionMarkerGetter));
        this.waitForIntelOpened = waitForIntelOpened;
    }

    /// <summary>Gets the message shown while waiting for the infection click.</summary>
    public string MessageText => messageText;

    protected override void OnEnter()
    {
        infectionSpawner = UnityEngine.Object.FindFirstObjectByType<InfectionSpawner>();
        notificationManager = UnityEngine.Object.FindFirstObjectByType<InfectionNotificationManager>();
        infectionIntelPopup = UnityEngine.Object.FindFirstObjectByType<InfectionIntelPopup>();
        tutorialPointer = UnityEngine.Object.FindFirstObjectByType<TutorialPointer>();
        tutorialFlowRuntime = UnityEngine.Object.FindFirstObjectByType<TutorialFlowRuntime>();
        tutorialFlowRuntime?.Register(this);
        messageOverlay = UnityEngine.Object.FindFirstObjectByType<TutorialFlowStepMessageOverlay>();
        messageOverlay?.ShowMessage(messageText);
        pointedMarker = null;
        expectedIconClicked = false;
        pointerTargetResolved = false;
        nextPollTime = Time.unscaledTime;
        if (waitForIntelOpened)
        {
            SubscribeToIntelOpened();
            SubscribeToIconClick();
        }
        else if (infectionSpawner != null)
        {
            infectionSpawner.OnInfectionTargetClicked += HandleInfectionTargetClicked;
        }
        RefreshPointerTarget();
    }

    /// <summary>Refreshes the notification pointer while waiting for the matching map click.</summary>
    public void TickFlowStep()
    {
        if (Time.unscaledTime < nextPollTime)
            return;

        nextPollTime = Time.unscaledTime + PollInterval;
        if (waitForIntelOpened)
        {
            if (infectionSpawner == null)
                infectionSpawner = UnityEngine.Object.FindFirstObjectByType<InfectionSpawner>();
            if (notificationManager == null)
                notificationManager = UnityEngine.Object.FindFirstObjectByType<InfectionNotificationManager>();
            if (infectionIntelPopup == null)
                infectionIntelPopup = UnityEngine.Object.FindFirstObjectByType<InfectionIntelPopup>();
            SubscribeToIntelOpened();
            SubscribeToIconClick();
            if (expectedIconClicked && infectionIntelPopup != null && infectionIntelPopup.IsOpen)
                Complete();
        }
        else if (infectionSpawner == null)
        {
            infectionSpawner = UnityEngine.Object.FindFirstObjectByType<InfectionSpawner>();
            if (infectionSpawner != null)
                infectionSpawner.OnInfectionTargetClicked += HandleInfectionTargetClicked;
        }

        RefreshPointerTarget();
    }

    protected override void OnExit()
    {
        if (infectionSpawner != null)
        {
            infectionSpawner.OnInfectionTargetClicked -= HandleInfectionTargetClicked;
            infectionSpawner.OnInfectionMapIconClicked -= HandleInfectionMapIconClicked;
        }
        if (notificationManager != null)
            notificationManager.OnIntelOpened -= HandleIntelOpened;
        isSubscribedToIntelOpened = false;
        isSubscribedToIconClick = false;
        expectedIconClicked = false;
        pointerTargetResolved = false;
        tutorialFlowRuntime?.Unregister(this);
        tutorialPointer?.Hide();
        messageOverlay?.ClearMessage();
        infectionMarkerGetter = null;
        infectionSpawner = null;
        notificationManager = null;
        infectionIntelPopup = null;
        tutorialPointer = null;
        tutorialFlowRuntime = null;
        messageOverlay = null;
        pointedMarker = null;
    }

    private void SubscribeToIconClick()
    {
        if (!waitForIntelOpened || isSubscribedToIconClick || infectionSpawner == null)
            return;

        infectionSpawner.OnInfectionMapIconClicked += HandleInfectionMapIconClicked;
        isSubscribedToIconClick = true;
    }

    private void HandleInfectionMapIconClicked(InfectionSpawner.InfectionMarker clickedMarker)
    {
        if (!waitForIntelOpened)
            return;

        InfectionSpawner.InfectionMarker expectedMarker = infectionMarkerGetter != null
            ? infectionMarkerGetter()
            : null;
        if (expectedMarker != null && clickedMarker == expectedMarker)
            expectedIconClicked = true;
    }

    private void HandleInfectionTargetClicked(InfectionSpawner.InfectionMarker clickedMarker)
    {
        if (waitForIntelOpened)
            return;

        InfectionSpawner.InfectionMarker expectedMarker = infectionMarkerGetter != null
            ? infectionMarkerGetter()
            : null;
        if (expectedMarker != null && clickedMarker == expectedMarker)
            Complete();
    }

    private void SubscribeToIntelOpened()
    {
        if (!waitForIntelOpened || isSubscribedToIntelOpened || notificationManager == null)
            return;

        notificationManager.OnIntelOpened += HandleIntelOpened;
        isSubscribedToIntelOpened = true;
    }

    private void HandleIntelOpened(InfectionSpawner.InfectionMarker openedMarker)
    {
        if (!waitForIntelOpened)
            return;

        InfectionSpawner.InfectionMarker expectedMarker = infectionMarkerGetter != null
            ? infectionMarkerGetter()
            : null;
        if (expectedMarker != null && openedMarker == expectedMarker)
        {
            expectedIconClicked = true;
            Complete();
        }
    }

    private void RefreshPointerTarget()
    {
        InfectionSpawner.InfectionMarker marker = infectionMarkerGetter != null
            ? infectionMarkerGetter()
            : null;
        if (marker != pointedMarker)
        {
            pointedMarker = marker;
            pointerTargetResolved = false;
        }

        if (!pointerTargetResolved && marker != null && marker.notificationRenderer != null && tutorialPointer != null)
        {
            tutorialPointer.PointAt(marker.notificationRenderer.transform);
            pointerTargetResolved = true;
        }
    }
}
