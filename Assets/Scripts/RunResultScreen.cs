using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>Displays a full-screen rating after a run ends, without replacing the existing HUD layout.</summary>
[DisallowMultipleComponent]
public sealed class RunResultScreen : MonoBehaviour
{
    private const string HudCanvasObjectName = "HUDCanvas";
    private const string RatingConfigResourceName = "RatingConfig";
    private const string PrefabAssetPath = "Assets/Resources/RunResultScreen.prefab";
    private const float MinimumTapTargetSize = 90f;
    private const float LetterRevealDuration = 0.7f;
    private const float ComponentRowSpacing = 62f;
    private const float GreenScoreThreshold = 0.7f;
    private const float AmberScoreThreshold = 0.4f;
    private const float ObjectiveSummaryCenterX = 710f;
    private const float ObjectiveSummaryTitleY = 407f;
    private const float ObjectiveSummaryFirstRowY = 376f;
    private const float ObjectiveSummaryRowSpacing = 30f;
    private const float ObjectiveSummaryWidth = 480f;
    private const float ObjectiveSummaryTitleFontSize = 21f;
    private const float ObjectiveSummaryRowFontSize = 16f;
    private const float ObjectiveSummaryTitleHeight = 28f;
    private const float ObjectiveSummaryRowHeight = 24f;
    private const float ObjectiveResultsHeaderY = 445f;
    private const float MainObjectiveY = 360f;
    private const float ObjectiveResultsSectionY = 305f;
    private const float ObjectiveResultFirstRowY = 250f;
    private const float ObjectiveResultRowSpacing = 52f;
    private const float ObjectiveResultTotalY = -285f;
    private const float ObjectiveResultNextButtonY = -430f;
    private const float ObjectiveResultLabelX = -120f;
    private const float ObjectiveResultLabelWidth = 1120f;
    private const float ObjectiveResultPointsX = 650f;
    private const float ObjectiveResultPointsWidth = 210f;
    private const float ObjectiveResultRowFontSize = 25f;
    private const float ObjectiveResultPointsFontSize = 24f;
    private const string WellnessObjectiveLabel = "Protect the body's wellness";
    private const string BarriersObjectiveLabel = "Maintain barriers";
    private const string InfectionObjectiveLabel = "Clear infections before they escalate";

    private static readonly Color ScreenBackground = new Color(0.012f, 0.025f, 0.04f, 0.97f);
    private static readonly Color SecondaryTextColor = new Color(0.69f, 0.83f, 0.88f, 1f);
    private static readonly Color BarBackgroundColor = new Color(0.075f, 0.13f, 0.17f, 1f);
    private static readonly Color ButtonColor = new Color(0.04f, 0.35f, 0.4f, 1f);
    private static readonly Color GreenBarColor = new Color(0.2f, 0.78f, 0.36f, 1f);
    private static readonly Color AmberBarColor = new Color(1f, 0.66f, 0.16f, 1f);
    private static readonly Color RedBarColor = new Color(0.9f, 0.24f, 0.26f, 1f);
    private static readonly Color WinOutcomeColor = new Color(0.08f, 0.86f, 0.91f, 1f);
    private static readonly Color LossOutcomeColor = new Color(0.98f, 0.22f, 0.27f, 1f);
    private static readonly Color ObjectivePassColor = new Color(0.2f, 0.88f, 0.48f, 1f);
    private static readonly Color ObjectiveFailColor = new Color(0.98f, 0.3f, 0.34f, 1f);
    private static readonly Color[] ComponentColors =
    {
        new Color(0.1f, 0.82f, 0.71f, 1f),
        new Color(0.15f, 0.72f, 0.95f, 1f),
        new Color(0.92f, 0.62f, 0.18f, 1f),
        new Color(0.65f, 0.62f, 0.96f, 1f),
        new Color(0.93f, 0.43f, 0.35f, 1f)
    };

    private static readonly string[] ComponentNames =
    {
        "Wellness",
        "Responsiveness",
        "Neglect",
        "Efficiency",
        "Defense"
    };

    private static readonly string[] WeakestComponentTips =
    {
        "Clear infections before they drain wellness.",
        "Respond sooner: tap new infections right away.",
        "Infections left alone escalate every day.",
        "Match the cell to the pathogen.",
        "Hold your barriers and finish the QTEs."
    };

    private static readonly int[] WeakestComponentTieBreakOrder = { 4, 3, 2, 1, 0 };

    private RectTransform screenRoot;
    private RectTransform introContentRoot;
    private RectTransform objectivesResultContentRoot;
    private RectTransform ratingContentRoot;
    private TextMeshProUGUI gradeLabel;
    private CanvasGroup gradeCanvasGroup;
    private TMP_FontAsset displayFont;
    private GameObject legacyGameOverPanel;
    private bool initialized;

    /// <summary>Creates the result screen prefab instance and shows the calculated run rating.</summary>
    public static void Show(WellnessManager wellnessManager, WellnessRunResult runResult)
    {
        if (TutorialConfig.IsTutorialModeActive)
            return;

        if (wellnessManager == null)
        {
            Debug.LogWarning("[RunResultScreen] Cannot show results without a WellnessManager.");
            return;
        }

        RunStats runStats = RunStats.Instance;
        RatingConfig ratingConfig = Resources.Load<RatingConfig>(RatingConfigResourceName);
        DayCounterUI dayCounter = FindFirstObjectByType<DayCounterUI>();
        string difficulty = DifficultySettings.CurrentStats != null
            ? DifficultySettings.CurrentStats.difficultyName
            : "Unknown";
        float targetDays = dayCounter != null ? dayCounter.TotalGameDays : 14f;
        RatingCalculator.RatingResult rating = RatingCalculator.Evaluate(
            runStats,
            difficulty,
            targetDays,
            ratingConfig);

        GameObject canvasObject = GameObject.Find(HudCanvasObjectName);
        Canvas canvas = canvasObject != null ? canvasObject.GetComponent<Canvas>() : null;
        if (canvas == null)
        {
            Debug.LogWarning("[RunResultScreen] HUDCanvas was not found; results were calculated but cannot be displayed.");
            return;
        }

        GameObject prefab = Resources.Load<GameObject>("RunResultScreen");
        if (prefab == null)
        {
            Debug.LogError("[RunResultScreen] Resources/RunResultScreen.prefab was not found.");
            return;
        }

        GameObject legacyPanel = FindLegacyGameOverPanel(canvas);
        if (legacyPanel != null)
            legacyPanel.SetActive(false);

        RunResultScreen screen = Instantiate(prefab).GetComponent<RunResultScreen>();
        if (screen == null)
        {
            Debug.LogError("[RunResultScreen] The result prefab requires a RunResultScreen component.");
            return;
        }

        screen.transform.SetParent(canvas.transform, false);
        screen.Initialize(wellnessManager, runResult, rating, difficulty, targetDays, legacyPanel);
    }

    private void Initialize(
        WellnessManager wellnessManager,
        WellnessRunResult runResult,
        RatingCalculator.RatingResult rating,
        string difficulty,
        float targetDays,
        GameObject hiddenLegacyGameOverPanel)
    {
        if (initialized)
            return;
        initialized = true;
        legacyGameOverPanel = hiddenLegacyGameOverPanel;

        screenRoot = transform as RectTransform;
        if (screenRoot == null)
        {
            Debug.LogError("[RunResultScreen] The prefab root must have a RectTransform.", this);
            return;
        }
        screenRoot.anchorMin = Vector2.zero;
        screenRoot.anchorMax = Vector2.one;
        screenRoot.pivot = new Vector2(0.5f, 0.5f);
        screenRoot.anchoredPosition = Vector2.zero;
        screenRoot.offsetMin = Vector2.zero;
        screenRoot.offsetMax = Vector2.zero;

        displayFont = Resources.Load<TMP_FontAsset>("BankGothicMediumSDF");
        CreateVisuals(wellnessManager, runResult, rating, difficulty, targetDays);
    }

    private void CreateVisuals(
        WellnessManager wellnessManager,
        WellnessRunResult runResult,
        RatingCalculator.RatingResult rating,
        string difficulty,
        float targetDays)
    {
        Image background = gameObject.GetComponent<Image>();
        if (background == null)
            background = gameObject.AddComponent<Image>();
        background.color = ScreenBackground;
        background.raycastTarget = true;

        CanvasGroup overlayCanvasGroup = GetComponent<CanvasGroup>();
        if (overlayCanvasGroup == null)
            overlayCanvasGroup = gameObject.AddComponent<CanvasGroup>();
        overlayCanvasGroup.blocksRaycasts = true;
        overlayCanvasGroup.interactable = true;

        introContentRoot = CreateRect("Outcome Content", screenRoot);
        SetFullScreenRect(introContentRoot);
        objectivesResultContentRoot = CreateRect("Objectives Result Content", screenRoot);
        SetFullScreenRect(objectivesResultContentRoot);
        ratingContentRoot = CreateRect("Rating Content", screenRoot);
        SetFullScreenRect(ratingContentRoot);
        introContentRoot.gameObject.SetActive(true);
        objectivesResultContentRoot.gameObject.SetActive(false);
        ratingContentRoot.gameObject.SetActive(false);

        bool isVictory = runResult == WellnessRunResult.PerfectWin || runResult == WellnessRunResult.Win;
        string outcome = isVictory ? "YOU WON" : "YOU LOST";
        CreateText(outcome, 62f, isVictory ? WinOutcomeColor : LossOutcomeColor, new Vector2(0f, 110f), new Vector2(1000f, 110f),
            FontStyles.Bold, TextAlignmentOptions.Center, introContentRoot);
        CreateButton("NEXT", new Vector2(0f, -50f), isVictory ? ShowObjectiveResults : ShowRating, introContentRoot);

        if (isVictory)
            CreateObjectivesResult(wellnessManager);

        CreateText("RUN COMPLETE", 34f, SecondaryTextColor, new Vector2(0f, 465f), new Vector2(1200f, 58f), FontStyles.Bold, TextAlignmentOptions.Center, ratingContentRoot);

        gradeCanvasGroup = CreateUiObject("Grade", ratingContentRoot).AddComponent<CanvasGroup>();
        RectTransform gradeRect = gradeCanvasGroup.GetComponent<RectTransform>();
        SetCenteredRect(gradeRect, new Vector2(-555f, 115f), new Vector2(430f, 390f));
        gradeLabel = gradeCanvasGroup.gameObject.AddComponent<TextMeshProUGUI>();
        ApplyFont(gradeLabel);
        gradeLabel.text = rating.Letter;
        gradeLabel.fontSize = 320f;
        gradeLabel.fontStyle = FontStyles.Bold;
        gradeLabel.alignment = TextAlignmentOptions.Center;
        gradeLabel.color = GetGradeColor(rating.Letter);
        gradeLabel.raycastTarget = false;
        gradeCanvasGroup.alpha = 0f;

        CreateText("PERFORMANCE SCORE", 28f, SecondaryTextColor, new Vector2(115f, 300f), new Vector2(700f, 50f), FontStyles.Bold, TextAlignmentOptions.Left);
        string performanceScoreText = rating.IsTooShortToRate
            ? "Run too short to rate"
            : Mathf.RoundToInt(rating.PerformanceScore).ToString() + " / 100";
        float performanceScoreFontSize = rating.IsTooShortToRate ? 36f : 72f;
        CreateText(performanceScoreText, performanceScoreFontSize, Color.white, new Vector2(115f, 230f), new Vector2(700f, 86f), FontStyles.Bold, TextAlignmentOptions.Left);
        CreateText("TOTAL SCORE", 26f, SecondaryTextColor, new Vector2(115f, 154f), new Vector2(310f, 44f), FontStyles.Bold, TextAlignmentOptions.Left);
        CreateText(rating.TotalScore.ToString("N0"), 42f, Color.white, new Vector2(420f, 154f), new Vector2(390f, 50f), FontStyles.Bold, TextAlignmentOptions.Left);

        RunStats runStats = RunStats.Instance;
        float daysSurvived = runStats != null ? runStats.GetRatingSnapshot().daysSurvived : 0f;
        string detailLine = $"DIFFICULTY  {difficulty}      DAYS SURVIVED  {daysSurvived:0.##} / {targetDays:0.##}";
        CreateText(detailLine, 26f, SecondaryTextColor, new Vector2(115f, 100f), new Vector2(830f, 48f), FontStyles.Bold, TextAlignmentOptions.Left);

        float[] componentScores =
        {
            rating.WellnessScore,
            rating.ResponsivenessScore,
            rating.NeglectScore,
            rating.EfficiencyScore,
            rating.DefenseScore
        };
        for (int index = 0; index < ComponentNames.Length; index++)
            CreateRatingBar(ComponentNames[index], componentScores[index], new Vector2(0f, 8f - index * ComponentRowSpacing));

        CreateObjectiveSummary(rating);

        string weakestComponent = GetWeakestComponentName(componentScores);
        string weakestTip = GetWeakestComponentTip(weakestComponent);
        CreateText("FOCUS NEXT RUN: " + weakestComponent.ToUpperInvariant(), 33f, GetWeakestColor(weakestComponent),
            new Vector2(60f, -320f), new Vector2(1100f, 44f), FontStyles.Bold, TextAlignmentOptions.Left);
        CreateText(weakestTip, 31f, Color.white, new Vector2(60f, -366f), new Vector2(1100f, 46f), FontStyles.Normal, TextAlignmentOptions.Left);

        CreateButton("RETRY", new Vector2(-190f, -480f), () => CloseAndRun(wellnessManager.RestartRun), ratingContentRoot);
        CreateButton("MAIN MENU", new Vector2(190f, -480f), () => CloseAndRun(wellnessManager.ReturnToMainMenu), ratingContentRoot);
    }
    private void CreateObjectivesResult(WellnessManager wellnessManager)
    {
        CreateText("OBJECTIVE RESULTS", 38f, SecondaryTextColor,
            new Vector2(0f, ObjectiveResultsHeaderY), new Vector2(1200f, 58f),
            FontStyles.Bold, TextAlignmentOptions.Center, objectivesResultContentRoot);

        float wellnessThreshold = wellnessManager != null ? wellnessManager.WinThreshold : 50f;
        string mainObjectiveCheck = "<color=#" + ColorUtility.ToHtmlStringRGB(ObjectivePassColor) + ">✓</color>";
        string mainObjectiveText = mainObjectiveCheck + " MAIN OBJECTIVE  Survive the run with at least " +
            Mathf.RoundToInt(wellnessThreshold) + " wellness.";
        CreateText("Main Objective Result", 29f, Color.white,
            new Vector2(0f, MainObjectiveY), new Vector2(1560f, 48f),
            FontStyles.Bold, TextAlignmentOptions.Center, objectivesResultContentRoot).text = mainObjectiveText;

        CreateText("ADDITIONAL OBJECTIVES", 25f, SecondaryTextColor,
            new Vector2(0f, ObjectiveResultsSectionY), new Vector2(1200f, 42f),
            FontStyles.Bold, TextAlignmentOptions.Center, objectivesResultContentRoot);

        ObjectiveTracker tracker = ObjectiveTracker.Instance;
        if (tracker == null)
            tracker = FindFirstObjectByType<ObjectiveTracker>();

        int objectiveBonus = tracker != null ? tracker.GetTotalBonus() : 0;
        if (tracker != null)
        {
            int rowIndex = 0;
            foreach (ObjectiveTracker.Objective objective in tracker.Objectives)
            {
                bool completed = objective.Completed;
                int earnedPoints = completed ? tracker.GetPoints(objective.Id) : 0;
                Color statusColor = completed ? ObjectivePassColor : ObjectiveFailColor;
                string statusMark = completed ? "✓" : "✗";
                string statusMarkup = "<color=#" + ColorUtility.ToHtmlStringRGB(statusColor) + ">" + statusMark +
                    "</color>  " + objective.DisplayName;
                float rowY = ObjectiveResultFirstRowY - rowIndex * ObjectiveResultRowSpacing;

                CreateText("Objective Result - " + objective.Id, ObjectiveResultRowFontSize, Color.white,
                    new Vector2(ObjectiveResultLabelX, rowY), new Vector2(ObjectiveResultLabelWidth, 42f),
                    FontStyles.Normal, TextAlignmentOptions.Left, objectivesResultContentRoot).text = statusMarkup;
                CreateText("Objective Points - " + objective.Id, ObjectiveResultPointsFontSize, Color.white,
                    new Vector2(ObjectiveResultPointsX, rowY), new Vector2(ObjectiveResultPointsWidth, 42f),
                    FontStyles.Bold, TextAlignmentOptions.Right, objectivesResultContentRoot).text = FormatObjectivePoints(earnedPoints);
                rowIndex++;
            }
        }
        else
        {
            Debug.LogWarning("[RunResultScreen] ObjectiveTracker was not found; objective results will show no bonus.", this);
        }

        CreateText("Objective Bonus", 42f, WinOutcomeColor,
            new Vector2(0f, ObjectiveResultTotalY), new Vector2(1000f, 58f),
            FontStyles.Bold, TextAlignmentOptions.Center, objectivesResultContentRoot).text = "Objective bonus +" + objectiveBonus;
        CreateButton("NEXT", new Vector2(0f, ObjectiveResultNextButtonY), ShowRating, objectivesResultContentRoot);
    }

    private static string FormatObjectivePoints(int points)
    {
        return points == 1 ? "1 pt" : points + " pts";
    }



    private void CreateObjectiveSummary(RatingCalculator.RatingResult rating)
    {
        CreateText("OBJECTIVES", ObjectiveSummaryTitleFontSize, SecondaryTextColor,
            new Vector2(ObjectiveSummaryCenterX, ObjectiveSummaryTitleY),
            new Vector2(ObjectiveSummaryWidth, ObjectiveSummaryTitleHeight),
            FontStyles.Bold, TextAlignmentOptions.Left);

        float infectionScore = Mathf.Clamp01(0.5f * (rating.ResponsivenessScore + rating.NeglectScore));
        CreateObjectiveSummaryRow(WellnessObjectiveLabel, rating.WellnessScore, 0);
        CreateObjectiveSummaryRow(BarriersObjectiveLabel, rating.DefenseScore, 1);
        CreateObjectiveSummaryRow(InfectionObjectiveLabel, infectionScore, 2);
    }

    private void CreateObjectiveSummaryRow(string label, float score, int rowIndex)
    {
        float rowY = ObjectiveSummaryFirstRowY - rowIndex * ObjectiveSummaryRowSpacing;
        CreateText("Objective - " + label, ObjectiveSummaryRowFontSize, Color.white,
            new Vector2(ObjectiveSummaryCenterX, rowY),
            new Vector2(ObjectiveSummaryWidth, ObjectiveSummaryRowHeight),
            FontStyles.Normal, TextAlignmentOptions.Left).text = FormatObjectiveSummaryLine(label, score);
    }

    private static string FormatObjectiveSummaryLine(string label, float score)
    {
        int percentage = Mathf.RoundToInt(Mathf.Clamp01(score) * 100f);
        bool passed = score >= GreenScoreThreshold;
        string indicator = passed ? "✔" : "✘";
        string indicatorColor = ColorUtility.ToHtmlStringRGB(passed ? GreenBarColor : RedBarColor);
        return "<color=#" + indicatorColor + ">" + indicator + "</color> " + label + ": " + percentage + "%";
    }

    private void CreateRatingBar(string label, float score, Vector2 position)
    {
        CreateText(label.ToUpperInvariant(), 31f, Color.white, position + new Vector2(-45f, 0f), new Vector2(340f, 44f), FontStyles.Bold, TextAlignmentOptions.Left);
        CreateText(Mathf.RoundToInt(Mathf.Clamp01(score) * 100f) + "%", 30f, SecondaryTextColor,
            position + new Vector2(715f, 0f), new Vector2(150f, 44f), FontStyles.Bold, TextAlignmentOptions.Right);

        RectTransform barRect = CreateRect("Bar - " + label, ratingContentRoot);
        SetCenteredRect(barRect, position + new Vector2(390f, 0f), new Vector2(480f, 18f));
        Image barBackground = barRect.gameObject.AddComponent<Image>();
        barBackground.color = BarBackgroundColor;
        barBackground.raycastTarget = false;

        RectTransform fillRect = CreateRect("Fill", barRect);
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = new Vector2(Mathf.Clamp01(score), 1f);
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;
        Image fill = fillRect.gameObject.AddComponent<Image>();
        fill.color = GetRatingBarColor(score);
        fill.raycastTarget = false;
    }

    private void ShowObjectiveResults()
    {
        introContentRoot.gameObject.SetActive(false);
        objectivesResultContentRoot.gameObject.SetActive(true);
    }

    private void ShowRating()
    {
        introContentRoot.gameObject.SetActive(false);
        objectivesResultContentRoot.gameObject.SetActive(false);
        ratingContentRoot.gameObject.SetActive(true);
        StartCoroutine(RevealGrade());
    }

    private void CloseAndRun(UnityEngine.Events.UnityAction action)
    {
        if (legacyGameOverPanel != null)
            legacyGameOverPanel.SetActive(false);
        if (gameObject.activeSelf)
            gameObject.SetActive(false);
        action?.Invoke();
    }

    private void CreateButton(string label, Vector2 position, UnityEngine.Events.UnityAction action, RectTransform parent = null)
    {
        RectTransform buttonParent = parent != null ? parent : ratingContentRoot;
        GameObject buttonObject = CreateUiObject(label + " Button", buttonParent);
        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        SetCenteredRect(buttonRect, position, new Vector2(350f, MinimumTapTargetSize));
        Image buttonImage = buttonObject.AddComponent<Image>();
        buttonImage.color = ButtonColor;
        Button button = buttonObject.AddComponent<Button>();
        button.targetGraphic = buttonImage;
        button.onClick.AddListener(action);

        TextMeshProUGUI buttonLabel = CreateText(label, 38f, Color.white, Vector2.zero,
            new Vector2(334f, MinimumTapTargetSize - 8f), FontStyles.Bold, TextAlignmentOptions.Center, buttonRect);
        buttonLabel.raycastTarget = false;
    }

    private TextMeshProUGUI CreateText(
        string objectName,
        float fontSize,
        Color color,
        Vector2 position,
        Vector2 size,
        FontStyles style,
        TextAlignmentOptions alignment,
        RectTransform parent = null)
    {
        RectTransform parentRect = parent != null ? parent : (ratingContentRoot != null ? ratingContentRoot : screenRoot);
        GameObject textObject = CreateUiObject(objectName, parentRect);
        RectTransform textRect = textObject.GetComponent<RectTransform>();
        SetCenteredRect(textRect, position, size);
        TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
        ApplyFont(text);
        text.text = objectName;
        text.fontSize = fontSize;
        text.fontStyle = style;
        text.color = color;
        text.alignment = alignment;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.overflowMode = TextOverflowModes.Ellipsis;
        text.raycastTarget = false;
        return text;
    }

    private void ApplyFont(TMP_Text text)
    {
        if (displayFont != null)
            text.font = displayFont;
    }

    private static GameObject CreateUiObject(string objectName, RectTransform parent)
    {
        GameObject child = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer));
        child.transform.SetParent(parent, false);
        return child;
    }

    private static RectTransform CreateRect(string objectName, RectTransform parent)
    {
        return CreateUiObject(objectName, parent).GetComponent<RectTransform>();
    }

    private static void SetFullScreenRect(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.localScale = Vector3.one;
    }

    private static void SetCenteredRect(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        rect.localScale = Vector3.one;
    }

    private IEnumerator RevealGrade()
    {
        float elapsed = 0f;
        while (elapsed < LetterRevealDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(elapsed / LetterRevealDuration);
            float eased = 1f - Mathf.Pow(1f - progress, 3f);
            gradeCanvasGroup.alpha = eased;
            gradeCanvasGroup.transform.localScale = Vector3.one * Mathf.Lerp(0.55f, 1f, eased);
            yield return null;
        }
        gradeCanvasGroup.alpha = 1f;
        gradeCanvasGroup.transform.localScale = Vector3.one;
    }

    private static Color GetGradeColor(string grade)
    {
        switch (grade)
        {
            case "S": return new Color(1f, 0.78f, 0.18f, 1f);
            case "A": return new Color(0.12f, 0.88f, 0.65f, 1f);
            case "B": return new Color(0.16f, 0.76f, 0.98f, 1f);
            case "C": return new Color(1f, 0.62f, 0.22f, 1f);
            default: return new Color(0.98f, 0.28f, 0.3f, 1f);
        }
    }

    private static GameObject FindLegacyGameOverPanel(Canvas canvas)
    {
        Transform outcomePanel = canvas.transform.Find("WellnessOutcomePanel");
        if (outcomePanel != null)
            return outcomePanel.gameObject;

        TextMeshProUGUI[] tmpTexts = canvas.GetComponentsInChildren<TextMeshProUGUI>(true);
        for (int index = 0; index < tmpTexts.Length; index++)
        {
            if (!IsLegacyGameOverMessage(tmpTexts[index].text))
                continue;

            Transform candidate = tmpTexts[index].transform;
            while (candidate != null && candidate != canvas.transform)
            {
                if (HasDescendantLabel(candidate, "Restart")
                    && (HasDescendantLabel(candidate, "Back to Menu") || HasDescendantLabel(candidate, "Back to Main Menu")))
                    return candidate.gameObject;
                candidate = candidate.parent;
            }
        }

        Text[] legacyTexts = canvas.GetComponentsInChildren<Text>(true);
        for (int index = 0; index < legacyTexts.Length; index++)
        {
            if (!IsLegacyGameOverMessage(legacyTexts[index].text))
                continue;

            Transform candidate = legacyTexts[index].transform;
            while (candidate != null && candidate != canvas.transform)
            {
                if (HasDescendantLabel(candidate, "Restart")
                    && (HasDescendantLabel(candidate, "Back to Menu") || HasDescendantLabel(candidate, "Back to Main Menu")))
                    return candidate.gameObject;
                candidate = candidate.parent;
            }
        }

        return null;
    }

    private static bool IsLegacyGameOverMessage(string value)
    {
        return !string.IsNullOrEmpty(value)
            && value.IndexOf("Your human has reached a critical state", System.StringComparison.OrdinalIgnoreCase) >= 0
            && value.IndexOf("Game over", System.StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private static bool HasDescendantLabel(Transform root, string expectedLabel)
    {
        TextMeshProUGUI[] tmpTexts = root.GetComponentsInChildren<TextMeshProUGUI>(true);
        for (int index = 0; index < tmpTexts.Length; index++)
        {
            if (tmpTexts[index].text.IndexOf(expectedLabel, System.StringComparison.OrdinalIgnoreCase) >= 0)
                return true;
        }

        Text[] legacyTexts = root.GetComponentsInChildren<Text>(true);
        for (int index = 0; index < legacyTexts.Length; index++)
        {
            if (legacyTexts[index].text.IndexOf(expectedLabel, System.StringComparison.OrdinalIgnoreCase) >= 0)
                return true;
        }
        return false;
    }

    private static Color GetRatingBarColor(float score)
    {
        float normalizedScore = Mathf.Clamp01(score);
        if (normalizedScore >= GreenScoreThreshold)
            return GreenBarColor;
        if (normalizedScore >= AmberScoreThreshold)
            return AmberBarColor;
        return RedBarColor;
    }

    private static string GetWeakestComponentName(float[] componentScores)
    {
        int weakestIndex = WeakestComponentTieBreakOrder[0];
        for (int orderIndex = 1; orderIndex < WeakestComponentTieBreakOrder.Length; orderIndex++)
        {
            int candidateIndex = WeakestComponentTieBreakOrder[orderIndex];
            if (componentScores[candidateIndex] < componentScores[weakestIndex])
                weakestIndex = candidateIndex;
        }
        return ComponentNames[weakestIndex];
    }

    private static Color GetWeakestColor(string weakestComponent)
    {
        for (int index = 0; index < ComponentNames.Length; index++)
        {
            if (string.Equals(ComponentNames[index], weakestComponent, System.StringComparison.OrdinalIgnoreCase))
                return ComponentColors[index];
        }
        return Color.white;
    }

    private static string GetWeakestComponentTip(string weakestComponent)
    {
        for (int index = 0; index < ComponentNames.Length; index++)
        {
            if (string.Equals(ComponentNames[index], weakestComponent, System.StringComparison.OrdinalIgnoreCase))
                return WeakestComponentTips[index];
        }
        return "Focus on improving your weakest component.";
    }

#if UNITY_EDITOR
    [InitializeOnLoadMethod]
    private static void EnsurePrefabAssetExists()
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(PrefabAssetPath) != null)
            return;

        GameObject prefabRoot = new GameObject(
            "RunResultScreen",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image),
            typeof(RunResultScreen));
        prefabRoot.layer = 5;
        Image background = prefabRoot.GetComponent<Image>();
        background.color = ScreenBackground;
        background.raycastTarget = true;
        PrefabUtility.SaveAsPrefabAsset(prefabRoot, PrefabAssetPath);
        DestroyImmediate(prefabRoot);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }
#endif
}
