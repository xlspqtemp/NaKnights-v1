using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Builds the Objectives HUD button and its mission board.</summary>
public sealed class HudObjectivesPanelUI : MonoBehaviour
{
    private const string ObjectivesIconResourcePath = "UI/Objectives icon";
    private const string FontResourcePath = "BankGothicMediumSDF";
    private const string ButtonObjectName = "ObjectivesIconButton";
    private const string PanelObjectName = "ObjectivesPanel";
    private const float HudIconScale = 1.5f;
    private const float IconButtonSize = 72f * HudIconScale;
    private const float IconButtonSpacing = 116f;
    private const float PanelWidthRatio = 0.92f;
    private const float PanelHeightRatio = 0.90f;
    private const float PanelMaximumWidth = 1500f;
    private const float PanelMaximumHeight = 1040f;
    private const int ObjectiveCount = 9;
    private const string ObjectiveProgressColor = "#FFC24B";
    private const float ObjectiveBadgeSize = 38f;

    private static readonly Color PanelColor = new Color(0.012f, 0.055f, 0.072f, 0.98f);
    private static readonly Color CardColor = new Color(0.025f, 0.285f, 0.32f, 1f);
    private static readonly Color CardHeaderColor = new Color(0.035f, 0.39f, 0.43f, 1f);
    private static readonly Color BannerColor = new Color(0.012f, 0.22f, 0.255f, 1f);
    private static readonly Color CyanColor = new Color(0f, 0.91f, 1f, 1f);
    private static readonly Color WellnessTextColor = new Color(0.02f, 1f, 0.24f, 1f);
    private static readonly Color CloseButtonColor = new Color(0.86f, 0.055f, 0.075f, 1f);
    private static readonly Color WhiteColor = Color.white;

    // Legacy ObjectiveStatus colors are intentionally unused by the mission-board presentation.
    private static readonly Color ObjectiveRedColor = new Color(0.96f, 0.12f, 0.16f, 1f);
    private static readonly Color ObjectiveAmberColor = new Color(1f, 0.65f, 0.08f, 1f);
    private static readonly Color ObjectiveGreenColor = new Color(0.0f, 0.86f, 0.42f, 1f);
    private static readonly Color BadgeColor = new Color(0.9f, 0.08f, 0.12f, 1f);

    private static readonly string[] CardHeaders =
    {
        "INNATE, THE FIRST LINE OF RESPONSE",
        "SPECIFIC, SLOW BUT STAGGERING",
        "DEFENSE, KEEPING THE BODIES OUT"
    };

    private static readonly string[][] CardItems =
    {
        new[]
        {
            "-Clear 3 bacterias successfully.",
            "-Respond to an infection within 20 seconds",
            "-Complete a day with no wellness drain."
        },
        new[]
        {
            "-Contain a viral.",
            "-Deploy a killer T cell on a viral.",
            "-Successfully tag a bacteria using B cell."
        },
        new[]
        {
            "-Prevent barrier breaches",
            "-Keep digestive barrier above 70 for a full day",
            "-Restore a damaged barrier"
        }
    };

    private static readonly string[] ObjectiveIds =
    {
        "clear-3-bacteria",
        "respond-within-20-seconds",
        "day-with-no-wellness-drain",
        "contain-a-viral",
        "deploy-killer-t-on-viral",
        "tag-a-bacteria-with-b-cell",
        "prevent-barrier-breaches",
        "digestive-barrier-above-70-for-a-full-day",
        "restore-a-damaged-barrier"
    };





    private RectTransform canvasRect;
    private RectTransform codexButtonRect;
    private RectTransform objectivesButtonRect;
    private RectTransform objectivesPanelRect;
    private readonly Image[][] cardSelectionEdges = new Image[3][];
    private readonly TextMeshProUGUI[] checklistLabels = new TextMeshProUGUI[ObjectiveCount];
    private readonly Image[] checklistCheckboxFills = new Image[ObjectiveCount];
    private RectTransform objectiveCountBadgeRect;
    private TextMeshProUGUI objectiveCountBadgeLabel;
    private ObjectiveTracker subscribedTracker;
    private bool boardNeedsRefresh = true;
    private int selectedCardIndex = -1;
    private static Sprite whiteSquareSprite;

    /// <summary>Creates the Objectives icon beneath the Codex icon and prepares its mission board.</summary>
    public void Initialize(RectTransform targetCanvas, RectTransform targetCodexButton)
    {
        canvasRect = targetCanvas;
        codexButtonRect = targetCodexButton;
        if (canvasRect == null || codexButtonRect == null)
            return;

        if (whiteSquareSprite == null)
            whiteSquareSprite = CreateWhiteSquareSprite();

        Transform previousButton = canvasRect.Find(ButtonObjectName);
        if (previousButton != null)
            Destroy(previousButton.gameObject);
        Transform previousPanel = canvasRect.Find(PanelObjectName);
        if (previousPanel != null)
            Destroy(previousPanel.gameObject);

        CreateObjectivesButton();
        CreateObjectivesPanel();
        UpdateButtonPosition();
        UpdatePanelSize();
    }

    private void Update()
    {
        if (objectivesPanelRect != null && objectivesPanelRect.gameObject.activeSelf && Input.GetKeyDown(KeyCode.Escape))
            CloseMissionBoard();
    }

    private void LateUpdate()
    {
        UpdateButtonPosition();
        UpdatePanelSize();
        RefreshTrackerSubscription();
        if (boardNeedsRefresh)
            RefreshMissionBoard();
    }

    private void OnDisable()
    {
        if (subscribedTracker != null)
            subscribedTracker.ObjectivesChanged -= HandleObjectivesChanged;
        subscribedTracker = null;
    }

    private void CreateObjectivesButton()
    {
        GameObject buttonObject = new GameObject(ButtonObjectName,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(canvasRect, false);
        objectivesButtonRect = buttonObject.GetComponent<RectTransform>();
        objectivesButtonRect.anchorMin = new Vector2(0f, 1f);
        objectivesButtonRect.anchorMax = new Vector2(0f, 1f);
        objectivesButtonRect.pivot = new Vector2(0f, 1f);
        objectivesButtonRect.sizeDelta = new Vector2(IconButtonSize, IconButtonSize);

        Image iconImage = buttonObject.GetComponent<Image>();
        iconImage.sprite = LoadIconSprite(ObjectivesIconResourcePath);
        iconImage.color = Color.white;
        iconImage.preserveAspect = true;
        iconImage.raycastTarget = true;
        if (iconImage.sprite == null)
            Debug.LogWarning("Objectives HUD icon was not found: " + ObjectivesIconResourcePath);

        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = iconImage;
        button.transition = Selectable.Transition.ColorTint;
        button.colors = new ColorBlock
        {
            normalColor = Color.white,
            highlightedColor = new Color(0.65f, 1f, 1f, 1f),
            pressedColor = new Color(0.2f, 0.9f, 0.95f, 1f),
            selectedColor = Color.white,
            disabledColor = new Color(1f, 1f, 1f, 0.5f),
            colorMultiplier = 1f,
            fadeDuration = 0.12f
        };
        TutorialHudIconStyle.Apply(button);
        button.onClick.AddListener(ToggleObjectivesPanel);
        button.onClick.AddListener(() => GameplaySfxManager.Instance?.PlaySideIconClick());
        CreateObjectiveCountBadge(buttonObject.transform);

        HudHoverTooltip tooltip = buttonObject.AddComponent<HudHoverTooltip>();
        tooltip.Initialize(canvasRect, objectivesButtonRect, "Objectives");
    }

    private void CreateObjectivesPanel()
    {
        GameObject panelObject = new GameObject(PanelObjectName,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panelObject.transform.SetParent(canvasRect, false);
        objectivesPanelRect = panelObject.GetComponent<RectTransform>();
        objectivesPanelRect.anchorMin = new Vector2(0.5f, 0.5f);
        objectivesPanelRect.anchorMax = new Vector2(0.5f, 0.5f);
        objectivesPanelRect.pivot = new Vector2(0.5f, 0.5f);
        objectivesPanelRect.anchoredPosition = Vector2.zero;

        Image panelImage = panelObject.GetComponent<Image>();
        ConfigureImage(panelImage, PanelColor, true);

        TMP_FontAsset font = Resources.Load<TMP_FontAsset>(FontResourcePath) ?? TMP_Settings.defaultFontAsset;
        CreateText(panelObject.transform, "Mission Board Title",
            new Vector2(0.08f, 0.895f), new Vector2(0.92f, 0.98f),
            font, 34f, 40f, 24f, WhiteColor, TextAlignmentOptions.Center, "MISSION BOARD");

        CreateWellnessBanner(panelObject.transform, font);

        for (int index = 0; index < CardHeaders.Length; index++)
            CreateMissionCard(panelObject.transform, index, font);

        CreateCloseButton(panelObject.transform, font);
        UpdatePanelSize();
        panelObject.SetActive(false);
    }

    private void CreateWellnessBanner(Transform parent, TMP_FontAsset font)
    {
        RectTransform bannerBorderRect = CreateImageRect(parent, "Wellness Banner Cyan Border",
            new Vector2(0.055f, 0.755f), new Vector2(0.945f, 0.865f), CyanColor, false);
        Image bannerBorderImage = bannerBorderRect.GetComponent<Image>();
        RectTransform bannerFillRect = CreateImageRect(bannerBorderRect,
            "Wellness Banner Teal Fill", Vector2.zero, Vector2.one, BannerColor, false);
        SetStretch(bannerFillRect, Vector2.zero, Vector2.one);
        bannerFillRect.offsetMin = new Vector2(3f, 3f);
        bannerFillRect.offsetMax = new Vector2(-3f, -3f);
        bannerBorderImage.raycastTarget = false;

        RectTransform checkboxRect = CreateImageRect(bannerFillRect, "Wellness Banner Checkbox",
            new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), CyanColor, false);
        checkboxRect.pivot = new Vector2(0.5f, 0.5f);
        checkboxRect.sizeDelta = new Vector2(30f, 30f);
        checkboxRect.anchoredPosition = new Vector2(27f, 0f);
        RectTransform checkboxFillRect = CreateImageRect(checkboxRect,
            "Wellness Banner Checkbox Empty", Vector2.zero, Vector2.one, BannerColor, false);
        SetStretch(checkboxFillRect, Vector2.zero, Vector2.one);
        checkboxFillRect.offsetMin = new Vector2(3f, 3f);
        checkboxFillRect.offsetMax = new Vector2(-3f, -3f);

        TextMeshProUGUI wellnessLabel = CreateText(bannerFillRect, "Wellness Mission Text",
            new Vector2(0f, 0f), Vector2.one, font, 24f, 30f, 16f,
            WellnessTextColor, TextAlignmentOptions.MidlineLeft,
            "MAINTAIN WELLNESS ABOVE 50 UNTIL DAY 14");
        wellnessLabel.rectTransform.offsetMin = new Vector2(76f, 2f);
        wellnessLabel.rectTransform.offsetMax = new Vector2(-16f, -2f);
        wellnessLabel.fontStyle = FontStyles.Bold;
    }

    private void CreateMissionCard(Transform parent, int index, TMP_FontAsset font)
    {
        float left = 0.055f + index * 0.30f;
        RectTransform cardRect = CreateImageRect(parent, "Mission Card " + index,
            new Vector2(left, 0.17f), new Vector2(left + 0.29f, 0.72f), CardColor, true);
        Button cardButton = cardRect.gameObject.AddComponent<Button>();
        cardButton.targetGraphic = cardRect.GetComponent<Image>();
        cardButton.transition = Selectable.Transition.None;
        int cardIndex = index;
        cardButton.onClick.AddListener(() => SelectCard(cardIndex));

        float edgeThickness = 3f;
        cardSelectionEdges[index] = CreateSelectionEdges(cardRect, edgeThickness);

        RectTransform headerStripRect = CreateImageRect(cardRect, "Mission Card Header Strip",
            new Vector2(0.035f, 0.84f), new Vector2(0.965f, 0.965f), CardHeaderColor, false);
        CreateText(headerStripRect, "Mission Card Header Text",
            Vector2.zero, Vector2.one, font, 19f, 22f, 13f,
            WhiteColor, TextAlignmentOptions.Center, CardHeaders[index]);

        for (int itemIndex = 0; itemIndex < CardItems[index].Length; itemIndex++)
        {
            float rowBottom = 0.64f - itemIndex * 0.245f;
            RectTransform rowRect = CreateEmptyRect(cardRect, "Mission Checklist Row " + itemIndex,
                new Vector2(0.055f, rowBottom), new Vector2(0.945f, rowBottom + 0.19f));
            CreateChecklistItem(rowRect, CardItems[index][itemIndex], font, index * 3 + itemIndex);
        }
    }

    private void CreateChecklistItem(Transform parent, string itemText, TMP_FontAsset font, int objectiveIndex)
    {
        float checkboxSize = 24f;
        RectTransform checkboxRect = CreateImageRect(parent, "Mission Checklist Cyan Checkbox",
            new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), CyanColor, false);
        checkboxRect.pivot = new Vector2(0f, 0.5f);
        checkboxRect.sizeDelta = new Vector2(checkboxSize, checkboxSize);
        checkboxRect.anchoredPosition = new Vector2(2f, 0f);
        RectTransform checkboxFillRect = CreateImageRect(checkboxRect,
            "Mission Checklist Empty Checkbox", Vector2.zero, Vector2.one, CardColor, false);
        SetStretch(checkboxFillRect, Vector2.zero, Vector2.one);
        checkboxFillRect.offsetMin = new Vector2(2.5f, 2.5f);
        checkboxFillRect.offsetMax = new Vector2(-2.5f, -2.5f);

        Image checkboxFillImage = checkboxFillRect.GetComponent<Image>();
        checkboxFillImage.color = CardColor;
        checklistCheckboxFills[objectiveIndex] = checkboxFillImage;

        TextMeshProUGUI itemLabel = CreateText(parent, "Mission Checklist Text",
            Vector2.zero, Vector2.one, font, 18f, 20f, 13f,
            WhiteColor, TextAlignmentOptions.MidlineLeft, itemText.TrimStart('-', ' '));
        itemLabel.rectTransform.offsetMin = new Vector2(38f, 1f);
        itemLabel.rectTransform.offsetMax = new Vector2(-1f, -1f);
        checklistLabels[objectiveIndex] = itemLabel;
    }

    private void CreateCloseButton(Transform parent, TMP_FontAsset font)
    {
        RectTransform closeButtonRect = CreateImageRect(parent, "Mission Board Close Button",
            new Vector2(0.79f, 0.055f), new Vector2(0.945f, 0.13f), CloseButtonColor, true);
        Button closeButton = closeButtonRect.gameObject.AddComponent<Button>();
        closeButton.targetGraphic = closeButtonRect.GetComponent<Image>();
        closeButton.transition = Selectable.Transition.None;
        closeButton.onClick.AddListener(CloseMissionBoard);

        CreateText(closeButtonRect, "Mission Board Close Label",
            Vector2.zero, Vector2.one, font, 20f, 24f, 15f,
            WhiteColor, TextAlignmentOptions.Center, "CLOSE");
    }

    private Image[] CreateSelectionEdges(RectTransform cardRect, float thickness)
    {
        Image[] edges = new Image[4];
        edges[0] = CreateEdge(cardRect, "Selected Outline Top", new Vector2(0f, 1f),
            new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, thickness));
        edges[1] = CreateEdge(cardRect, "Selected Outline Bottom", new Vector2(0f, 0f),
            new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, thickness));
        edges[2] = CreateEdge(cardRect, "Selected Outline Left", new Vector2(0f, 0f),
            new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(thickness, 0f));
        edges[3] = CreateEdge(cardRect, "Selected Outline Right", new Vector2(1f, 0f),
            new Vector2(1f, 1f), new Vector2(1f, 0.5f), new Vector2(thickness, 0f));

        for (int index = 0; index < edges.Length; index++)
            edges[index].gameObject.SetActive(false);
        return edges;
    }

    private Image CreateEdge(Transform parent, string objectName, Vector2 anchorMin,
        Vector2 anchorMax, Vector2 pivot, Vector2 sizeDelta)
    {
        RectTransform edgeRect = CreateImageRect(parent, objectName,
            anchorMin, anchorMax, CyanColor, false);
        edgeRect.pivot = pivot;
        edgeRect.sizeDelta = sizeDelta;
        return edgeRect.GetComponent<Image>();
    }

    private void SelectCard(int cardIndex)
    {
        selectedCardIndex = cardIndex;
        for (int index = 0; index < cardSelectionEdges.Length; index++)
        {
            if (cardSelectionEdges[index] == null)
                continue;

            for (int edgeIndex = 0; edgeIndex < cardSelectionEdges[index].Length; edgeIndex++)
                cardSelectionEdges[index][edgeIndex].gameObject.SetActive(index == selectedCardIndex);
        }
    }

    private void CreateObjectiveCountBadge(Transform parent)
    {
        GameObject badgeObject = new GameObject("Objectives Completion Count",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        badgeObject.transform.SetParent(parent, false);
        objectiveCountBadgeRect = badgeObject.GetComponent<RectTransform>();
        objectiveCountBadgeRect.anchorMin = Vector2.one;
        objectiveCountBadgeRect.anchorMax = Vector2.one;
        objectiveCountBadgeRect.pivot = Vector2.one;
        objectiveCountBadgeRect.anchoredPosition = new Vector2(-2f, -2f);
        objectiveCountBadgeRect.sizeDelta = new Vector2(ObjectiveBadgeSize, ObjectiveBadgeSize);

        Image badgeImage = badgeObject.GetComponent<Image>();
        badgeImage.sprite = whiteSquareSprite;
        badgeImage.color = BadgeColor;
        badgeImage.raycastTarget = false;

        TMP_FontAsset font = Resources.Load<TMP_FontAsset>(FontResourcePath) ?? TMP_Settings.defaultFontAsset;
        objectiveCountBadgeLabel = CreateText(badgeObject.transform, "Objectives Completion Count Label",
            Vector2.zero, Vector2.one, font, 22f, 24f, 16f,
            Color.white, TextAlignmentOptions.Center, string.Empty);
        badgeObject.SetActive(false);
    }

    private void RefreshTrackerSubscription()
    {
        ObjectiveTracker currentTracker = ObjectiveTracker.Instance;
        if (currentTracker == subscribedTracker)
            return;

        if (subscribedTracker != null)
            subscribedTracker.ObjectivesChanged -= HandleObjectivesChanged;
        subscribedTracker = currentTracker;
        if (subscribedTracker != null)
            subscribedTracker.ObjectivesChanged += HandleObjectivesChanged;
        boardNeedsRefresh = true;
    }

    private void HandleObjectivesChanged()
    {
        boardNeedsRefresh = true;
    }

    private void RefreshMissionBoard()
    {
        ObjectiveTracker tracker = subscribedTracker != null ? subscribedTracker : ObjectiveTracker.Instance;
        for (int index = 0; index < ObjectiveIds.Length; index++)
        {
            ObjectiveTracker.Objective objective = FindObjective(tracker, ObjectiveIds[index]);
            bool isCompleted = objective != null && objective.Completed;
            bool isInProgress = objective != null && objective.InProgress;
            if (checklistCheckboxFills[index] != null)
                checklistCheckboxFills[index].color = isCompleted ? ObjectiveGreenColor : CardColor;
            if (checklistLabels[index] != null)
            {
                checklistLabels[index].text = CardItems[index / 3][index % 3].TrimStart('-', ' ');
                if (isInProgress && !isCompleted)
                {
                    checklistLabels[index].text += " <color=" + ObjectiveProgressColor + ">(IN PROGRESS)</color>";
                }
            }
        }

        int completedCount = tracker != null ? tracker.CompletedObjectiveCount : 0;
        if (objectiveCountBadgeRect != null)
            objectiveCountBadgeRect.gameObject.SetActive(completedCount > 0);
        if (objectiveCountBadgeLabel != null)
            objectiveCountBadgeLabel.text = completedCount.ToString();

        boardNeedsRefresh = false;
    }

    private static ObjectiveTracker.Objective FindObjective(ObjectiveTracker tracker, string objectiveId)
    {
        if (tracker == null)
            return null;

        foreach (ObjectiveTracker.Objective objective in tracker.Objectives)
        {
            if (string.Equals(objective.Id, objectiveId, System.StringComparison.OrdinalIgnoreCase))
                return objective;
        }

        return null;
    }

    private void ToggleObjectivesPanel()
    {
        if (TutorialConfig.IsTutorialModeActive || objectivesPanelRect == null)
            return;

        bool shouldOpen = !objectivesPanelRect.gameObject.activeSelf;
        objectivesPanelRect.gameObject.SetActive(shouldOpen);
        if (shouldOpen)
            objectivesPanelRect.SetAsLastSibling();
    }

    private void CloseMissionBoard()
    {
        if (objectivesPanelRect != null)
            objectivesPanelRect.gameObject.SetActive(false);
    }

    private void UpdateButtonPosition()
    {
        if (objectivesButtonRect == null || codexButtonRect == null)
            return;

        objectivesButtonRect.anchoredPosition = codexButtonRect.anchoredPosition +
            new Vector2(0f, -IconButtonSpacing);
    }

    private void UpdatePanelSize()
    {
        if (objectivesPanelRect == null || canvasRect == null)
            return;

        objectivesPanelRect.sizeDelta = new Vector2(
            Mathf.Min(canvasRect.rect.width * PanelWidthRatio, PanelMaximumWidth),
            Mathf.Min(canvasRect.rect.height * PanelHeightRatio, PanelMaximumHeight));
    }

    private RectTransform CreateImageRect(Transform parent, string objectName,
        Vector2 anchorMin, Vector2 anchorMax, Color color, bool raycastTarget)
    {
        GameObject imageObject = new GameObject(objectName,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        imageObject.transform.SetParent(parent, false);
        RectTransform rect = imageObject.GetComponent<RectTransform>();
        SetStretch(rect, anchorMin, anchorMax);
        Image image = imageObject.GetComponent<Image>();
        ConfigureImage(image, color, raycastTarget);
        return rect;
    }

    private RectTransform CreateEmptyRect(Transform parent, string objectName,
        Vector2 anchorMin, Vector2 anchorMax)
    {
        GameObject rowObject = new GameObject(objectName, typeof(RectTransform));
        rowObject.transform.SetParent(parent, false);
        RectTransform rect = rowObject.GetComponent<RectTransform>();
        SetStretch(rect, anchorMin, anchorMax);
        return rect;
    }

    private TextMeshProUGUI CreateText(Transform parent, string objectName,
        Vector2 anchorMin, Vector2 anchorMax, TMP_FontAsset font, float fontSize,
        float maximumFontSize, float minimumFontSize, Color color,
        TextAlignmentOptions alignment, string text)
    {
        GameObject textObject = new GameObject(objectName,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        SetStretch(rect, anchorMin, anchorMax);

        TextMeshProUGUI label = textObject.GetComponent<TextMeshProUGUI>();
        label.font = font;
        label.fontSize = fontSize;
        label.enableAutoSizing = true;
        label.fontSizeMin = minimumFontSize;
        label.fontSizeMax = maximumFontSize;
        label.textWrappingMode = TextWrappingModes.Normal;
        label.color = color;
        label.alignment = alignment;
        label.text = text;
        label.raycastTarget = false;
        return label;
    }

    private void ConfigureImage(Image image, Color color, bool raycastTarget)
    {
        image.sprite = whiteSquareSprite;
        image.type = Image.Type.Simple;
        image.color = color;
        image.preserveAspect = false;
        image.raycastTarget = raycastTarget;
    }

    private static void SetStretch(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax)
    {
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static Sprite CreateWhiteSquareSprite()
    {
        const int textureSize = 2;
        Texture2D texture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false)
        {
            name = "Mission Board White Square",
            hideFlags = HideFlags.HideAndDontSave,
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };
        texture.SetPixels32(new[]
        {
            new Color32(255, 255, 255, 255),
            new Color32(255, 255, 255, 255),
            new Color32(255, 255, 255, 255),
            new Color32(255, 255, 255, 255)
        });
        texture.Apply(false, true);
        Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, textureSize, textureSize),
            new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        sprite.name = "Mission Board White Square Sprite";
        sprite.hideFlags = HideFlags.HideAndDontSave;
        return sprite;
    }

    private static Sprite LoadIconSprite(string resourcePath)
    {
        Sprite sprite = Resources.Load<Sprite>(resourcePath);
        if (sprite != null)
            return sprite;

        Texture2D texture = Resources.Load<Texture2D>(resourcePath);
        if (texture == null)
            return null;

        sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height),
            new Vector2(0.5f, 0.5f), 100f);
        sprite.name = "Objectives HUD Icon";
        return sprite;
    }
}
