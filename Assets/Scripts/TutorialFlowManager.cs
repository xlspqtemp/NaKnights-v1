using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Runs ordered TutorialFlow chapters and steps.</summary>
public sealed class TutorialFlowManager : MonoBehaviour
{
    private const string GameSceneName = "Game";
    private const string TutorialCompletedPreferenceKey = "tutorialCompleted";

    [SerializeReference] private List<TutorialFlowChapter> chapters = new List<TutorialFlowChapter>();

    private int currentChapterIndex = -1;
    private int currentStepIndex = -1;
    private TutorialFlowStep currentStep;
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
    }

    private void Start()
    {
        PlayFromChapter(0);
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

    /// <summary>Returns to the prior step for messages, or restarts the chapter for other step types.</summary>
    public void Back()
    {
        if (currentStep == null || !IsValidChapter(currentChapterIndex))
            return;

        if (!(currentStep is TutorialFlowMessageStep))
        {
            RestartChapter(currentChapterIndex);
            return;
        }

        if (currentStepIndex > 0)
        {
            EnterStep(currentChapterIndex, currentStepIndex - 1, false);
            return;
        }

        if (currentChapterIndex > 0)
        {
            int previousChapterIndex = currentChapterIndex - 1;
            int previousStepIndex = chapters[previousChapterIndex].Steps.Count - 1;
            if (previousStepIndex >= 0)
                EnterStep(previousChapterIndex, previousStepIndex, true);
        }
        else
        {
            RestartChapter(currentChapterIndex);
        }
    }

    /// <summary>Skips the current chapter when it is chapter 2 or later.</summary>
    public void SkipChapter()
    {
        if (currentChapterIndex <= 0 || tutorialFinished)
            return;

        BeginChapter(currentChapterIndex + 1);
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
        if (chapters != null && chapters.Count > 0)
            return;

        chapters = new List<TutorialFlowChapter>
        {
            CreateChapter("Train and Deploy!", "Placeholder: learn how training and deployment work.", "Placeholder: review the training controls."),
            CreateChapter("Maintaining Barriers!", "Placeholder: learn how barriers protect each system.", "Placeholder: review barrier maintenance."),
            CreateChapter("Fixing QTEs!", "Placeholder: learn how to respond to QTEs.", "Placeholder: review the available QTE responses."),
            CreateChapter("The Real Training!", "Placeholder: prepare for the full training run.", "Placeholder: complete the final training overview.")
        };
    }

    private TutorialFlowChapter CreateChapter(string name, string firstMessage, string secondMessage)
    {
        return new TutorialFlowChapter(name, new List<TutorialFlowStep>
        {
            new TutorialFlowMessageStep(firstMessage),
            new TutorialFlowMessageStep(secondMessage)
        });
    }

    private void BeginChapter(int chapterIndex)
    {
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

        tutorialFinished = true;
        ExitCurrentStep();
        PlayerPrefs.SetInt(TutorialCompletedPreferenceKey, 1);
        PlayerPrefs.Save();
        LeaderboardManager.CompleteTutorialForActiveSession();
        OnTutorialFinished?.Invoke();
        SceneManager.LoadScene(GameSceneName);
    }
}