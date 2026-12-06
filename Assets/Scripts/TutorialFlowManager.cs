using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Runs ordered TutorialFlow chapters and steps.</summary>
public sealed class TutorialFlowManager : MonoBehaviour
{
    private const string GameSceneName = "Game";
    private const string TutorialCompletedPreferenceKey = "tutorialCompleted";
    private const string TutorialStepCompleteAudioResourcePath = "SFX/TutorialStepComplete";
    private const float CompletionFeedbackDuration = 0.6f;

    [SerializeReference] private List<TutorialFlowChapter> chapters = new List<TutorialFlowChapter>();
    [SerializeField] private AudioClip completedStepSfx;

    private AudioSource completionAudioSource;

    private int currentChapterIndex = -1;
    private int currentStepIndex = -1;
    private TutorialFlowStep currentStep;
    private TutorialFlowStep stepWaitingForAdvance;
    private float advanceAtUnscaledTime;
    private bool tutorialFinished;

    public event Action<TutorialFlowStep> OnStepChanged;
    public event Action<TutorialFlowChapter> OnChapterChanged;
    public event Action OnTutorialFinished;

    public IReadOnlyList<TutorialFlowChapter> Chapters => chapters;
    public TutorialFlowChapter CurrentChapter => IsValidChapter(currentChapterIndex) ? chapters[currentChapterIndex] : null;
    public TutorialFlowStep CurrentStep => currentStep;
    public int CurrentChapterIndex => currentChapterIndex;
    public int CurrentStepIndex => currentStepIndex;

    private void Awake()
    {
        EnsureDefaultChapters();
        completionAudioSource = GetComponent<AudioSource>();
        if (completionAudioSource == null)
            completionAudioSource = gameObject.AddComponent<AudioSource>();
        completionAudioSource.playOnAwake = false;
        completionAudioSource.spatialBlend = 0f;
        if (completedStepSfx == null)
            completedStepSfx = Resources.Load<AudioClip>(TutorialStepCompleteAudioResourcePath);
    }

    private void Start()
    {
        if (IsValidChapter(0))
            PlayFromChapter(0);
    }

    private void Update()
    {
        if (stepWaitingForAdvance == null || Time.unscaledTime < advanceAtUnscaledTime)
            return;

        TutorialFlowStep completedStep = stepWaitingForAdvance;
        stepWaitingForAdvance = null;
        advanceAtUnscaledTime = 0f;
        AdvanceAfterCompletedStep(completedStep);
    }

    /// <summary>Adds a chapter at runtime and returns its index.</summary>
    public int AddChapter(TutorialFlowChapter chapter)
    {
        if (chapter == null)
            throw new ArgumentNullException(nameof(chapter));

        if (chapters == null)
            chapters = new List<TutorialFlowChapter>();

        chapters.Add(chapter);
        return chapters.Count - 1;
    }

    private void OnDestroy()
    {
        ExitCurrentStep();
    }

    /// <summary>Completes the current step and advances the flow.</summary>
    public void Next()
    {
        if (currentStep == null || currentStep.IsComplete || tutorialFinished)
            return;

        currentStep.Complete();
    }

    /// <summary>Restarts the current chapter from its first step.</summary>
    public void Back()
    {
        if (currentStep == null || !IsValidChapter(currentChapterIndex))
            return;

        RestartChapter(currentChapterIndex);
    }

    /// <summary>Skips to the next chapter, or finishes the tutorial if this is the last chapter.</summary>
    public void SkipChapter()
    {
        if (!IsValidChapter(currentChapterIndex) || tutorialFinished)
            return;

        int nextChapterIndex = currentChapterIndex + 1;
        if (!IsValidChapter(nextChapterIndex))
        {
            SkipAll();
            return;
        }

        BeginChapter(nextChapterIndex);
    }

    /// <summary>Marks the tutorial complete and loads the main game scene.</summary>
    public void SkipAll()
    {
        FinishTutorial();
    }

    /// <summary>Restarts the requested chapter from its first step.</summary>
    public void RestartChapter(int index)
    {
        if (!IsValidChapter(index) || tutorialFinished)
            return;

        ExitCurrentStep();
        chapters[index].ResetRuntimeStateForRestart();
        BeginChapter(index);
    }

    /// <summary>Starts or resumes the flow at the first step of the requested chapter.</summary>
    public void PlayFromChapter(int index)
    {
        if (!IsValidChapter(index) || tutorialFinished)
            return;

        BeginChapter(index);
    }

    private void EnsureDefaultChapters()
    {
        if (chapters == null)
            chapters = new List<TutorialFlowChapter>();
    }

    private void BeginChapter(int chapterIndex)
    {
        stepWaitingForAdvance = null;
        advanceAtUnscaledTime = 0f;
        if (!IsValidChapter(chapterIndex))
        {
            FinishTutorial();
            return;
        }

        EnterStep(chapterIndex, 0, true);
    }

    private void EnterStep(int chapterIndex, int stepIndex, bool chapterChanged)
    {
        ExitCurrentStep();

        while (IsValidChapter(chapterIndex))
        {
            IReadOnlyList<TutorialFlowStep> chapterSteps = chapters[chapterIndex].Steps;
            if (chapterSteps != null && chapterSteps.Count > 0)
            {
                if (stepIndex < 0 || stepIndex >= chapterSteps.Count)
                    return;

                bool shouldNotifyChapter = chapterChanged || currentChapterIndex != chapterIndex;
                currentChapterIndex = chapterIndex;
                currentStepIndex = stepIndex;
                if (shouldNotifyChapter)
                    OnChapterChanged?.Invoke(CurrentChapter);

                currentStep = chapterSteps[currentStepIndex];
                if (currentStep == null)
                    return;

                currentStep.OnCompleted -= HandleStepCompleted;
                currentStep.OnCompleted += HandleStepCompleted;
                currentStep.Enter();
                OnStepChanged?.Invoke(currentStep);
                return;
            }

            chapterIndex++;
            stepIndex = 0;
            chapterChanged = true;
        }

        FinishTutorial();
    }

    private void HandleStepCompleted(TutorialFlowStep completedStep)
    {
        if (tutorialFinished || completedStep != currentStep || !IsValidChapter(currentChapterIndex))
            return;

        stepWaitingForAdvance = completedStep;
        advanceAtUnscaledTime = Time.unscaledTime + CompletionFeedbackDuration;
        if (completedStepSfx != null && completionAudioSource != null)
            completionAudioSource.PlayOneShot(completedStepSfx);
    }

    private void AdvanceAfterCompletedStep(TutorialFlowStep completedStep)
    {
        if (tutorialFinished || completedStep != currentStep || !IsValidChapter(currentChapterIndex))
            return;

        int nextStepIndex = currentStepIndex + 1;
        if (nextStepIndex < chapters[currentChapterIndex].Steps.Count)
        {
            EnterStep(currentChapterIndex, nextStepIndex, false);
            return;
        }

        BeginChapter(currentChapterIndex + 1);
    }

    private void ExitCurrentStep()
    {
        if (currentStep == null)
            return;

        currentStep.OnCompleted -= HandleStepCompleted;
        currentStep.Exit();
        currentStep = null;
    }

    private bool IsValidChapter(int index)
    {
        return chapters != null && index >= 0 && index < chapters.Count;
    }

    private void FinishTutorial()
    {
        if (tutorialFinished)
            return;

        stepWaitingForAdvance = null;
        advanceAtUnscaledTime = 0f;
        tutorialFinished = true;
        ExitCurrentStep();
        PlayerPrefs.SetInt(TutorialCompletedPreferenceKey, 1);
        PlayerPrefs.Save();
        LeaderboardManager.CompleteTutorialForActiveSession();
        OnTutorialFinished?.Invoke();
        TutorialFlowStepMessageOverlay.QueueGameOpeningMessage();
        SceneManager.LoadScene(GameSceneName);
    }
}