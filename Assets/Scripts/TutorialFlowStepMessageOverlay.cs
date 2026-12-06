using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Displays tutorial messages and in-panel navigation controls.</summary>
public sealed class TutorialFlowStepMessageOverlay : MonoBehaviour
{
    private const float MaximumPanelWidth = 450f;
    private const float MinimumPanelHeight = 118f;
    private const float PanelScreenPadding = 14f;
    private const float TopScreenFraction = 0.10f;
    private const float BottomScreenFraction = 0.10f;
    private const float FadeDuration = 0.22f;
    private const float PanelPadding = 14f;
    private const float CounterStripHeight = 22f;
    private const float ButtonHeight = 34f;
    private const float ButtonGap = 6f;
    private const float BorderThickness = 1.5f;
    private const float WelcomePanelWidthFraction = 0.69f;
    private const float WelcomePanelHeightFraction = 0.73f;
    private const float WelcomeButtonWidthFraction = 0.17f;
    private const float WelcomeButtonHeightFraction = 0.09f;
    private const float WelcomeAccentWidth = 0.52f;
    private const float WelcomeAccentHeightFraction = 0.003f;
    private const float WelcomeButtonLabelFontSize = 18f;
    private const float WelcomeFontSizeFraction = 0.030f;
    private const int MessageFontSize = 24;
    private const int MinimumWelcomeFontSize = 24;
    private const int MaximumWelcomeFontSize = 42;
    private const int ButtonFontSize = 12;
    private const int CounterFontSize = 11;
    private const int ChapterLabelFontSize = 12;
    private const float GameOpeningMessageDuration = 10f;
    private const string BankGothicFontResourcePath = "BankGothicMediumBT";
    private const string GameOpeningMessage = "Keep the body healthy! Clear infections and maintain your barriers! Your performance will be rated after. Good luck!";
    private static bool showGameOpeningMessageAfterLoad;
    private static readonly Color PanelBorderColor = new Color(0.0f, 0.87f, 0.84f, 0.95f);
    private static readonly Color PanelBackgroundColor = new Color(0.012f, 0.10f, 0.13f, 0.96f);
    private static readonly Color WelcomePanelBackgroundColor = new Color(0.0f, 0.31f, 0.28f, 0.82f);
    private static readonly Color SuccessPanelBorderColor = new Color(0.32f, 1f, 0.44f, 1f);
    private static readonly Color SuccessPanelBackgroundColor = new Color(0.025f, 0.24f, 0.075f, 0.96f);
    private static readonly Color SuccessWelcomeBackgroundColor = new Color(0.025f, 0.34f, 0.11f, 0.92f);
    private static readonly Color PrimaryButtonColor = new Color(0.0f, 0.67f, 0.65f, 1f);
    private static readonly Color SecondaryButtonColor = new Color(0.025f, 0.31f, 0.33f, 1f);
    private static readonly Color CounterColor = new Color(0.31f, 0.96f, 0.91f, 1f);

    [SerializeField] private TutorialFlowManager tutorialFlowManager;
    [SerializeField] private TutorialFlowDebugOverlay buttonRouter;
    [SerializeField] private Font panelFont;

    private string message;
    private string pendingMessage;
    private TutorialFlowMessagePosition messagePosition = TutorialFlowMessagePosition.Top;
    private TutorialFlowMessagePosition pendingMessagePosition = TutorialFlowMessagePosition.Top;
    private float fadeAlpha;
    private bool fadingOut;
    private GUIStyle messageStyle;
    private GUIStyle buttonLabelStyle;
    private GUIStyle counterStyle;
    private GUIStyle chapterLabelStyle;
    private GUIStyle welcomeCallToActionStyle;
    private float temporaryMessageEndTime;

    /// <summary>Queues the one-time top-of-screen reminder for the Game scene.</summary>
    public static void QueueGameOpeningMessage()
    {
        showGameOpeningMessageAfterLoad = true;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void RegisterGameOpeningMessageSceneListener()
    {
        SceneManager.sceneLoaded -= HandleGameOpeningMessageSceneLoaded;
        SceneManager.sceneLoaded += HandleGameOpeningMessageSceneLoaded;
    }

    private static void HandleGameOpeningMessageSceneLoaded(Scene scene, LoadSceneMode loadSceneMode)
    {
        if (!showGameOpeningMessageAfterLoad || scene.name != "Game")
            return;

        showGameOpeningMessageAfterLoad = false;
        GameObject overlayObject = new GameObject("TutorialGameOpeningMessage");
        TutorialFlowStepMessageOverlay overlay = overlayObject.AddComponent<TutorialFlowStepMessageOverlay>();
        overlay.tutorialFlowManager = null;
        overlay.buttonRouter = null;
        overlay.panelFont = Resources.Load<Font>(BankGothicFontResourcePath);
        if (overlay.panelFont == null)
            Debug.LogWarning("Bank Gothic font was not found at Resources/" + BankGothicFontResourcePath + ".ttf");
        overlay.ShowMessage(GameOpeningMessage);
        overlay.temporaryMessageEndTime = Time.unscaledTime + GameOpeningMessageDuration;
    }

    private Texture2D roundedCornerTexture;

    /// <summary>Shows the supplied step message.</summary>
    public void ShowMessage(string text)
    {
        temporaryMessageEndTime = 0f;
        if (string.IsNullOrEmpty(text))
        {
            ClearMessage();
            return;
        }

        TutorialFlowMessagePosition requestedPosition = tutorialFlowManager != null && tutorialFlowManager.CurrentStep != null
            ? tutorialFlowManager.CurrentStep.MessagePosition
            : TutorialFlowMessagePosition.Top;

        if (string.IsNullOrEmpty(message) || (fadeAlpha <= 0f && !fadingOut))
        {
            message = text;
            messagePosition = requestedPosition;
            fadeAlpha = 0f;
            fadingOut = false;
            pendingMessage = null;
            return;
        }

        if (message == text && messagePosition == requestedPosition && !fadingOut)
            return;

        pendingMessage = text;
        pendingMessagePosition = requestedPosition;
        fadingOut = true;
    }

    /// <summary>Fades out and hides the current step message.</summary>
    public void ClearMessage()
    {
        pendingMessage = null;
        if (!string.IsNullOrEmpty(message))
            fadingOut = true;
    }

    private void Awake()
    {
        if (tutorialFlowManager == null)
            tutorialFlowManager = GetComponent<TutorialFlowManager>();
        if (tutorialFlowManager == null)
            tutorialFlowManager = FindFirstObjectByType<TutorialFlowManager>();
        if (buttonRouter == null)
            buttonRouter = GetComponent<TutorialFlowDebugOverlay>();
    }

    private void OnDestroy()
    {
        if (roundedCornerTexture != null)
            Destroy(roundedCornerTexture);
    }

    private void Update()
    {
        if (temporaryMessageEndTime > 0f && Time.unscaledTime >= temporaryMessageEndTime)
        {
            temporaryMessageEndTime = 0f;
            ClearMessage();
        }

        float fadeStep = Time.unscaledDeltaTime / FadeDuration;
        if (fadingOut)
        {
            fadeAlpha = Mathf.MoveTowards(fadeAlpha, 0f, fadeStep);
            if (fadeAlpha <= 0f)
            {
                if (!string.IsNullOrEmpty(pendingMessage))
                {
                    message = pendingMessage;
                    messagePosition = pendingMessagePosition;
                    pendingMessage = null;
                    fadingOut = false;
                }
                else
                {
                    message = null;
                    fadingOut = false;
                }
            }
        }
        else if (!string.IsNullOrEmpty(message))
        {
            fadeAlpha = Mathf.MoveTowards(fadeAlpha, 1f, fadeStep);
        }
    }

    private void OnGUI()
    {
        if (string.IsNullOrEmpty(message) || fadeAlpha <= 0f)
            return;

        EnsureStyles();
        TutorialFlowMessagePosition position = messagePosition;
        bool isChapterOneWelcome = position == TutorialFlowMessagePosition.Center &&
            tutorialFlowManager != null && tutorialFlowManager.CurrentChapter != null &&
            tutorialFlowManager.CurrentChapter.Name == "Train and Deploy!" &&
            tutorialFlowManager.CurrentStepIndex == 0;
        bool isTutorialCompletion = position == TutorialFlowMessagePosition.Center &&
            tutorialFlowManager != null && tutorialFlowManager.CurrentChapter != null &&
            tutorialFlowManager.CurrentChapter.Name == "The real training!" &&
            tutorialFlowManager.CurrentStep is TutorialFlowMessageStep &&
            tutorialFlowManager.CurrentStepIndex == tutorialFlowManager.CurrentChapter.Steps.Count - 1;
        bool isLargeWelcomePanel = isChapterOneWelcome || isTutorialCompletion;

        float panelWidth = isLargeWelcomePanel
            ? Mathf.Min(Screen.width * WelcomePanelWidthFraction, Screen.width - PanelScreenPadding * 2f)
            : Mathf.Min(MaximumPanelWidth, Screen.width - PanelScreenPadding * 2f);
        float contentWidth = Mathf.Max(160f, panelWidth - (isLargeWelcomePanel ? panelWidth * 0.19f : PanelPadding * 2f));
        GUIStyle activeMessageStyle = messageStyle;
        activeMessageStyle.fontSize = isLargeWelcomePanel
            ? Mathf.Clamp(Mathf.RoundToInt(Screen.width * WelcomeFontSizeFraction), MinimumWelcomeFontSize, MaximumWelcomeFontSize)
            : MessageFontSize;
        activeMessageStyle.alignment = isChapterOneWelcome ? TextAnchor.UpperLeft : TextAnchor.MiddleCenter;
        activeMessageStyle.fontStyle = isLargeWelcomePanel ? FontStyle.Bold : FontStyle.Normal;
        activeMessageStyle.richText = ContainsPerkName(message);
        float contentHeight = activeMessageStyle.CalcHeight(new GUIContent(message), contentWidth);
        float panelHeight = isLargeWelcomePanel
            ? Mathf.Min(Screen.height * WelcomePanelHeightFraction, Screen.height - PanelScreenPadding * 2f)
            : Mathf.Max(MinimumPanelHeight,
                CounterStripHeight + contentHeight + ButtonGap + ButtonHeight + PanelPadding * 2f);
        Rect panelRect = GetPanelRect(panelWidth, panelHeight, position);

        bool isStepComplete = tutorialFlowManager != null && tutorialFlowManager.CurrentStep != null &&
            tutorialFlowManager.CurrentStep.IsComplete;
        Color previousGuiColor = GUI.color;
        GUI.color = new Color(1f, 1f, 1f, fadeAlpha);
        if (position == TutorialFlowMessagePosition.Center)
            DrawFilledRect(new Rect(0f, 0f, Screen.width, Screen.height), Color.black, 0.68f);

        DrawPanel(panelRect, isLargeWelcomePanel, isStepComplete);
        if (isLargeWelcomePanel)
            DrawWelcomeAccent(panelRect);
        DrawChapterLabel(panelRect, isLargeWelcomePanel, isStepComplete);
        DrawMessageAndCounter(panelRect, contentHeight, activeMessageStyle,
            isLargeWelcomePanel, isChapterOneWelcome);
        DrawButtons(panelRect, isLargeWelcomePanel);
        GUI.color = previousGuiColor;
    }

    private Rect GetPanelRect(float panelWidth, float panelHeight, TutorialFlowMessagePosition position)
    {
        float left = (Screen.width - panelWidth) * 0.5f;
        float top;
        switch (position)
        {
            case TutorialFlowMessagePosition.Bottom:
                top = Screen.height - panelHeight - Screen.height * BottomScreenFraction;
                break;
            case TutorialFlowMessagePosition.Center:
                top = (Screen.height - panelHeight) * 0.5f;
                break;
            default:
                top = Screen.height * TopScreenFraction;
                break;
        }

        top = Mathf.Clamp(top, PanelScreenPadding,
            Mathf.Max(PanelScreenPadding, Screen.height - panelHeight - PanelScreenPadding));
        return new Rect(left, top, panelWidth, panelHeight);
    }

    private void DrawPanel(Rect panelRect, bool isLargeWelcomePanel, bool isStepComplete)
    {
        if (!isLargeWelcomePanel)
        {
            Color borderColor = isStepComplete ? SuccessPanelBorderColor : PanelBorderColor;
            Color backgroundColor = isStepComplete ? SuccessPanelBackgroundColor : PanelBackgroundColor;
            DrawFilledRect(panelRect, borderColor, 1f);
            Rect innerRect = new Rect(panelRect.x + BorderThickness, panelRect.y + BorderThickness,
                panelRect.width - BorderThickness * 2f, panelRect.height - BorderThickness * 2f);
            DrawFilledRect(innerRect, backgroundColor, 1f);
            return;
        }

        EnsureRoundedCornerTexture();
        Color welcomeBackgroundColor = isStepComplete ? SuccessWelcomeBackgroundColor : WelcomePanelBackgroundColor;
        Color previousGuiColor = GUI.color;
        GUI.color = new Color(welcomeBackgroundColor.r, welcomeBackgroundColor.g,
            welcomeBackgroundColor.b, welcomeBackgroundColor.a * previousGuiColor.a);
        GUI.DrawTexture(panelRect, roundedCornerTexture);
        GUI.color = previousGuiColor;
    }

    private void EnsureRoundedCornerTexture()
    {
        if (roundedCornerTexture != null)
            return;

        const int textureWidth = 336;
        const int textureHeight = 200;
        const float cornerRadius = 16f;
        roundedCornerTexture = new Texture2D(textureWidth, textureHeight, TextureFormat.RGBA32, false)
        {
            name = "Tutorial Welcome Panel Rounded Background",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };
        Color[] pixels = new Color[textureWidth * textureHeight];
        for (int y = 0; y < textureHeight; y++)
        {
            for (int x = 0; x < textureWidth; x++)
            {
                float nearestX = Mathf.Clamp(x, cornerRadius, textureWidth - cornerRadius - 1f);
                float nearestY = Mathf.Clamp(y, cornerRadius, textureHeight - cornerRadius - 1f);
                float distance = Vector2.Distance(new Vector2(x, y), new Vector2(nearestX, nearestY));
                float alpha = Mathf.Clamp01(cornerRadius + 0.5f - distance);
                pixels[y * textureWidth + x] = new Color(1f, 1f, 1f, alpha);
            }
        }

        roundedCornerTexture.SetPixels(pixels);
        roundedCornerTexture.Apply(false, true);
    }

    private void DrawWelcomeAccent(Rect panelRect)
    {
        float accentWidth = panelRect.width * WelcomeAccentWidth;
        float accentHeight = Mathf.Max(2f, Screen.width * WelcomeAccentHeightFraction);
        Rect accentRect = new Rect(panelRect.center.x - accentWidth * 0.5f,
            panelRect.y + panelRect.height * 0.07f, accentWidth, accentHeight);
        DrawFilledRect(accentRect, Color.white, 0.95f);
    }

    private void DrawChapterLabel(Rect panelRect, bool isLargeWelcomePanel, bool isStepComplete)
    {
        string chapterLabel = GetChapterLabel();
        if (string.IsNullOrEmpty(chapterLabel))
            return;

        chapterLabelStyle.normal.textColor = isStepComplete ? SuccessPanelBorderColor : CounterColor;
        Rect labelRect = isLargeWelcomePanel
            ? new Rect(panelRect.x + panelRect.width * 0.10f, panelRect.y + panelRect.height * 0.018f,
                panelRect.width * 0.80f, panelRect.height * 0.045f)
            : new Rect(panelRect.x + PanelPadding, panelRect.y + 2f,
                panelRect.width - PanelPadding * 2f - 64f, CounterStripHeight - 2f);
        GUI.Label(labelRect, chapterLabel, chapterLabelStyle);
    }

    private string GetChapterLabel()
    {
        if (tutorialFlowManager == null || tutorialFlowManager.CurrentChapter == null)
            return null;

        string chapterName = tutorialFlowManager.CurrentChapter.Name;
        if (chapterName == "Train and Deploy!")
        {
            return tutorialFlowManager.CurrentStepIndex == 1
                ? "NAVIGATION"
                : "CHAPTER 1 - TRAINING AND DEPLOYMENT";
        }

        if (chapterName == "Maintaining Barriers!")
            return "CHAPTER 2 - MAINTAINING BARRIERS";
        if (chapterName == "Fixing QTEs!")
            return "CHAPTER 3 - FIXING QTES";
        if (chapterName == "The real training!")
            return "CHAPTER 4 - THE REAL TRAINING";

        return chapterName.ToUpperInvariant();
    }

    private void DrawMessageAndCounter(Rect panelRect, float contentHeight, GUIStyle activeMessageStyle,
        bool isLargeWelcomePanel, bool isChapterOneWelcome)
    {
        Rect messageRect = isLargeWelcomePanel
            ? new Rect(panelRect.x + panelRect.width * 0.095f, panelRect.y + panelRect.height * 0.15f,
                panelRect.width * 0.81f, panelRect.height * 0.43f)
            : new Rect(panelRect.x + PanelPadding, panelRect.y + CounterStripHeight,
                panelRect.width - PanelPadding * 2f, contentHeight);
        string displayMessage = isLargeWelcomePanel ? message.ToUpperInvariant() : message;
        displayMessage = HighlightPerkNames(displayMessage);
        GUI.Label(messageRect, displayMessage, activeMessageStyle);

        if (isChapterOneWelcome)
        {
            welcomeCallToActionStyle.fontSize = activeMessageStyle.fontSize;
            Rect callToActionRect = new Rect(panelRect.x + panelRect.width * 0.10f,
                panelRect.y + panelRect.height * 0.68f, panelRect.width * 0.80f, panelRect.height * 0.12f);
            GUI.Label(callToActionRect, "LET'S GET STARTED!", welcomeCallToActionStyle);
            return;
        }

        if (isLargeWelcomePanel || tutorialFlowManager == null || tutorialFlowManager.CurrentChapter == null)
            return;

        int stepCount = tutorialFlowManager.CurrentChapter.Steps != null
            ? tutorialFlowManager.CurrentChapter.Steps.Count
            : 0;
        if (stepCount <= 0)
            return;

        string stepCounter = (tutorialFlowManager.CurrentStepIndex + 1) + "/" + stepCount;
        Rect counterRect = new Rect(panelRect.xMax - PanelPadding - 58f, panelRect.y + 5f, 58f, 22f);
        GUI.Label(counterRect, stepCounter, counterStyle);
    }

    private static bool ContainsPerkName(string text)
    {
        return !string.IsNullOrEmpty(text) &&
            (text.Contains("Shield Perk") || text.Contains("Oxygen Boost Perk"));
    }

    private static string HighlightPerkNames(string text)
    {
        return text
            .Replace("Shield Perk", "<color=#55F276>Shield Perk</color>")
            .Replace("Oxygen Boost Perk", "<color=#35E6FF>Oxygen Boost Perk</color>");
    }

    private void DrawButtons(Rect panelRect, bool isLargeWelcomePanel)
    {
        TutorialFlowStep currentStep = tutorialFlowManager != null ? tutorialFlowManager.CurrentStep : null;
        if (currentStep == null || currentStep.IsComplete || fadingOut || !string.IsNullOrEmpty(pendingMessage))
            return;

        if (isLargeWelcomePanel)
        {
            float welcomeButtonWidth = panelRect.width * WelcomeButtonWidthFraction;
            float welcomeButtonHeight = panelRect.height * WelcomeButtonHeightFraction;
            Rect welcomeNextRect = new Rect(panelRect.xMax - panelRect.width * 0.055f - welcomeButtonWidth,
                panelRect.yMax - panelRect.height * 0.03f - welcomeButtonHeight,
                welcomeButtonWidth, welcomeButtonHeight);
            DrawWelcomeNextButton(welcomeNextRect);
            return;
        }

        float rowWidth = panelRect.width - PanelPadding * 2f;
        float buttonWidth = (rowWidth - ButtonGap * 3f) / 4f;
        float buttonTop = panelRect.yMax - PanelPadding - ButtonHeight;
        bool isFirstStepOfChapterOne = tutorialFlowManager.CurrentStepIndex == 0 &&
            tutorialFlowManager.CurrentChapter != null &&
            tutorialFlowManager.CurrentChapter.Name == "Train and Deploy!";
        bool showNext = currentStep is TutorialFlowMessageStep || currentStep.CanAdvanceWithNext;

        Rect backRect = GetButtonRect(panelRect, buttonTop, buttonWidth, 0);
        Rect skipChapterRect = GetButtonRect(panelRect, buttonTop, buttonWidth, 1);
        Rect skipTutorialRect = GetButtonRect(panelRect, buttonTop, buttonWidth, 2);
        Rect nextRect = GetButtonRect(panelRect, buttonTop, buttonWidth, 3);

        if (!isFirstStepOfChapterOne && DrawButton(backRect, "Back", false))
            buttonRouter?.RequestBack();
        if (DrawButton(skipChapterRect, buttonWidth >= 112f ? "Skip chapter" : "Skip", false))
            buttonRouter?.RequestSkipChapter();
        if (DrawButton(skipTutorialRect, buttonWidth >= 112f ? "Skip tutorial" : "Skip All", false))
            buttonRouter?.RequestSkipAll();
        if (showNext && DrawButton(nextRect, "Next", true))
            buttonRouter?.RequestNext();
    }

    private Rect GetButtonRect(Rect panelRect, float top, float width, int index)
    {
        return new Rect(panelRect.x + PanelPadding + (width + ButtonGap) * index, top, width, ButtonHeight);
    }

    private bool DrawButton(Rect buttonRect, string label, bool isPrimary)
    {
        DrawFilledRect(buttonRect, isPrimary ? PrimaryButtonColor : SecondaryButtonColor, 1f);
        bool clicked = GUI.Button(buttonRect, GUIContent.none, GUIStyle.none);
        GUI.Label(buttonRect, label, buttonLabelStyle);
        return clicked;
    }

    private static void DrawFilledRect(Rect rect, Color color, float opacity)
    {
        Color previousGuiColor = GUI.color;
        color.a *= opacity * previousGuiColor.a;
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = previousGuiColor;
    }

    private void DrawWelcomeNextButton(Rect buttonRect)
    {
        DrawFilledRect(buttonRect, PrimaryButtonColor, 1f);
        if (GUI.Button(buttonRect, GUIContent.none, GUIStyle.none))
            buttonRouter?.RequestNext();

        GUIStyle welcomeButtonStyle = new GUIStyle(buttonLabelStyle)
        {
            fontSize = Mathf.RoundToInt(WelcomeButtonLabelFontSize)
        };
        GUI.Label(buttonRect, "Next", welcomeButtonStyle);
    }

    private void EnsureStyles()
    {
        if (messageStyle == null)
        {
            messageStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                font = panelFont,
                fontSize = MessageFontSize,
                wordWrap = true,
                richText = false,
                normal = { textColor = Color.white }
            };
            buttonLabelStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                font = panelFont,
                fontSize = ButtonFontSize,
                fontStyle = FontStyle.Bold,
                wordWrap = false,
                normal = { textColor = Color.white }
            };
            counterStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleRight,
                font = panelFont,
                fontSize = CounterFontSize,
                fontStyle = FontStyle.Bold,
                normal = { textColor = CounterColor }
            };
            chapterLabelStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                font = panelFont,
                fontSize = ChapterLabelFontSize,
                fontStyle = FontStyle.Bold,
                wordWrap = false,
                normal = { textColor = CounterColor }
            };
            welcomeCallToActionStyle = new GUIStyle(messageStyle)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
                wordWrap = false,
                normal = { textColor = Color.white }
            };
        }
    }
}
