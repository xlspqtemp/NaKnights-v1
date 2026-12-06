using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>Waits for the newly trained batch's slot to be clicked for deployment selection.</summary>
[Serializable]
public sealed class TutorialFlowClickTrainedBatchStep : TutorialFlowStep, ITutorialFlowTickableStep
{
    private const float PollInterval = 0.25f;

    [SerializeField, TextArea(2, 5)] private string messageText;
    [NonSerialized] private Func<string> trainedUnitTypeGetter;
    [NonSerialized] private readonly List<LymphaticBatchGroup> batches = new List<LymphaticBatchGroup>();
    [NonSerialized] private LymphaticBatchSpawner batchSpawner;
    [NonSerialized] private TutorialPointer tutorialPointer;
    [NonSerialized] private TutorialFlowRuntime tutorialFlowRuntime;
    [NonSerialized] private TutorialFlowStepMessageOverlay messageOverlay;
    [NonSerialized] private Button targetButton;
    [NonSerialized] private UnityAction clickListener;
    [NonSerialized] private float nextPollTime;

    /// <summary>Creates an empty trained-batch click step for Unity serialization.</summary>
    public TutorialFlowClickTrainedBatchStep()
    {
        messageText = string.Empty;
    }

    /// <summary>Creates a step that waits for the selected trained unit batch to be clicked.</summary>
    public TutorialFlowClickTrainedBatchStep(string messageText, Func<string> trainedUnitTypeGetter)
    {
        this.messageText = messageText ?? string.Empty;
        this.trainedUnitTypeGetter = trainedUnitTypeGetter ??
            throw new ArgumentNullException(nameof(trainedUnitTypeGetter));
    }

    /// <summary>Gets the message shown while waiting for batch selection.</summary>
    public string MessageText => messageText;

    protected override void OnEnter()
    {
        batchSpawner = UnityEngine.Object.FindFirstObjectByType<LymphaticBatchSpawner>();
        tutorialPointer = UnityEngine.Object.FindFirstObjectByType<TutorialPointer>();
        tutorialFlowRuntime = UnityEngine.Object.FindFirstObjectByType<TutorialFlowRuntime>();
        tutorialFlowRuntime?.Register(this);
        messageOverlay = UnityEngine.Object.FindFirstObjectByType<TutorialFlowStepMessageOverlay>();
        messageOverlay?.ShowMessage(messageText);
        nextPollTime = Time.unscaledTime;
        batches.Clear();
        TryBindTargetButton();
    }

    /// <summary>Resolves the ready batch slot and waits for its normal UI click.</summary>
    public void TickFlowStep()
    {
        if (Time.unscaledTime < nextPollTime)
            return;

        nextPollTime = Time.unscaledTime + PollInterval;
        TryBindTargetButton();
    }

    protected override void OnExit()
    {
        ClearTargetButton();
        tutorialFlowRuntime?.Unregister(this);
        tutorialPointer?.Hide();
        messageOverlay?.ClearMessage();
        batches.Clear();
        batchSpawner = null;
        tutorialPointer = null;
        tutorialFlowRuntime = null;
        messageOverlay = null;
        nextPollTime = 0f;
    }

    private void TryBindTargetButton()
    {
        if (targetButton != null)
            return;

        if (batchSpawner == null)
            batchSpawner = UnityEngine.Object.FindFirstObjectByType<LymphaticBatchSpawner>();
        if (batchSpawner == null)
            return;

        string requestedUnitType = trainedUnitTypeGetter != null ? trainedUnitTypeGetter() : null;
        if (string.IsNullOrWhiteSpace(requestedUnitType))
            return;

        batchSpawner.GetBatches(batches);
        for (int index = 0; index < batches.Count; index++)
        {
            LymphaticBatchGroup batch = batches[index];
            if (batch == null || batch.Status != LymphaticBatchGroup.BatchStatus.Ready ||
                !string.Equals(batch.UnitType, requestedUnitType, StringComparison.OrdinalIgnoreCase))
                continue;

            GameObject buttonObject = GameObject.Find("BatchIcon_" + batch.BatchId);
            Button candidateButton = buttonObject != null ? buttonObject.GetComponent<Button>() : null;
            if (candidateButton == null || !candidateButton.gameObject.activeInHierarchy)
                continue;

            targetButton = candidateButton;
            clickListener = Complete;
            targetButton.onClick.AddListener(clickListener);
            RectTransform targetRect = targetButton.transform as RectTransform;
            if (targetRect != null && tutorialPointer != null)
            {
                tutorialPointer.PointAt(targetRect);
                tutorialPointer.Blink(targetRect);
            }
            return;
        }
    }

    private void ClearTargetButton()
    {
        if (targetButton != null && clickListener != null)
            targetButton.onClick.RemoveListener(clickListener);
        targetButton = null;
        clickListener = null;
    }
}
