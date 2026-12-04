using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Waits for either the Neutrophil or Macrophage training icon to be selected.</summary>
[Serializable]
public sealed class TutorialFlowClickTrainingUnitStep : TutorialFlowStep, ITutorialFlowTickableStep
{
    private const float PollInterval = 0.2f;
    private const string NeutrophilButtonName = "UnitIcon_1";
    private const string MacrophageButtonName = "UnitIcon_2";

    [SerializeField, TextArea(2, 5)] private string messageText;
    [NonSerialized] private Action<string> selectedUnitCallback;
    [NonSerialized] private TutorialPointer tutorialPointer;
    [NonSerialized] private TutorialFlowRuntime tutorialFlowRuntime;
    [NonSerialized] private TutorialFlowStepMessageOverlay messageOverlay;
    [NonSerialized] private Button neutrophilButton;
    [NonSerialized] private Button macrophageButton;
    [NonSerialized] private UnityEngine.Events.UnityAction neutrophilClickListener;
    [NonSerialized] private UnityEngine.Events.UnityAction macrophageClickListener;
    [NonSerialized] private float nextPollTime;
    [NonSerialized] private bool pointerWasSet;

    /// <summary>Creates an empty training-unit selection step for Unity serialization.</summary>
    public TutorialFlowClickTrainingUnitStep()
    {
        messageText = string.Empty;
    }

    /// <summary>Creates a step that accepts either Neutrophil or Macrophage training selection.</summary>
    public TutorialFlowClickTrainingUnitStep(string messageText, Action<string> selectedUnitCallback)
    {
        this.messageText = messageText ?? string.Empty;
        this.selectedUnitCallback = selectedUnitCallback ??
            throw new ArgumentNullException(nameof(selectedUnitCallback));
    }

    /// <summary>Gets the message shown while waiting for a unit selection.</summary>
    public string MessageText => messageText;

    protected override void OnEnter()
    {
        tutorialPointer = UnityEngine.Object.FindFirstObjectByType<TutorialPointer>();
        tutorialFlowRuntime = UnityEngine.Object.FindFirstObjectByType<TutorialFlowRuntime>();
        tutorialFlowRuntime?.Register(this);
        messageOverlay = UnityEngine.Object.FindFirstObjectByType<TutorialFlowStepMessageOverlay>();
        messageOverlay?.ShowMessage(messageText);
        nextPollTime = Time.unscaledTime;
        pointerWasSet = false;
        ResolveButtons();
    }

    /// <summary>Finds active training controls and keeps the pointer on the first supported unit.</summary>
    public void TickFlowStep()
    {
        if (Time.unscaledTime < nextPollTime)
            return;

        nextPollTime = Time.unscaledTime + PollInterval;
        ResolveButtons();
    }

    protected override void OnExit()
    {
        if (neutrophilButton != null && neutrophilClickListener != null)
            neutrophilButton.onClick.RemoveListener(neutrophilClickListener);
        if (macrophageButton != null && macrophageClickListener != null)
            macrophageButton.onClick.RemoveListener(macrophageClickListener);
        tutorialFlowRuntime?.Unregister(this);
        tutorialPointer?.Hide();
        messageOverlay?.ClearMessage();
        selectedUnitCallback = null;
        tutorialPointer = null;
        tutorialFlowRuntime = null;
        messageOverlay = null;
        neutrophilButton = null;
        macrophageButton = null;
        neutrophilClickListener = null;
        macrophageClickListener = null;
        pointerWasSet = false;
    }

    private void ResolveButtons()
    {
        if (neutrophilButton == null)
        {
            GameObject buttonObject = GameObject.Find(NeutrophilButtonName);
            neutrophilButton = buttonObject != null ? buttonObject.GetComponent<Button>() : null;
            if (neutrophilButton != null)
            {
                neutrophilClickListener = () => HandleUnitSelected("Neutrophil");
                neutrophilButton.onClick.AddListener(neutrophilClickListener);
            }
        }

        if (macrophageButton == null)
        {
            GameObject buttonObject = GameObject.Find(MacrophageButtonName);
            macrophageButton = buttonObject != null ? buttonObject.GetComponent<Button>() : null;
            if (macrophageButton != null)
            {
                macrophageClickListener = () => HandleUnitSelected("Macrophage");
                macrophageButton.onClick.AddListener(macrophageClickListener);
            }
        }

        if (pointerWasSet || tutorialPointer == null)
            return;

        Button targetButton = neutrophilButton != null ? neutrophilButton : macrophageButton;
        if (targetButton == null)
            return;

        RectTransform targetRect = targetButton.transform as RectTransform;
        if (targetRect != null)
        {
            tutorialPointer.PointAt(targetRect);
            tutorialPointer.Blink(targetRect);
            pointerWasSet = true;
        }
    }

    private void HandleUnitSelected(string unitType)
    {
        selectedUnitCallback?.Invoke(unitType);
        Complete();
    }
}
