using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Builds the Codex gameplay guide with screenshot and explanation steps.</summary>
public sealed class CodexGameplayPageUI : MonoBehaviour
{
    private const int StepsPerTopic = 2;
    private const int LastIndexOffset = 1;
    private const int MinimumTextureDimension = 1;
    private const float ContentLeftInset = 34f;
    private const float ContentRightInset = 40f;
    private const float HeaderTop = 72f;
    private const float HeaderHeight = 64f;
    private const float ScreenshotTopGap = 16f;
    private const float ScreenshotBottomGap = 116f;
    private const float NavigationButtonSize = 68f;
    private const float PageJumpRowWidth = 294f;
    private const float PageJumpInputWidth = 96f;
    private const float PageJumpButtonWidth = 76f;
    private const float PageJumpControlHeight = 48f;
    private const float PageJumpTopOffset = 10f;
    private const float ScreenshotPadding = 0f;
    private const string FontResourcePath = "BankGothicMediumSDF";
    private const string TaggingMechanicDescription = "Deploy a B cell onto a pathogen to mark it as tagged. Once tagged, the pathogen becomes much easier for phagocytes like neutrophils and macrophages to destroy. This mirrors opsonization, where antibodies coat a pathogen so phagocytes can recognize and engulf it.";
    private const string ViralContainmentDescription = "Viruses can't be damaged by regular units, so the infection is only contained rather than destroyed. Only a Killer T cell trained for that specific virus can eliminate it. This reflects how cytotoxic T cells recognize their matching antigen on infected cells and destroy them.";

    private static readonly Color HeaderColor = new Color(0.015f, 0.43f, 0.22f, 0.98f);
    private static readonly Color PanelColor = new Color(0.002f, 0.025f, 0.032f, 0.96f);
    private static readonly Color PanelBorderColor = new Color(0.02f, 0.78f, 0.82f, 0.9f);
    private static readonly Color TextColor = new Color(0.91f, 0.98f, 0.98f, 1f);
    private static readonly Color MutedTextColor = new Color(0.56f, 0.75f, 0.77f, 1f);
    private static readonly Color ButtonColor = new Color(0.02f, 0.55f, 0.60f, 0.94f);

    private static readonly GameplayTopic[] Topics =
    {
        new GameplayTopic("MAP LEGEND", "Gameplay screenshots/Map Legend HD (2)",
            "The Map Legend lists every icon you'll see in the circulatory layer, such as infection markers, bacterial and viral types, and breached (purple) pathogens. Open it if you're unsure what an icon means, so you can read the map at a glance."),
        new GameplayTopic("CODEX", "Gameplay screenshots/Codex",
            "The Codex is your all-in-one reference. It stores the concept cards you've collected, the pathogens you've encountered, and the entries for your cell units. Entries unlock as you play, so it fills up the more you explore."),
        new GameplayTopic("PENDING INFECTIONS PANEL", "Gameplay screenshots/Pending infection panel HD",
            "This panel lists every active infection in the body, with colored squares showing whether each one is bacterial or viral. Select an infection here, then deploy a unit to it. Clear them quickly, because unresolved infections escalate and cost you wellness."),
        new GameplayTopic("HINT SYSTEM", "Gameplay screenshots/Hint system HD",
            "The Hint System shows on-screen tips whenever you need a nudge, like what to do next or what an indicator means. Toggle it with the \"?\" button, so veterans can switch it off and new players can keep it on."),
        new GameplayTopic("QTES (QUICK TIME EVENTS)", "Gameplay screenshots/QTE",
            "QTEs are short, time-sensitive actions that pop up when the body needs urgent help, such as repairing a wound or a lung. Complete them in time for a perk, like the Wellness Shield or Oxygen Boost. Miss them and the problem gets worse, and a new infection can spawn."),
        new GameplayTopic("RANDOM EVENTS", "Gameplay screenshots/Random events HD",
            "Random events are everyday things happening to the body, like getting nicked by something sharp, eating spoiled food, drinking contaminated water or contact with someone who coughs. These are what bring named pathogens into the game, so watch the events to anticipate what's coming."),
        new GameplayTopic("UNIT COMMANDS", "Gameplay screenshots/Unit command HD",
            "<b>Follow:</b> Locks the camera onto the selected unit so you can watch it work.\n\n<b>Abort Target:</b> Cancels the unit's current target so you can send it somewhere else.\n\n<b>Destroy Batch:</b> Removes the whole unit batch from the field."),
        new GameplayTopic("TRAINING", "Gameplay screenshots/Trainin",
            "Open the Lymphatic layer and use the Training Console to prepare a cell batch. Select a cell type and confirm its training options. Some specialized cells require a pathogen choice or an unlocked antigen. When the training timer finishes, the batch is ready to deploy."),
        new GameplayTopic("DEPLOYING", "Gameplay screenshots/Deployment",
            "Switch to the Circulatory layer and select a completed batch. Choose a compatible infection target to mobilize the cells. The game checks whether the selected unit can respond to that pathogen, so an incompatible target cannot be dispatched."),
        new GameplayTopic("TAGGING MECHANIC", "Gameplay screenshots/Tagging", TaggingMechanicDescription),
        new GameplayTopic("VIRAL CONTAINMENT", "Gameplay screenshots/Containment", ViralContainmentDescription),
        new GameplayTopic("MAINTAINING BARRIERS", "Gameplay screenshots/Maintaining barriers",
            "Keep the Respiratory and Digestive barriers from reaching zero. Respond to respiratory threats with Cough, and wind the Digestive barrier with its on-screen control or Space. Incoming events can damage a barrier; act before it is breached."),
        new GameplayTopic("HUMAN SNAPSHOT", "Gameplay screenshots/Human snapshot",
            "Open Human Snapshot from the gameplay icon rail to see the body and its current activity. The snapshot reflects active routines and selected events, helping you connect what is happening in the simulation to the system you are managing."),
        new GameplayTopic("CONSOLE", "Gameplay screenshots/Console",
            "Open the Console to review timestamped activity. Use the Routines and Random Events tabs to follow system updates and incoming events. The event count and log entries help you track what happened while you were focused on another layer.")
    };

    private RectTransform pageRoot;
    private float canvasWidth;
    private float canvasHeight;
    private float sidebarWidth;
    private int activeStepIndex;
    private TMP_FontAsset guideFont;
    private TMP_InputField pageJumpInput;
    private GameObject pageJumpControlRoot;

    /// <summary>Initializes this guide inside the supplied Codex page root.</summary>
    public void Initialize(RectTransform targetPageRoot, float targetCanvasWidth, float targetCanvasHeight,
        float targetSidebarWidth)
    {
        pageRoot = targetPageRoot;
        canvasWidth = targetCanvasWidth;
        canvasHeight = targetCanvasHeight;
        sidebarWidth = targetSidebarWidth;
        guideFont = Resources.Load<TMP_FontAsset>(FontResourcePath) ?? TMP_Settings.defaultFontAsset;
        activeStepIndex = 0;
        pageRoot.gameObject.SetActive(false);
        RenderCurrentStep();
    }

    /// <summary>Resets the guide to the first topic screenshot when the tab opens.</summary>
    public void Open()
    {
        activeStepIndex = 0;
        RenderCurrentStep();
    }

    private void RenderCurrentStep()
    {
        if (pageRoot == null)
            return;

        ClearPage();
        int topicIndex = activeStepIndex / StepsPerTopic;
        bool isExplanationStep = activeStepIndex % StepsPerTopic == LastIndexOffset;
        GameplayTopic topic = Topics[topicIndex];
        float contentLeft = sidebarWidth + ContentLeftInset;
        float contentWidth = Mathf.Max(200f, canvasWidth - contentLeft - ContentRightInset);

        Image header = CreatePanel("Gameplay Topic Header", contentLeft, HeaderTop, contentWidth, HeaderHeight,
            HeaderColor, true);
        TextMeshProUGUI title = CreateText("Gameplay Topic Title", header.transform, topic.Title,
            30f, TextColor, TextAlignmentOptions.Center, FontStyles.Bold);
        SetFullRect(title.rectTransform);
        title.enableAutoSizing = true;
        title.fontSizeMin = 20f;
        title.fontSizeMax = 32f;

        float panelTop = HeaderTop + HeaderHeight + ScreenshotTopGap;
        float panelHeight = Mathf.Max(120f, canvasHeight - panelTop - ScreenshotBottomGap);
        Image contentPanel = CreatePanel(isExplanationStep ? "Gameplay Explanation Panel" : "Gameplay Screenshot Panel",
            contentLeft, panelTop, contentWidth, panelHeight, PanelColor, true);

        if (isExplanationStep)
            CreateExplanation(topic, contentPanel.rectTransform);
        else
            CreateScreenshot(topic, contentPanel.rectTransform, contentWidth, panelHeight);

        CreateNavigation(contentLeft, contentWidth, topicIndex, isExplanationStep);
    }

    private void CreateScreenshot(GameplayTopic topic, RectTransform panelRect, float panelWidth, float panelHeight)
    {
        if (string.IsNullOrWhiteSpace(topic.ScreenshotResourcePath))
            return;

        Texture2D screenshot = Resources.Load<Texture2D>(topic.ScreenshotResourcePath);
        if (screenshot == null)
        {
            TextMeshProUGUI placeholder = CreateText("Screenshot Placeholder", panelRect,
                "SCREENSHOT NOT ADDED\n\nAdd the image at:\nAssets/Resources/" + topic.ScreenshotResourcePath + ".png",
                22f, MutedTextColor, TextAlignmentOptions.Center, FontStyles.Bold);
            placeholder.enableAutoSizing = true;
            placeholder.fontSizeMin = 16f;
            placeholder.fontSizeMax = 24f;
            placeholder.textWrappingMode = TextWrappingModes.Normal;
            SetInsetRect(placeholder.rectTransform, ScreenshotPadding);
            return;
        }

        float imageAspectRatio = (float)screenshot.width / Mathf.Max(MinimumTextureDimension, screenshot.height);
        float availableImageWidth = Mathf.Max(MinimumTextureDimension, panelWidth - ScreenshotPadding * 2f);
        float availableImageHeight = Mathf.Max(MinimumTextureDimension, panelHeight - ScreenshotPadding * 2f);
        float availableAspectRatio = availableImageWidth / availableImageHeight;
        float imageWidth = availableAspectRatio > imageAspectRatio
            ? availableImageHeight * imageAspectRatio
            : availableImageWidth;
        float imageHeight = imageWidth / imageAspectRatio;
        float fittedPanelWidth = imageWidth + ScreenshotPadding * 2f;
        float fittedPanelHeight = imageHeight + ScreenshotPadding * 2f;
        float panelLeft = panelRect.anchoredPosition.x + (panelWidth - fittedPanelWidth) * 0.5f;
        float panelTop = -panelRect.anchoredPosition.y + (panelHeight - fittedPanelHeight) * 0.5f;
        SetTopLeftRect(panelRect, panelLeft, panelTop, fittedPanelWidth, fittedPanelHeight);

        GameObject screenshotObject = new GameObject("Gameplay Topic Screenshot",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
        screenshotObject.transform.SetParent(panelRect, false);
        RawImage screenshotImage = screenshotObject.GetComponent<RawImage>();
        screenshotImage.texture = screenshot;
        screenshotImage.color = Color.white;
        screenshotImage.raycastTarget = false;
        RectTransform screenshotRect = screenshotImage.rectTransform;
        screenshotRect.anchorMin = Vector2.zero;
        screenshotRect.anchorMax = Vector2.one;
        screenshotRect.offsetMin = new Vector2(ScreenshotPadding, ScreenshotPadding);
        screenshotRect.offsetMax = new Vector2(-ScreenshotPadding, -ScreenshotPadding);
    }

    private void CreateExplanation(GameplayTopic topic, RectTransform panelRect)
    {
        TextMeshProUGUI explanation = CreateText("Gameplay Topic Explanation", panelRect, topic.Explanation,
            30f, TextColor, TextAlignmentOptions.Center, FontStyles.Normal);
        explanation.enableAutoSizing = true;
        explanation.fontSizeMin = 20f;
        explanation.fontSizeMax = 32f;
        explanation.textWrappingMode = TextWrappingModes.Normal;
        explanation.margin = new Vector4(40f, 34f, 40f, 34f);
        SetFullRect(explanation.rectTransform);
    }

    private void CreateNavigation(float contentLeft, float contentWidth, int topicIndex, bool isExplanationStep)
    {
        float navigationY = canvasHeight - 92f;
        Button previousButton = CreateArrowButton("Gameplay Previous Page", "‹",
            contentLeft, navigationY, () => MoveStep(-1));
        previousButton.interactable = activeStepIndex > 0;

        Button nextButton = CreateArrowButton("Gameplay Next Page", "›",
            contentLeft + contentWidth - NavigationButtonSize, navigationY,
            () => MoveStep(1));
        nextButton.interactable = activeStepIndex < Topics.Length * StepsPerTopic - LastIndexOffset;

        string pageKind = isExplanationStep ? "EXPLANATION" : "SCREENSHOT";
        Button pageCounterButton = CreateTextButton("Gameplay Page Counter", pageRoot,
            (topicIndex + 1) + " / " + Topics.Length + "  |  " + pageKind,
            TextColor, TextAlignmentOptions.Center, FontStyles.Bold,
            () => OpenPageJump(contentLeft, contentWidth, navigationY));
        SetTopLeftRect(pageCounterButton.GetComponent<RectTransform>(),
            contentLeft + NavigationButtonSize + 16f, navigationY + PageJumpTopOffset,
            Mathf.Max(100f, contentWidth - NavigationButtonSize * 2f - 32f), PageJumpControlHeight);
    }

    private Button CreateTextButton(string objectName, Transform parent, string labelText, Color labelColor,
        TextAlignmentOptions alignment, FontStyles style, UnityEngine.Events.UnityAction onClick)
    {
        GameObject buttonObject = new GameObject(objectName,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        Image background = buttonObject.GetComponent<Image>();
        background.color = Color.clear;
        background.raycastTarget = true;
        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = background;
        button.transition = Selectable.Transition.None;
        button.onClick.AddListener(onClick);
        TextMeshProUGUI label = CreateText("Label", buttonObject.transform, labelText,
            18f, labelColor, alignment, style);
        SetFullRect(label.rectTransform);
        label.raycastTarget = false;
        return button;
    }

    private void OpenPageJump(float contentLeft, float contentWidth, float navigationY)
    {
        if (pageJumpControlRoot != null)
        {
            pageJumpControlRoot.SetActive(true);
            if (pageJumpInput != null)
                pageJumpInput.ActivateInputField();
            return;
        }

        float rowLeft = contentLeft + (contentWidth - PageJumpRowWidth) * 0.5f;
        pageJumpControlRoot = new GameObject("Gameplay Page Jump Controls",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        pageJumpControlRoot.transform.SetParent(pageRoot, false);
        SetTopLeftRect(pageJumpControlRoot.GetComponent<RectTransform>(), rowLeft,
            navigationY + PageJumpTopOffset, PageJumpRowWidth, PageJumpControlHeight);
        Image rowBackground = pageJumpControlRoot.GetComponent<Image>();
        rowBackground.color = PanelColor;
        rowBackground.raycastTarget = true;

        GameObject inputObject = new GameObject("Gameplay Page Number Input",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(TMP_InputField));
        inputObject.transform.SetParent(pageJumpControlRoot.transform, false);
        SetTopLeftRect(inputObject.GetComponent<RectTransform>(), 0f, 0f,
            PageJumpInputWidth, PageJumpControlHeight);
        Image inputBackground = inputObject.GetComponent<Image>();
        inputBackground.color = new Color(0.01f, 0.12f, 0.14f, 1f);
        inputBackground.raycastTarget = true;

        GameObject textAreaObject = new GameObject("Text Area", typeof(RectTransform), typeof(RectMask2D));
        textAreaObject.transform.SetParent(inputObject.transform, false);
        RectTransform textAreaRect = textAreaObject.GetComponent<RectTransform>();
        SetInsetRect(textAreaRect, 5f);

        TextMeshProUGUI inputText = CreateText("Text", textAreaObject.transform, string.Empty,
            20f, TextColor, TextAlignmentOptions.Center, FontStyles.Bold);
        SetFullRect(inputText.rectTransform);
        inputText.raycastTarget = true;
        TextMeshProUGUI placeholder = CreateText("Placeholder", textAreaObject.transform, "1-" + Topics.Length,
            18f, MutedTextColor, TextAlignmentOptions.Center, FontStyles.Normal);
        SetFullRect(placeholder.rectTransform);
        placeholder.raycastTarget = false;

        pageJumpInput = inputObject.GetComponent<TMP_InputField>();
        pageJumpInput.textViewport = textAreaRect;
        pageJumpInput.textComponent = inputText;
        pageJumpInput.placeholder = placeholder;
        pageJumpInput.targetGraphic = inputBackground;
        pageJumpInput.contentType = TMP_InputField.ContentType.IntegerNumber;
        pageJumpInput.lineType = TMP_InputField.LineType.SingleLine;
        pageJumpInput.characterLimit = Topics.Length.ToString().Length;

        Button goButton = CreateTextButton("Gameplay Page Jump Go", pageJumpControlRoot.transform,
            "GO", TextColor, TextAlignmentOptions.Center, FontStyles.Bold, SubmitPageJump);
        RectTransform goRect = goButton.GetComponent<RectTransform>();
        SetTopLeftRect(goRect, PageJumpInputWidth + 6f, 0f, PageJumpButtonWidth, PageJumpControlHeight);
        Image goBackground = goButton.GetComponent<Image>();
        goBackground.color = ButtonColor;
        ColorBlock goColors = CreateButtonColors();
        goButton.colors = goColors;
        goButton.transition = Selectable.Transition.ColorTint;

        Button cancelButton = CreateTextButton("Gameplay Page Jump Cancel", pageJumpControlRoot.transform,
            "X", MutedTextColor, TextAlignmentOptions.Center, FontStyles.Bold, ClosePageJump);
        SetTopLeftRect(cancelButton.GetComponent<RectTransform>(),
            PageJumpInputWidth + PageJumpButtonWidth + 12f, 0f,
            PageJumpControlHeight, PageJumpControlHeight);
        pageJumpInput.ActivateInputField();
    }

    private void SubmitPageJump()
    {
        if (pageJumpInput == null || !int.TryParse(pageJumpInput.text, out int pageNumber) ||
            pageNumber < 1 || pageNumber > Topics.Length)
        {
            if (pageJumpInput != null)
            {
                pageJumpInput.text = string.Empty;
                pageJumpInput.ActivateInputField();
            }
            return;
        }

        activeStepIndex = (pageNumber - 1) * StepsPerTopic;
        RenderCurrentStep();
    }

    private void ClosePageJump()
    {
        if (pageJumpControlRoot != null)
            Destroy(pageJumpControlRoot);
        pageJumpControlRoot = null;
        pageJumpInput = null;
    }

    private void MoveStep(int direction)
    {
        int lastStepIndex = Topics.Length * StepsPerTopic - LastIndexOffset;
        activeStepIndex = Mathf.Clamp(activeStepIndex + direction, 0, lastStepIndex);
        RenderCurrentStep();
    }

    private Button CreateArrowButton(string objectName, string glyph, float left, float top,
        UnityEngine.Events.UnityAction onClick)
    {
        GameObject buttonObject = new GameObject(objectName,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(pageRoot, false);
        SetTopLeftRect(buttonObject.GetComponent<RectTransform>(), left, top,
            NavigationButtonSize, NavigationButtonSize);
        Image buttonImage = buttonObject.GetComponent<Image>();
        buttonImage.color = ButtonColor;
        buttonImage.raycastTarget = true;
        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = buttonImage;
        button.transition = Selectable.Transition.ColorTint;
        button.colors = CreateButtonColors();
        button.onClick.AddListener(onClick);

        TextMeshProUGUI glyphLabel = CreateText("Arrow Glyph", buttonObject.transform, glyph,
            56f, TextColor, TextAlignmentOptions.Center, FontStyles.Bold);
        SetFullRect(glyphLabel.rectTransform);
        glyphLabel.raycastTarget = false;
        return button;
    }

    private Image CreatePanel(string objectName, float left, float top, float width, float height,
        Color color, bool withBorder)
    {
        GameObject panelObject = new GameObject(objectName,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panelObject.transform.SetParent(pageRoot, false);
        SetTopLeftRect(panelObject.GetComponent<RectTransform>(), left, top, width, height);
        Image panelImage = panelObject.GetComponent<Image>();
        panelImage.color = color;
        panelImage.raycastTarget = false;
        if (withBorder)
        {
            Outline outline = panelObject.AddComponent<Outline>();
            outline.effectColor = PanelBorderColor;
            outline.effectDistance = new Vector2(2f, 2f);
            outline.useGraphicAlpha = true;
        }
        return panelImage;
    }

    private TextMeshProUGUI CreateText(string objectName, Transform parent, string text, float fontSize,
        Color color, TextAlignmentOptions alignment, FontStyles fontStyle)
    {
        GameObject textObject = new GameObject(objectName,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);
        TextMeshProUGUI label = textObject.GetComponent<TextMeshProUGUI>();
        label.font = guideFont;
        label.fontSize = fontSize;
        label.fontStyle = fontStyle;
        label.alignment = alignment;
        label.color = color;
        label.text = text;
        label.raycastTarget = false;
        return label;
    }

    private void ClearPage()
    {
        pageJumpControlRoot = null;
        pageJumpInput = null;
        for (int index = pageRoot.childCount - 1; index >= 0; index--)
        {
            Transform child = pageRoot.GetChild(index);
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }
    }

    private static ColorBlock CreateButtonColors()
    {
        return new ColorBlock
        {
            normalColor = ButtonColor,
            highlightedColor = new Color(0.04f, 0.79f, 0.82f, 1f),
            pressedColor = new Color(0.01f, 0.39f, 0.44f, 1f),
            selectedColor = ButtonColor,
            disabledColor = new Color(0.22f, 0.32f, 0.34f, 0.7f),
            colorMultiplier = 1f,
            fadeDuration = 0.12f
        };
    }

    private static void SetFullRect(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void SetInsetRect(RectTransform rect, float inset)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(inset, inset);
        rect.offsetMax = new Vector2(-inset, -inset);
    }

    private static void SetTopLeftRect(RectTransform rect, float left, float top, float width, float height)
    {
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(left, -top);
        rect.sizeDelta = new Vector2(width, height);
    }

    private sealed class GameplayTopic
    {
        public readonly string Title;
        public readonly string ScreenshotResourcePath;
        public readonly string Explanation;

        public GameplayTopic(string title, string screenshotResourcePath, string explanation)
        {
            Title = title;
            ScreenshotResourcePath = screenshotResourcePath;
            Explanation = explanation;
        }
    }
}
