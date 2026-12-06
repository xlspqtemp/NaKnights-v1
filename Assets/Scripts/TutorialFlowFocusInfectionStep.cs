using System;
using UnityEngine;

/// <summary>Focuses the camera on an infection and points at its floating notification icon.</summary>
[Serializable]
public sealed class TutorialFlowFocusInfectionStep : TutorialFlowStep, ITutorialFlowTickableStep
{
    private const float PollInterval = 0.25f;
    private const float FocusHoldDuration = 1.5f;
    private const float FocusRetryInterval = 0.75f;
    private const float FocusPositionTolerance = 1f;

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
    [NonSerialized] private float lastFocusAttemptTime;
    [NonSerialized] private Vector3 focusTargetPosition;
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
        lastFocusAttemptTime = 0f;
        focusTargetPosition = Vector3.zero;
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
            lastFocusAttemptTime = 0f;
        }

        if (cameraScript == null)
            cameraScript = UnityEngine.Object.FindFirstObjectByType<CameraScript>();
        if (tutorialPointer == null)
            tutorialPointer = UnityEngine.Object.FindFirstObjectByType<TutorialPointer>();
        focusTargetPosition = GetInfectionFocusPosition(marker);
        if (cameraScript != null && (!focusStarted ||
            (Time.unscaledTime - lastFocusAttemptTime >= FocusRetryInterval && !IsCameraAtFocusTarget())))
        {
            cameraScript.FocusOnWorldPosition(focusTargetPosition);
            focusStarted = true;
            focusStartedTime = Time.unscaledTime;
            lastFocusAttemptTime = Time.unscaledTime;
        }

        if (!pointerTargetResolved && marker.notificationRenderer != null && tutorialPointer != null)
        {
            tutorialPointer.PointAt(marker.notificationRenderer.transform, pointerDirection);
            pointerTargetResolved = true;
        }

        if (focusStarted && pointerTargetResolved && IsCameraAtFocusTarget() &&
            Time.unscaledTime - focusStartedTime >= FocusHoldDuration)
            Complete();
    }

    private bool IsCameraAtFocusTarget()
    {
        return cameraScript != null &&
            Vector3.Distance(cameraScript.transform.position, focusTargetPosition) <= FocusPositionTolerance;
    }

    private static Vector3 GetInfectionFocusPosition(InfectionSpawner.InfectionMarker marker)
    {
        if (marker == null)
            return Vector3.zero;

        Vector3 pathogenCenter = Vector3.zero;
        int pathogenCount = 0;
        if (marker.threatVisuals != null)
        {
            for (int index = 0; index < marker.threatVisuals.Count; index++)
            {
                GameObject pathogen = marker.threatVisuals[index];
                if (pathogen == null || !pathogen.activeInHierarchy)
                    continue;

                Health health = pathogen.GetComponent<Health>();
                if (health != null && health.IsDead)
                    continue;

                pathogenCenter += pathogen.transform.position;
                pathogenCount++;
            }
        }

        return pathogenCount > 0 ? pathogenCenter / pathogenCount : marker.worldPosition;
    }

    protected override void OnExit()
    {
        tutorialFlowRuntime?.Unregister(this);
        if (tutorialPointer != null)
            tutorialPointer.Hide();
        if (messageOverlay != null)
            messageOverlay.ClearMessage();

        focusedMarker = null;
        cameraScript = null;
        tutorialPointer = null;
        tutorialFlowRuntime = null;
        messageOverlay = null;
        nextPollTime = 0f;
        focusStartedTime = 0f;
        lastFocusAttemptTime = 0f;
        focusTargetPosition = Vector3.zero;
        focusStarted = false;
        pointerTargetResolved = false;
    }
}
