using System;
using UnityEngine;

/// <summary>Waits for the player to select a body-system layer without intercepting UI input.</summary>
[Serializable]
public sealed class TutorialFlowSwitchLayerStep : TutorialFlowStep, ITutorialFlowTickableStep
{
    private const float ResolveInterval = 0.25f;
    private const string SelectorPath = "/Event Handlers/HUDCanvas/SystemLayerButtons/LayerSelectionButton";
    private const string LayerRowsPath = "/Event Handlers/HUDCanvas/SystemLayerButtons/LayerSelectionRows";

    private static readonly TutorialFlowTargetResolver SelectorResolver =
        new TutorialFlowTargetResolver(SelectorPath, null, 0, null);

    [SerializeField, TextArea(2, 5)] private string messageText;
    [SerializeField, Range(1, 4)] private int targetLayer = 1;
    [SerializeField] private TutorialPointerDirection pointerDirection = TutorialPointerDirection.Auto;

    [NonSerialized] private Func<bool> onEnterCondition;
    [NonSerialized] private bool enterConditionComplete;
    private TutorialPointer tutorialPointer;
    private TutorialFlowRuntime tutorialFlowRuntime;
    private TutorialFlowStepMessageOverlay messageOverlay;
    private CameraScript cameraScript;
    private GameObject selectorObject;
    private LayerSelectionDropdownController dropdownController;
    private GameObject resolvedTarget;
    private float nextResolveTime;
    private bool hasDropdownState;
    private bool lastDropdownExpanded;

    /// <summary>Creates an empty layer-switch step for Unity serialization.</summary>
    public TutorialFlowSwitchLayerStep()
    {
        messageText = string.Empty;
        targetLayer = 1;
        pointerDirection = TutorialPointerDirection.Auto;
    }

    /// <summary>Creates a layer-switch step for the supplied numeric layer.</summary>
    public TutorialFlowSwitchLayerStep(string messageText, int targetLayer,
        TutorialPointerDirection pointerDirection = TutorialPointerDirection.Auto,
        Func<bool> onEnterCondition = null)
    {
        ValidateLayer(targetLayer);
        this.messageText = messageText;
        this.targetLayer = targetLayer;
        this.pointerDirection = pointerDirection;
        this.onEnterCondition = onEnterCondition;
    }

    /// <summary>Creates a layer-switch step for a layer name or numeric string.</summary>
    public TutorialFlowSwitchLayerStep(string messageText, string targetLayerNameOrNumber,
        TutorialPointerDirection pointerDirection = TutorialPointerDirection.Auto,
        Func<bool> onEnterCondition = null)
        : this(messageText, ParseLayer(targetLayerNameOrNumber), pointerDirection, onEnterCondition)
    {
    }

    /// <summary>Gets the requested layer number.</summary>
    public int TargetLayer => targetLayer;

    /// <summary>Gets the message shown while the player selects the requested layer.</summary>
    public string MessageText => messageText;

    protected override void OnEnter()
    {
        tutorialPointer = UnityEngine.Object.FindFirstObjectByType<TutorialPointer>();
        tutorialFlowRuntime = UnityEngine.Object.FindFirstObjectByType<TutorialFlowRuntime>();
        tutorialFlowRuntime?.Register(this);
        messageOverlay = UnityEngine.Object.FindFirstObjectByType<TutorialFlowStepMessageOverlay>();
        if (messageOverlay != null)
            messageOverlay.ShowMessage(messageText);

        cameraScript = UnityEngine.Object.FindFirstObjectByType<CameraScript>();
        enterConditionComplete = onEnterCondition == null;
        if (!TryCompleteEnterCondition())
            return;

        if (IsTargetLayerSelected())
        {
            Complete();
            return;
        }

        nextResolveTime = Time.unscaledTime;
        TryResolveTarget();
    }

    /// <summary>Polls the selected layer and refreshes the pointer target as the dropdown changes.</summary>
    public void TickFlowStep()
    {
        if (cameraScript == null)
            cameraScript = UnityEngine.Object.FindFirstObjectByType<CameraScript>();

        if (!TryCompleteEnterCondition())
            return;

        if (IsTargetLayerSelected())
        {
            Complete();
            return;
        }

        if (resolvedTarget != null && !resolvedTarget.activeInHierarchy)
            ClearResolvedTarget();

        bool dropdownStateChanged = dropdownController != null &&
            (!hasDropdownState || dropdownController.IsExpanded != lastDropdownExpanded);
        if (dropdownStateChanged)
        {
            lastDropdownExpanded = dropdownController.IsExpanded;
            hasDropdownState = true;
            ClearResolvedTarget();
            nextResolveTime = Time.unscaledTime;
        }

        if (resolvedTarget == null && Time.unscaledTime >= nextResolveTime)
            TryResolveTarget();
    }

    protected override void OnExit()
    {
        ClearResolvedTarget();
        tutorialFlowRuntime?.Unregister(this);
        if (tutorialPointer != null)
            tutorialPointer.Hide();
        if (messageOverlay != null)
            messageOverlay.ClearMessage();

        tutorialPointer = null;
        tutorialFlowRuntime = null;
        messageOverlay = null;
        cameraScript = null;
        selectorObject = null;
        dropdownController = null;
        hasDropdownState = false;
        lastDropdownExpanded = false;
        nextResolveTime = 0f;
        enterConditionComplete = false;
    }

    private bool TryCompleteEnterCondition()
    {
        if (enterConditionComplete)
            return true;

        if (onEnterCondition == null)
        {
            enterConditionComplete = true;
            return true;
        }

        enterConditionComplete = onEnterCondition();
        return enterConditionComplete;
    }

    private bool IsTargetLayerSelected()
    {
        return cameraScript != null && cameraScript.SelectedLayer == targetLayer;
    }

    private void TryResolveTarget()
    {
        nextResolveTime = Time.unscaledTime + ResolveInterval;

        if (cameraScript == null)
            cameraScript = UnityEngine.Object.FindFirstObjectByType<CameraScript>();

        if (selectorObject == null || !selectorObject.activeInHierarchy)
        {
            selectorObject = SelectorResolver.Resolve();
            dropdownController = null;
            hasDropdownState = false;
        }

        if (selectorObject == null || !selectorObject.activeInHierarchy)
        {
            ClearResolvedTarget();
            return;
        }

        if (dropdownController == null)
            dropdownController = selectorObject.GetComponent<LayerSelectionDropdownController>();

        if (dropdownController == null)
        {
            ClearResolvedTarget();
            return;
        }

        bool dropdownExpanded = dropdownController.IsExpanded;
        lastDropdownExpanded = dropdownExpanded;
        hasDropdownState = true;

        GameObject candidate = dropdownExpanded
            ? CreateLayerButtonResolver().Resolve()
            : selectorObject;

        if (candidate == null || !candidate.activeInHierarchy)
        {
            ClearResolvedTarget();
            return;
        }

        if (resolvedTarget == candidate)
            return;

        ClearResolvedTarget();
        resolvedTarget = candidate;
        if (tutorialPointer == null)
            return;

        RectTransform targetRect = candidate.transform as RectTransform;
        if (targetRect != null)
            tutorialPointer.PointAt(targetRect, pointerDirection);
        else
            tutorialPointer.PointAt(candidate.transform, pointerDirection);
    }

    private TutorialFlowTargetResolver CreateLayerButtonResolver()
    {
        string layerName = GetLayerName(targetLayer);
        string buttonPath = $"{LayerRowsPath}/LayerButtonRow_{layerName}/{GetLayerButtonName(targetLayer)}";
        return new TutorialFlowTargetResolver(buttonPath, null, 0, null);
    }

    private static string GetLayerName(int layerNumber)
    {
        switch (layerNumber)
        {
            case 1:
                return "Lymphatic";
            case 2:
                return "Circulatory";
            case 3:
                return "Digestive";
            case 4:
                return "Respiratory";
            default:
                throw new ArgumentOutOfRangeException(nameof(layerNumber), layerNumber,
                    "Layer number must be between 1 and 4.");
        }
    }

    private static string GetLayerButtonName(int layerNumber)
    {
        switch (layerNumber)
        {
            case 1:
                return "SelectLymphaticButton";
            case 2:
                return "SelectCirculatoryButton";
            case 3:
                return "SelectDigestiveButton";
            case 4:
                return "SelectRespiratoryButton";
            default:
                throw new ArgumentOutOfRangeException(nameof(layerNumber), layerNumber,
                    "Layer number must be between 1 and 4.");
        }
    }

    private void ClearResolvedTarget()
    {
        if (tutorialPointer != null)
            tutorialPointer.Hide();
        resolvedTarget = null;
    }

    private static int ParseLayer(string layerNameOrNumber)
    {
        if (string.IsNullOrWhiteSpace(layerNameOrNumber))
            throw new ArgumentException("A layer name or number is required.", nameof(layerNameOrNumber));

        string value = layerNameOrNumber.Trim();
        if (int.TryParse(value, out int numericLayer))
        {
            ValidateLayer(numericLayer);
            return numericLayer;
        }

        switch (value.ToLowerInvariant())
        {
            case "lymphatic":
                return 1;
            case "circulatory":
                return 2;
            case "digestive":
                return 3;
            case "respiratory":
                return 4;
            default:
                throw new ArgumentException(
                    "Layer must be 1-4 or one of: lymphatic, circulatory, digestive, respiratory.",
                    nameof(layerNameOrNumber));
        }
    }

    private static void ValidateLayer(int layerNumber)
    {
        if (layerNumber < 1 || layerNumber > 4)
            throw new ArgumentOutOfRangeException(nameof(layerNumber), layerNumber,
                "Layer number must be between 1 and 4.");
    }
}
