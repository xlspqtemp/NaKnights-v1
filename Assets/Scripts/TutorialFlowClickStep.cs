using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Waits for a click on a scene target without consuming its normal UI behavior.</summary>
[Serializable]
public sealed class TutorialFlowClickStep : TutorialFlowStep, ITutorialFlowTickableStep
{
    private const float ResolveInterval = 0.25f;

    [SerializeField, TextArea(2, 5)] private string messageText;
    [SerializeReference] private TutorialFlowTargetResolver targetResolver;
    [SerializeField] private TutorialPointerDirection pointerDirection = TutorialPointerDirection.Auto;
    [SerializeField] private bool blinkTarget;
    private TutorialPointer tutorialPointer;
    private TutorialFlowRuntime tutorialFlowRuntime;
    private TutorialFlowStepMessageOverlay messageOverlay;
    private GameObject resolvedTarget;
    private Button targetButton;
    private UnityAction buttonClickListener;
    private EventTrigger targetEventTrigger;
    private EventTrigger.Entry pointerClickEntry;
    private UnityAction<BaseEventData> pointerClickListener;
    private bool addedEventTrigger;
    private float nextResolveTime;

    /// <summary>Creates an empty click step for Unity serialization.</summary>
    public TutorialFlowClickStep()
    {
        messageText = string.Empty;
        targetResolver = new TutorialFlowTargetResolver();
        pointerDirection = TutorialPointerDirection.Auto;
        blinkTarget = false;
    }


    /// <summary>Creates a click step using a target path or object-name resolver.</summary>
    public TutorialFlowClickStep(string messageText, TutorialFlowTargetResolver targetResolver,
        TutorialPointerDirection pointerDirection = TutorialPointerDirection.Auto, bool blinkTarget = false)
    {
        this.messageText = messageText;
        this.targetResolver = targetResolver;
        this.pointerDirection = pointerDirection;
        this.blinkTarget = blinkTarget;
    }

    /// <summary>Gets the message shown while the player waits to click the target.</summary>
    public string MessageText => messageText;

    protected override void OnEnter()
    {
        tutorialPointer = UnityEngine.Object.FindFirstObjectByType<TutorialPointer>();
        tutorialFlowRuntime = UnityEngine.Object.FindFirstObjectByType<TutorialFlowRuntime>();
        tutorialFlowRuntime?.Register(this);
        messageOverlay = UnityEngine.Object.FindFirstObjectByType<TutorialFlowStepMessageOverlay>();
        if (messageOverlay != null)
            messageOverlay.ShowMessage(messageText);
        nextResolveTime = Time.unscaledTime;
        TryResolveTarget();
    }

    public void TickFlowStep()
    {
        if (resolvedTarget != null && !resolvedTarget.activeInHierarchy)
        {
            ClearResolvedTarget();
            nextResolveTime = Time.unscaledTime + ResolveInterval;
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
        nextResolveTime = 0f;
    }

    private void TryResolveTarget()
    {
        nextResolveTime = Time.unscaledTime + ResolveInterval;
        if (targetResolver == null)
            return;

        GameObject candidate = targetResolver.Resolve();
        if (candidate == null || !candidate.activeInHierarchy)
            return;

        resolvedTarget = candidate;
        AttachClickListener(candidate);
        if (tutorialPointer != null)
        {
            RectTransform targetRect = candidate.transform as RectTransform;
            if (targetRect != null)
            {
                tutorialPointer.PointAt(targetRect, pointerDirection);
                if (blinkTarget)
                    tutorialPointer.Blink(targetRect);
            }
            else
            {
                tutorialPointer.PointAt(candidate.transform, pointerDirection);
            }
        }
    }

    private void AttachClickListener(GameObject target)
    {
        targetButton = target.GetComponent<Button>();
        if (targetButton == null)
            targetButton = target.GetComponentInParent<Button>();

        if (targetButton != null)
        {
            buttonClickListener = HandleTargetClicked;
            targetButton.onClick.AddListener(buttonClickListener);
            return;
        }

        targetEventTrigger = target.GetComponent<EventTrigger>();
        if (targetEventTrigger == null)
        {
            targetEventTrigger = target.AddComponent<EventTrigger>();
            addedEventTrigger = true;
        }
        if (targetEventTrigger.triggers == null)
            targetEventTrigger.triggers = new System.Collections.Generic.List<EventTrigger.Entry>();

        pointerClickEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerClick };
        pointerClickListener = HandlePointerClick;
        pointerClickEntry.callback.AddListener(pointerClickListener);
        targetEventTrigger.triggers.Add(pointerClickEntry);
    }

    private void HandleTargetClicked()
    {
        Complete();
    }

    private void HandlePointerClick(BaseEventData eventData)
    {
        Complete();
    }

    private void ClearResolvedTarget()
    {
        if (targetButton != null && buttonClickListener != null)
            targetButton.onClick.RemoveListener(buttonClickListener);

        if (targetEventTrigger != null && pointerClickEntry != null)
        {
            if (pointerClickListener != null)
                pointerClickEntry.callback.RemoveListener(pointerClickListener);
            if (targetEventTrigger.triggers != null)
                targetEventTrigger.triggers.Remove(pointerClickEntry);
            if (addedEventTrigger && targetEventTrigger.triggers != null && targetEventTrigger.triggers.Count == 0)
                UnityEngine.Object.Destroy(targetEventTrigger);
        }

        if (tutorialPointer != null)
            tutorialPointer.Hide();

        resolvedTarget = null;
        targetButton = null;
        buttonClickListener = null;
        targetEventTrigger = null;
        pointerClickEntry = null;
        pointerClickListener = null;
        addedEventTrigger = false;
    }
}