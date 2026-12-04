using System;
using UnityEngine;

/// <summary>Focuses the camera on an infection and points at its floating notification icon.</summary>
[Serializable]
public sealed class TutorialFlowFocusInfectionStep : TutorialFlowStep, ITutorialFlowTickableStep
{
    private const float PollInterval = 0.25f;
    private const float FocusHoldDuration = 1.5f;

    [SerializeField, TextArea(2, 5)] private string messageText;
    [SerializeField] private TutorialPointerDirection pointerDirection = TutorialPointerDirection.Auto;

    [NonSerialized] private Func<InfectionSpawner.InfectionMarker> infectionMarkerGetter;
    [NonSerialized] private InfectionSpawner.InfectionMarker focusedMarker;
    [NonSerialized] private CameraScript cameraScript;
    [NonSerialized] private TutorialPointer tutorialPointer;
    [NonSerialized] private TutorialFlowRuntime tutorialFlowRuntime;
    [NonSerialized] private TutorialFlowStepMessageOverlay messageOverlay;
    [NonSerialized] private float nextPollTime;
    [NonSerialized] private float focusStartedTime;
    [NonSerialized] private bool focusStarted;
    [NonSerialized] private bool pointerTargetResolved;

    /// <summary>Creates an empty infection-focus step for Unity serialization.</summary>
    public TutorialFlowFocusInfectionStep()
    {
        messageText = string.Empty;
        pointerDirection = TutorialPointerDirection.Auto;
    }

    /// <summary>Creates an infection-focus step using a runtime getter for the tutorial infection marker.</summary>
    public TutorialFlowFocusInfectionStep(string messageText,
        Func<InfectionSpawner.InfectionMarker> infectionMarkerGetter,
        TutorialPointerDirection pointerDirection = TutorialPointerDirection.Auto)
    {
        this.messageText = messageText ?? string.Empty;
        this.infectionMarkerGetter = infectionMarkerGetter ??
            throw new ArgumentNullException(nameof(infectionMarkerGetter));
        this.pointerDirection = pointerDirection;
    }

    /// <summary>Gets the message shown while the camera and icon pointer focus the infection.</summary>
    public string MessageText => messageText;

    protected override void OnEnter()
    {
        cameraScript = UnityEngine.Object.FindFirstObjectByType<CameraScript>();
        tutorialPointer = UnityEngine.Object.FindFirstObjectByType<TutorialPointer>();
        tutorialFlowRuntime = UnityEngine.Object.FindFirstObjectByType<TutorialFlowRuntime>();
        tutorialFlowRuntime?.Register(this);
        messageOverlay = UnityEngine.Object.FindFirstObjectByType<TutorialFlowStepMessageOverlay>();
        if (messageOverlay != null)
            messageOverlay.ShowMessage(messageText);

        focusedMarker = null;
        focusStarted = false;
        pointerTargetResolved = false;
        focusStartedTime = 0f;
        nextPollTime = Time.unscaledTime;
        TickFlowStep();
    }

    /// <summary>Starts the camera focus, resolves the floating icon, and waits for the fixed focus interval.</summary>
    public void TickFlowStep()
    {
        if (Time.unscaledTime < nextPollTime)
            return;
        nextPollTime = Time.unscaledTime + PollInterval;

        InfectionSpawner.InfectionMarker marker = infectionMarkerGetter != null
            ? infectionMarkerGetter()
            : null;
        if (marker == null)
            return;

        if (focusedMarker != marker)
        {
            focusedMarker = marker;
            focusStarted = false;
            pointerTargetResolved = false;
        }

        if (cameraScript == null)
            cameraScript = UnityEngine.Object.FindFirstObjectByType<CameraScript>();
        if (tutorialPointer == null)
            tutorialPointer = UnityEngine.Object.FindFirstObjectByType<TutorialPointer>();
        if (!focusStarted && cameraScript != null)
        {
            cameraScript.FocusOnWorldPosition(marker.worldPosition);
            focusStarted = true;
            focusStartedTime = Time.unscaledTime;
        }

        if (!pointerTargetResolved && marker.notificationRenderer != null && tutorialPointer != null)
        {
            tutorialPointer.PointAt(marker.notificationRenderer.transform, pointerDirection);
            pointerTargetResolved = true;
        }

        if (focusStarted && pointerTargetResolved && Time.unscaledTime - focusStartedTime >= FocusHoldDuration)
            Complete();
    }

    protected override void OnExit()
    {
        tutorialFlowRuntime?.Unregister(this);
        if (tutorialPointer != null)
            tutorialPointer.Hide();
        if (messageOverlay != null)
            messageOverlay.ClearMessage();

        infectionMarkerGetter = null;
        focusedMarker = null;
        cameraScript = null;
        tutorialPointer = null;
        tutorialFlowRuntime = null;
        messageOverlay = null;
        focusStarted = false;
        pointerTargetResolved = false;
    }
}
