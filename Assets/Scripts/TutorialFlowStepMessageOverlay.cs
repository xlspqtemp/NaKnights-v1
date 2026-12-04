using UnityEngine;

/// <summary>Displays tutorial messages and in-panel navigation controls.</summary>
public sealed class TutorialFlowStepMessageOverlay : MonoBehaviour
{
    private const float MaximumPanelWidth = 450f;
    private const float MinimumPanelHeight = 118f;
    private const float PanelScreenPadding = 14f;
    private const float TopScreenFraction = 0.10f;
    private const float BottomScreenFraction = 0.10f;
    private const float FadeDuration = 0.22f;
    private const float BorderThickness = 1.5f;
    private const float PanelPadding = 14f;
    private const float CounterStripHeight = 22f;
    private const float ButtonHeight = 34f;
    private const float ButtonGap = 6f;
    private const float WelcomePanelWidth = 940f;
    private const float WelcomePanelHeight = 560f;
    private const float WelcomePanelPadding = 24f;
    private const float WelcomeButtonWidth = 170f;
    private const float WelcomeButtonHeight = 58f;
    private const float WelcomeAccentWidth = 0.56f;
    private const float WelcomeAccentHeight = 3f;
    private const float WelcomeButtonLabelFontSize = 18f;
    private const int MessageFontSize = 16;
    private const int WelcomeFontSize = 28;
    private const int ButtonFontSize = 12;
    private const int CounterFontSize = 11;
    private static readonly Color PanelBorderColor = new Color(0.0f, 0.87f, 0.84f, 0.95f);
    private static readonly Color PanelBackgroundColor = new Color(0.012f, 0.10f, 0.13f, 0.96f);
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

    /// <summary>Shows the supplied step message.</summary>
    public void ShowMessage(string text)
    {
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

    private void Update()
    {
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

        float panelWidth = isChapterOneWelcome
            ? Mathf.Min(WelcomePanelWidth, Screen.width - PanelScreenPadding * 2f)
            : Mathf.Min(MaximumPanelWidth, Screen.width - PanelScreenPadding * 2f);
        float contentWidth = Mathf.Max(160f, panelWidth - (isChapterOneWelcome ? WelcomePanelPadding * 2f : PanelPadding * 2f));
        GUIStyle activeMessageStyle = messageStyle;
        activeMessageStyle.fontSize = isChapterOneWelcome ? WelcomeFontSize : MessageFontSize;
        float contentHeight = activeMessageStyle.CalcHeight(new GUIContent(message), contentWidth);
        float panelHeight = isChapterOneWelcome
            ? Mathf.Min(WelcomePanelHeight, Screen.height - PanelScreenPadding * 2f)
            : Mathf.Max(MinimumPanelHeight,
                CounterStripHeight + contentHeight + ButtonGap + ButtonHeight + PanelPadding * 2f);
        Rect panelRect = GetPanelRect(panelWidth, panelHeight, position);

        Color previousGuiColor = GUI.color;
        GUI.color = new Color(1f, 1f, 1f, fadeAlpha);
        if (position == TutorialFlowMessagePosition.Center)
            DrawFilledRect(new Rect(0f, 0f, Screen.width, Screen.height), Color.black, 0.68f);

        DrawPanel(panelRect);
        if (isChapterOneWelcome)
            DrawWelcomeAccent(panelRect);
        DrawMessageAndCounter(panelRect, contentHeight, activeMessageStyle, isChapterOneWelcome);
        DrawButtons(panelRect, isChapterOneWelcome);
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

    private void DrawPanel(Rect panelRect)
    {
        DrawFilledRect(panelRect, PanelBorderColor, 1f);
        Rect innerRect = new Rect(panelRect.x + BorderThickness, panelRect.y + BorderThickness,
            panelRect.width - BorderThickness * 2f, panelRect.height - BorderThickness * 2f);
        DrawFilledRect(innerRect, PanelBackgroundColor, 1f);
    }

    private void DrawWelcomeAccent(Rect panelRect)
    {
        float accentWidth = panelRect.width * WelcomeAccentWidth;
        Rect accentRect = new Rect(panelRect.center.x - accentWidth * 0.5f,
            panelRect.y + panelRect.height * 0.12f, accentWidth, WelcomeAccentHeight);
        DrawFilledRect(accentRect, Color.white, 0.95f);
    }

    private void DrawMessageAndCounter(Rect panelRect, float contentHeight, GUIStyle activeMessageStyle,
        bool isChapterOneWelcome)
    {
        Rect messageRect = isChapterOneWelcome
            ? new Rect(panelRect.x + WelcomePanelPadding, panelRect.y + panelRect.height * 0.19f,
                panelRect.width - WelcomePanelPadding * 2f, panelRect.height * 0.60f)
            : new Rect(panelRect.x + PanelPadding, panelRect.y + CounterStripHeight,
                panelRect.width - PanelPadding * 2f, contentHeight);
        GUI.Label(messageRect, message, activeMessageStyle);

        if (isChapterOneWelcome || tutorialFlowManager == null || tutorialFlowManager.CurrentChapter == null)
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

    private void DrawButtons(Rect panelRect, bool isChapterOneWelcome)
    {
        TutorialFlowStep currentStep = tutorialFlowManager != null ? tutorialFlowManager.CurrentStep : null;
        if (currentStep == null || fadingOut || !string.IsNullOrEmpty(pendingMessage))
            return;

        if (isChapterOneWelcome)
        {
            Rect welcomeNextRect = new Rect(panelRect.xMax - WelcomePanelPadding - WelcomeButtonWidth,
                panelRect.yMax - WelcomePanelPadding - WelcomeButtonHeight, WelcomeButtonWidth, WelcomeButtonHeight);
            DrawWelcomeNextButton(welcomeNextRect);
            return;
        }

        float rowWidth = panelRect.width - PanelPadding * 2f;
        float buttonWidth = (rowWidth - ButtonGap * 3f) / 4f;
        float buttonTop = panelRect.yMax - PanelPadding - ButtonHeight;
        bool isFirstStepOfChapterOne = tutorialFlowManager.CurrentStepIndex == 0 &&
            tutorialFlowManager.CurrentChapter != null &&
            tutorialFlowManager.CurrentChapter.Name == "Train and Deploy!";
        bool showNext = currentStep is TutorialFlowMessageStep;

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
        }
    }
}
