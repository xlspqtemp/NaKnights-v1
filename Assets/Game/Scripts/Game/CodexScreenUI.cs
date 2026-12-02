using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Builds and manages the gameplay Codex overlay.</summary>
public sealed class CodexScreenUI : MonoBehaviour
{
    private const string RootObjectName = "CodexScreenRoot";
    private const string CodexIconResourcePath = "UI/Codex icon";
    private const string ConceptCardIconResourcePath = "UI/Concept card icon";
    private const string PathogenTabIconResourcePath = "UI/Pathogen for codex";
    private const string CellUnitsTabIconResourcePath = "UI/Units for codex";
    private const string ConceptLockedMessage = "Locked! play the game more!";
    private const string PathogenLockedMessage = "Locked! play the game more! theres more to discover!";
    private const int ConceptCardCount = 10;
    private const float ConceptIconSize = 148f;
    private const float OpenBlinkOpacity = 0.075f;
    private const float OpenBlinkDuration = 0.045f;
    private const float OpenBlinkSettleDuration = 0.035f;
    private const float SidebarWidthRatio = 0.19f;
    private static readonly Color ScreenBackgroundColor = new Color(0.004f, 0.105f, 0.105f, 0.985f);
    private static readonly Color SidebarBackgroundColor = new Color(0.005f, 0.075f, 0.078f, 0.98f);
    private static readonly Color DividerColor = new Color(0.015f, 0.31f, 0.30f, 0.55f);
    private static readonly Color RowBackgroundColor = new Color(0.005f, 0.43f, 0.39f, 0.94f);
    private static readonly Color LockedIconColor = new Color(0.43f, 0.48f, 0.50f, 0.82f);
    private static readonly Color LockedTextColor = new Color(0.60f, 0.65f, 0.66f, 1f);
    private static readonly Color AvailableTextColor = new Color(0.91f, 0.98f, 0.98f, 1f);
    private static readonly Color AccentColor = new Color(0.02f, 0.82f, 0.88f, 1f);
    private static readonly Color CloseButtonColor = new Color(0.91f, 0.035f, 0.09f, 1f);
    private static readonly Dictionary<string, Sprite> LoadedSprites = new Dictionary<string, Sprite>();
    private static readonly CategoryDefinition[] Categories =
    {
        new CategoryDefinition(InfectionPathogenType.Allergen, "ALLERGEN", "UI/Allergen icon"),
        new CategoryDefinition(InfectionPathogenType.Bacterial, "BACTERIAL", "UI/Red bacteria icon"),
        new CategoryDefinition(InfectionPathogenType.Parasite, "PARASITE", "UI/Parasite icon"),
        new CategoryDefinition(InfectionPathogenType.Viral, "VIRAL", "UI/Blue virus icon"),
        new CategoryDefinition(InfectionPathogenType.Fungal, "FUNGAL", "UI/Neon_Circuit_Mushroom_Emblem-removebg-preview")
    };

    private enum CodexPage
    {
        None,
        ConceptCards,
        Pathogens,
        CellUnits
    }

    private sealed class CategoryDefinition
    {
        public readonly InfectionPathogenType Type;
        public readonly string Label;
        public readonly string IconResourcePath;

        public CategoryDefinition(InfectionPathogenType type, string label, string iconResourcePath)
        {
            Type = type;
            Label = label;
            IconResourcePath = iconResourcePath;
        }
    }

    private RectTransform canvasRect;
    private GameObject rootObject;
    private GameObject openBlinkObject;
    private Image openBlinkImage;
    private RectTransform titleRect;
    private TextMeshProUGUI titleLabel;
    private RectTransform conceptPageRoot;
    private RectTransform pathogenPageRoot;
    private RectTransform cellUnitsPageRoot;
    private CodexCellUnitsPageUI cellUnitsPageUI;
    private RectTransform modalRoot;
    private TextMeshProUGUI modalMessageLabel;
    private Button conceptTabButton;
    private Button pathogenTabButton;
    private Button cellUnitsTabButton;
    private Image conceptTabBackground;
    private Image pathogenTabBackground;
    private Image cellUnitsTabBackground;
    private TextMeshProUGUI pathogenProgressLabel;
    private CodexPage activePage;
    private bool transitionInProgress;
    private float canvasWidth;
    private float canvasHeight;
    private float sidebarWidth;
    private TMP_FontAsset codexFont;

    /// <summary>Creates the full-screen Codex UI under the gameplay HUD canvas.</summary>
    public void Initialize(RectTransform targetCanvas)
    {
        canvasRect = targetCanvas;
        if (canvasRect == null)
            return;

        Transform existingRoot = canvasRect.Find(RootObjectName);
        if (existingRoot != null)
            Destroy(existingRoot.gameObject);

        canvasWidth = Mathf.Max(1f, canvasRect.rect.width);
        canvasHeight = Mathf.Max(1f, canvasRect.rect.height);
        sidebarWidth = Mathf.Clamp(canvasWidth * SidebarWidthRatio, 180f, 365f);
        codexFont = Resources.Load<TMP_FontAsset>("BankGothicMediumSDF");
        if (codexFont == null)
            codexFont = TMP_Settings.defaultFontAsset;

        rootObject = new GameObject(RootObjectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        rootObject.transform.SetParent(canvasRect, false);
        RectTransform rootRect = rootObject.GetComponent<RectTransform>();
        SetFullRect(rootRect);
        Image background = rootObject.GetComponent<Image>();
        background.color = ScreenBackgroundColor;
        background.raycastTarget = true;

        CreateSidebar(rootRect);
        CreateTitle(rootRect);
        CreatePageRoots(rootRect);
        CreateNavigationButtons(rootRect);
        CreateMainCloseButton(rootRect);
        CreateLockedMessageModal(rootRect);
        DrawSubtleBackgroundMarks(rootRect);

        rootObject.SetActive(false);
        CreateOpenBlinkOverlay();
        activePage = CodexPage.None;
        UpdateTitleAndTabs();
    }

    /// <summary>Opens the Codex on its landing view and blocks input to the HUD beneath it.</summary>
    public void Open()
    {
        if (rootObject == null)
            Initialize(canvasRect);
        if (rootObject == null || rootObject.activeSelf || transitionInProgress)
            return;

        StartCoroutine(OpenAfterBlink());
    }

    private IEnumerator OpenAfterBlink()
    {
        transitionInProgress = true;
        if (openBlinkObject != null && openBlinkImage != null)
        {
            openBlinkObject.SetActive(true);
            openBlinkObject.transform.SetAsLastSibling();
            openBlinkImage.color = new Color(0.55f, 0.97f, 1f, OpenBlinkOpacity);
            yield return new WaitForSecondsRealtime(OpenBlinkDuration);

            Color transparentBlink = openBlinkImage.color;
            transparentBlink.a = 0f;
            openBlinkImage.color = transparentBlink;
            yield return new WaitForSecondsRealtime(OpenBlinkSettleDuration);
            openBlinkObject.SetActive(false);
        }

        ShowCodexMenu();
        transitionInProgress = false;
    }

    private void ShowCodexMenu()
    {
        HideLockedMessage();
        CodexProgress.MarkPathogenDiscoveriesRead();
        SetPage(CodexPage.None);
        rootObject.SetActive(true);
        rootObject.transform.SetAsLastSibling();
    }

    private void CreateOpenBlinkOverlay()
    {
        Transform existingBlink = canvasRect.Find("CodexOpenBlink");
        if (existingBlink != null)
            Destroy(existingBlink.gameObject);

        openBlinkObject = CreateImageObject("CodexOpenBlink", canvasRect);
        RectTransform blinkRect = openBlinkObject.GetComponent<RectTransform>();
        SetFullRect(blinkRect);
        openBlinkImage = openBlinkObject.GetComponent<Image>();
        openBlinkImage.color = new Color(0.55f, 0.97f, 1f, 0f);
        openBlinkImage.raycastTarget = false;
        openBlinkObject.SetActive(false);
    }

    private void CreateSidebar(RectTransform parent)
    {
        GameObject sidebarObject = CreateImageObject("Codex Sidebar", parent);
        RectTransform sidebarRect = sidebarObject.GetComponent<RectTransform>();
        sidebarRect.anchorMin = new Vector2(0f, 0f);
        sidebarRect.anchorMax = new Vector2(0f, 1f);
        sidebarRect.pivot = new Vector2(0f, 0.5f);
        sidebarRect.anchoredPosition = Vector2.zero;
        sidebarRect.sizeDelta = new Vector2(sidebarWidth, 0f);
        Image sidebarImage = sidebarObject.GetComponent<Image>();
        sidebarImage.color = SidebarBackgroundColor;
        sidebarImage.raycastTarget = false;

        for (int index = 0; index < 8; index++)
        {
            GameObject dividerObject = CreateImageObject("Codex Sidebar Segment " + index, parent);
            RectTransform dividerRect = dividerObject.GetComponent<RectTransform>();
            SetTopLeftRect(dividerRect, sidebarWidth - 18f, index * canvasHeight / 8f, 16f,
                Mathf.Max(42f, canvasHeight / 8f - 18f));
            Image divider = dividerObject.GetComponent<Image>();
            divider.color = DividerColor;
            divider.raycastTarget = false;
        }
    }

    private void CreateTitle(RectTransform parent)
    {
        titleLabel = CreateText("Codex Title", parent, "CODEX", 38f, AvailableTextColor,
            TextAlignmentOptions.Center, FontStyles.Bold, 1.8f);
        titleRect = titleLabel.rectTransform;
        SetTopLeftRect(titleRect, 30f, 0f, 250f, 58f);
    }

    private void CreatePageRoots(RectTransform parent)
    {
        conceptPageRoot = CreateRectObject("Concept Cards Page", parent);
        conceptPageRoot.anchorMin = Vector2.zero;
        conceptPageRoot.anchorMax = Vector2.one;
        conceptPageRoot.offsetMin = Vector2.zero;
        conceptPageRoot.offsetMax = Vector2.zero;
        conceptPageRoot.gameObject.SetActive(false);

        pathogenPageRoot = CreateRectObject("Pathogens Page", parent);
        pathogenPageRoot.anchorMin = Vector2.zero;
        pathogenPageRoot.anchorMax = Vector2.one;
        pathogenPageRoot.offsetMin = Vector2.zero;
        pathogenPageRoot.offsetMax = Vector2.zero;
        pathogenPageRoot.gameObject.SetActive(false);

        cellUnitsPageRoot = CreatePageRoot("Cell Units Page", parent);
        cellUnitsPageUI = cellUnitsPageRoot.gameObject.AddComponent<CodexCellUnitsPageUI>();
        cellUnitsPageUI.Initialize(cellUnitsPageRoot, canvasWidth, canvasHeight, sidebarWidth);
    }

    private RectTransform CreatePageRoot(string objectName, Transform parent)
    {
        RectTransform pageRoot = CreateRectObject(objectName, parent);
        pageRoot.anchorMin = Vector2.zero;
        pageRoot.anchorMax = Vector2.one;
        pageRoot.offsetMin = Vector2.zero;
        pageRoot.offsetMax = Vector2.zero;
        pageRoot.gameObject.SetActive(false);
        return pageRoot;
    }

    private void CreateNavigationButtons(RectTransform parent)
    {
        float tabWidth = Mathf.Max(148f, sidebarWidth - 48f);
        float tabHeight = Mathf.Min(180f, canvasHeight * 0.25f);
        conceptTabButton = CreateNavigationButton(parent, "Concept Cards Tab", "CONCEPT CARDS",
            ConceptCardIconResourcePath, 20f, Mathf.Max(82f, canvasHeight * 0.10f), tabWidth, tabHeight,
            out conceptTabBackground, () => SetPage(CodexPage.ConceptCards));
        pathogenTabButton = CreateNavigationButton(parent, "Pathogens Tab", "PATHOGENS",
            PathogenTabIconResourcePath, 20f, Mathf.Max(220f, canvasHeight * 0.36f), tabWidth, tabHeight,
            out pathogenTabBackground, () => SetPage(CodexPage.Pathogens));
        cellUnitsTabButton = CreateNavigationButton(parent, "Cell Units Tab", "CELL UNITS",
            CellUnitsTabIconResourcePath, 20f, Mathf.Max(360f, canvasHeight * 0.62f), tabWidth, tabHeight,
            out cellUnitsTabBackground, () => SetPage(CodexPage.CellUnits));
    }

    private Button CreateNavigationButton(RectTransform parent, string objectName, string label,
        string iconResourcePath, float x, float y, float width, float height, out Image buttonBackground,
        UnityEngine.Events.UnityAction onClick)
    {
        GameObject buttonObject = new GameObject(objectName,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        SetTopLeftRect(buttonRect, x, y, width, height);

        buttonBackground = buttonObject.GetComponent<Image>();
        buttonBackground.color = Color.clear;
        buttonBackground.raycastTarget = true;

        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = buttonBackground;
        button.transition = Selectable.Transition.ColorTint;
        button.colors = CreateButtonColors(Color.clear, new Color(0.03f, 0.48f, 0.50f, 0.22f));
        button.onClick.AddListener(onClick);

        Image icon = CreateChildImage(buttonRect, "Icon", iconResourcePath);
        RectTransform iconRect = icon.rectTransform;
        float iconHeight = height - 44f;
        float iconWidth = Mathf.Min(width - 42f, iconResourcePath == PathogenTabIconResourcePath ? iconHeight * 1.65f : iconHeight);
        SetTopLeftRect(iconRect, (width - iconWidth) * 0.5f, 0f, iconWidth, iconHeight);
        icon.preserveAspect = true;
        icon.raycastTarget = false;

        TextMeshProUGUI labelText = CreateText("Label", buttonRect, label, 20f, AvailableTextColor,
            TextAlignmentOptions.Center, FontStyles.Bold, 0.8f);
        SetTopLeftRect(labelText.rectTransform, 4f, height - 40f, width - 8f, 34f);
        if (objectName == "Pathogens Tab")
        {
            SetTopLeftRect(labelText.rectTransform, 4f, height - 52f, width - 8f, 28f);
            pathogenProgressLabel = CreateText("Pathogen Discovery Count", buttonRect, string.Empty,
                11f, AccentColor, TextAlignmentOptions.Center, FontStyles.Bold, 0.4f);
            SetTopLeftRect(pathogenProgressLabel.rectTransform, 4f, height - 25f, width - 8f, 20f);
            UpdatePathogenProgressLabel();
        }
        return button;
    }

    private void CreateMainCloseButton(RectTransform parent)
    {
        float buttonWidth = Mathf.Clamp(canvasWidth * 0.14f, 176f, 264f);
        float buttonHeight = Mathf.Clamp(canvasHeight * 0.06f, 52f, 72f);
        float x = canvasWidth - buttonWidth - 22f;
        float y = canvasHeight - buttonHeight - 16f;
        Button closeButton = CreateButton(parent, "Codex Close Button", x, y, buttonWidth, buttonHeight,
            CloseButtonColor, null, Close, Color.white, FontStyles.Bold, 1.2f);
        SetButtonLabel(closeButton, "CLOSE", 19f, Color.white);
    }

    private void CreateLockedMessageModal(RectTransform parent)
    {
        GameObject modalObject = new GameObject("Codex Locked Message", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        modalObject.transform.SetParent(parent, false);
        modalRoot = modalObject.GetComponent<RectTransform>();
        SetFullRect(modalRoot);
        Image dimmer = modalObject.GetComponent<Image>();
        dimmer.color = new Color(0f, 0.025f, 0.035f, 0.30f);
        dimmer.raycastTarget = true;

        float panelWidth = Mathf.Min(canvasWidth * 0.72f, canvasWidth - sidebarWidth - 60f);
        float panelHeight = Mathf.Min(270f, canvasHeight * 0.36f);
        GameObject panelObject = CreateImageObject("Locked Message Panel", modalRoot);
        RectTransform panelRect = panelObject.GetComponent<RectTransform>();
        SetTopLeftRect(panelRect, sidebarWidth + (canvasWidth - sidebarWidth - panelWidth) * 0.5f,
            (canvasHeight - panelHeight) * 0.5f, panelWidth, panelHeight);
        panelObject.GetComponent<Image>().color = new Color(0.005f, 0.30f, 0.38f, 0.95f);
        panelObject.GetComponent<Image>().raycastTarget = true;

        modalMessageLabel = CreateText("Locked Message", panelRect, string.Empty, 34f, AvailableTextColor,
            TextAlignmentOptions.Center, FontStyles.Bold, 1.1f);
        SetTopLeftRect(modalMessageLabel.rectTransform, 28f, 30f, panelWidth - 56f, panelHeight - 112f);
        modalMessageLabel.enableAutoSizing = true;
        modalMessageLabel.fontSizeMin = 20f;
        modalMessageLabel.fontSizeMax = 36f;

        float closeWidth = Mathf.Clamp(panelWidth * 0.17f, 150f, 200f);
        float closeHeight = 76f;
        Button closeButton = CreateButton(panelRect, "Locked Message Close Button",
            (panelWidth - closeWidth) * 0.5f, panelHeight - closeHeight - 4f,
            closeWidth, closeHeight, CloseButtonColor, null, HideLockedMessage,
            Color.white, FontStyles.Bold, 1.1f);
        SetButtonLabel(closeButton, "CLOSE", 25f, Color.white);
        modalRoot.gameObject.SetActive(false);
    }

    private void DrawSubtleBackgroundMarks(RectTransform parent)
    {
        float[] xPositions = { canvasWidth * 0.35f, canvasWidth * 0.58f, canvasWidth * 0.82f };
        float[] yPositions = { canvasHeight * 0.17f, canvasHeight * 0.52f, canvasHeight * 0.91f };
        for (int xIndex = 0; xIndex < xPositions.Length; xIndex++)
        {
            for (int yIndex = 0; yIndex < yPositions.Length; yIndex++)
            {
                TextMeshProUGUI mark = CreateText("Codex Background Mark", parent, "+", 28f,
                    new Color(0.10f, 0.50f, 0.49f, 0.22f), TextAlignmentOptions.Center,
                    FontStyles.Normal, 0f);
                SetTopLeftRect(mark.rectTransform, xPositions[xIndex] - 18f, yPositions[yIndex] - 18f, 36f, 36f);
            }
        }
    }

    private void SetPage(CodexPage page)
    {
        activePage = page;
        if (conceptPageRoot != null)
            conceptPageRoot.gameObject.SetActive(page == CodexPage.ConceptCards);
        if (pathogenPageRoot != null)
            pathogenPageRoot.gameObject.SetActive(page == CodexPage.Pathogens);
        if (cellUnitsPageRoot != null)
        {
            cellUnitsPageRoot.gameObject.SetActive(page == CodexPage.CellUnits);
            if (page != CodexPage.CellUnits && cellUnitsPageUI != null)
                cellUnitsPageUI.ResetDetailView();
        }

        if (page == CodexPage.ConceptCards)
            BuildConceptCards();
        else if (page == CodexPage.Pathogens)
        {
            UpdatePathogenProgressLabel();
            BuildPathogenRows();
        }

        UpdateTitleAndTabs();
    }

    private void UpdateTitleAndTabs()
    {
        if (titleLabel != null)
        {
            if (activePage == CodexPage.CellUnits)
                titleLabel.text = "CODEX - CELL UNITS";
            else if (activePage == CodexPage.Pathogens)
                titleLabel.text = "CODEX - PATHOGENS";
            else if (activePage == CodexPage.ConceptCards)
                titleLabel.text = "CODEX - CONCEPT CARDS";
            else
                titleLabel.text = "CODEX";
        }
        if (titleRect != null)
        {
            float titleWidth = activePage == CodexPage.None ? 300f : 420f;
            float x = activePage == CodexPage.None
                ? 34f
                : sidebarWidth + (canvasWidth - sidebarWidth - titleWidth) * 0.5f;
            SetTopLeftRect(titleRect, x, 0f, titleWidth, 58f);
        }

        if (conceptTabBackground != null)
            conceptTabBackground.color = activePage == CodexPage.ConceptCards
                ? new Color(0.02f, 0.36f, 0.38f, 0.26f)
                : Color.clear;
        if (pathogenTabBackground != null)
            pathogenTabBackground.color = activePage == CodexPage.Pathogens
                ? new Color(0.02f, 0.36f, 0.38f, 0.26f)
                : Color.clear;
        if (cellUnitsTabBackground != null)
            cellUnitsTabBackground.color = activePage == CodexPage.CellUnits
                ? new Color(0.02f, 0.36f, 0.38f, 0.26f)
                : Color.clear;
    }

    private void BuildConceptCards()
    {
        ClearChildren(conceptPageRoot);
        float contentLeft = sidebarWidth + 64f;
        float contentRight = canvasWidth - 56f;
        float columnWidth = (contentRight - contentLeft) / 4f;
        float iconSize = Mathf.Min(ConceptIconSize, columnWidth * 0.68f, canvasHeight * 0.18f);
        float firstRowY = Mathf.Max(94f, canvasHeight * 0.13f);
        float rowStep = Mathf.Clamp(canvasHeight * 0.28f, 190f, 310f);

        for (int cardIndex = 0; cardIndex < ConceptCardCount; cardIndex++)
        {
            int row = cardIndex / 4;
            int column = cardIndex % 4;
            float x = contentLeft + column * columnWidth + (columnWidth - iconSize) * 0.5f;
            float y = firstRowY + row * rowStep;
            Button cardButton = CreateButton(conceptPageRoot, "Locked Concept Card " + (cardIndex + 1),
                x, y, iconSize, iconSize, Color.clear, ConceptCardIconResourcePath,
                () => ShowLockedMessage(ConceptLockedMessage), LockedIconColor, FontStyles.Normal, 0f);
            cardButton.transition = Selectable.Transition.None;
        }
    }

    private void UpdatePathogenProgressLabel()
    {
        if (pathogenProgressLabel == null)
            return;

        InfectionSpawner infectionSpawner = FindFirstObjectByType<InfectionSpawner>();
        List<InfectionData> entries = infectionSpawner != null
            ? infectionSpawner.GetNamedPathogenEntriesForCodex()
            : new List<InfectionData>();
        int unlockedCount = 0;
        foreach (InfectionData entry in entries)
        {
            if (CodexProgress.IsPathogenUnlocked(GetPathogenName(entry)))
                unlockedCount++;
        }

        pathogenProgressLabel.text = $"{unlockedCount}/{entries.Count} DISCOVERED";
    }

    private void BuildPathogenRows()
    {
        ClearChildren(pathogenPageRoot);
        InfectionSpawner infectionSpawner = FindFirstObjectByType<InfectionSpawner>();
        List<InfectionData> namedEntries = infectionSpawner != null
            ? infectionSpawner.GetNamedPathogenEntriesForCodex()
            : new List<InfectionData>();

        float rowX = sidebarWidth + 32f;
        float rowWidth = canvasWidth - rowX - 26f;
        float rowStartY = Mathf.Max(88f, canvasHeight * 0.115f);
        float rowHeight = Mathf.Clamp((canvasHeight - rowStartY - 88f - 64f) / Categories.Length, 100f, 152f);
        float rowGap = Mathf.Clamp(canvasHeight * 0.016f, 10f, 20f);
        float categoryColumnWidth = Mathf.Clamp(rowWidth * 0.19f, 160f, 220f);
        float iconSize = Mathf.Min(rowHeight - 20f, 112f);

        for (int categoryIndex = 0; categoryIndex < Categories.Length; categoryIndex++)
        {
            CategoryDefinition category = Categories[categoryIndex];
            float rowY = rowStartY + categoryIndex * (rowHeight + rowGap);
            GameObject rowObject = CreateImageObject(category.Label + " Pathogen Row", pathogenPageRoot);
            RectTransform rowRect = rowObject.GetComponent<RectTransform>();
            SetTopLeftRect(rowRect, rowX, rowY, rowWidth, rowHeight);
            Image rowBackground = rowObject.GetComponent<Image>();
            rowBackground.color = RowBackgroundColor;
            rowBackground.raycastTarget = false;

            Image categoryIcon = CreateChildImage(rowRect, category.Label + " Category Icon", category.IconResourcePath);
            float categoryIconWidth = category.IconResourcePath == "UI/Parasite icon" ? iconSize * 1.25f : iconSize;
            SetTopLeftRect(categoryIcon.rectTransform,
                (categoryColumnWidth - categoryIconWidth) * 0.5f, 4f, categoryIconWidth, iconSize - 10f);
            categoryIcon.preserveAspect = true;
            categoryIcon.raycastTarget = false;

            TextMeshProUGUI categoryLabel = CreateText(category.Label + " Label", rowRect, category.Label,
                18f, AvailableTextColor, TextAlignmentOptions.Center, FontStyles.Bold, 0.8f);
            SetTopLeftRect(categoryLabel.rectTransform, 4f, rowHeight - 36f,
                categoryColumnWidth - 8f, 32f);

            List<InfectionData> entriesForCategory = GetEntriesForCategory(namedEntries, category.Type);
            if (entriesForCategory.Count == 0)
                continue;

            float entryAreaX = categoryColumnWidth;
            float entryAreaWidth = rowWidth - entryAreaX - 8f;
            float cellWidth = entryAreaWidth / entriesForCategory.Count;
            float entryIconSize = Mathf.Clamp(Mathf.Min((rowHeight - 32f) * 0.60f, cellWidth * 0.58f), 42f, 88f);
            for (int entryIndex = 0; entryIndex < entriesForCategory.Count; entryIndex++)
            {
                InfectionData entry = entriesForCategory[entryIndex];
                bool unlocked = CodexProgress.IsPathogenUnlocked(GetPathogenName(entry));
                float entryX = entryAreaX + entryIndex * cellWidth;
                CreatePathogenEntry(rowRect, entry, category.IconResourcePath,
                    entryX, rowHeight, cellWidth, entryIconSize, unlocked);
            }
        }
    }

    private static List<InfectionData> GetEntriesForCategory(List<InfectionData> allEntries, InfectionPathogenType type)
    {
        List<InfectionData> categoryEntries = new List<InfectionData>();
        for (int index = 0; index < allEntries.Count; index++)
        {
            InfectionData entry = allEntries[index];
            if (entry != null && entry.pathogenType == type)
                categoryEntries.Add(entry);
        }
        return categoryEntries;
    }

    private void CreatePathogenEntry(RectTransform parent, InfectionData entry, string iconResourcePath,
        float x, float rowHeight, float cellWidth, float iconSize, bool unlocked)
    {
        string pathogenName = GetPathogenName(entry);
        GameObject entryObject = new GameObject("Pathogen Entry " + pathogenName,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        entryObject.transform.SetParent(parent, false);
        RectTransform entryRect = entryObject.GetComponent<RectTransform>();
        SetTopLeftRect(entryRect, x, 0f, cellWidth, rowHeight);
        Image hitTarget = entryObject.GetComponent<Image>();
        hitTarget.color = Color.clear;
        hitTarget.raycastTarget = true;
        Button entryButton = entryObject.GetComponent<Button>();
        entryButton.targetGraphic = hitTarget;
        entryButton.transition = Selectable.Transition.None;
        if (!unlocked)
            entryButton.onClick.AddListener(() => ShowLockedMessage(PathogenLockedMessage));

        Image pathogenIcon = CreateChildImage(entryRect, "Pathogen Icon", iconResourcePath);
        SetTopLeftRect(pathogenIcon.rectTransform, (cellWidth - iconSize) * 0.5f, 6f, iconSize, iconSize);
        pathogenIcon.color = unlocked ? Color.white : LockedIconColor;
        pathogenIcon.preserveAspect = true;
        pathogenIcon.raycastTarget = false;

        TextMeshProUGUI nameLabel = CreateText("Pathogen Name", entryRect, unlocked ? pathogenName : string.Empty,
            15f, AvailableTextColor, TextAlignmentOptions.Center, FontStyles.Bold, 0.1f);
        SetTopLeftRect(nameLabel.rectTransform, 2f, rowHeight - 30f, cellWidth - 4f, 26f);
        nameLabel.enableAutoSizing = true;
        nameLabel.fontSizeMin = 10f;
        nameLabel.fontSizeMax = 15f;
    }

    private void ShowLockedMessage(string message)
    {
        if (modalRoot == null || modalMessageLabel == null)
            return;

        modalMessageLabel.text = message;
        modalRoot.gameObject.SetActive(true);
        modalRoot.SetAsLastSibling();
    }

    private void HideLockedMessage()
    {
        if (modalRoot != null)
            modalRoot.gameObject.SetActive(false);
    }

    private void Close()
    {
        if (rootObject == null || !rootObject.activeSelf || transitionInProgress)
            return;

        StartCoroutine(CloseAfterBlink());
    }

    private IEnumerator CloseAfterBlink()
    {
        transitionInProgress = true;
        if (openBlinkObject != null && openBlinkImage != null)
        {
            openBlinkObject.SetActive(true);
            openBlinkObject.transform.SetAsLastSibling();
            openBlinkImage.color = new Color(0.55f, 0.97f, 1f, OpenBlinkOpacity);
            yield return new WaitForSecondsRealtime(OpenBlinkDuration);

            Color transparentBlink = openBlinkImage.color;
            transparentBlink.a = 0f;
            openBlinkImage.color = transparentBlink;
            yield return new WaitForSecondsRealtime(OpenBlinkSettleDuration);
            openBlinkObject.SetActive(false);
        }

        HideLockedMessage();
        rootObject.SetActive(false);
        activePage = CodexPage.None;
        transitionInProgress = false;
    }

    private Button CreateButton(Transform parent, string objectName, float x, float y, float width, float height,
        Color backgroundColor, string iconResourcePath, UnityEngine.Events.UnityAction onClick,
        Color iconColor, FontStyles labelStyle, float characterSpacing)
    {
        GameObject buttonObject = new GameObject(objectName,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        SetTopLeftRect(buttonRect, x, y, width, height);

        Image buttonImage = buttonObject.GetComponent<Image>();
        buttonImage.color = backgroundColor;
        buttonImage.raycastTarget = true;

        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = buttonImage;
        button.transition = backgroundColor.a > 0f ? Selectable.Transition.ColorTint : Selectable.Transition.None;
        button.colors = CreateButtonColors(backgroundColor, new Color(0.15f, 0.85f, 0.88f, 0.25f));
        if (onClick != null)
            button.onClick.AddListener(onClick);

        if (!string.IsNullOrWhiteSpace(iconResourcePath))
        {
            Image icon = CreateChildImage(buttonRect, "Icon", iconResourcePath);
            SetFullRect(icon.rectTransform);
            icon.color = iconColor;
            icon.preserveAspect = true;
            icon.raycastTarget = false;
        }
        return button;
    }

    private void SetButtonLabel(Button button, string text, float fontSize, Color color)
    {
        if (button == null)
            return;
        TextMeshProUGUI label = CreateText("Label", button.transform, text, fontSize, color,
            TextAlignmentOptions.Center, FontStyles.Bold, 1f);
        SetFullRect(label.rectTransform);
        label.raycastTarget = false;
    }

    private Image CreateChildImage(Transform parent, string objectName, string resourcePath)
    {
        GameObject imageObject = CreateImageObject(objectName, parent);
        Image image = imageObject.GetComponent<Image>();
        image.sprite = LoadIconSprite(resourcePath);
        image.color = Color.white;
        image.preserveAspect = true;
        image.raycastTarget = false;
        if (image.sprite == null)
            Debug.LogWarning("Codex UI icon resource was not found: " + resourcePath);
        return image;
    }

    private GameObject CreateImageObject(string objectName, Transform parent)
    {
        GameObject imageObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        imageObject.transform.SetParent(parent, false);
        return imageObject;
    }

    private static RectTransform CreateRectObject(string objectName, Transform parent)
    {
        GameObject rectObject = new GameObject(objectName, typeof(RectTransform));
        rectObject.transform.SetParent(parent, false);
        return rectObject.GetComponent<RectTransform>();
    }

    private TextMeshProUGUI CreateText(string objectName, Transform parent, string value, float fontSize,
        Color color, TextAlignmentOptions alignment, FontStyles style, float characterSpacing)
    {
        GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);
        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        text.font = codexFont != null ? codexFont : TMP_Settings.defaultFontAsset;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = alignment;
        text.fontStyle = style;
        text.characterSpacing = characterSpacing;
        text.text = value;
        text.raycastTarget = false;
        text.enableAutoSizing = true;
        text.fontSizeMin = Mathf.Max(8f, fontSize * 0.65f);
        text.fontSizeMax = fontSize;
        return text;
    }

    private static Sprite LoadIconSprite(string resourcePath)
    {
        if (string.IsNullOrWhiteSpace(resourcePath))
            return null;
        if (LoadedSprites.TryGetValue(resourcePath, out Sprite cachedSprite) && cachedSprite != null)
            return cachedSprite;

        Sprite sprite = Resources.Load<Sprite>(resourcePath);
        if (sprite == null)
        {
            Texture2D texture = Resources.Load<Texture2D>(resourcePath);
            if (texture != null)
                sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f), 100f);
        }

        if (sprite != null)
            LoadedSprites[resourcePath] = sprite;
        return sprite;
    }

    private static string GetPathogenName(InfectionData infection)
    {
        if (infection == null)
            return string.Empty;
        return !string.IsNullOrWhiteSpace(infection.pathogenDatabaseName)
            ? infection.pathogenDatabaseName.Trim()
            : infection.displayName?.Trim();
    }

    private static void ClearChildren(RectTransform parent)
    {
        if (parent == null)
            return;
        for (int index = parent.childCount - 1; index >= 0; index--)
        {
            Transform child = parent.GetChild(index);
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }
    }

    private static ColorBlock CreateButtonColors(Color normalColor, Color highlightedColor)
    {
        return new ColorBlock
        {
            normalColor = normalColor,
            highlightedColor = highlightedColor,
            pressedColor = new Color(0.01f, 0.73f, 0.80f, 0.42f),
            selectedColor = highlightedColor,
            disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.5f),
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

    private static void SetTopLeftRect(RectTransform rect, float x, float y, float width, float height)
    {
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(x, -y);
        rect.sizeDelta = new Vector2(width, height);
    }
}
