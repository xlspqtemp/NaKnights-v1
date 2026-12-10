using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;

/// <summary>
/// Controls the main menu and difficulty selection flow.
/// </summary>
public class MainMenuController : MonoBehaviour
{
    private const string GameSceneName = "Game";
    private const string MainMenuSceneName = "MainMenu";
    private const string BankGothicFontResourceName = "BankGothicMediumSDF";
    private const string EasyDifficultyIconResourcePath = "UI/Easy";
    private const string NormalDifficultyIconResourcePath = "UI/Normal";
    private const string HardDifficultyIconResourcePath = "UI/hard";
    private const int DifficultyIconSize = 46;
    private const int SelectedDifficultyIconSize = 164;
    private const int DifficultyBadgeSize = 236;
    private const int DifficultyBadgeTextureSize = 128;
    private const int OverlayWidth = 1360;
    private const int OverlayHeight = 740;
    private const int SubtitleFontSize = 22;
    private const int ButtonFontSize = 28;
    private const int DifficultyTitleFontSize = 44;
    private const int RowTitleFontSize = 22;
    private const int ValueFontSize = 18;
    private const int ButtonWidth = 250;
    private const int ButtonHeight = 64;
    private const int DifficultyOptionWidth = 340;
    private const int DifficultyOptionHeight = 108;
    private const int DifficultyInfoPanelWidth = 860;
    private const int DifficultyInfoPanelHeight = 410;
    private const int DifficultyInfoPanelX = 175;
    private const int DifficultyInfoPanelY = -14;
    private const int DifficultyInfoHeaderFontSize = 29;
    private const int DifficultyInfoBodyFontSize = 22;
    private const int RowHeight = 112;
    private const int SliderWidth = 480;
    private const int SliderHeight = 30;
    private const int ControlButtonSize = 42;
    private const int RowLabelWidth = 330;
    private const int LevelValueWidth = 54;
    private const int StartButtonY = -322;
    private const int BackButtonX = -520;
    private const int StartButtonX = 520;
    private const int ResumePanelWidth = 700;
    private const int ResumePanelHeight = 360;
    private const int HardDifficultyPresetIndex = 3;
    private const int NormalDifficultyPresetIndex = 1;
    private const int EasyDifficultyPresetIndex = 0;

    private static readonly Color OverlayColor = new Color(0.012f, 0.022f, 0.032f, 0.82f);
    private static readonly Color PanelColor = new Color(0.006f, 0.145f, 0.16f, 0.98f);
    private static readonly Color CardColor = new Color(0.01f, 0.205f, 0.22f, 1f);
    private static readonly Color RowColor = new Color(0.025f, 0.16f, 0.18f, 1f);
    private static readonly Color SelectedDifficultyColor = new Color(0.035f, 0.31f, 0.33f, 1f);
    private static readonly Color AccentColor = new Color(0.28f, 0.89f, 0.87f, 1f);
    private static readonly Color ButtonColor = new Color(0.025f, 0.2f, 0.22f, 1f);
    private static readonly Color BackActionColor = new Color(0.58f, 0.13f, 0.15f, 1f);
    private static readonly Color StartActionColor = new Color(0f, 0.62f, 0.31f, 1f);
    private static readonly Color MildSeverityColor = new Color(0.12f, 0.88f, 0.24f, 1f);
    private static readonly Color ModerateSeverityColor = new Color(1f, 0.58f, 0.08f, 1f);
    private static readonly Color SevereSeverityColor = new Color(1f, 0.19f, 0.16f, 1f);
    private static readonly Color TextColor = new Color(0.92f, 0.97f, 0.97f, 1f);
    private static readonly Color MutedTextColor = new Color(0.65f, 0.77f, 0.79f, 1f);
    private static readonly string[] DifficultyNames = { "EASY", "NORMAL", "HARD" };
    private static readonly int[] VisibleDifficultyPresetIndices =
    {
        EasyDifficultyPresetIndex, NormalDifficultyPresetIndex, HardDifficultyPresetIndex
    };
    private static readonly string[] DifficultySummaries =
    {
        "GOOD FOR LEARNING THE CORE LOOP OF IMMUNOLOGY.",
        "A BALANCED CHALLENGE WITH A BROADER PATHOGEN MIX.",
        "A HIGH-PRESSURE RUN FOR IMMUNE SYSTEM MASTERS."
    };


    private Canvas menuCanvas;
    private GameObject overlay;
    private GameObject difficultyPanel;
    private GameObject resumePanel;
    private Button[] difficultyOptionButtons;
    private Image[] difficultyOptionBackgrounds;
    private Image[] difficultyOptionIcons;
    private Outline[] difficultyOptionOutlines;
    private TextMeshProUGUI[] difficultyOptionLockLabels;
    private TextMeshProUGUI descriptionText;
    private TextMeshProUGUI difficultyOverviewText;
    private TextMeshProUGUI difficultySeverityText;
    private Button startGameButton;
    private bool showingHardUnlockRequirements;
    private Image selectedDifficultyIcon;
    private ScrollRect difficultyInfoScrollRect;
    private TMP_FontAsset difficultyInfoFont;
    private static Sprite difficultyBadgeSprite;
    private static TMP_FontAsset bankGothicFont;
    [Header("Manual Artwork")]
    [SerializeField] private Texture2D manualButtonTexture;
    [SerializeField] private Texture2D manualHomeTexture;
    [SerializeField] private Texture2D[] unitManualSlides;
    [SerializeField] private Texture2D[] mapManualSlides;
    [SerializeField] private Texture2D[] pathogenManualSlides;
    [SerializeField] private Texture2D[] gameplayManualSlides;
    [SerializeField] private DifficultyStats[] difficultyStats = DifficultySettings.CreateDefaultStats();
    private int selectedDifficultyIndex = 1;

    private void Start()
    {
        DifficultySettings.ConfigureStats(difficultyStats);
        selectedDifficultyIndex = DifficultySettings.SelectedDifficultyIndex;
        if (GetDifficultyOptionIndex(selectedDifficultyIndex) < 0)
        {
            selectedDifficultyIndex = NormalDifficultyPresetIndex;
            DifficultySettings.SaveSelectedDifficulty(selectedDifficultyIndex);
        }
        if (menuCanvas == null)
        {
            menuCanvas = FindFirstObjectByType<Canvas>();
        }

        SlideshowManualScreen.ConfigureManual(manualButtonTexture, manualHomeTexture, unitManualSlides,
            mapManualSlides, pathogenManualSlides, gameplayManualSlides);
        if (menuCanvas != null)
        {
            MainMenuAccountUI accountUI = menuCanvas.GetComponent<MainMenuAccountUI>();
            if (accountUI == null)
                accountUI = menuCanvas.gameObject.AddComponent<MainMenuAccountUI>();
            accountUI.Initialize(menuCanvas);
        }
    }

    /// <summary>
    /// Opens the slideshow manual over the main menu.
    /// </summary>
    public void ShowManual()
    {
        if (menuCanvas == null)
        {
            menuCanvas = FindFirstObjectByType<Canvas>();
        }

        if (menuCanvas != null)
        {
            SlideshowManualScreen.Show(menuCanvas.transform, manualHomeTexture, unitManualSlides,
                mapManualSlides, pathogenManualSlides, gameplayManualSlides);
        }
    }

    /// <summary>
    /// Opens the difficulty selection screen when the Play button is selected.
    /// </summary>
    public void PlayGame()
    {
        if (LeaderboardManager.ShouldStartTutorialOnPlay())
        {
            LeaderboardManager.MarkTutorialStartedForActiveSession();
            TutorialSceneTransitionFade.LoadTutorialScene();
            return;
        }

        if (menuCanvas == null)
        {
            menuCanvas = FindFirstObjectByType<Canvas>();
        }

        if (menuCanvas == null)
        {
            int difficultyIndex = DifficultySettings.SelectedDifficultyIndex;
            RunPersistence.BeginNewRun(difficultyIndex);
            SceneManager.LoadScene(GameSceneName);
            return;
        }

        if (overlay == null)
        {
            CreateDialogFlow();
        }

        overlay.SetActive(true);
        overlay.transform.SetAsLastSibling();
        if (RunPersistence.HasValidUnfinishedRun())
        {
            difficultyPanel.SetActive(false);
            resumePanel.SetActive(true);
        }
        else
        {
            resumePanel.SetActive(false);
            difficultyPanel.SetActive(true);
        }
    }

    /// <summary>
    /// Opens the static placeholder leaderboards panel over the main menu.
    /// </summary>
    public void ShowLeaderboards()
    {
        if (menuCanvas == null)
        {
            menuCanvas = FindFirstObjectByType<Canvas>();
        }

        if (menuCanvas != null)
        {
            LeaderboardsScreen.Show(menuCanvas.transform);
        }
    }

    /// <summary>
    /// Exits the application from the main menu.
    /// </summary>
    public void QuitGame()
    {
        Application.Quit();
    }

    private void CreateDialogFlow()
    {
        overlay = new GameObject("DemoAndDifficultyOverlay", typeof(RectTransform), typeof(Image));
        overlay.transform.SetParent(menuCanvas.transform, false);
        overlay.transform.SetAsLastSibling();
        RectTransform overlayRect = overlay.GetComponent<RectTransform>();
        SetRect(overlayRect, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        Image overlayImage = overlay.GetComponent<Image>();
        overlayImage.color = OverlayColor;
        overlayImage.raycastTarget = true;

        difficultyPanel = CreatePanel(overlay.transform, "DifficultySelection", OverlayWidth, OverlayHeight);
        CreateText(difficultyPanel.transform, "DifficultyTitle", "DIFFICULTY\nSELECTION", DifficultyTitleFontSize,
            FontStyle.Bold, TextColor, TextAnchor.MiddleLeft, new Vector2(-440f, 286f), new Vector2(380f, 96f));
        CreateImage(difficultyPanel.transform, "DifficultyHeaderDivider", new Color(0.88f, 0.98f, 0.98f, 0.92f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(175f, 282f), new Vector2(870f, 3f));

        CreateDifficultySelector(difficultyPanel.transform);

        startGameButton = CreateButton(difficultyPanel.transform, "StartGameButton", "START", ButtonWidth,
            ButtonHeight, new Vector2(StartButtonX, StartButtonY), StartGame);
        ApplyActionButtonStyle(startGameButton, StartActionColor);
        RefreshDifficultyOptionStates();
        Button backButton = CreateButton(difficultyPanel.transform, "DifficultyBackButton", "BACK", ButtonWidth,
            ButtonHeight, new Vector2(BackButtonX, StartButtonY), ReturnToMainMenu);
        ApplyActionButtonStyle(backButton, BackActionColor);
        difficultyPanel.SetActive(false);

        resumePanel = CreatePanel(overlay.transform, "ContinueRunPrompt", ResumePanelWidth, ResumePanelHeight);
        CreateText(resumePanel.transform, "ContinueRunTitle", "UNFINISHED RUN FOUND", DifficultyTitleFontSize,
            FontStyle.Bold, TextColor, TextAnchor.MiddleCenter, new Vector2(0f, 72f), new Vector2(560f, 64f));
        CreateText(resumePanel.transform, "ContinueRunSubtitle", "Continue your saved run or start over?", SubtitleFontSize,
            FontStyle.Normal, MutedTextColor, TextAnchor.MiddleCenter, new Vector2(0f, 20f), new Vector2(560f, 42f));
        CreateButton(resumePanel.transform, "ContinueRunButton", "Continue", ButtonWidth, ButtonHeight,
            new Vector2(-150f, -82f), ContinueSavedRun);
        CreateButton(resumePanel.transform, "StartNewRunButton", "Start New", ButtonWidth, ButtonHeight,
            new Vector2(150f, -82f), StartNewRun);
        CreateButton(resumePanel.transform, "ResumeBackButton", "Back", 180, 48,
            new Vector2(0f, -152f), ReturnToMainMenu);
        resumePanel.SetActive(false);
    }

    private GameObject CreatePanel(Transform parent, string objectName, int width, int height)
    {
        GameObject panel = new GameObject(objectName, typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(parent, false);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        SetRect(panelRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(width, height));
        Image panelImage = panel.GetComponent<Image>();
        panelImage.color = PanelColor;
        panelImage.raycastTarget = true;
        return panel;
    }
    private void CreateDifficultySelector(Transform parent)
    {
        difficultyOptionButtons = new Button[DifficultyNames.Length];
        difficultyOptionBackgrounds = new Image[DifficultyNames.Length];
        difficultyOptionIcons = new Image[DifficultyNames.Length];
        difficultyOptionOutlines = new Outline[DifficultyNames.Length];
        difficultyOptionLockLabels = new TextMeshProUGUI[DifficultyNames.Length];
        Sprite[] difficultyIcons =
        {
            LoadDifficultyIcon(EasyDifficultyIconResourcePath),
            LoadDifficultyIcon(NormalDifficultyIconResourcePath),
            LoadDifficultyIcon(HardDifficultyIconResourcePath)
        };

        for (int index = 0; index < DifficultyNames.Length; index++)
        {
            int optionIndex = index;
            Vector2 position = new Vector2(-475f, 128f - index * 128f);
            Button button = CreateButton(parent, "DifficultyOption" + DifficultyNames[index] + "Button",
                DifficultyNames[index], DifficultyOptionWidth, DifficultyOptionHeight, position,
                () => HandleDifficultyOptionClicked(VisibleDifficultyPresetIndices[optionIndex]));
            HideDifficultyOptionExtraText(button);

            Image difficultyIcon = CreateImage(button.transform, "DifficultyIcon", Color.white,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(-112f, 0f), new Vector2(DifficultyIconSize, DifficultyIconSize));
            difficultyIcon.sprite = difficultyIcons[index];
            difficultyIcon.preserveAspect = true;
            difficultyIcon.raycastTarget = false;
            difficultyOptionIcons[index] = difficultyIcon;

            Transform buttonLabelTransform = button.transform.Find("Label");
            if (buttonLabelTransform != null)
            {
                RectTransform buttonLabelRect = buttonLabelTransform.GetComponent<RectTransform>();
                SetRect(buttonLabelRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    new Vector2(0.5f, 0.5f), new Vector2(32f, 0f), new Vector2(214f, 64f));
                TMP_Text buttonLabel = buttonLabelTransform.GetComponent<TMP_Text>();
                if (buttonLabel != null)
                    buttonLabel.fontSize = 29f;
            }

            Outline outline = button.gameObject.AddComponent<Outline>();
            outline.effectColor = AccentColor;
            outline.effectDistance = new Vector2(2f, -2f);
            outline.useGraphicAlpha = true;

            difficultyOptionButtons[index] = button;
            difficultyOptionBackgrounds[index] = button.GetComponent<Image>();
            difficultyOptionOutlines[index] = outline;
            TextMeshProUGUI lockLabel = CreateText(button.transform, "DifficultyLockedLabel", "LOCKED", 12,
                FontStyle.Bold, MutedTextColor, TextAnchor.MiddleCenter, new Vector2(30f, -33f),
                new Vector2(116f, 20f));
            lockLabel.gameObject.SetActive(false);
            difficultyOptionLockLabels[index] = lockLabel;
        }

        CreateDifficultyInfoPanel(parent);
        SetSelectedDifficulty(selectedDifficultyIndex);
    }

    private static void HideDifficultyOptionExtraText(Button button)
    {
        if (button == null)
            return;

        Text[] labels = button.GetComponentsInChildren<Text>(true);
        foreach (Text label in labels)
        {
            if (label != null && label.gameObject.name != "Label")
                label.enabled = false;
        }

        TMP_Text[] additionalLabels = button.GetComponentsInChildren<TMP_Text>(true);
        foreach (TMP_Text label in additionalLabels)
        {
            if (label != null && label.gameObject.name != "Label")
                label.enabled = false;
        }
    }

    private void CreateDifficultyInfoPanel(Transform parent)
    {
        difficultyInfoFont = Resources.Load<TMP_FontAsset>(BankGothicFontResourceName);
        if (difficultyInfoFont == null)
            difficultyInfoFont = TMP_Settings.defaultFontAsset;

        GameObject panel = CreatePanel(parent, "SelectedDifficultyInfoPanel",
            DifficultyInfoPanelWidth, DifficultyInfoPanelHeight);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchoredPosition = new Vector2(DifficultyInfoPanelX, DifficultyInfoPanelY);
        panel.GetComponent<Image>().color = CardColor;
        Outline outline = panel.AddComponent<Outline>();
        outline.effectColor = new Color(AccentColor.r, AccentColor.g, AccentColor.b, 0.5f);
        outline.effectDistance = new Vector2(1.5f, -1.5f);
        outline.useGraphicAlpha = true;

        descriptionText = CreateDifficultyInfoLabel(panel.transform, "DifficultyInfoDescription", "",
            30, TextColor, TextAlignmentOptions.TopLeft,
            new Vector2(0f, 103f), new Vector2(780f, 104f));
        descriptionText.textWrappingMode = TextWrappingModes.Normal;
        descriptionText.overflowMode = TextOverflowModes.Ellipsis;
        descriptionText.richText = false;

        difficultyOverviewText = CreateDifficultyInfoLabel(panel.transform, "DifficultyInfoOverview", "",
            29, TextColor, TextAlignmentOptions.MidlineLeft,
            new Vector2(0f, 5f), new Vector2(780f, 48f));
        difficultyOverviewText.textWrappingMode = TextWrappingModes.NoWrap;
        difficultyOverviewText.overflowMode = TextOverflowModes.Ellipsis;
        difficultyOverviewText.richText = false;

        difficultySeverityText = CreateDifficultyInfoLabel(panel.transform, "DifficultySeverity", "",
            29, TextColor, TextAlignmentOptions.TopLeft,
            new Vector2(0f, -101f), new Vector2(780f, 140f));
        difficultySeverityText.textWrappingMode = TextWrappingModes.Normal;
        difficultySeverityText.overflowMode = TextOverflowModes.Ellipsis;
        difficultySeverityText.richText = true;
    }



    private void CreateDifficultyInfoScrollView(Transform parent)
    {
        GameObject scrollViewObject = new GameObject("DifficultyInfoScrollView", typeof(RectTransform), typeof(ScrollRect));
        scrollViewObject.transform.SetParent(parent, false);
        RectTransform scrollViewRect = scrollViewObject.GetComponent<RectTransform>();
        SetRect(scrollViewRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f), new Vector2(0f, -12f),
            new Vector2(DifficultyInfoPanelWidth - 72f, 126f));

        GameObject viewportObject = new GameObject("DifficultyInfoViewport", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(Image), typeof(Mask));
        viewportObject.transform.SetParent(scrollViewObject.transform, false);
        RectTransform viewportRect = viewportObject.GetComponent<RectTransform>();
        SetRect(viewportRect, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(-18f, 0f));
        Image viewportImage = viewportObject.GetComponent<Image>();
        viewportImage.color = Color.white;
        viewportImage.raycastTarget = true;
        viewportObject.GetComponent<Mask>().showMaskGraphic = false;

        GameObject contentObject = new GameObject("DifficultyInfoStats", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(TextMeshProUGUI), typeof(ContentSizeFitter));
        contentObject.transform.SetParent(viewportObject.transform, false);
        RectTransform contentRect = contentObject.GetComponent<RectTransform>();
        SetRect(contentRect, new Vector2(0f, 1f), Vector2.one, new Vector2(0.5f, 1f),
            Vector2.zero, Vector2.zero);
        TextMeshProUGUI contentText = contentObject.GetComponent<TextMeshProUGUI>();
        contentText.font = difficultyInfoFont;
        contentText.fontSize = DifficultyInfoBodyFontSize;
        contentText.fontStyle = FontStyles.Bold;
        contentText.color = Color.white;
        contentText.alpha = 1f;
        contentText.alignment = TextAlignmentOptions.TopLeft;
        contentText.textWrappingMode = TextWrappingModes.Normal;
        contentText.overflowMode = TextOverflowModes.Overflow;
        contentText.raycastTarget = false;
        ContentSizeFitter contentSizeFitter = contentObject.GetComponent<ContentSizeFitter>();
        contentSizeFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        contentSizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        GameObject scrollbarObject = new GameObject("DifficultyInfoVerticalScrollbar", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(Image), typeof(Scrollbar));
        scrollbarObject.transform.SetParent(scrollViewObject.transform, false);
        RectTransform scrollbarRect = scrollbarObject.GetComponent<RectTransform>();
        SetRect(scrollbarRect, new Vector2(1f, 0f), Vector2.one, new Vector2(1f, 0.5f),
            new Vector2(-2f, 0f), new Vector2(10f, 0f));
        Image scrollbarBackground = scrollbarObject.GetComponent<Image>();
        scrollbarBackground.color = RowColor;
        scrollbarBackground.raycastTarget = true;

        Image scrollbarHandle = CreateImage(scrollbarObject.transform, "Handle", AccentColor,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-4f, -8f));
        scrollbarHandle.raycastTarget = true;
        Scrollbar scrollbar = scrollbarObject.GetComponent<Scrollbar>();
        scrollbar.handleRect = scrollbarHandle.rectTransform;
        scrollbar.targetGraphic = scrollbarHandle;
        scrollbar.direction = Scrollbar.Direction.BottomToTop;

        ScrollRect scrollRect = scrollViewObject.GetComponent<ScrollRect>();
        difficultyInfoScrollRect = scrollRect;
        scrollRect.content = contentRect;
        scrollRect.viewport = viewportRect;
        scrollRect.horizontal = false;
        scrollRect.vertical = true;
        scrollRect.inertia = false;
        scrollRect.movementType = ScrollRect.MovementType.Clamped;
        scrollRect.scrollSensitivity = DifficultyInfoBodyFontSize;
        scrollRect.horizontalScrollbar = null;
        scrollRect.verticalScrollbar = scrollbar;
        scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
        scrollRect.horizontalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
        descriptionText = contentText;
    }

    private TextMeshProUGUI CreateDifficultyInfoLabel(Transform parent, string objectName, string content,
        int fontSize, Color color, TextAlignmentOptions alignment, Vector2 anchoredPosition, Vector2 sizeDelta)
    {
        GameObject labelObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer),
            typeof(TextMeshProUGUI));
        labelObject.transform.SetParent(parent, false);
        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        SetRect(labelRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f), anchoredPosition, sizeDelta);

        TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
        label.font = difficultyInfoFont;
        label.fontSize = fontSize;
        label.fontStyle = FontStyles.Bold;
        label.color = color;
        label.alignment = alignment;
        label.textWrappingMode = TextWrappingModes.Normal;
        label.text = content;
        label.raycastTarget = false;
        return label;
    }


    private void HandleDifficultyOptionClicked(int difficultyPresetIndex)
    {
        if (difficultyPresetIndex == HardDifficultyPresetIndex &&
            !DifficultySettings.IsDifficultyUnlocked(difficultyPresetIndex))
        {
            showingHardUnlockRequirements = true;
            RefreshDifficultyOptionStates();
            RefreshDifficultyInfoPanel();
            return;
        }

        SetSelectedDifficulty(difficultyPresetIndex);
    }

    private void SetSelectedDifficulty(int difficultyPresetIndex)
    {
        int optionIndex = GetDifficultyOptionIndex(difficultyPresetIndex);
        if (difficultyOptionButtons == null || optionIndex < 0)
            return;
        if (!DifficultySettings.IsDifficultyUnlocked(difficultyPresetIndex))
        {
            HandleDifficultyOptionClicked(difficultyPresetIndex);
            return;
        }

        showingHardUnlockRequirements = false;
        selectedDifficultyIndex = difficultyPresetIndex;
        DifficultySettings.ConfigureStats(difficultyStats);
        DifficultySettings.SaveSelectedDifficulty(selectedDifficultyIndex);
        RefreshDifficultyOptionStates();
        RefreshDifficultyInfoPanel();
    }

    private void RefreshDifficultyOptionStates()
    {
        if (difficultyOptionButtons == null)
            return;

        for (int index = 0; index < difficultyOptionButtons.Length; index++)
        {
            int visiblePresetIndex = VisibleDifficultyPresetIndices[index];
            bool isSelected = visiblePresetIndex == selectedDifficultyIndex ||
                (showingHardUnlockRequirements && visiblePresetIndex == HardDifficultyPresetIndex);
            bool isUnlocked = DifficultySettings.IsDifficultyUnlocked(visiblePresetIndex);
            difficultyOptionBackgrounds[index].color = isUnlocked
                ? isSelected ? SelectedDifficultyColor : ButtonColor
                : new Color(0.035f, 0.045f, 0.052f, 0.92f);
            difficultyOptionOutlines[index].enabled = isSelected;
            if (difficultyOptionIcons[index] != null)
            {
                Color iconColor = isUnlocked ? Color.white : MutedTextColor;
                iconColor.a = isUnlocked ? (isSelected ? 1f : 0.78f) : 0.38f;
                difficultyOptionIcons[index].color = iconColor;
            }
            difficultyOptionButtons[index].interactable = isUnlocked ||
                visiblePresetIndex == HardDifficultyPresetIndex;
            if (difficultyOptionLockLabels[index] != null)
                difficultyOptionLockLabels[index].gameObject.SetActive(!isUnlocked);
        }

        if (startGameButton != null)
            startGameButton.interactable = !showingHardUnlockRequirements &&
                DifficultySettings.IsDifficultyUnlocked(selectedDifficultyIndex);
    }

    private void RefreshDifficultyInfoPanel()
    {
        if (descriptionText == null)
            return;
        if (showingHardUnlockRequirements)
        {
            descriptionText.text = "WIN A RUN ON NORMAL OR MEDIUM TO UNLOCK HARD.";
            if (difficultyOverviewText != null)
                difficultyOverviewText.text = "- FINISH WITH MORE THAN 50 WELLNESS";
            if (difficultySeverityText != null)
                difficultySeverityText.text = "- HARD UNLOCKS AFTER THE QUALIFYING WIN";

            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(descriptionText.rectTransform);
            return;
        }


        int optionIndex = GetDifficultyOptionIndex(selectedDifficultyIndex);
        if (optionIndex < 0)
            optionIndex = 0;

        int presetIndex = VisibleDifficultyPresetIndices[optionIndex];
        DifficultyStats[] defaultStats = null;
        DifficultyStats stats = difficultyStats != null && presetIndex < difficultyStats.Length
            ? difficultyStats[presetIndex]
            : null;
        if (stats == null)
        {
            defaultStats = DifficultySettings.CreateDefaultStats();
            stats = defaultStats[presetIndex];
        }

        descriptionText.text = DifficultySummaries[optionIndex];
        if (difficultyOverviewText != null)
            difficultyOverviewText.text = "-" + stats.infectionsPerDay + " INFECTIONS PER DAY";
        if (difficultySeverityText != null)
            difficultySeverityText.text = BuildDifficultySeverity(optionIndex);

        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(descriptionText.rectTransform);
    }

    private static string BuildDifficultySeverity(int optionIndex)
    {
        string severityRange = optionIndex switch
        {
            0 => ColorizeSeverity("MILD", MildSeverityColor) + " TO " + ColorizeSeverity("MODERATE", ModerateSeverityColor),
            1 => ColorizeSeverity("MILD", MildSeverityColor) + " TO " + ColorizeSeverity("SEVERE", SevereSeverityColor),
            _ => ColorizeSeverity("MODERATE", ModerateSeverityColor) + " TO " + ColorizeSeverity("SEVERE", SevereSeverityColor)
        };

        return "-" + severityRange + "\nPATHOGENS\n" + GetDifficultyCallout(optionIndex);
    }

    private static string GetDifficultyCallout(int optionIndex)
    {
        return optionIndex switch
        {
            0 => "- FOR BEGINNERS",
            1 => "- BALANCED GAMEPLAY",
            _ => "- NO HINTS"
        };
    }

    private static string ColorizeSeverity(string label, Color color)
    {
        return "<color=#" + ColorUtility.ToHtmlStringRGB(color) + "><b>" + label + "</b></color>";
    }

    private static int GetDifficultyOptionIndex(int difficultyPresetIndex)
    {
        for (int index = 0; index < VisibleDifficultyPresetIndices.Length; index++)
        {
            if (VisibleDifficultyPresetIndices[index] == difficultyPresetIndex)
                return index;
        }

        return -1;
    }

    private static string FormatDifficultyValue(float value)
    {
        return value.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
    }


    private Slider CreateDifficultyRow(Transform parent, string settingName, string displayLabel, int anchoredY, int initialValue)
    {
        GameObject row = new GameObject(settingName + "DifficultyRow", typeof(RectTransform), typeof(Image));
        row.transform.SetParent(parent, false);
        RectTransform rowRect = row.GetComponent<RectTransform>();
        SetRect(rowRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f), new Vector2(0, anchoredY), new Vector2(OverlayWidth - 100, RowHeight));
        Image rowImage = row.GetComponent<Image>();
        rowImage.color = RowColor;
        rowImage.raycastTarget = false;

        CreateText(row.transform, settingName + "Label", displayLabel, RowTitleFontSize, FontStyle.Bold,
            TextColor, TextAnchor.MiddleLeft, new Vector2(24, 30), new Vector2(RowLabelWidth, 34),
            new Vector2(0, 0.5f));
        TextMeshProUGUI valueText = CreateText(row.transform, settingName + "Value", initialValue.ToString(), ValueFontSize,
            FontStyle.Bold, AccentColor, TextAnchor.MiddleRight, new Vector2(-24, 30),
            new Vector2(LevelValueWidth, 34), new Vector2(1f, 0.5f));

        Slider slider = CreateSlider(row.transform, settingName + "Slider", initialValue,
            new Vector2(0, -24), SliderWidth, SliderHeight);
        slider.onValueChanged.AddListener(value => valueText.text = Mathf.RoundToInt(value).ToString());

        CreateButton(row.transform, settingName + "MinusButton", "−", ControlButtonSize, ControlButtonSize,
            new Vector2(-310, -24), () => slider.value = Mathf.Max(slider.minValue, slider.value - 1));
        CreateButton(row.transform, settingName + "PlusButton", "+", ControlButtonSize, ControlButtonSize,
            new Vector2(310, -24), () => slider.value = Mathf.Min(slider.maxValue, slider.value + 1));
        return slider;
    }

    private Slider CreateSlider(Transform parent, string objectName, int initialValue, Vector2 position,
        int width, int height)
    {
        GameObject sliderObject = new GameObject(objectName, typeof(RectTransform), typeof(Slider));
        sliderObject.transform.SetParent(parent, false);
        RectTransform sliderRect = sliderObject.GetComponent<RectTransform>();
        SetRect(sliderRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f), position, new Vector2(width, height));

        Image background = CreateImage(sliderObject.transform, "Background", RowColor,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        RectTransform fillArea = CreateSliderArea(sliderObject.transform, "Fill Area");
        Image fill = CreateImage(fillArea, "Fill", AccentColor,
            new Vector2(0, 0.25f), new Vector2(1, 0.75f), new Vector2(0, 0.5f),
            Vector2.zero, Vector2.zero);
        RectTransform handleArea = CreateSliderArea(sliderObject.transform, "Handle Slide Area");
        Image handle = CreateImage(handleArea, "Handle", TextColor,
            new Vector2(0, 0), new Vector2(0, 1), new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(24, 0));

        Slider slider = sliderObject.GetComponent<Slider>();
        slider.fillRect = fill.rectTransform;
        slider.handleRect = handle.rectTransform;
        slider.targetGraphic = handle;
        slider.minValue = DifficultySettings.MinimumLevel;
        slider.maxValue = DifficultySettings.MaximumLevel;
        slider.wholeNumbers = true;
        slider.value = Mathf.Clamp(initialValue, DifficultySettings.MinimumLevel, DifficultySettings.MaximumLevel);
        slider.direction = Slider.Direction.LeftToRight;
        slider.navigation = new Navigation { mode = Navigation.Mode.Automatic };
        background.raycastTarget = true;
        fill.raycastTarget = false;
        handle.raycastTarget = true;
        return slider;
    }

    private static RectTransform CreateSliderArea(Transform parent, string objectName)
    {
        GameObject areaObject = new GameObject(objectName, typeof(RectTransform));
        areaObject.transform.SetParent(parent, false);
        RectTransform areaRect = areaObject.GetComponent<RectTransform>();
        SetRect(areaRect, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(-24, 0));
        return areaRect;
    }


    private Button CreateButton(Transform parent, string objectName, string label, int width, int height,
        Vector2 position, UnityAction onClick)
    {
        GameObject buttonObject = new GameObject(objectName, typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        SetRect(buttonRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f), position, new Vector2(width, height));

        Image buttonImage = buttonObject.GetComponent<Image>();
        buttonImage.color = ButtonColor;
        buttonImage.raycastTarget = true;
        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = buttonImage;
        button.transition = Selectable.Transition.ColorTint;
        button.onClick.AddListener(onClick);
        button.colors = new ColorBlock
        {
            normalColor = ButtonColor,
            highlightedColor = AccentColor,
            pressedColor = new Color(0.12f, 0.55f, 0.54f, 1f),
            selectedColor = AccentColor,
            disabledColor = new Color(0.25f, 0.32f, 0.34f, 0.5f),
            colorMultiplier = 1f,
            fadeDuration = 0.12f
        };

        CreateText(buttonObject.transform, "Label", label, ButtonFontSize, FontStyle.Bold, TextColor,
            TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), true);
        return button;
    }

    private static void ApplyActionButtonStyle(Button button, Color normalColor)
    {
        if (button == null)
            return;

        Image buttonImage = button.GetComponent<Image>();
        if (buttonImage != null)
            buttonImage.color = normalColor;

        ColorBlock colors = button.colors;
        colors.normalColor = normalColor;
        colors.highlightedColor = Color.Lerp(normalColor, Color.white, 0.16f);
        colors.selectedColor = colors.highlightedColor;
        colors.pressedColor = Color.Lerp(normalColor, Color.black, 0.18f);
        button.colors = colors;
    }

    private static Sprite LoadDifficultyIcon(string resourcePath)
    {
        Texture2D iconTexture = Resources.Load<Texture2D>(resourcePath);
        if (iconTexture == null)
        {
            Debug.LogWarning($"Difficulty icon could not be loaded from Resources/{resourcePath}.");
            return null;
        }

        return Sprite.Create(iconTexture, new Rect(0f, 0f, iconTexture.width, iconTexture.height),
            new Vector2(0.5f, 0.5f), 100f);
    }
    private static Sprite GetDifficultyBadgeSprite()
    {
        if (difficultyBadgeSprite != null)
            return difficultyBadgeSprite;

        Texture2D texture = new Texture2D(DifficultyBadgeTextureSize, DifficultyBadgeTextureSize,
            TextureFormat.RGBA32, false);
        texture.name = "Difficulty Badge Texture";
        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;

        Color32[] pixels = new Color32[DifficultyBadgeTextureSize * DifficultyBadgeTextureSize];
        float center = DifficultyBadgeTextureSize * 0.5f;
        float radius = center - 2f;
        for (int y = 0; y < DifficultyBadgeTextureSize; y++)
        {
            for (int x = 0; x < DifficultyBadgeTextureSize; x++)
            {
                float dx = x + 0.5f - center;
                float dy = y + 0.5f - center;
                float alpha = Mathf.Clamp01(radius + 0.5f - Mathf.Sqrt(dx * dx + dy * dy));
                pixels[y * DifficultyBadgeTextureSize + x] = new Color32(255, 255, 255,
                    (byte)Mathf.RoundToInt(alpha * 255f));
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply(false, true);
        difficultyBadgeSprite = Sprite.Create(texture,
            new Rect(0f, 0f, DifficultyBadgeTextureSize, DifficultyBadgeTextureSize),
            new Vector2(0.5f, 0.5f), DifficultyBadgeTextureSize);
        difficultyBadgeSprite.name = "Difficulty Badge Sprite";
        return difficultyBadgeSprite;
    }



    private static Image CreateImage(Transform parent, string objectName, Color color,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPosition, Vector2 sizeDelta)
    {
        GameObject imageObject = new GameObject(objectName, typeof(RectTransform), typeof(Image));
        imageObject.transform.SetParent(parent, false);
        RectTransform rect = imageObject.GetComponent<RectTransform>();
        SetRect(rect, anchorMin, anchorMax, pivot, anchoredPosition, sizeDelta);
        Image image = imageObject.GetComponent<Image>();
        image.color = color;
        return image;
    }

    private static TextMeshProUGUI CreateText(Transform parent, string objectName, string content, int fontSize,
        FontStyle fontStyle, Color color, TextAnchor alignment, Vector2 anchoredPosition, Vector2 sizeDelta,
        Vector2? anchor = null, bool stretch = false)
    {
        GameObject textObject = new GameObject(objectName,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);
        RectTransform textRect = textObject.GetComponent<RectTransform>();
        Vector2 resolvedAnchor = anchor ?? new Vector2(0.5f, 0.5f);
        SetRect(textRect, stretch ? Vector2.zero : resolvedAnchor, stretch ? Vector2.one : resolvedAnchor,
            stretch ? new Vector2(0.5f, 0.5f) : resolvedAnchor, anchoredPosition, sizeDelta);

        if (bankGothicFont == null)
            bankGothicFont = Resources.Load<TMP_FontAsset>(BankGothicFontResourceName);

        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        text.font = bankGothicFont != null ? bankGothicFont : TMP_Settings.defaultFontAsset;
        text.text = content;
        text.fontSize = fontSize;
        text.fontStyle = fontStyle == FontStyle.Bold ? FontStyles.Bold :
            fontStyle == FontStyle.Italic ? FontStyles.Italic : FontStyles.Normal;
        text.color = color;
        text.alignment = ConvertTextAlignment(alignment);
        text.textWrappingMode = TextWrappingModes.Normal;
        text.overflowMode = TextOverflowModes.Overflow;
        text.raycastTarget = false;
        return text;
    }

    private static TextAlignmentOptions ConvertTextAlignment(TextAnchor alignment)
    {
        switch (alignment)
        {
            case TextAnchor.UpperLeft: return TextAlignmentOptions.TopLeft;
            case TextAnchor.UpperCenter: return TextAlignmentOptions.Top;
            case TextAnchor.UpperRight: return TextAlignmentOptions.TopRight;
            case TextAnchor.MiddleLeft: return TextAlignmentOptions.MidlineLeft;
            case TextAnchor.MiddleRight: return TextAlignmentOptions.MidlineRight;
            case TextAnchor.LowerLeft: return TextAlignmentOptions.BottomLeft;
            case TextAnchor.LowerCenter: return TextAlignmentOptions.Bottom;
            case TextAnchor.LowerRight: return TextAlignmentOptions.BottomRight;
            default: return TextAlignmentOptions.Center;
        }
    }

    private static void SetRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
        Vector2 anchoredPosition, Vector2 sizeDelta)
    {
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = sizeDelta;
        rect.localScale = Vector3.one;
    }

    private void ReturnToMainMenu()
    {
        SceneManager.LoadScene(MainMenuSceneName);
    }

    private void ContinueSavedRun()
    {
        if (!RunPersistence.RequestContinue())
        {
            resumePanel.SetActive(false);
            difficultyPanel.SetActive(true);
            return;
        }

        SceneManager.LoadScene(GameSceneName);
    }

    private void StartNewRun()
    {
        if (resumePanel != null)
            resumePanel.SetActive(false);
        if (difficultyPanel != null)
            difficultyPanel.SetActive(true);

        showingHardUnlockRequirements = false;
        RefreshDifficultyOptionStates();
        RefreshDifficultyInfoPanel();
    }

    private void StartGame()
    {
        if (showingHardUnlockRequirements ||
            !DifficultySettings.IsDifficultyUnlocked(selectedDifficultyIndex))
        {
            return;
        }

        DifficultySettings.ConfigureStats(difficultyStats);
        DifficultySettings.SaveSelectedDifficulty(selectedDifficultyIndex);
        RunPersistence.BeginNewRun(selectedDifficultyIndex);
        SceneManager.LoadScene(GameSceneName);
    }
}
