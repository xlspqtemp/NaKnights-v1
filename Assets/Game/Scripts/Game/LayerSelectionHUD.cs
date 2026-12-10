using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

/// <summary>
/// Builds the four explicit body-system controls and keeps the HUD layout responsive.
/// </summary>
internal static class LayerSelectionHUD
{
    private const string GameSceneName = "Game";
    private const string TutorialSceneName = "TutorialScene";
    private const string HudCanvasName = "HUDCanvas";
    private const string SelectorObjectName = "LayerSelectionButton";
    private const string ControlsObjectName = "SystemLayerButtons";
    private const string SelectedLayerArrowObjectName = "SelectedLayerArrow";
    private const string BracketedSelectedLayerArrowObjectName = "[SelectedLayerArrow]";
    private const string CirculatoryNoUnitsMessageObjectName = "CirculatoryNoUnitsMessage";
    private const string CirculatoryNoUnitsMessageText = "<color=#FFFFFF>YOU HAVE NO UNITS! TRAIN SOME IN </color><color=#22F52A>LYMPHATIC.</color>";
    private const string CirculatoryBarrierIntegrityMessageObjectName = "CirculatoryBarrierIntegrityMessage";
    private const string RespiratoryGuidanceMessageObjectName = "RespiratoryGuidanceMessage";
    private const string LymphaticTrainingSpeedMessageObjectName = "LymphaticTrainingSpeedMessage";
    private const string LymphaticTrainingSpeedMessageText = "Use the fast forward button to speed up training!";
    private const string GameplayHintPanelObjectName = "GameplayHintPanel";
    private const float GameplayHintPanelWidth = 1260f;
    private const float GameplayHintPanelHeight = 104f;
    private const float GameplayHintPanelTopOffset = 112f;
    private const float GameplayHintIconSize = 64f;
    private const int LymphaticLayerNumber = 1;
    private const int CirculatoryLayerNumber = 2;
    private const int DigestiveLayerNumber = 3;
    private const string RespiratoryCoughIconResourcePath = "UI/Cough icon final";
    private const int RespiratoryLayerNumber = 4;
    private const float RespiratoryGuidanceMessageWidth = 1200f;
    private const float RespiratoryGuidanceMessageHeight = 140f;
    private const float RespiratoryGuidanceFontSize = 24f;
    private const float RespiratoryGuidanceFirstLineWidth = 1160f;
    private const float RespiratoryGuidanceCoughIconScale = 2.4919f;
    private const float RespiratoryGuidanceCoughIconHorizontalOffset = -37.5f;
    private const float RespiratoryGuidanceGap = 8f;
    private const float LayerInstructionClearance = 18f;
    private const string LayerIconResourcePathPrefix = "UI/";
    private const float LayerIconSize = 92f;
    private const float LayerIconVerticalOffset = 28f;
    private const float LayerHexStatusQteOffset = 50f;
    private const float LayerHexStatusBarrierOffset = 85f;
    private const float LayerHexStatusThreatOffset = 120f;
    private const float LayerIndicatorTextSize = 30f;
    private const float LayerIndicatorTextHeight = 36f;
    private const float LayerHoverNameTextSize = 28f;
    internal const float LayerHexButtonWidth = 320f;
    internal const float LayerHexButtonHeight = 280f;
    internal const float LayerHexClusterWidth = 820f;
    internal const float LayerHexClusterHeight = 560f;
    private const float LayerIconInactiveAlpha = 0.24f;
    private const float LayerBackdropAlpha = 0.68f;
    private const float HoveredLayerColorBoost = 1.35f;
    private const float MinimumWellnessNoticeGap = 30f;
    private const float BarrierAlertNoticeGap = 12f;
    private const float BarrierNoticeSlideSpeed = 720f;
    private const float CirculatoryBarrierIntegrityPreferredWidth = 746f;
    private const float CirculatoryBarrierIntegrityHorizontalMargin = 24f;
    private const float CirculatoryBarrierIntegritySingleLineHeight = 46f;
    private const float CirculatoryBarrierIntegrityMultiLineHeight = 92f;
    private const float CirculatoryBarrierIntegrityFontSize = 26f;
    private const float CirculatoryBarrierIntegrityMinimumFontSize = 14f;
    private const float CirculatoryUnitCountRefreshInterval = 0.5f;
    private const float CirculatoryNoUnitsPopupOffset = -72f;
    private const float CirculatoryNoUnitsMoveSpeed = 420f;
    private const string BuiltInFontName = "LegacyRuntime.ttf";
    private const string BankGothicResourcePath = "BankGothicMediumSDF";
    private const float DigestiveBarrierWarningThreshold = 35f;
    private const float DigestiveBarrierCriticalThreshold = 15f;
    private const float DigestiveBarrierWarningPulseSpeed = 5f;
    private const float DigestiveBarrierWarningBadgeSize = 18f;
    private const float DigestiveBarrierWarningBadgeRightOffset = -104f;
    private const float LayerIndicatorHeight = LayerIndicatorTextHeight;
    private const float LayerIndicatorQteRightOffset = 146f;
    private const float LayerIndicatorBarrierRightOffset = 92f;
    private const float LayerIndicatorThreatRightOffset = 48f;
    private const int LayerShapeTextureWidth = 256;
    private const int LayerShapeTextureHeight = 224;

    private static readonly int[] LayerNumbers = { 4, 3, 2, 1 };
    private static readonly Color NormalButtonColor = new Color(0.035f, 0.065f, 0.085f, 0.96f);
    private static readonly Color SelectedButtonColor = new Color(0.055f, 0.24f, 0.28f, 1f);
    private static readonly Color AccentColor = new Color(0.12f, 0.78f, 0.88f, 1f);
    private static readonly Color LabelColor = new Color(0.92f, 0.96f, 0.97f, 1f);
    private static readonly Color InfoButtonColor = new Color(0.09f, 0.15f, 0.18f, 1f);
    private static readonly Color QTELabelColor = new Color(1f, 0.16f, 0.18f, 1f);
    private static readonly Color[] LayerAccentColors =
    {
        new Color(0.12f, 0.9f, 1f, 1f),
        new Color(1f, 0.48f, 0.04f, 1f),
        new Color(1f, 0.12f, 0.16f, 1f),
        new Color(0.08f, 0.96f, 0.1f, 1f)
    };
    private static readonly Color LayerIndicatorBackgroundColor = new Color(0.008f, 0.028f, 0.04f, 0.98f);
    private static readonly Color RespiratoryGuidanceTextColor = new Color(0.72f, 0.96f, 1f, 1f);
    private static readonly Color RespiratoryGuidanceBackgroundColor = new Color(0.008f, 0.028f, 0.04f, 0.94f);
    private static readonly Color GameplayHintPanelColor = new Color(0.008f, 0.028f, 0.04f, 0.94f);
    private static readonly Color GameplayHintTextColor = new Color(0.92f, 0.97f, 0.98f, 1f);
    private static readonly GameplayHintEntry[] LymphaticHints =
    {
        new GameplayHintEntry(LymphaticTrainingSpeedMessageText, "UI/FF icon button"),
        new GameplayHintEntry(GetFieldGuideHintMessage())
    };
    private static readonly GameplayHintEntry[] CirculatoryHints =
    {
        new GameplayHintEntry(GetNeutrophilVariantHintMessage(), "UI/WBC HEADSHOT ICON"),
        new GameplayHintEntry("Use Follow to track your units.", "UI/Follow command icon White"),
        new GameplayHintEntry("Use Abort Target to cancel a unit's current pathogen target.", "UI/Abort target icon Yellow"),
        new GameplayHintEntry("Use Destroy Batch to remove the current unit batch.", "UI/Destroy batches icon"),
        new GameplayHintEntry("Fix wound QTEs ASAP! If left untreated, they can turn into a bacterial infection."),
        new GameplayHintEntry("Click a pathogen icon to see its details and which unit is effective against it."),
        new GameplayHintEntry("You can deploy two units to one pathogen; more units make the fight stronger.")
    };
    private static readonly GameplayHintEntry[] DigestiveHints =
    {
        new GameplayHintEntry("Watch for random events! Keep the barrier full by winding it up. Breached barrier can cause <color=#C084FC>Severe</color> infections!", "UI/Vomit icon final")
    };
    private static readonly GameplayHintEntry[] RespiratoryHints =
    {
        new GameplayHintEntry("Keep the gauge full! Use the cough button to restore the barrier. Breached barrier can cause <color=#C65AFF>severe infections!</color>", RespiratoryCoughIconResourcePath)
    };
    private static readonly Dictionary<string, Sprite> GameplayHintIconCache = new Dictionary<string, Sprite>();
    private static readonly Color SelectedLayerPointerColor = new Color(0.08f, 0.9f, 1f, 1f);
    private static Color SelectedLayerRowColor = new Color(0.08f, 0.78f, 0.9f, 0.4f);
    private static Color SelectedLayerTextColor = new Color(0.22f, 0.92f, 1f, 1f);
    private const string DigestiveBarrierAlertTextColor = "#FFB347";
    private const string RespiratoryBarrierAlertTextColor = "#36E9FF";
    private static readonly Vector3[] WellnessRectCorners = new Vector3[4];

    private static Button[] layerButtons;
    private static Image[] layerButtonBackgrounds;
    private static Image[] layerButtonIcons;
    private static TextMeshProUGUI[] layerButtonLabels;
    private static TextMeshProUGUI selectedLayerArrow;
    private static TextMeshProUGUI[] layerButtonQteLabels;
    private static Image[] layerButtonQteBackgrounds;
    private static TextMeshProUGUI[] layerButtonBarrierLabels;
    private static Image[] layerButtonBarrierBackgrounds;
    private static TextMeshProUGUI[] layerButtonThreatLabels;
    private static Image[] layerButtonThreatBackgrounds;
    private static Sprite[] layerShapeSprites;
    private static Sprite barrierHitOutlineSprite;
    private static Sprite barrierBreachFillSprite;
    private static bool[] barrierHitLayers;
    private static bool[] breachedLayers;
    private static Sprite layerIndicatorSprite;
    private static Image digestiveBarrierWarningBadge;
    private static RectTransform digestiveBarrierWarningBadgeRect;
    private static Sprite digestiveBarrierWarningBadgeSprite;
    private static float digestiveBarrierPercent = 100f;
    private static GameObject circulatoryNoUnitsMessage;
    private static RectTransform circulatoryNoUnitsMessageRect;
    private static GameObject circulatoryBarrierIntegrityMessage;
    private static RectTransform circulatoryBarrierIntegrityMessageRect;
    private static RectTransform circulatoryHudCanvasRect;
    private static TextMeshProUGUI circulatoryBarrierIntegrityMessageLabel;
    private static GameObject gameplayHintPanel;
    private static RectTransform gameplayHintPanelRect;
    private static Image gameplayHintIcon;
    private static TextMeshProUGUI gameplayHintLabel;
    private static GameObject respiratoryGuidanceMessage;
    private static GameObject lymphaticTrainingSpeedMessage;
    private static RectTransform respiratoryGuidanceMessageRect;
    private static RectTransform respiratoryGuidanceCanvasRect;
    private static RectTransform respiratoryGuidanceWellnessBarRect;
    private static Sprite respiratoryGuidanceCoughIcon;
    private static int digestiveBarrierAlertSeverity;
    private static int respiratoryBarrierAlertSeverity;
    private static Vector2 circulatoryNoUnitsMessageBasePosition;
    private static float circulatoryNoUnitsCurrentPopupOffset;
    private static float circulatoryNoUnitsTargetPopupOffset;
    private static float nextCirculatoryUnitCountCheckTime;
    private static bool hasLivingCirculatoryUnits;
    private static Image[] layerButtonInfoBackgrounds;
    private static Image[] layerButtonHitOutlines;
    private static Image[] layerButtonBreachPulses;
    private static RectTransform layerRowsRoot;
    private static Image layerSelectionBackdrop;
    private static LayerSelectionDropdownController layerDropdownController;
    private static float layerRowsBaseWidth;
    private static float layerRowsLastAdjustedWidth;
    private static bool hasLayerRowsAdjustedWidth;
    private static readonly Vector3[] LayerRowsWorldCorners = new Vector3[4];
    private static HashSet<string>[] activeThreatKeys;
    private static RandomEventIconHistoryUI randomEventIconHistoryUI;
    private static readonly Dictionary<string, int> ActiveThreatLayers = new Dictionary<string, int>();
    private static int selectedLayer = 1;
    private static int hoveredLayerIndex = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void RegisterSceneLoaded()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        GameplayHints.StateChanged -= HandleGameplayHintsStateChanged;
        GameplayHints.StateChanged += HandleGameplayHintsStateChanged;
    }

    private static void HandleGameplayHintsStateChanged()
    {
        RefreshGameplayHintDisplay();
    }

    internal static bool CycleGameplayHint()
    {
        return GameplayHints.Cycle(selectedLayer, GetGameplayHintCount(selectedLayer));
    }

    internal static int SelectedGameplayLayer => selectedLayer;

    private static bool IsGameplayScene(Scene scene)
    {
        return scene.name == GameSceneName || scene.name == TutorialSceneName;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        RandomEventSystem.OnRandomEventTriggered -= HandleRandomEventTriggered;
        ActiveThreatLayers.Clear();
        hoveredLayerIndex = -1;
        QTETracker.ClearAll();
        activeThreatKeys = null;
        layerButtons = null;
        layerButtonBackgrounds = null;
        layerButtonIcons = null;
        layerButtonLabels = null;
        selectedLayerArrow = null;
        layerButtonQteLabels = null;
        layerButtonQteBackgrounds = null;
        layerButtonBarrierLabels = null;
        layerButtonBarrierBackgrounds = null;
        layerButtonThreatLabels = null;
        layerButtonThreatBackgrounds = null;
        layerShapeSprites = null;
        barrierHitOutlineSprite = null;
        barrierBreachFillSprite = null;
        barrierHitLayers = null;
        breachedLayers = null;
        layerIndicatorSprite = null;
        digestiveBarrierWarningBadge = null;
        digestiveBarrierWarningBadgeRect = null;
        digestiveBarrierPercent = 100f;
        circulatoryNoUnitsMessage = null;
        circulatoryNoUnitsMessageRect = null;
        circulatoryBarrierIntegrityMessage = null;
        circulatoryBarrierIntegrityMessageRect = null;
        circulatoryHudCanvasRect = null;
        circulatoryBarrierIntegrityMessageLabel = null;
        gameplayHintPanel = null;
        gameplayHintPanelRect = null;
        gameplayHintIcon = null;
        gameplayHintLabel = null;
        respiratoryGuidanceMessage = null;
        lymphaticTrainingSpeedMessage = null;
        respiratoryGuidanceMessageRect = null;
        respiratoryGuidanceCanvasRect = null;
        respiratoryGuidanceWellnessBarRect = null;
        respiratoryGuidanceCoughIcon = null;
        digestiveBarrierAlertSeverity = 0;
        respiratoryBarrierAlertSeverity = 0;
        circulatoryNoUnitsMessageBasePosition = Vector2.zero;
        circulatoryNoUnitsCurrentPopupOffset = 0f;
        circulatoryNoUnitsTargetPopupOffset = 0f;
        nextCirculatoryUnitCountCheckTime = 0f;
        hasLivingCirculatoryUnits = false;
        AdaptiveResponsePopup.PathogenAppearanceVisibilityChanged -= HandlePathogenAppearanceVisibilityChanged;
        layerButtonInfoBackgrounds = null;
        layerButtonHitOutlines = null;
        layerButtonBreachPulses = null;
        layerRowsRoot = null;
        layerSelectionBackdrop = null;
        layerDropdownController = null;
        layerRowsBaseWidth = 0f;
        layerRowsLastAdjustedWidth = 0f;
        hasLayerRowsAdjustedWidth = false;
        randomEventIconHistoryUI = null;
        GameplayHints.ResetForScene();
        if (!IsGameplayScene(scene))
            return;

        AdaptiveResponsePopup.PathogenAppearanceVisibilityChanged += HandlePathogenAppearanceVisibilityChanged;
        circulatoryNoUnitsTargetPopupOffset = AdaptiveResponsePopup.IsPathogenAppearanceVisible
            ? CirculatoryNoUnitsPopupOffset
            : 0f;
        RemoveStaleSelectedLayerArrows(scene);
        GameObject canvasObject = GameObject.Find(HudCanvasName);
        Canvas canvas = canvasObject != null ? canvasObject.GetComponent<Canvas>() : null;
        if (canvas == null)
        {
            Debug.LogWarning("System layer controls could not find HUDCanvas in the Game scene.");
            return;
        }

        Transform existingSelector = canvas.transform.Find(SelectorObjectName);
        if (existingSelector != null)
            Object.Destroy(existingSelector.gameObject);

        Transform existingControls = canvas.transform.Find(ControlsObjectName);
        if (existingControls != null)
            Object.Destroy(existingControls.gameObject);

        RectTransform snapshotPanel = canvas.transform.Find("HumanSnapshotPanel") as RectTransform;
        RectTransform dayPanel = canvas.transform.Find("DayCounterPanel") as RectTransform;
        RectTransform consolePanel = canvas.transform.Find("ConsoleLogPanel") as RectTransform;
        RectTransform controlsRoot = CreateLayerControls(canvas.transform, canvas.transform as RectTransform,
            out RectTransform toggleRect);
        CreateCirculatoryNoUnitsMessage(canvas.transform as RectTransform);
        CreateCirculatoryBarrierIntegrityMessage(canvas.transform as RectTransform);
        CreateRespiratoryGuidanceMessage(canvas.transform as RectTransform);
        CreateLymphaticTrainingSpeedMessage(canvas.transform as RectTransform);
        CreateGameplayHintPanel(canvas.transform as RectTransform);

        HudLeftControlRail controlRail = canvas.GetComponent<HudLeftControlRail>();
        if (controlRail == null)
            controlRail = canvas.gameObject.AddComponent<HudLeftControlRail>();
        controlRail.Initialize(canvas, snapshotPanel, consolePanel, dayPanel, controlsRoot, toggleRect, layerRowsRoot);

        randomEventIconHistoryUI = canvas.GetComponent<RandomEventIconHistoryUI>();
        if (randomEventIconHistoryUI == null)
            randomEventIconHistoryUI = canvas.gameObject.AddComponent<RandomEventIconHistoryUI>();
        randomEventIconHistoryUI.Initialize(canvas.transform as RectTransform,
            canvas.transform.Find("GameProgressBar") as RectTransform);

        SetSelectedLayer(1);
        QTETracker.ActiveQTECountChanged -= RefreshLayerButtonVisualsFromQte;
        QTETracker.ActiveQTECountChanged += RefreshLayerButtonVisualsFromQte;
        RandomEventSystem.OnRandomEventTriggered -= HandleRandomEventTriggered;
        RandomEventSystem.OnRandomEventTriggered += HandleRandomEventTriggered;
        GameplayTutorial tutorial = canvas.GetComponent<GameplayTutorial>();
        if (tutorial == null)
            canvas.gameObject.AddComponent<GameplayTutorial>();
    }

    private static void RemoveStaleSelectedLayerArrows(Scene scene)
    {
        GameObject[] sceneObjects = Resources.FindObjectsOfTypeAll<GameObject>();
        for (int index = 0; index < sceneObjects.Length; index++)
        {
            GameObject sceneObject = sceneObjects[index];
            if (sceneObject == null || !sceneObject.scene.IsValid() || sceneObject.scene != scene ||
                !IsSelectedLayerArrowName(sceneObject.name))
            {
                continue;
            }

            Object.Destroy(sceneObject);
        }
    }

    private static bool IsSelectedLayerArrowName(string objectName)
    {
        return objectName == SelectedLayerArrowObjectName || objectName.StartsWith(SelectedLayerArrowObjectName + "(") ||
               objectName.StartsWith(SelectedLayerArrowObjectName + " (") || objectName == BracketedSelectedLayerArrowObjectName ||
               objectName.StartsWith(BracketedSelectedLayerArrowObjectName + "(") ||
               objectName.StartsWith(BracketedSelectedLayerArrowObjectName + " (");
    }

    private static RectTransform CreateLayerControls(Transform parent, RectTransform canvasRect, out RectTransform toggleRect)
    {
        GameObject backdropObject = new GameObject("LayerSelectionBackdrop",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(CanvasGroup));
        backdropObject.transform.SetParent(parent, false);
        RectTransform backdropRect = backdropObject.GetComponent<RectTransform>();
        backdropRect.anchorMin = Vector2.zero;
        backdropRect.anchorMax = Vector2.one;
        backdropRect.offsetMin = Vector2.zero;
        backdropRect.offsetMax = Vector2.zero;
        Image backdropImage = backdropObject.GetComponent<Image>();
        backdropImage.color = new Color(0f, 0f, 0f, LayerBackdropAlpha);
        backdropImage.raycastTarget = true;
        layerSelectionBackdrop = backdropImage;
        backdropObject.GetComponent<CanvasGroup>().alpha = 0f;
        backdropObject.SetActive(false);

        GameObject rootObject = new GameObject(ControlsObjectName, typeof(RectTransform));
        rootObject.transform.SetParent(parent, false);
        RectTransform rootRect = rootObject.GetComponent<RectTransform>();
        rootRect.anchorMin = new Vector2(0f, 1f);
        rootRect.anchorMax = new Vector2(0f, 1f);
        rootRect.pivot = new Vector2(0f, 1f);
        rootRect.localScale = Vector3.one;

        GameObject toggleObject = new GameObject(SelectorObjectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        toggleObject.transform.SetParent(rootRect, false);
        toggleRect = toggleObject.GetComponent<RectTransform>();
        toggleRect.anchorMin = new Vector2(0f, 1f);
        toggleRect.anchorMax = new Vector2(0f, 1f);
        toggleRect.pivot = new Vector2(0f, 1f);
        toggleRect.anchoredPosition = Vector2.zero;
        toggleRect.sizeDelta = new Vector2(72f, 72f);
        Image toggleBackground = toggleObject.GetComponent<Image>();
        toggleBackground.color = Color.clear;
        toggleBackground.raycastTarget = true;
        Button toggleButton = toggleObject.GetComponent<Button>();
        toggleButton.targetGraphic = toggleBackground;
        toggleButton.transition = Selectable.Transition.ColorTint;
        toggleButton.colors = CreateButtonColors(toggleBackground.color);
        CreateLabel("LayerToggleLabel", toggleRect, "Layers  −", 14f, TextAlignmentOptions.MidlineLeft);
        TextMeshProUGUI toggleLabel = toggleRect.Find("LayerToggleLabel").GetComponent<TextMeshProUGUI>();
        toggleLabel.gameObject.SetActive(false);

        layerRowsRoot = CreateRectObject("LayerSelectionRows", rootRect);
        layerRowsRoot.anchorMin = new Vector2(0f, 1f);
        layerRowsRoot.anchorMax = new Vector2(0f, 1f);
        layerRowsRoot.pivot = new Vector2(0.5f, 0.5f);
        layerRowsRoot.anchoredPosition = Vector2.zero;
        layerRowsRoot.sizeDelta = new Vector2(LayerHexClusterWidth, LayerHexClusterHeight);
        CanvasGroup rowsCanvasGroup = layerRowsRoot.gameObject.AddComponent<CanvasGroup>();
        rowsCanvasGroup.alpha = 1f;
        rowsCanvasGroup.interactable = false;
        rowsCanvasGroup.blocksRaycasts = false;
        layerDropdownController = toggleObject.AddComponent<LayerSelectionDropdownController>();

        string[] labels = { "Respiratory", "Digestive", "Circulatory", "Lymphatic" };
        int[] layerNumbers = LayerNumbers;
        layerButtons = new Button[labels.Length];
        layerButtonBackgrounds = new Image[labels.Length];
        layerButtonIcons = new Image[labels.Length];
        layerButtonLabels = new TextMeshProUGUI[labels.Length];
        layerButtonQteLabels = new TextMeshProUGUI[labels.Length];
        layerButtonQteBackgrounds = new Image[labels.Length];
        layerButtonBarrierLabels = new TextMeshProUGUI[labels.Length];
        layerButtonBarrierBackgrounds = new Image[labels.Length];
        layerButtonThreatLabels = new TextMeshProUGUI[labels.Length];
        layerButtonThreatBackgrounds = new Image[labels.Length];
        layerButtonInfoBackgrounds = new Image[labels.Length];
        layerButtonHitOutlines = new Image[labels.Length];
        layerButtonBreachPulses = new Image[labels.Length];
        activeThreatKeys = new HashSet<string>[labels.Length];
        layerShapeSprites = new Sprite[labels.Length * 3];
        barrierHitLayers = new bool[labels.Length];
        breachedLayers = new bool[labels.Length];

        for (int index = 0; index < labels.Length; index++)
        {
            activeThreatKeys[index] = new HashSet<string>();
            RectTransform rowRect = CreateRectObject("LayerButtonRow_" + labels[index], layerRowsRoot);
            rowRect.anchorMin = new Vector2(0.5f, 0.5f);
            rowRect.anchorMax = new Vector2(0.5f, 0.5f);
            rowRect.pivot = new Vector2(0.5f, 0.5f);
            rowRect.sizeDelta = new Vector2(LayerHexButtonWidth, LayerHexButtonHeight);
            Button layerButton = CreateButton("Select" + labels[index] + "Button", rowRect, out Image layerBackground);
            layerBackground.sprite = CreateLayerShapeSprite(index, LayerNumbers[index] == selectedLayer);
            layerBackground.type = Image.Type.Simple;
            layerBackground.preserveAspect = true;
            layerBackground.color = Color.white;
            layerButton.transition = Selectable.Transition.None;

            GameObject breachPulseObject = new GameObject("BarrierBreachHexPulse",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            breachPulseObject.transform.SetParent(layerButton.transform, false);
            RectTransform breachPulseRect = breachPulseObject.GetComponent<RectTransform>();
            breachPulseRect.anchorMin = Vector2.zero;
            breachPulseRect.anchorMax = Vector2.one;
            breachPulseRect.offsetMin = Vector2.zero;
            breachPulseRect.offsetMax = Vector2.zero;
            Image breachPulse = breachPulseObject.GetComponent<Image>();
            breachPulse.sprite = GetBarrierBreachFillSprite();
            breachPulse.preserveAspect = true;
            breachPulse.raycastTarget = false;
            breachPulse.color = new Color(1f, 0.025f, 0.01f, 0f);
            layerButtonBreachPulses[index] = breachPulse;

            GameObject hitOutlineObject = new GameObject("BarrierHitHexOutline",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            hitOutlineObject.transform.SetParent(layerButton.transform, false);
            RectTransform hitOutlineRect = hitOutlineObject.GetComponent<RectTransform>();
            hitOutlineRect.anchorMin = Vector2.zero;
            hitOutlineRect.anchorMax = Vector2.one;
            hitOutlineRect.offsetMin = Vector2.zero;
            hitOutlineRect.offsetMax = Vector2.zero;
            Image hitOutline = hitOutlineObject.GetComponent<Image>();
            hitOutline.sprite = GetBarrierHitOutlineSprite();
            hitOutline.preserveAspect = true;
            hitOutline.raycastTarget = false;
            hitOutline.color = new Color(1f, 0.025f, 0.01f, 0f);
            layerButtonHitOutlines[index] = hitOutline;

            GameObject iconObject = new GameObject("LayerIcon",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            iconObject.transform.SetParent(layerButton.transform, false);
            RectTransform iconRect = iconObject.GetComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0.5f, 0.5f);
            iconRect.anchorMax = new Vector2(0.5f, 0.5f);
            iconRect.pivot = new Vector2(0.5f, 0.5f);
            iconRect.anchoredPosition = new Vector2(0f, LayerIconVerticalOffset);
            iconRect.sizeDelta = new Vector2(LayerIconSize, LayerIconSize);
            Image iconImage = iconObject.GetComponent<Image>();
            string iconResourcePath = LayerIconResourcePathPrefix + labels[index] + " icon layer";
            iconImage.sprite = LoadLayerIconSprite(iconResourcePath);
            iconImage.color = new Color(1f, 1f, 1f,
                LayerNumbers[index] == selectedLayer ? 1f : LayerIconInactiveAlpha);
            iconImage.preserveAspect = true;
            iconImage.raycastTarget = false;
            if (iconImage.sprite == null)
                Debug.LogWarning("Layer icon resource was not found: " + iconResourcePath);
            layerButtonIcons[index] = iconImage;

            CreateLayerStatusBadge(rowRect, "LayerQTEIndicator", "QTE", 120f, LayerHexStatusQteOffset,
                QTELabelColor, out layerButtonQteLabels[index], out layerButtonQteBackgrounds[index]);
            CreateLayerStatusBadge(rowRect, "LayerBarrierIndicator", "!", 190f, LayerHexStatusBarrierOffset,
                new Color(1f, 0.56f, 0.08f, 1f), out layerButtonBarrierLabels[index],
                out layerButtonBarrierBackgrounds[index]);
            CreateLayerStatusBadge(rowRect, "LayerThreatIndicator", "NO UNIT", 210f, LayerHexStatusThreatOffset,
                new Color(1f, 0.18f, 0.16f, 1f), out layerButtonThreatLabels[index],
                out layerButtonThreatBackgrounds[index]);

            TextAlignmentOptions hoverAlignment = index == 0
                ? TextAlignmentOptions.MidlineLeft
                : index == 3 ? TextAlignmentOptions.MidlineRight : TextAlignmentOptions.Center;
            TextMeshProUGUI hoverName = CreateLabel("LayerHoverName", rowRect,
                labels[index].ToUpperInvariant(), LayerHoverNameTextSize, hoverAlignment);
            RectTransform hoverNameRect = hoverName.rectTransform;
            hoverNameRect.anchorMin = new Vector2(0.5f, 0.5f);
            hoverNameRect.anchorMax = new Vector2(0.5f, 0.5f);
            hoverNameRect.pivot = new Vector2(0.5f, 0.5f);
            hoverNameRect.sizeDelta = new Vector2(260f, 42f);
            hoverNameRect.anchoredPosition = index switch
            {
                0 => new Vector2(190f, 0f),
                1 => new Vector2(0f, -164f),
                2 => new Vector2(0f, 164f),
                _ => new Vector2(-190f, 0f)
            };
            hoverName.font = Resources.Load<TMP_FontAsset>(BankGothicResourcePath) ?? TMP_Settings.defaultFontAsset;
            hoverName.color = LayerAccentColors[index];
            hoverName.enableAutoSizing = true;
            hoverName.fontSizeMin = 18f;
            hoverName.fontSizeMax = LayerHoverNameTextSize;
            hoverName.gameObject.SetActive(false);
            layerButton.gameObject.AddComponent<LayerNameHover>().Initialize(hoverName, index);

            int layerNumber = layerNumbers[index];
            layerButton.onClick.AddListener(() => SelectLayer(layerNumber));

            layerButtons[index] = layerButton;
            layerButtonBackgrounds[index] = layerBackground;
        }

        layerDropdownController.Initialize(layerRowsRoot, rowsCanvasGroup, toggleLabel, toggleButton,
            layerSelectionBackdrop);
        toggleObject.transform.SetAsLastSibling();

        rootObject.AddComponent<LayerEventGlowAnimator>();
        return rootRect;
    }

    private static void CreateRespiratoryGuidanceMessage(RectTransform canvasRect)
    {
        if (canvasRect == null)
            return;

        Transform existingMessage = canvasRect.Find(RespiratoryGuidanceMessageObjectName);
        if (existingMessage != null)
            Object.Destroy(existingMessage.gameObject);

        GameObject messageObject = new GameObject(RespiratoryGuidanceMessageObjectName,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        messageObject.transform.SetParent(canvasRect, false);
        RectTransform messageRect = messageObject.GetComponent<RectTransform>();
        messageRect.anchorMin = new Vector2(0.5f, 0.5f);
        messageRect.anchorMax = new Vector2(0.5f, 0.5f);
        messageRect.pivot = new Vector2(0.5f, 0.5f);
        messageRect.anchoredPosition = Vector2.zero;
        messageRect.sizeDelta = new Vector2(RespiratoryGuidanceMessageWidth, RespiratoryGuidanceMessageHeight);
        respiratoryGuidanceMessageRect = messageRect;
        respiratoryGuidanceCanvasRect = canvasRect;
        respiratoryGuidanceWellnessBarRect = canvasRect.Find("GameProgressBar") as RectTransform;

        Image background = messageObject.GetComponent<Image>();
        background.color = RespiratoryGuidanceBackgroundColor;
        background.raycastTarget = false;

        RectTransform firstLineRect = CreateRectObject("RespiratoryGuidanceFirstLine", messageRect);
        firstLineRect.anchorMin = new Vector2(0.5f, 1f);
        firstLineRect.anchorMax = new Vector2(0.5f, 1f);
        firstLineRect.pivot = new Vector2(0.5f, 0.5f);
        firstLineRect.anchoredPosition = new Vector2(0f, -42f);
        firstLineRect.sizeDelta = new Vector2(RespiratoryGuidanceFirstLineWidth, 40f);

        TextMeshProUGUI openingText = CreateRespiratoryGuidanceLabel(firstLineRect, "OpeningText",
            "Keep the gauge full! use the", new Vector2(-330f, 0f), new Vector2(460f, 40f), RespiratoryGuidanceFontSize);
        openingText.alignment = TextAlignmentOptions.MidlineRight;

        GameObject coughIconObject = new GameObject("CoughIcon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        coughIconObject.transform.SetParent(firstLineRect, false);
        RectTransform coughIconRect = coughIconObject.GetComponent<RectTransform>();
        coughIconRect.anchorMin = new Vector2(0.5f, 0.5f);
        coughIconRect.anchorMax = new Vector2(0.5f, 0.5f);
        coughIconRect.pivot = new Vector2(0.5f, 0.5f);
        coughIconRect.anchoredPosition = new Vector2(RespiratoryGuidanceCoughIconHorizontalOffset, 0f);
        coughIconRect.sizeDelta = new Vector2(30f, 30f);
        coughIconRect.localScale = Vector3.one * RespiratoryGuidanceCoughIconScale;
        Image coughIcon = coughIconObject.GetComponent<Image>();
        coughIcon.preserveAspect = true;
        coughIcon.raycastTarget = false;
        if (respiratoryGuidanceCoughIcon == null)
        {
            Texture2D coughIconTexture = Resources.Load<Texture2D>(RespiratoryCoughIconResourcePath);
            if (coughIconTexture != null)
            {
                respiratoryGuidanceCoughIcon = Sprite.Create(coughIconTexture,
                    new Rect(0f, 0f, coughIconTexture.width, coughIconTexture.height),
                    new Vector2(0.5f, 0.5f), 100f);
                respiratoryGuidanceCoughIcon.name = "Respiratory Guidance Cough Icon";
            }
        }
        coughIcon.sprite = respiratoryGuidanceCoughIcon;
        coughIcon.enabled = respiratoryGuidanceCoughIcon != null;
        if (respiratoryGuidanceCoughIcon == null)
            Debug.LogWarning("Respiratory guidance could not load the cough button icon.");

        TextMeshProUGUI closingText = CreateRespiratoryGuidanceLabel(firstLineRect, "ClosingText",
            "cough button to restore barrier!", new Vector2(300f, 0f), new Vector2(550f, 40f), RespiratoryGuidanceFontSize);
        closingText.alignment = TextAlignmentOptions.MidlineLeft;

        TextMeshProUGUI consequenceText = CreateRespiratoryGuidanceLabel(messageRect, "ConsequenceText",
            "Breached barrier can cause <color=#C65AFF>severe infections!</color>",
            new Vector2(0f, -22f), new Vector2(1120f, 40f), RespiratoryGuidanceFontSize);
        consequenceText.alignment = TextAlignmentOptions.Center;
        consequenceText.richText = true;

        respiratoryGuidanceMessage = messageObject;
        messageObject.SetActive(false);
        PositionRespiratoryGuidanceMessage();
        messageObject.transform.SetAsLastSibling();
    }

    private static void CreateGameplayHintPanel(RectTransform canvasRect)
    {
        if (canvasRect == null)
            return;

        Transform existingPanel = canvasRect.Find(GameplayHintPanelObjectName);
        if (existingPanel != null)
            Object.Destroy(existingPanel.gameObject);

        GameObject panelObject = new GameObject(GameplayHintPanelObjectName,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panelObject.transform.SetParent(canvasRect, false);
        gameplayHintPanel = panelObject;
        gameplayHintPanelRect = panelObject.GetComponent<RectTransform>();
        gameplayHintPanelRect.anchorMin = new Vector2(0.5f, 1f);
        gameplayHintPanelRect.anchorMax = new Vector2(0.5f, 1f);
        gameplayHintPanelRect.pivot = new Vector2(0.5f, 1f);
        gameplayHintPanelRect.anchoredPosition = new Vector2(0f, -GameplayHintPanelTopOffset);
        gameplayHintPanelRect.sizeDelta = new Vector2(GameplayHintPanelWidth, GameplayHintPanelHeight);

        Image panelBackground = panelObject.GetComponent<Image>();
        panelBackground.color = GameplayHintPanelColor;
        panelBackground.raycastTarget = false;

        GameObject iconObject = new GameObject("HintIcon",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        iconObject.transform.SetParent(panelObject.transform, false);
        RectTransform iconRect = iconObject.GetComponent<RectTransform>();
        iconRect.anchorMin = new Vector2(0f, 0.5f);
        iconRect.anchorMax = new Vector2(0f, 0.5f);
        iconRect.pivot = new Vector2(0f, 0.5f);
        iconRect.anchoredPosition = new Vector2(18f, 0f);
        iconRect.sizeDelta = new Vector2(GameplayHintIconSize, GameplayHintIconSize);
        gameplayHintIcon = iconObject.GetComponent<Image>();
        gameplayHintIcon.preserveAspect = true;
        gameplayHintIcon.raycastTarget = false;

        GameObject labelObject = new GameObject("HintText",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        labelObject.transform.SetParent(panelObject.transform, false);
        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = new Vector2(98f, 8f);
        labelRect.offsetMax = new Vector2(-18f, -8f);
        gameplayHintLabel = labelObject.GetComponent<TextMeshProUGUI>();
        gameplayHintLabel.font = Resources.Load<TMP_FontAsset>(BankGothicResourcePath) ?? TMP_Settings.defaultFontAsset;
        gameplayHintLabel.fontSize = 26f;
        gameplayHintLabel.fontStyle = FontStyles.Bold;
        gameplayHintLabel.enableAutoSizing = true;
        gameplayHintLabel.fontSizeMin = 18f;
        gameplayHintLabel.fontSizeMax = 26f;
        gameplayHintLabel.color = GameplayHintTextColor;
        gameplayHintLabel.alignment = TextAlignmentOptions.Center;
        gameplayHintLabel.verticalAlignment = VerticalAlignmentOptions.Middle;
        gameplayHintLabel.textWrappingMode = TextWrappingModes.Normal;
        gameplayHintLabel.richText = true;
        gameplayHintLabel.raycastTarget = false;
        panelObject.SetActive(false);
        panelObject.transform.SetAsLastSibling();
    }

    private static void RefreshGameplayHintDisplay()
    {
        if (gameplayHintPanel == null || gameplayHintLabel == null || gameplayHintIcon == null)
            return;

        if (!GameplayHints.AreHintsAllowed || !GameplayHints.IsVisible || GameplayHints.VisibleLayer != selectedLayer)
        {
            gameplayHintPanel.SetActive(false);
            return;
        }

        GameplayHintEntry[] hints = GetGameplayHints(selectedLayer);
        if (hints == null || hints.Length == 0)
        {
            gameplayHintPanel.SetActive(false);
            return;
        }

        int hintIndex = Mathf.Clamp(GameplayHints.VisibleHintIndex, 0, hints.Length - 1);
        GameplayHintEntry hint = hints[hintIndex];
        gameplayHintLabel.text = hint.message;
        Sprite iconSprite = string.IsNullOrEmpty(hint.iconResourcePath)
            ? null
            : LoadGameplayHintIcon(hint.iconResourcePath);
        gameplayHintIcon.sprite = iconSprite;
        gameplayHintIcon.gameObject.SetActive(iconSprite != null);
        RectTransform labelRect = gameplayHintLabel.rectTransform;
        labelRect.offsetMin = new Vector2(iconSprite != null ? 98f : 18f, 8f);
        gameplayHintPanel.SetActive(true);
    }

    private static int GetGameplayHintCount(int layerNumber)
    {
        GameplayHintEntry[] hints = GetGameplayHints(layerNumber);
        return hints != null ? hints.Length : 0;
    }

    private static string GetNeutrophilVariantHintMessage()
    {
        return Application.isMobilePlatform
            ? "Long-press a ready Neutrophil batch slot to choose its variant."
            : "Right-click a ready Neutrophil batch slot to choose its variant.";
    }

    private static string GetFieldGuideHintMessage()
    {
        return Application.isMobilePlatform
            ? "Long press any unit to open its field guide."
            : "Right-click any unit to open its field guide.";
    }



    private static GameplayHintEntry[] GetGameplayHints(int layerNumber)
    {
        switch (layerNumber)
        {
            case LymphaticLayerNumber: return LymphaticHints;
            case CirculatoryLayerNumber: return CirculatoryHints;
            case DigestiveLayerNumber: return DigestiveHints;
            case RespiratoryLayerNumber: return RespiratoryHints;
            default: return null;
        }
    }

    private static Sprite LoadGameplayHintIcon(string resourcePath)
    {
        if (GameplayHintIconCache.TryGetValue(resourcePath, out Sprite cachedIcon))
            return cachedIcon;

        Sprite sprite = Resources.Load<Sprite>(resourcePath);
        if (sprite == null)
        {
            Texture2D texture = Resources.Load<Texture2D>(resourcePath);
            if (texture != null)
            {
                sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f), 100f);
                sprite.name = "Gameplay Hint " + resourcePath;
            }
        }

        GameplayHintIconCache[resourcePath] = sprite;
        if (sprite == null)
            Debug.LogWarning("Gameplay hint icon was not found at Resources/" + resourcePath + ".png");
        return sprite;
    }

    private static void CreateLymphaticTrainingSpeedMessage(RectTransform canvasRect)
    {
        if (canvasRect == null)
            return;

        Transform existingMessage = canvasRect.Find(LymphaticTrainingSpeedMessageObjectName);
        if (existingMessage != null)
            Object.Destroy(existingMessage.gameObject);

        GameObject messageObject = new GameObject(LymphaticTrainingSpeedMessageObjectName,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        messageObject.transform.SetParent(canvasRect, false);
        RectTransform messageRect = messageObject.GetComponent<RectTransform>();
        messageRect.anchorMin = new Vector2(0.5f, 1f);
        messageRect.anchorMax = new Vector2(0.5f, 1f);
        messageRect.pivot = new Vector2(0.5f, 1f);
        messageRect.anchoredPosition = new Vector2(0f, -96f);
        messageRect.sizeDelta = new Vector2(1300f, 64f);

        Image background = messageObject.GetComponent<Image>();
        background.color = RespiratoryGuidanceBackgroundColor;
        background.raycastTarget = false;

        GameObject labelObject = new GameObject("Message", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        labelObject.transform.SetParent(messageRect, false);
        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = new Vector2(14f, 4f);
        labelRect.offsetMax = new Vector2(-14f, -4f);

        TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
        label.font = Resources.Load<TMP_FontAsset>(BankGothicResourcePath) ?? TMP_Settings.defaultFontAsset;
        label.fontSize = RespiratoryGuidanceFontSize;
        label.fontStyle = FontStyles.Bold;
        label.color = Color.white;
        label.alignment = TextAlignmentOptions.Center;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.richText = true;
        label.text = LymphaticTrainingSpeedMessageText;
        label.raycastTarget = false;

        lymphaticTrainingSpeedMessage = messageObject;
        messageObject.SetActive(false);
    }



    private static void PositionRespiratoryGuidanceMessage()
    {
        if (respiratoryGuidanceMessageRect == null || respiratoryGuidanceCanvasRect == null ||
            respiratoryGuidanceWellnessBarRect == null)
        {
            return;
        }

        respiratoryGuidanceWellnessBarRect.GetWorldCorners(WellnessRectCorners);
        Vector3 wellnessBarBottomCenter = (WellnessRectCorners[0] + WellnessRectCorners[3]) * 0.5f;
        Vector3 localBottomCenter = respiratoryGuidanceCanvasRect.InverseTransformPoint(wellnessBarBottomCenter);
        Vector2 canvasCenter = respiratoryGuidanceCanvasRect.rect.center;
        float verticalOffset = RespiratoryGuidanceGap + respiratoryGuidanceMessageRect.rect.height * 0.5f;
        respiratoryGuidanceMessageRect.anchoredPosition = new Vector2(
            localBottomCenter.x - canvasCenter.x,
            localBottomCenter.y - canvasCenter.y - verticalOffset);
    }

    internal static void KeepLayerRowsClearOfInstructionMessages()
    {
        if (layerRowsRoot == null || layerRowsRoot.parent == null || respiratoryGuidanceCanvasRect == null ||
            layerRowsRoot.sizeDelta.x >= LayerHexClusterWidth - 1f)
        {
            return;
        }

        RectTransform coordinateSpace = layerRowsRoot.parent as RectTransform;
        if (coordinateSpace == null)
            return;

        float currentWidth = layerRowsRoot.sizeDelta.x;
        if (hasLayerRowsAdjustedWidth && Mathf.Abs(currentWidth - layerRowsLastAdjustedWidth) < 0.1f)
        {
            SetLayerRowsWidth(layerRowsBaseWidth);
        }
        else
        {
            layerRowsBaseWidth = currentWidth;
            hasLayerRowsAdjustedWidth = false;
        }

        Rect rowsBounds = GetRectInCoordinateSpace(layerRowsRoot, coordinateSpace);
        float targetWidth = layerRowsBaseWidth;
        Transform digestiveMessage = respiratoryGuidanceCanvasRect.Find(
            "DigestiveOrdersContainer/DigestiveBarrierInstruction");
        targetWidth = GetLayerRowsWidthClearOfMessage(targetWidth, rowsBounds,
            digestiveMessage as RectTransform, coordinateSpace);
        targetWidth = GetLayerRowsWidthClearOfMessage(targetWidth, rowsBounds,
            respiratoryGuidanceMessageRect, coordinateSpace);

        if (Mathf.Abs(targetWidth - layerRowsBaseWidth) < 0.1f)
            return;

        SetLayerRowsWidth(targetWidth);
        layerRowsLastAdjustedWidth = targetWidth;
        hasLayerRowsAdjustedWidth = true;
    }

    private static float GetLayerRowsWidthClearOfMessage(float currentTargetWidth, Rect rowsBounds,
        RectTransform messageRect, RectTransform coordinateSpace)
    {
        if (messageRect == null || !messageRect.gameObject.activeInHierarchy)
            return currentTargetWidth;

        Rect messageBounds = GetRectInCoordinateSpace(messageRect, coordinateSpace);
        bool verticalOverlap = rowsBounds.yMin < messageBounds.yMax && rowsBounds.yMax > messageBounds.yMin;
        if (!verticalOverlap)
            return currentTargetWidth;

        float availableWidthInParent = messageBounds.xMin - rowsBounds.xMin - LayerInstructionClearance;
        float localScaleRatio = Mathf.Abs(layerRowsRoot.lossyScale.x / coordinateSpace.lossyScale.x);
        if (localScaleRatio <= 0.0001f)
            return currentTargetWidth;

        float availableLocalWidth = Mathf.Max(1f, availableWidthInParent / localScaleRatio);
        return Mathf.Min(currentTargetWidth, availableLocalWidth);
    }

    private static void SetLayerRowsWidth(float width)
    {
        Vector2 rootSize = layerRowsRoot.sizeDelta;
        if (Mathf.Abs(rootSize.x - width) > 0.1f)
        {
            rootSize.x = width;
            layerRowsRoot.sizeDelta = rootSize;
        }

        for (int index = 0; index < layerRowsRoot.childCount; index++)
        {
            RectTransform rowRect = layerRowsRoot.GetChild(index) as RectTransform;
            if (rowRect == null || Mathf.Abs(rowRect.sizeDelta.x - width) <= 0.1f)
                continue;

            Vector2 rowSize = rowRect.sizeDelta;
            rowSize.x = width;
            rowRect.sizeDelta = rowSize;
        }
    }

    private static Rect GetRectInCoordinateSpace(RectTransform target, RectTransform coordinateSpace)
    {
        target.GetWorldCorners(LayerRowsWorldCorners);
        float minimumX = float.PositiveInfinity;
        float maximumX = float.NegativeInfinity;
        float minimumY = float.PositiveInfinity;
        float maximumY = float.NegativeInfinity;
        for (int index = 0; index < LayerRowsWorldCorners.Length; index++)
        {
            Vector3 localCorner = coordinateSpace.InverseTransformPoint(LayerRowsWorldCorners[index]);
            minimumX = Mathf.Min(minimumX, localCorner.x);
            maximumX = Mathf.Max(maximumX, localCorner.x);
            minimumY = Mathf.Min(minimumY, localCorner.y);
            maximumY = Mathf.Max(maximumY, localCorner.y);
        }

        return Rect.MinMaxRect(minimumX, minimumY, maximumX, maximumY);
    }

    private static TextMeshProUGUI CreateRespiratoryGuidanceLabel(RectTransform parent, string objectName,
        string value, Vector2 anchoredPosition, Vector2 size, float fontSize)
    {
        GameObject labelObject = new GameObject(objectName, typeof(RectTransform),
            typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        labelObject.transform.SetParent(parent, false);
        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.anchorMin = new Vector2(0.5f, 0.5f);
        labelRect.anchorMax = new Vector2(0.5f, 0.5f);
        labelRect.pivot = new Vector2(0.5f, 0.5f);
        labelRect.anchoredPosition = anchoredPosition;
        labelRect.sizeDelta = size;

        TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
        label.font = Resources.Load<TMP_FontAsset>(BankGothicResourcePath) ?? TMP_Settings.defaultFontAsset;
        label.fontSize = fontSize;
        label.fontStyle = FontStyles.Bold;
        label.color = Color.white;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.text = value;
        label.raycastTarget = false;
        return label;
    }

    private static void CreateCirculatoryNoUnitsMessage(RectTransform canvasRect)
    {
        if (canvasRect == null)
            return;

        Transform existingMessage = canvasRect.Find(CirculatoryNoUnitsMessageObjectName);
        if (existingMessage != null)
            Object.Destroy(existingMessage.gameObject);

        GameObject messageObject = new GameObject(CirculatoryNoUnitsMessageObjectName,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        messageObject.transform.SetParent(canvasRect, false);
        RectTransform messageRect = messageObject.GetComponent<RectTransform>();
        messageRect.anchorMin = new Vector2(0.5f, 1f);
        messageRect.anchorMax = new Vector2(0.5f, 1f);
        messageRect.pivot = new Vector2(0.5f, 1f);
        messageRect.anchoredPosition = new Vector2(0f, -96f);
        messageRect.sizeDelta = new Vector2(720f, 54f);
        circulatoryNoUnitsMessageRect = messageRect;
        circulatoryNoUnitsMessageBasePosition = messageRect.anchoredPosition;
        circulatoryNoUnitsTargetPopupOffset = AdaptiveResponsePopup.IsPathogenAppearanceVisible
            ? CirculatoryNoUnitsPopupOffset
            : 0f;

        Image background = messageObject.GetComponent<Image>();
        background.color = new Color(0.012f, 0.028f, 0.038f, 0.88f);
        background.raycastTarget = false;

        GameObject labelObject = new GameObject("Message", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        labelObject.transform.SetParent(messageRect, false);
        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = new Vector2(14f, 4f);
        labelRect.offsetMax = new Vector2(-14f, -4f);

        TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
        label.font = Resources.Load<TMP_FontAsset>(BankGothicResourcePath) ?? TMP_Settings.defaultFontAsset;
        label.fontSize = 20f;
        label.fontStyle = FontStyles.Bold;
        label.color = Color.white;
        label.alignment = TextAlignmentOptions.Center;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.richText = true;
        label.text = CirculatoryNoUnitsMessageText;
        label.raycastTarget = false;

        circulatoryNoUnitsMessage = messageObject;
        messageObject.SetActive(false);
        nextCirculatoryUnitCountCheckTime = 0f;
    }

    private static void CreateCirculatoryBarrierIntegrityMessage(RectTransform canvasRect)
    {
        if (canvasRect == null)
            return;

        Transform existingMessage = canvasRect.Find(CirculatoryBarrierIntegrityMessageObjectName);
        if (existingMessage != null)
            Object.Destroy(existingMessage.gameObject);

        GameObject messageObject = new GameObject(CirculatoryBarrierIntegrityMessageObjectName,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        messageObject.transform.SetParent(canvasRect, false);
        RectTransform messageRect = messageObject.GetComponent<RectTransform>();
        messageRect.anchorMin = new Vector2(0.5f, 1f);
        messageRect.anchorMax = new Vector2(0.5f, 1f);
        messageRect.pivot = new Vector2(0.5f, 1f);
        messageRect.anchoredPosition = Vector2.zero;
        messageRect.sizeDelta = new Vector2(GetCirculatoryBarrierIntegrityMessageWidth(canvasRect),
            CirculatoryBarrierIntegritySingleLineHeight);
        circulatoryBarrierIntegrityMessageRect = messageRect;
        circulatoryHudCanvasRect = canvasRect;

        Image background = messageObject.GetComponent<Image>();
        background.color = new Color(0.012f, 0.028f, 0.038f, 0.9f);
        background.raycastTarget = false;

        GameObject labelObject = new GameObject("Message", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        labelObject.transform.SetParent(messageRect, false);
        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = new Vector2(12f, 5f);
        labelRect.offsetMax = new Vector2(-12f, -5f);

        circulatoryBarrierIntegrityMessageLabel = labelObject.GetComponent<TextMeshProUGUI>();
        circulatoryBarrierIntegrityMessageLabel.font =
            Resources.Load<TMP_FontAsset>(BankGothicResourcePath) ?? TMP_Settings.defaultFontAsset;
        circulatoryBarrierIntegrityMessageLabel.fontSize = CirculatoryBarrierIntegrityFontSize;
        circulatoryBarrierIntegrityMessageLabel.fontStyle = FontStyles.Bold;
        circulatoryBarrierIntegrityMessageLabel.alignment = TextAlignmentOptions.Center;
        circulatoryBarrierIntegrityMessageLabel.textWrappingMode = TextWrappingModes.Normal;
        circulatoryBarrierIntegrityMessageLabel.enableAutoSizing = true;
        circulatoryBarrierIntegrityMessageLabel.fontSizeMin = CirculatoryBarrierIntegrityMinimumFontSize;
        circulatoryBarrierIntegrityMessageLabel.fontSizeMax = CirculatoryBarrierIntegrityFontSize;
        circulatoryBarrierIntegrityMessageLabel.overflowMode = TextOverflowModes.Truncate;
        circulatoryBarrierIntegrityMessageLabel.richText = true;
        circulatoryBarrierIntegrityMessageLabel.raycastTarget = false;
        messageObject.SetActive(false);
        circulatoryBarrierIntegrityMessage = messageObject;
    }

    private static float GetCirculatoryBarrierIntegrityMessageWidth(RectTransform canvasRect)
    {
        if (canvasRect == null)
            return CirculatoryBarrierIntegrityPreferredWidth;

        float availableWidth = Mathf.Max(0f,
            canvasRect.rect.width - (2f * CirculatoryBarrierIntegrityHorizontalMargin));
        return Mathf.Min(CirculatoryBarrierIntegrityPreferredWidth, availableWidth);
    }


    private static void RefreshCirculatoryBarrierIntegrityMessage()
    {
        if (circulatoryBarrierIntegrityMessage == null || circulatoryBarrierIntegrityMessageLabel == null)
            return;

        StringBuilder messageBuilder = new StringBuilder();
        int alertCount = 0;
        AppendBarrierIntegrityAlert(messageBuilder, "Digestive", digestiveBarrierAlertSeverity, ref alertCount);
        AppendBarrierIntegrityAlert(messageBuilder, "Respiratory", respiratoryBarrierAlertSeverity, ref alertCount);

        string messageText = messageBuilder.ToString();
        if (circulatoryBarrierIntegrityMessageLabel.text != messageText)
            circulatoryBarrierIntegrityMessageLabel.text = messageText;
        if (circulatoryBarrierIntegrityMessageRect != null)
        {
            float messageHeight = alertCount > 1
                ? CirculatoryBarrierIntegrityMultiLineHeight
                : CirculatoryBarrierIntegritySingleLineHeight;
            circulatoryBarrierIntegrityMessageRect.sizeDelta =
                new Vector2(circulatoryBarrierIntegrityMessageRect.sizeDelta.x, messageHeight);
        }

        bool shouldShow = ShouldShowCirculatoryBarrierIntegrityMessage(alertCount);
        if (circulatoryBarrierIntegrityMessage.activeSelf != shouldShow)
            circulatoryBarrierIntegrityMessage.SetActive(shouldShow);
    }


    private static bool ShouldShowCirculatoryBarrierIntegrityMessage(int alertCount)
    {
        if (selectedLayer != 2 || alertCount <= 0)
            return false;

        int visibleMessageCount = AdaptiveResponsePopup.VisibleMessageCount;
        if (circulatoryNoUnitsMessage != null && circulatoryNoUnitsMessage.activeSelf)
            visibleMessageCount++;
        if (InfectionSpawner.IsSquadPromptVisible)
            visibleMessageCount++;

        return visibleMessageCount < 2;
    }

    private static void UpdateCirculatoryBarrierIntegrityMessagePosition()
    {
        if (circulatoryBarrierIntegrityMessageRect == null || circulatoryHudCanvasRect == null ||
            circulatoryBarrierIntegrityMessage == null)
        {
            return;
        }

        int alertCount = (digestiveBarrierAlertSeverity > 0 ? 1 : 0) +
            (respiratoryBarrierAlertSeverity > 0 ? 1 : 0);
        bool shouldShow = ShouldShowCirculatoryBarrierIntegrityMessage(alertCount);
        if (circulatoryBarrierIntegrityMessage.activeSelf != shouldShow)
            circulatoryBarrierIntegrityMessage.SetActive(shouldShow);
        if (!shouldShow)
            return;

        float targetWidth = GetCirculatoryBarrierIntegrityMessageWidth(circulatoryHudCanvasRect);
        Vector2 currentSize = circulatoryBarrierIntegrityMessageRect.sizeDelta;
        if (Mathf.Abs(currentSize.x - targetWidth) > 0.5f)
        {
            circulatoryBarrierIntegrityMessageRect.sizeDelta = new Vector2(targetWidth, currentSize.y);
        }

        float wellnessBottomLocalY = float.PositiveInfinity;
        RectTransform wellnessBarRect = circulatoryHudCanvasRect.Find("GameProgressBar") as RectTransform;
        RectTransform wellnessValueRect = circulatoryHudCanvasRect.Find("ProgressValueLabel") as RectTransform;
        if (wellnessBarRect != null)
            wellnessBottomLocalY = GetBottomEdgeCanvasLocalY(wellnessBarRect, circulatoryHudCanvasRect);
        if (wellnessValueRect != null)
            wellnessBottomLocalY = Mathf.Min(wellnessBottomLocalY,
                GetBottomEdgeCanvasLocalY(wellnessValueRect, circulatoryHudCanvasRect));

        float targetY = MinimumWellnessNoticeGap;
        if (!float.IsPositiveInfinity(wellnessBottomLocalY))
            targetY = wellnessBottomLocalY - circulatoryHudCanvasRect.rect.yMax - MinimumWellnessNoticeGap;

        if (AdaptiveResponsePopup.IsPopupVisible)
            targetY -= AdaptiveResponsePopup.PopupHeight + BarrierAlertNoticeGap;
        if (InfectionSpawner.IsSquadPromptVisible)
            targetY -= InfectionSpawner.SquadPromptHeight + BarrierAlertNoticeGap;

        Vector2 targetPosition = new Vector2(0f, targetY);
        circulatoryBarrierIntegrityMessageRect.anchoredPosition = Vector2.MoveTowards(
            circulatoryBarrierIntegrityMessageRect.anchoredPosition,
            targetPosition,
            BarrierNoticeSlideSpeed * Time.unscaledDeltaTime);
    }

    private static float GetBottomEdgeCanvasLocalY(RectTransform targetRect, RectTransform canvasRect)
    {
        targetRect.GetWorldCorners(WellnessRectCorners);
        float bottomLeftY = canvasRect.InverseTransformPoint(WellnessRectCorners[0]).y;
        float bottomRightY = canvasRect.InverseTransformPoint(WellnessRectCorners[3]).y;
        return Mathf.Min(bottomLeftY, bottomRightY);
    }

    private static void AppendBarrierIntegrityAlert(StringBuilder messageBuilder, string layerName,
        int alertSeverity, ref int alertCount)
    {
        if (alertSeverity <= 0)
            return;

        if (alertCount > 0)
            messageBuilder.AppendLine();

        string textColor = layerName == "Respiratory"
            ? RespiratoryBarrierAlertTextColor
            : DigestiveBarrierAlertTextColor;
        messageBuilder.Append("<color=");
        messageBuilder.Append(textColor);
        messageBuilder.Append(">");
        messageBuilder.Append(layerName);
        messageBuilder.Append("</color>");
        if (alertSeverity >= 2)
            messageBuilder.Append(" has been breached! restore barrier immediately!");
        else
            messageBuilder.Append(" integrity compromised, need action!");
        alertCount++;
    }

    private static void RefreshCirculatoryNoUnitsMessage(float unscaledTime)
    {
        if (unscaledTime < nextCirculatoryUnitCountCheckTime)
            return;

        nextCirculatoryUnitCountCheckTime = unscaledTime + CirculatoryUnitCountRefreshInterval;
        hasLivingCirculatoryUnits = HasLivingCirculatoryTrainedUnits();
        if (circulatoryNoUnitsMessage == null)
            return;

        circulatoryNoUnitsMessage.SetActive(selectedLayer == 2 && !hasLivingCirculatoryUnits);
    }

    private static void HandlePathogenAppearanceVisibilityChanged(bool isVisible)
    {
        circulatoryNoUnitsTargetPopupOffset = isVisible ? CirculatoryNoUnitsPopupOffset : 0f;
    }

    private static void UpdateCirculatoryNoUnitsMessagePosition()
    {
        if (circulatoryNoUnitsMessageRect == null)
            return;

        circulatoryNoUnitsCurrentPopupOffset = Mathf.MoveTowards(
            circulatoryNoUnitsCurrentPopupOffset,
            circulatoryNoUnitsTargetPopupOffset,
            CirculatoryNoUnitsMoveSpeed * Time.unscaledDeltaTime);
        circulatoryNoUnitsMessageRect.anchoredPosition = circulatoryNoUnitsMessageBasePosition +
            Vector2.up * circulatoryNoUnitsCurrentPopupOffset;
    }

    private static bool HasLivingCirculatoryTrainedUnits()
    {
        LymphaticBatchGroup[] batches = Object.FindObjectsByType<LymphaticBatchGroup>(FindObjectsSortMode.None);
        for (int batchIndex = 0; batchIndex < batches.Length; batchIndex++)
        {
            LymphaticBatchGroup batch = batches[batchIndex];
            if (batch == null)
                continue;

            LymphaticBatchGroup leader = batch.GroupLeader;
            if (leader == null || leader != batch)
                continue;

            IReadOnlyList<GameObject> members = leader.Members;
            for (int memberIndex = 0; memberIndex < members.Count; memberIndex++)
            {
                GameObject member = members[memberIndex];
                if (member != null && member.activeInHierarchy)
                    return true;
            }
        }

        CirculatoryCellRoute[] circulatingUnits = Object.FindObjectsByType<CirculatoryCellRoute>(FindObjectsSortMode.None);
        for (int unitIndex = 0; unitIndex < circulatingUnits.Length; unitIndex++)
        {
            CirculatoryCellRoute circulatingUnit = circulatingUnits[unitIndex];
            if (circulatingUnit != null && circulatingUnit.gameObject.activeInHierarchy &&
                circulatingUnit.GetComponent<LymphaticBatchGroup>() == null)
            {
                return true;
            }
        }

        return false;
    }


    private static RectTransform CreateRectObject(string objectName, RectTransform parent)
    {
        GameObject rectObject = new GameObject(objectName, typeof(RectTransform));
        rectObject.transform.SetParent(parent, false);
        RectTransform rect = rectObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        return rect;
    }

    private static Button CreateButton(string objectName, RectTransform parent, out Image background)
    {
        GameObject buttonObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.anchorMin = Vector2.zero;
        buttonRect.anchorMax = Vector2.one;
        buttonRect.offsetMin = Vector2.zero;
        buttonRect.offsetMax = Vector2.zero;

        background = buttonObject.GetComponent<Image>();
        background.color = NormalButtonColor;
        background.raycastTarget = true;
        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = background;
        button.transition = Selectable.Transition.ColorTint;
        button.colors = CreateButtonColors(NormalButtonColor);
        return button;
    }

    private static void CreateLayerStatusBadge(RectTransform parent, string objectName, string labelText,
        float badgeWidth, float rightOffset, Color labelColor, out TextMeshProUGUI label, out Image background)
    {
        GameObject badgeObject = new GameObject(objectName,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        badgeObject.transform.SetParent(parent, false);
        RectTransform badgeRect = badgeObject.GetComponent<RectTransform>();
        badgeRect.anchorMin = new Vector2(0.5f, 0.5f);
        badgeRect.anchorMax = new Vector2(0.5f, 0.5f);
        badgeRect.pivot = new Vector2(0.5f, 0.5f);
        badgeRect.sizeDelta = new Vector2(badgeWidth, LayerIndicatorHeight);
        badgeRect.anchoredPosition = new Vector2(0f, -rightOffset);

        background = badgeObject.GetComponent<Image>();
        background.sprite = null;
        background.color = Color.clear;
        background.raycastTarget = false;
        background.enabled = false;

        GameObject labelObject = new GameObject("Label",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        labelObject.transform.SetParent(badgeObject.transform, false);
        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        label = labelObject.GetComponent<TextMeshProUGUI>();
        label.font = Resources.Load<TMP_FontAsset>(BankGothicResourcePath) ?? TMP_Settings.defaultFontAsset;
        label.fontSize = LayerIndicatorTextSize;
        label.enableAutoSizing = true;
        label.fontSizeMin = 22f;
        label.fontSizeMax = LayerIndicatorTextSize;
        label.fontStyle = FontStyles.Bold;
        label.color = labelColor;
        label.alignment = TextAlignmentOptions.Center;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.text = labelText;
        label.raycastTarget = false;
        label.margin = new Vector4(2f, 0f, 2f, 0f);
        badgeObject.SetActive(false);
    }

    private static Sprite CreateLayerShapeSprite(int layerIndex, bool isSelected, bool isHovered = false)
    {
        if (layerShapeSprites == null || layerIndex < 0 || layerIndex >= LayerAccentColors.Length)
            return null;

        int cacheIndex = layerIndex * 3 + (isHovered ? 2 : isSelected ? 1 : 0);
        if (layerShapeSprites[cacheIndex] != null)
            return layerShapeSprites[cacheIndex];

        Color accent = LayerAccentColors[layerIndex];
        Color fillColor = isHovered
            ? new Color(Mathf.Min(1f, accent.r * HoveredLayerColorBoost),
                Mathf.Min(1f, accent.g * HoveredLayerColorBoost),
                Mathf.Min(1f, accent.b * HoveredLayerColorBoost), 1f)
            : accent;
        fillColor.a = isHovered ? 1f : isSelected ? 0.84f : 0.78f;
        Texture2D texture = new Texture2D(LayerShapeTextureWidth, LayerShapeTextureHeight,
            TextureFormat.RGBA32, false)
        {
            name = "Layer Hexagon " + layerIndex + (isHovered ? " Hovered" : isSelected ? " Selected" : " Inactive"),
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp,
            hideFlags = HideFlags.HideAndDontSave
        };
        Color32[] pixels = new Color32[LayerShapeTextureWidth * LayerShapeTextureHeight];
        const float BorderThickness = 3.5f;
        const float EdgeAntialiasWidth = 1f;
        float slope = 0.5f * LayerShapeTextureWidth / LayerShapeTextureHeight;
        float slantNormal = Mathf.Sqrt(1f + slope * slope);

        Color borderColor = isHovered || isSelected ? accent : Color.black;
        borderColor.a = isHovered ? 1f : isSelected ? 0.98f : 0.92f;

        for (int y = 0; y < LayerShapeTextureHeight; y++)
        {
            for (int x = 0; x < LayerShapeTextureWidth; x++)
            {
                float pixelX = x + 0.5f;
                float pixelY = y + 0.5f;
                float edgeDistance = Mathf.Min(
                    pixelY,
                    0.75f * LayerShapeTextureWidth + slope * pixelY - pixelX,
                    1.25f * LayerShapeTextureWidth - slope * pixelY - pixelX,
                    LayerShapeTextureHeight - pixelY,
                    pixelX - slope * pixelY + 0.25f * LayerShapeTextureWidth,
                    pixelX + slope * pixelY - 0.25f * LayerShapeTextureWidth);
                edgeDistance /= slantNormal;
                if (edgeDistance < -EdgeAntialiasWidth)
                    continue;

                Color pixelColor = edgeDistance < BorderThickness ? borderColor : fillColor;
                pixelColor.a *= Mathf.Clamp01(edgeDistance + EdgeAntialiasWidth);
                pixels[y * LayerShapeTextureWidth + x] = pixelColor;
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply(false, true);
        Sprite sprite = Sprite.Create(texture,
            new Rect(0f, 0f, LayerShapeTextureWidth, LayerShapeTextureHeight),
            new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        sprite.name = "Layer Hexagon Sprite " + layerIndex + (isHovered ? " Hovered" : isSelected ? " Selected" : " Inactive");
        layerShapeSprites[cacheIndex] = sprite;
        return sprite;
    }

    private static Sprite GetLayerShapeSprite(int layerIndex, bool isSelected, bool isHovered = false)
    {
        int cacheIndex = layerIndex * 3 + (isHovered ? 2 : isSelected ? 1 : 0);
        return layerShapeSprites != null && cacheIndex >= 0 && cacheIndex < layerShapeSprites.Length
            ? layerShapeSprites[cacheIndex] ?? CreateLayerShapeSprite(layerIndex, isSelected, isHovered)
            : null;
    }

    internal static void SetHoveredLayer(int layerIndex)
    {
        if (layerIndex < 0 || layerIndex >= LayerAccentColors.Length)
            return;

        int previouslyHoveredLayerIndex = hoveredLayerIndex;
        hoveredLayerIndex = layerIndex;
        if (layerSelectionBackdrop != null)
            layerSelectionBackdrop.transform.SetAsFirstSibling();
        if (layerRowsRoot != null && layerRowsRoot.parent != null)
            layerRowsRoot.parent.SetAsLastSibling();
        RefreshLayerButtonBackgroundSprite(previouslyHoveredLayerIndex);
        RefreshLayerButtonBackgroundSprite(layerIndex);
    }

    internal static void ClearHoveredLayer(int layerIndex)
    {
        if (hoveredLayerIndex != layerIndex)
            return;

        hoveredLayerIndex = -1;
        RefreshLayerButtonBackgroundSprite(layerIndex);
    }

    private static void RefreshLayerButtonBackgroundSprite(int layerIndex)
    {
        if (layerButtonBackgrounds == null || layerIndex < 0 || layerIndex >= layerButtonBackgrounds.Length)
            return;

        Image background = layerButtonBackgrounds[layerIndex];
        if (background == null)
            return;

        bool isSelected = LayerNumbers[layerIndex] == selectedLayer;
        Sprite stateSprite = GetLayerShapeSprite(layerIndex, isSelected, hoveredLayerIndex == layerIndex);
        if (stateSprite != null)
            background.sprite = stateSprite;
    }

    private static Sprite GetBarrierBreachFillSprite()
    {
        if (barrierBreachFillSprite != null)
            return barrierBreachFillSprite;

        Texture2D texture = new Texture2D(LayerShapeTextureWidth, LayerShapeTextureHeight,
            TextureFormat.RGBA32, false)
        {
            name = "Barrier Breach Hexagon Pulse Fill",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp,
            hideFlags = HideFlags.HideAndDontSave
        };
        Color32[] pixels = new Color32[LayerShapeTextureWidth * LayerShapeTextureHeight];
        float slope = 0.5f * LayerShapeTextureWidth / LayerShapeTextureHeight;
        float slantNormal = Mathf.Sqrt(1f + slope * slope);

        for (int y = 0; y < LayerShapeTextureHeight; y++)
        {
            for (int x = 0; x < LayerShapeTextureWidth; x++)
            {
                float pixelX = x + 0.5f;
                float pixelY = y + 0.5f;
                float edgeDistance = Mathf.Min(
                    pixelY,
                    0.75f * LayerShapeTextureWidth + slope * pixelY - pixelX,
                    1.25f * LayerShapeTextureWidth - slope * pixelY - pixelX,
                    LayerShapeTextureHeight - pixelY,
                    pixelX - slope * pixelY + 0.25f * LayerShapeTextureWidth,
                    pixelX + slope * pixelY - 0.25f * LayerShapeTextureWidth) / slantNormal;
                if (edgeDistance < -1f)
                    continue;

                byte alpha = (byte)Mathf.RoundToInt(Mathf.Clamp01(edgeDistance + 1f) * 255f);
                pixels[y * LayerShapeTextureWidth + x] = new Color32(255, 255, 255, alpha);
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply(false, true);
        barrierBreachFillSprite = Sprite.Create(texture,
            new Rect(0f, 0f, LayerShapeTextureWidth, LayerShapeTextureHeight),
            new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        barrierBreachFillSprite.name = "Barrier Breach Hexagon Pulse Fill Sprite";
        return barrierBreachFillSprite;
    }

    private static Sprite GetBarrierHitOutlineSprite()
    {
        if (barrierHitOutlineSprite != null)
            return barrierHitOutlineSprite;

        Texture2D texture = new Texture2D(LayerShapeTextureWidth, LayerShapeTextureHeight,
            TextureFormat.RGBA32, false)
        {
            name = "Barrier Hit Hexagon Red Outline",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp,
            hideFlags = HideFlags.HideAndDontSave
        };
        Color32[] pixels = new Color32[LayerShapeTextureWidth * LayerShapeTextureHeight];
        float slope = 0.5f * LayerShapeTextureWidth / LayerShapeTextureHeight;
        float slantNormal = Mathf.Sqrt(1f + slope * slope);
        const float OutlineThickness = 15f;

        for (int y = 0; y < LayerShapeTextureHeight; y++)
        {
            for (int x = 0; x < LayerShapeTextureWidth; x++)
            {
                float pixelX = x + 0.5f;
                float pixelY = y + 0.5f;
                float edgeDistance = Mathf.Min(
                    pixelY,
                    0.75f * LayerShapeTextureWidth + slope * pixelY - pixelX,
                    1.25f * LayerShapeTextureWidth - slope * pixelY - pixelX,
                    LayerShapeTextureHeight - pixelY,
                    pixelX - slope * pixelY + 0.25f * LayerShapeTextureWidth,
                    pixelX + slope * pixelY - 0.25f * LayerShapeTextureWidth) / slantNormal;
                if (edgeDistance < 0f || edgeDistance > OutlineThickness)
                    continue;

                float edgeFade = Mathf.Clamp01((OutlineThickness - edgeDistance) / 3f);
                byte alpha = (byte)Mathf.RoundToInt(edgeFade * 255f);
                pixels[y * LayerShapeTextureWidth + x] = new Color32(255, 12, 8, alpha);
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply(false, true);
        barrierHitOutlineSprite = Sprite.Create(texture,
            new Rect(0f, 0f, LayerShapeTextureWidth, LayerShapeTextureHeight),
            new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        barrierHitOutlineSprite.name = "Barrier Hit Hexagon Red Outline Sprite";
        return barrierHitOutlineSprite;
    }


    private static Sprite LoadLayerIconSprite(string resourcePath)
    {
        Sprite icon = Resources.Load<Sprite>(resourcePath);
        if (icon != null)
            return icon;

        Texture2D texture = Resources.Load<Texture2D>(resourcePath);
        return texture == null
            ? null
            : Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f), 100f);
    }

    private static Sprite GetLayerIndicatorSprite()
    {
        if (layerIndicatorSprite != null)
            return layerIndicatorSprite;

        const int textureSize = 64;
        const float cornerRadius = 24f;
        Texture2D texture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false)
        {
            name = "Layer Indicator Capsule",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp,
            hideFlags = HideFlags.HideAndDontSave
        };
        Color32[] pixels = new Color32[textureSize * textureSize];
        for (int y = 0; y < textureSize; y++)
        {
            for (int x = 0; x < textureSize; x++)
            {
                float nearestX = Mathf.Clamp(x + 0.5f, cornerRadius, textureSize - cornerRadius);
                float nearestY = Mathf.Clamp(y + 0.5f, cornerRadius, textureSize - cornerRadius);
                float distance = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(nearestX, nearestY));
                byte alpha = (byte)Mathf.RoundToInt(Mathf.Clamp01(cornerRadius + 0.5f - distance) * 255f);
                pixels[y * textureSize + x] = new Color32(255, 255, 255, alpha);
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply(false, true);
        layerIndicatorSprite = Sprite.Create(texture, new Rect(0f, 0f, textureSize, textureSize),
            new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect,
            new Vector4(cornerRadius, cornerRadius, cornerRadius, cornerRadius));
        layerIndicatorSprite.name = "Layer Indicator Capsule Sprite";
        return layerIndicatorSprite;
    }

    private static int GetBarrierSeverityForLayer(int layerIndex)
    {
        if (layerIndex == 1)
            return GetBarrierAlertSeverity(digestiveBarrierPercent);
        if (layerIndex == 0)
            return respiratoryBarrierAlertSeverity;
        return 0;
    }

    private static void SetLayerBadge(TextMeshProUGUI label, Image background, bool isVisible,
        string value, Color color)
    {
        if (label == null || background == null)
            return;

        if (background.gameObject.activeSelf != isVisible)
            background.gameObject.SetActive(isVisible);
        if (!isVisible)
            return;

        if (label.text != value)
            label.text = value;
        label.color = color;
        background.color = LayerIndicatorBackgroundColor;
    }


    private static void CreateDigestiveBarrierWarningBadge(Button digestiveButton)
    {
        if (digestiveButton == null)
            return;

        GameObject badgeObject = new GameObject("DigestiveBarrierWarningBadge", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        badgeObject.transform.SetParent(digestiveButton.transform, false);
        digestiveBarrierWarningBadgeRect = badgeObject.GetComponent<RectTransform>();
        digestiveBarrierWarningBadgeRect.anchorMin = new Vector2(0.5f, 0.5f);
        digestiveBarrierWarningBadgeRect.anchorMax = new Vector2(0.5f, 0.5f);
        digestiveBarrierWarningBadgeRect.pivot = new Vector2(0.5f, 0.5f);
        digestiveBarrierWarningBadgeRect.sizeDelta = new Vector2(DigestiveBarrierWarningBadgeSize, DigestiveBarrierWarningBadgeSize);
        digestiveBarrierWarningBadgeRect.anchoredPosition = new Vector2(-28f, -112f);
        digestiveBarrierWarningBadgeRect.localScale = Vector3.one;

        digestiveBarrierWarningBadge = badgeObject.GetComponent<Image>();
        digestiveBarrierWarningBadge.sprite = GetDigestiveBarrierWarningBadgeSprite();
        digestiveBarrierWarningBadge.type = Image.Type.Simple;
        digestiveBarrierWarningBadge.color = new Color(1f, 0.58f, 0.08f, 1f);
        digestiveBarrierWarningBadge.raycastTarget = false;

        UpdateDigestiveBarrierWarningBadge(Time.unscaledTime);
    }

    private static Sprite GetDigestiveBarrierWarningBadgeSprite()
    {
        if (digestiveBarrierWarningBadgeSprite != null)
            return digestiveBarrierWarningBadgeSprite;

        const int textureSize = 64;
        Color32[] pixels = new Color32[textureSize * textureSize];
        float center = (textureSize - 1) * 0.5f;
        float radius = textureSize * 0.5f;
        for (int y = 0; y < textureSize; y++)
        {
            for (int x = 0; x < textureSize; x++)
            {
                float normalizedX = (x - center) / radius;
                float normalizedY = (y - center) / radius;
                float distance = Mathf.Sqrt(normalizedX * normalizedX + normalizedY * normalizedY);
                byte alpha = (byte)Mathf.RoundToInt(Mathf.Clamp01((1f - distance) * 24f) * 255f);
                pixels[y * textureSize + x] = new Color32(255, 255, 255, alpha);
            }
        }

        Texture2D texture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false);
        texture.name = "Digestive Barrier Warning Badge Texture";
        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.SetPixels32(pixels);
        texture.Apply(false, true);
        digestiveBarrierWarningBadgeSprite = Sprite.Create(texture,
            new Rect(0f, 0f, textureSize, textureSize), new Vector2(0.5f, 0.5f), 100f);
        digestiveBarrierWarningBadgeSprite.name = "Digestive Barrier Warning Badge";
        return digestiveBarrierWarningBadgeSprite;
    }

    private static void UpdateDigestiveBarrierWarningBadge(float unscaledTime)
    {
        if (digestiveBarrierWarningBadge == null || digestiveBarrierWarningBadgeRect == null)
            return;

        bool isVisible = !float.IsNaN(digestiveBarrierPercent) && digestiveBarrierPercent <= DigestiveBarrierWarningThreshold;
        if (digestiveBarrierWarningBadge.gameObject.activeSelf != isVisible)
            digestiveBarrierWarningBadge.gameObject.SetActive(isVisible);
        if (!isVisible)
            return;

        bool isCritical = digestiveBarrierPercent <= DigestiveBarrierCriticalThreshold;
        Color pulseColor = isCritical ? new Color(1f, 0.12f, 0.1f, 1f) : new Color(1f, 0.58f, 0.08f, 1f);
        float pulse = (Mathf.Sin(unscaledTime * DigestiveBarrierWarningPulseSpeed) + 1f) * 0.5f;
        pulseColor.a = Mathf.Lerp(0.72f, 1f, pulse);
        digestiveBarrierWarningBadge.color = pulseColor;
        float scale = Mathf.Lerp(0.88f, 1.12f, pulse);
        digestiveBarrierWarningBadgeRect.localScale = new Vector3(scale, scale, 1f);
    }

    private static ColorBlock CreateButtonColors(Color baseColor)
    {
        return new ColorBlock
        {
            normalColor = baseColor,
            highlightedColor = new Color(0.08f, 0.22f, 0.26f, 1f),
            pressedColor = new Color(0.1f, 0.55f, 0.62f, 1f),
            selectedColor = new Color(0.08f, 0.22f, 0.26f, 1f),
            disabledColor = new Color(baseColor.r, baseColor.g, baseColor.b, 0.5f),
            colorMultiplier = 1f,
            fadeDuration = 0.12f
        };
    }

    private static GameObject CreateTooltip(RectTransform canvasRect, string description)
    {
        GameObject tooltipObject = new GameObject("LayerInfoTooltip", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        tooltipObject.transform.SetParent(canvasRect, false);
        RectTransform tooltipRect = tooltipObject.GetComponent<RectTransform>();
        tooltipRect.anchorMin = new Vector2(0.5f, 0.5f);
        tooltipRect.anchorMax = new Vector2(0.5f, 0.5f);
        tooltipRect.pivot = new Vector2(0f, 0.5f);
        tooltipRect.sizeDelta = new Vector2(292f, 100f);

        Image background = tooltipObject.GetComponent<Image>();
        background.color = new Color(0.012f, 0.028f, 0.038f, 0.98f);
        background.raycastTarget = false;

        RectTransform labelRect = CreateRectObject("Description", tooltipRect);
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.pivot = new Vector2(0.5f, 0.5f);
        labelRect.offsetMin = new Vector2(12f, 9f);
        labelRect.offsetMax = new Vector2(-12f, -9f);
        TextMeshProUGUI label = labelRect.gameObject.AddComponent<TextMeshProUGUI>();
        label.font = TMP_Settings.defaultFontAsset;
        label.fontSize = 12f;
        label.color = LabelColor;
        label.alignment = TextAlignmentOptions.MidlineLeft;
        label.textWrappingMode = TextWrappingModes.Normal;
        label.text = description;
        label.raycastTarget = false;
        tooltipObject.SetActive(false);
        return tooltipObject;
    }

    private static TextMeshProUGUI CreateLabel(string objectName, RectTransform parent, string value, float fontSize, TextAlignmentOptions alignment)
    {
        GameObject labelObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        labelObject.transform.SetParent(parent, false);
        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = new Vector2(10f, 0f);
        labelRect.offsetMax = new Vector2(-10f, 0f);

        TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
        label.font = TMP_Settings.defaultFontAsset;
        label.fontSize = fontSize;
        label.fontStyle = FontStyles.Bold;
        label.color = objectName == "InfoIndicator" ? AccentColor : LabelColor;
        label.alignment = alignment;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.text = value;
        label.raycastTarget = false;
        return label;
    }

    private static void ConfigureSelectedLayerArrowRect(RectTransform arrowRect)
    {
        arrowRect.anchorMin = new Vector2(1f, 0.5f);
        arrowRect.anchorMax = new Vector2(1f, 0.5f);
        arrowRect.pivot = new Vector2(0.5f, 0.5f);
        arrowRect.sizeDelta = new Vector2(38f, 42f);
        arrowRect.anchoredPosition = new Vector2(29f, 0f);
    }

    private static void MoveSelectedLayerArrowToSelectedRow()
    {
        if (selectedLayerArrow == null || layerButtons == null)
            return;

        int selectedIndex = -1;
        for (int index = 0; index < LayerNumbers.Length; index++)
        {
            if (LayerNumbers[index] == selectedLayer)
            {
                selectedIndex = index;
                break;
            }
        }

        if (selectedIndex < 0 || layerButtons[selectedIndex] == null)
            return;

        RectTransform targetRow = layerButtons[selectedIndex].transform.parent as RectTransform;
        RectTransform arrowRect = selectedLayerArrow.rectTransform;
        if (targetRow == null || arrowRect.parent == targetRow)
            return;

        arrowRect.SetParent(targetRow, false);
        ConfigureSelectedLayerArrowRect(arrowRect);
    }

    private static void SelectLayer(int layerNumber)
    {
        CameraScript cameraController = Object.FindFirstObjectByType<CameraScript>();
        if (cameraController == null)
        {
            Debug.LogWarning("System layer controls could not find CameraScript in the Game scene.");
            return;
        }

        cameraController.SelectLayer(layerNumber);
        layerDropdownController?.SetExpanded(false);
    }

    private static void RefreshLayerButtonVisualsFromQte()
    {
        RefreshLayerButtonVisuals(Time.unscaledTime);
    }

    private static void HandleRandomEventTriggered(RandomEventData eventData)
    {
        if (eventData == null || activeThreatKeys == null)
            return;

        int layerIndex;
        string eventId;
        if (!TryGetTrackedLayerEvent(eventData, out layerIndex, out eventId))
            return;

        string eventKey = WellnessManager.BuildEventKey(eventId, eventData.day, eventData.hour);
        if (ActiveThreatLayers.ContainsKey(eventKey))
            return;

        ActiveThreatLayers.Add(eventKey, layerIndex);
        activeThreatKeys[layerIndex].Add(eventKey);
        RefreshLayerButtonVisuals(Time.unscaledTime);
    }

    private static bool TryGetTrackedLayerEvent(RandomEventData eventData, out int layerIndex, out string eventId)
    {
        layerIndex = -1;
        eventId = string.Empty;
        switch (eventData.eventType)
        {
            case RandomEventType.Respiratory:
                layerIndex = 0;
                switch (eventData.eventName)
                {
                    case "Inhaled dust/allergen": eventId = "InhaledDustOrAllergen"; return true;
                    case "Caught a cold from a sick classmate/coworker": eventId = "ColdFromSickPerson"; return true;
                    case "Came Into Contact With Someone Who Was Sick": eventId = "ContactWithSickPerson"; return true;
                    case "Smoked cigarette": eventId = "SmokedCigarette"; return true;
                    default: return false;
                }
            case RandomEventType.Digestive:
                layerIndex = 1;
                switch (eventData.eventName)
                {
                    case "Ate expired/spoiled food": eventId = "AteExpiredFood"; return true;
                    case "Junk food binge": eventId = "JunkFoodBinge"; return true;
                    case "Accidentally Drank Contaminated Water": eventId = "ContaminatedWater"; return true;
                    case "Accidentally Ate Spoiled Food": eventId = "AccidentallyAteSpoiledFood"; return true;
                    default: return false;
                }
            default:
                return false;
        }
    }

    /// <summary>Ends the layer alert when an active event is resolved, reaches a target, or expires.</summary>
    internal static void EndThreatGlow(string eventKey)
    {
        if (string.IsNullOrWhiteSpace(eventKey) || !ActiveThreatLayers.TryGetValue(eventKey, out int layerIndex))
            return;

        ActiveThreatLayers.Remove(eventKey);
        if (activeThreatKeys != null && layerIndex >= 0 && layerIndex < activeThreatKeys.Length)
            activeThreatKeys[layerIndex].Remove(eventKey);
        RefreshLayerButtonVisuals(Time.unscaledTime);
    }

    /// <summary>Updates the Circulatory alert from the current Digestive and Respiratory barrier values.</summary>
    internal static void SetBarrierIntegrityStatus(float digestivePercent, float respiratoryPercent)
    {
        int digestiveSeverity = GetBarrierAlertSeverity(digestivePercent);
        int respiratorySeverity = GetBarrierAlertSeverity(respiratoryPercent);
        if (digestiveBarrierAlertSeverity == digestiveSeverity &&
            respiratoryBarrierAlertSeverity == respiratorySeverity)
        {
            return;
        }

        digestiveBarrierAlertSeverity = digestiveSeverity;
        respiratoryBarrierAlertSeverity = respiratorySeverity;
        RefreshCirculatoryBarrierIntegrityMessage();
        RefreshLayerButtonVisuals(Time.unscaledTime);
    }

    private static int GetBarrierAlertSeverity(float percent)
    {
        if (float.IsNaN(percent) || float.IsInfinity(percent))
            return 0;
        if (percent <= 0f)
            return 2;
        return percent <= 50f ? 1 : 0;
    }

    /// <summary>Updates the Digestive layer badge from the current barrier percentage.</summary>
    internal static void SetDigestiveBarrierWarning(float percent)
    {
        digestiveBarrierPercent = percent;
        UpdateDigestiveBarrierWarningBadge(Time.unscaledTime);
        RefreshLayerButtonVisuals(Time.unscaledTime);
    }

    internal static void UpdateThreatGlow(float unscaledTime)
    {
        RefreshLayerButtonVisuals(unscaledTime);
        UpdateDigestiveBarrierWarningBadge(unscaledTime);
        UpdateCirculatoryNoUnitsMessagePosition();
        UpdateCirculatoryBarrierIntegrityMessagePosition();
        PositionRespiratoryGuidanceMessage();
        KeepLayerRowsClearOfInstructionMessages();
    }

    private static void RefreshLayerButtonVisuals(float unscaledTime)
    {
        RefreshCirculatoryNoUnitsMessage(unscaledTime);
        if (layerButtonBackgrounds == null || layerButtonHitOutlines == null ||
            layerButtonBreachPulses == null || activeThreatKeys == null)
            return;

        float arrowAlpha = Mathf.Lerp(0.5f, 1f, (Mathf.Sin(unscaledTime * 3.5f) + 1f) * 0.5f);
        for (int index = 0; index < layerButtonBackgrounds.Length; index++)
        {
            Image background = layerButtonBackgrounds[index];
            Image barrierHitOutline = layerButtonHitOutlines[index];
            if (background == null)
                continue;

            bool isSelected = LayerNumbers[index] == selectedLayer;
            Sprite selectedStateSprite = GetLayerShapeSprite(index, isSelected, hoveredLayerIndex == index);
            if (selectedStateSprite != null && background.sprite != selectedStateSprite)
                background.sprite = selectedStateSprite;
            bool hasNoCirculatoryUnits = LayerNumbers[index] == 2 && !hasLivingCirculatoryUnits;
            bool hasActiveQte = QTETracker.HasActiveQTE(index);
            int barrierSeverity = GetBarrierSeverityForLayer(index);
            SetLayerBadge(layerButtonQteLabels[index], layerButtonQteBackgrounds[index], hasActiveQte,
                "QTE", QTELabelColor);
            bool isBreached = breachedLayers != null && breachedLayers[index];
            SetLayerBadge(layerButtonBarrierLabels[index], layerButtonBarrierBackgrounds[index],
                isBreached || barrierSeverity == 1,
                isBreached ? "BREACH" : "LOW",
                isBreached ? new Color(1f, 0.04f, 0.035f, 1f) : new Color(1f, 0.58f, 0.12f, 1f));
            RectTransform barrierBadgeRect = layerButtonBarrierLabels[index] != null
                ? layerButtonBarrierLabels[index].transform.parent as RectTransform
                : null;
            if (barrierBadgeRect != null)
            {
                barrierBadgeRect.sizeDelta = isBreached
                    ? new Vector2(250f, 46f)
                    : new Vector2(190f, LayerIndicatorHeight);
                barrierBadgeRect.anchoredPosition = new Vector2(0f,
                    isBreached ? 0f : -LayerHexStatusBarrierOffset);
            }
            SetLayerBadge(layerButtonThreatLabels[index], layerButtonThreatBackgrounds[index],
                hasNoCirculatoryUnits, "NO UNIT", new Color(1f, 0.58f, 0.12f, 1f));

            if (layerButtonLabels != null && layerButtonLabels[index] != null)
                layerButtonLabels[index].color = isSelected ? LayerAccentColors[index] : LabelColor;
            if (layerButtonIcons != null && layerButtonIcons[index] != null)
                layerButtonIcons[index].color = new Color(1f, 1f, 1f,
                    isSelected ? 1f : LayerIconInactiveAlpha);
            if (layerButtonInfoBackgrounds != null && layerButtonInfoBackgrounds[index] != null)
                layerButtonInfoBackgrounds[index].color = isSelected ? LayerAccentColors[index] : InfoButtonColor;

            background.color = Color.white;
            bool isBarrierTakingHit = barrierHitLayers != null && barrierHitLayers[index];
            float pulse = (Mathf.Sin(unscaledTime * 8f) + 1f) * 0.5f;
            if (barrierHitOutline != null)
            {
                float outlineAlpha = isBreached ? 1f : isBarrierTakingHit ? Mathf.Lerp(0.72f, 1f, pulse) : 0f;
                barrierHitOutline.color = new Color(1f, 0.025f, 0.01f, outlineAlpha);
            }

            Image breachPulse = layerButtonBreachPulses[index];
            if (breachPulse != null)
            {
                float fillAlpha = isBreached ? Mathf.Lerp(0.2f, 0.56f, pulse) : 0f;
                breachPulse.color = new Color(1f, 0.015f, 0.005f, fillAlpha);
            }
        }

        if (selectedLayerArrow != null)
        {
            MoveSelectedLayerArrowToSelectedRow();
            Color arrowColor = SelectedLayerPointerColor;
            arrowColor.a = arrowAlpha;
            selectedLayerArrow.color = arrowColor;
        }
    }

    internal static void SetLayerBreached(int layerNumber, bool isBreached)
    {
        if (breachedLayers == null)
            return;

        for (int index = 0; index < LayerNumbers.Length; index++)
        {
            if (LayerNumbers[index] != layerNumber)
                continue;

            breachedLayers[index] = isBreached;
            return;
        }
    }

    internal static void SetBarrierTakingHit(int layerNumber, bool isTakingHit)
    {
        if (barrierHitLayers == null)
            return;

        for (int index = 0; index < LayerNumbers.Length; index++)
        {
            if (LayerNumbers[index] != layerNumber || barrierHitLayers[index] == isTakingHit)
                continue;

            barrierHitLayers[index] = isTakingHit;
            return;
        }
    }

    internal static void ConfigureSelectionAppearance(Color selectedLayerColor, Color selectedTextColor)
    {
        SelectedLayerRowColor = selectedLayerColor;
        SelectedLayerTextColor = selectedTextColor;
        RefreshLayerButtonVisuals(Time.unscaledTime);
    }

    internal static void SetSelectedLayer(int layerNumber)
    {
        if (layerNumber < 1 || layerNumber > 4)
            return;

        int previousLayer = selectedLayer;
        selectedLayer = layerNumber;
        layerDropdownController?.SetExpanded(false);
        if (previousLayer != layerNumber)
            GameplayHints.HideForLayerChange();
        RefreshGameplayHintDisplay();
        RefreshCirculatoryBarrierIntegrityMessage();
        if (randomEventIconHistoryUI != null)
            randomEventIconHistoryUI.SetSelectedLayer(layerNumber);
        RefreshLayerButtonVisuals(Time.unscaledTime);
        KeepLayerRowsClearOfInstructionMessages();
    }
    private sealed class GameplayHintEntry
    {
        public readonly string message;
        public readonly string iconResourcePath;

        public GameplayHintEntry(string message, string iconResourcePath = null)
        {
            this.message = message;
            this.iconResourcePath = iconResourcePath;
        }
    }
}

/// <summary>Animates independent layer warning glows and the selected-layer arrow using unscaled time.</summary>
public sealed class LayerEventGlowAnimator : MonoBehaviour
{
    [SerializeField] private Color selectedLayerColor = new Color(0.08f, 0.78f, 0.9f, 0.4f);
    [SerializeField] private Color selectedTextColor = new Color(0.22f, 0.92f, 1f, 1f);

    private void OnEnable()
    {
        LayerSelectionHUD.ConfigureSelectionAppearance(selectedLayerColor, selectedTextColor);
    }

    private void Update()
    {
        LayerSelectionHUD.UpdateThreatGlow(Time.unscaledTime);
    }
}

/// <summary>Positions the snapshot and related HUD panels without overlap as the canvas changes size.</summary>
internal sealed class ResponsiveHudLayout : MonoBehaviour
{
    private const float DayPanelWidth = 204f;
    private const float DayPanelHeight = 64f;
    private const float SnapshotBaseWidth = 320f;
    private const float SnapshotPreviewWidth = 240f;
    private const float SnapshotBaseHeight = 534f;
    private const float LayerToggleHeight = 72f;
    private const float LayerToggleGap = 8f;
    private const float LayerRowsHorizontalOffset = 62f;
    private const float LayerRowHeight = 40f;
    private const float LayerRowGap = 12f;

    private RectTransform canvasRect;
    private RectTransform snapshotRect;
    private RectTransform controlsRect;
    private RectTransform layerRowsRect;
    private RectTransform layerToggleRect;
    private RectTransform dayPanelRect;
    private RectTransform consoleRect;
    private float previousWidth = -1f;
    private float previousHeight = -1f;

    internal void Configure(RectTransform snapshot, RectTransform controls, RectTransform dayPanel, RectTransform console,
        RectTransform layerRows, RectTransform layerToggle)
    {
        canvasRect = transform as RectTransform;
        snapshotRect = snapshot;
        controlsRect = controls;
        dayPanelRect = dayPanel;
        consoleRect = console;
        layerRowsRect = layerRows;
        layerToggleRect = layerToggle;
        ApplyLayout();
    }

    private void LateUpdate()
    {
        if (canvasRect == null || snapshotRect == null || controlsRect == null)
            return;

        Rect canvasBounds = canvasRect.rect;
        if (Mathf.Abs(canvasBounds.width - previousWidth) > 1f || Mathf.Abs(canvasBounds.height - previousHeight) > 1f)
            ApplyLayout();
    }

    private void ApplyLayout()
    {
        if (canvasRect == null || snapshotRect == null || controlsRect == null)
            return;

        Rect canvasBounds = canvasRect.rect;
        float canvasWidth = canvasBounds.width;
        float canvasHeight = canvasBounds.height;
        previousWidth = canvasWidth;
        previousHeight = canvasHeight;

        float margin = Mathf.Clamp(Mathf.Min(canvasWidth, canvasHeight) * 0.025f, 14f, 28f);
        if (dayPanelRect != null)
            SetTopLeftRect(dayPanelRect, new Vector2(margin, -margin), new Vector2(DayPanelWidth, DayPanelHeight));

        float consoleHeight = Mathf.Min(440f, Mathf.Max(220f, canvasHeight * 0.42f));
        float consoleWidth = Mathf.Min(460f, Mathf.Max(180f, canvasWidth * 0.28f));
        consoleHeight = Mathf.Min(consoleHeight, Mathf.Max(120f, canvasHeight - margin * 2f));
        if (consoleRect != null)
        {
            consoleRect.anchorMin = Vector2.zero;
            consoleRect.anchorMax = Vector2.zero;
            consoleRect.pivot = Vector2.zero;
            consoleRect.anchoredPosition = new Vector2(margin, margin);
            consoleRect.sizeDelta = new Vector2(consoleWidth, consoleHeight);
            consoleRect.localScale = Vector3.one;
        }

        float consoleTopFromCanvasTop = canvasHeight - margin - consoleHeight;
        float snapshotTop = margin + DayPanelHeight + 12f;
        float controlsTop = snapshotTop;
        float verticalSpace = Mathf.Max(1f, consoleTopFromCanvasTop - snapshotTop - margin);
        float availableWidth = Mathf.Max(1f, canvasWidth - margin * 2f);
        bool controlsBelow = availableWidth < 560f;
        bool twoColumnGrid = false;
        float controlsGap = controlsBelow ? 8f : 12f;
        float controlsWidth = controlsBelow
            ? Mathf.Min(350f, availableWidth)
            : Mathf.Clamp(availableWidth * 0.26f, 260f, 350f);
        float controlsRowHeight = LayerRowHeight;
        float controlsGapY = LayerRowGap;
        float snapshotScale;

        if (!controlsBelow)
        {
            float availableSideHeight = Mathf.Max(1f, consoleTopFromCanvasTop - controlsTop - margin);
            float availableRowsHeight = availableSideHeight - LayerToggleHeight - LayerToggleGap - controlsGapY * 3f;
            float rowHeight = Mathf.Min(LayerRowHeight, availableRowsHeight / 4f);
            if (rowHeight < 34f)
            {
                controlsBelow = true;
                controlsWidth = availableWidth;
            }
            else
            {
                controlsRowHeight = rowHeight;
                float sideLayoutHeight = LayerToggleHeight + LayerToggleGap + 4f * controlsRowHeight + 3f * controlsGapY;
                float snapshotAvailableWidth = availableWidth - controlsWidth - controlsGap;
                snapshotScale = Mathf.Min(1f, snapshotAvailableWidth / SnapshotBaseWidth, verticalSpace / SnapshotBaseHeight);
                // Layout helper is declared after this method.
                PlaceSnapshot(snapshotTop, margin, snapshotScale);
                controlsRect.anchoredPosition = new Vector2(margin + (SnapshotBaseWidth + SnapshotPreviewWidth) * 0.5f * snapshotScale, -controlsTop);
                controlsRect.localScale = Vector3.one;
                ConfigureLayerControlRects(controlsWidth, sideLayoutHeight);
                ArrangeLayerRows(layerRowsRect, controlsWidth, controlsRowHeight, controlsGapY, false);
                return;
            }
        }

        controlsRowHeight = LayerRowHeight;
        controlsGapY = LayerRowGap;
        float rowCount = 4f;
        float controlsHeight = LayerToggleHeight + LayerToggleGap + rowCount * controlsRowHeight + (rowCount - 1f) * controlsGapY;
        float snapshotAvailableHeight = Mathf.Max(1f, verticalSpace - controlsHeight - controlsGap);
        snapshotScale = Mathf.Min(1f, availableWidth / SnapshotBaseWidth, snapshotAvailableHeight / SnapshotBaseHeight);
        PlaceSnapshot(snapshotTop, margin, snapshotScale);
        controlsRect.anchoredPosition = new Vector2(margin, -snapshotTop - SnapshotBaseHeight * snapshotScale - controlsGap);
        controlsRect.localScale = Vector3.one;
        ConfigureLayerControlRects(controlsWidth, controlsHeight);
        ArrangeLayerRows(layerRowsRect, controlsWidth, controlsRowHeight, controlsGapY, twoColumnGrid);
    }
    private void ConfigureLayerControlRects(float width, float totalHeight)
    {
        if (controlsRect != null)
            controlsRect.sizeDelta = new Vector2(width, totalHeight);
        if (layerToggleRect != null)
            layerToggleRect.sizeDelta = new Vector2(width, LayerToggleHeight);
        if (layerRowsRect != null)
        {
            layerRowsRect.anchorMin = new Vector2(0f, 1f);
            layerRowsRect.anchorMax = new Vector2(0f, 1f);
            layerRowsRect.pivot = new Vector2(0f, 1f);
            layerRowsRect.anchoredPosition = new Vector2(LayerRowsHorizontalOffset, 0f);
            layerRowsRect.sizeDelta = new Vector2(width, 1f);
            layerToggleRect.GetComponent<LayerSelectionDropdownController>()?.SetExpandedPosition(layerRowsRect.anchoredPosition);
        }
    }


    private void PlaceSnapshot(float topOffset, float leftOffset, float scale)
    {
        snapshotRect.anchorMin = new Vector2(0f, 1f);
        snapshotRect.anchorMax = new Vector2(0f, 1f);
        snapshotRect.pivot = new Vector2(0f, 1f);
        snapshotRect.anchoredPosition = new Vector2(leftOffset, -topOffset);
        snapshotRect.sizeDelta = new Vector2(SnapshotBaseWidth, SnapshotBaseHeight);
        snapshotRect.localScale = new Vector3(scale, scale, 1f);
    }


    private static void SetTopLeftRect(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        rect.localScale = Vector3.one;
    }

    private static void ArrangeLayerRows(RectTransform controlsRoot, float width, float rowHeight, float gap, bool grid)
    {
        int columnCount = grid ? 2 : 1;
        float cellWidth = grid ? (width - gap) / 2f : width;
        for (int index = 0; index < controlsRoot.childCount; index++)
        {
            RectTransform rowRect = controlsRoot.GetChild(index) as RectTransform;
            if (rowRect == null)
                continue;

            int row = grid ? index / columnCount : index;
            int column = grid ? index % columnCount : 0;
            rowRect.anchorMin = new Vector2(0f, 1f);
            rowRect.anchorMax = new Vector2(0f, 1f);
            rowRect.pivot = new Vector2(0f, 1f);
            rowRect.anchoredPosition = new Vector2(column * (cellWidth + gap), -row * (rowHeight + gap));
            rowRect.sizeDelta = new Vector2(cellWidth, rowHeight);
        }
    }
}

/// <summary>Expands or collapses the four hexagonal layer buttons with a staggered entrance.</summary>
public sealed class LayerSelectionDropdownController : MonoBehaviour
{
    private const float TransitionDuration = 0.24f;
    private const float StaggerDelay = 0.085f;
    private const float CollapsedScale = 0.74f;

    private RectTransform rowsRect;
    private CanvasGroup rowsCanvasGroup;
    private CanvasGroup backdropCanvasGroup;
    private GameObject backdropObject;
    private TextMeshProUGUI toggleLabel;
    private Button toggleButton;
    private Vector3[] rowStartScales;
    private float[] rowStartAlphas;
    private float transitionElapsed;
    private bool isExpanded;
    private bool isTransitioning;

    /// <summary>Gets whether the system layer selector is currently expanded.</summary>
    public bool IsExpanded => isExpanded;

    /// <summary>Raised when the system layer selector is expanded or collapsed.</summary>
    public event Action<bool> ExpandedStateChanged;

    internal void Initialize(RectTransform layerRows, CanvasGroup rowsGroup, TextMeshProUGUI label,
        Button button, Image backdrop)
    {
        rowsRect = layerRows;
        rowsCanvasGroup = rowsGroup;
        toggleLabel = label;
        toggleButton = button;
        expandedPosition = rowsRect != null ? rowsRect.anchoredPosition : Vector2.zero;
        if (rowsRect != null)
        {
            rowStartScales = new Vector3[rowsRect.childCount];
            rowStartAlphas = new float[rowsRect.childCount];
            for (int index = 0; index < rowsRect.childCount; index++)
            {
                RectTransform row = rowsRect.GetChild(index) as RectTransform;
                if (row == null)
                    continue;

                CanvasGroup rowGroup = row.GetComponent<CanvasGroup>();
                if (rowGroup == null)
                    rowGroup = row.gameObject.AddComponent<CanvasGroup>();
                rowGroup.alpha = 0f;
                row.localScale = Vector3.one * CollapsedScale;
            }
        }

        if (rowsCanvasGroup != null)
        {
            rowsCanvasGroup.alpha = 1f;
            rowsCanvasGroup.interactable = false;
            rowsCanvasGroup.blocksRaycasts = false;
        }

        if (backdrop != null)
        {
            backdropObject = backdrop.gameObject;
            backdropCanvasGroup = backdrop.GetComponent<CanvasGroup>();
            if (backdropCanvasGroup != null)
                backdropCanvasGroup.alpha = 0f;
            backdropObject.SetActive(false);
        }

        if (toggleButton != null)
            toggleButton.onClick.AddListener(Toggle);
        UpdateToggleLabel();
    }

    private Vector2 expandedPosition;

    internal void SetExpandedPosition(Vector2 position)
    {
        expandedPosition = position;
        if (rowsRect != null)
            rowsRect.anchoredPosition = expandedPosition;
    }

    internal void SetExpanded(bool expanded)
    {
        if (rowsRect == null || rowsCanvasGroup == null || (isExpanded == expanded && !isTransitioning))
            return;

        isExpanded = expanded;
        ExpandedStateChanged?.Invoke(isExpanded);
        if (isExpanded && backdropObject != null)
        {
            backdropObject.SetActive(true);
            if (backdropCanvasGroup != null)
                backdropCanvasGroup.alpha = 0f;
            backdropObject.transform.SetAsLastSibling();
            rowsRect.parent.SetAsLastSibling();
        }

        for (int index = 0; index < rowsRect.childCount; index++)
        {
            RectTransform row = rowsRect.GetChild(index) as RectTransform;
            if (row == null)
                continue;

            CanvasGroup rowGroup = row.GetComponent<CanvasGroup>();
            if (rowGroup == null)
                continue;
            rowStartScales[index] = row.localScale;
            rowStartAlphas[index] = rowGroup.alpha;
        }

        transitionElapsed = 0f;
        isTransitioning = true;
        // Hover-name component is declared after the selector controller.
        rowsCanvasGroup.interactable = false;
        rowsCanvasGroup.blocksRaycasts = false;
        UpdateToggleLabel();
    }

    private void Toggle()
    {
        SetExpanded(!isExpanded);
    }

    private void Update()
    {
        if (!isTransitioning || rowsRect == null || rowsCanvasGroup == null)
            return;

        transitionElapsed += Time.unscaledDeltaTime;
        int rowCount = rowsRect.childCount;
        for (int index = 0; index < rowCount; index++)
        {
            RectTransform row = rowsRect.GetChild(index) as RectTransform;
            if (row == null)
                continue;

            CanvasGroup rowGroup = row.GetComponent<CanvasGroup>();
            if (rowGroup == null)
                continue;

            int staggerIndex = isExpanded ? index : rowCount - index - 1;
            float localProgress = Mathf.Clamp01((transitionElapsed - staggerIndex * StaggerDelay) /
                TransitionDuration);
            float easedProgress = Mathf.SmoothStep(0f, 1f, localProgress);
            float targetAlpha = isExpanded ? 1f : 0f;
            float targetScale = isExpanded ? 1f : CollapsedScale;
            rowGroup.alpha = Mathf.Lerp(rowStartAlphas[index], targetAlpha, easedProgress);
            row.localScale = Vector3.Lerp(rowStartScales[index], Vector3.one * targetScale, easedProgress);
        }

        float fullDuration = TransitionDuration + Mathf.Max(0, rowCount - 1) * StaggerDelay;
        float backdropProgress = Mathf.Clamp01(transitionElapsed / fullDuration);
        if (backdropCanvasGroup != null)
            backdropCanvasGroup.alpha = isExpanded ? backdropProgress : 1f - backdropProgress;
        if (transitionElapsed < fullDuration)
            return;

        isTransitioning = false;
        rowsCanvasGroup.interactable = isExpanded;
        rowsCanvasGroup.blocksRaycasts = isExpanded;
        if (!isExpanded && backdropObject != null)
            backdropObject.SetActive(false);
    }

    private void UpdateToggleLabel()
    {
        if (toggleLabel != null)
            toggleLabel.text = isExpanded ? "Layers  −" : "Layers  +";
    }
}


/// <summary>Shows a layer name while its hexagonal selector is hovered.</summary>
internal sealed class LayerNameHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private TextMeshProUGUI layerNameLabel;
    private int layerIndex;

    internal void Initialize(TextMeshProUGUI label, int index)
    {
        layerNameLabel = label;
        layerIndex = index;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (layerNameLabel != null)
            layerNameLabel.gameObject.SetActive(true);
        LayerSelectionHUD.SetHoveredLayer(layerIndex);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (layerNameLabel != null)
            layerNameLabel.gameObject.SetActive(false);
        LayerSelectionHUD.ClearHoveredLayer(layerIndex);
    }
}



/// <summary>Shows a layer description while the corresponding information indicator is hovered.</summary>
internal sealed class LayerInfoTooltip : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private RectTransform canvasRect;
    private RectTransform indicatorRect;
    private RectTransform tooltipRect;

    internal void Initialize(RectTransform targetCanvas, RectTransform indicator, RectTransform tooltip)
    {
        canvasRect = targetCanvas;
        indicatorRect = indicator;
        tooltipRect = tooltip;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (canvasRect == null || indicatorRect == null || tooltipRect == null)
            return;

        Rect bounds = canvasRect.rect;
        float tooltipWidth = Mathf.Min(292f, bounds.width - 24f);
        float tooltipHeight = 100f;
        Vector3[] corners = new Vector3[4];
        indicatorRect.GetWorldCorners(corners);
        Vector2 rightCenter = canvasRect.InverseTransformPoint((corners[2] + corners[3]) * 0.5f);
        Vector2 leftCenter = canvasRect.InverseTransformPoint((corners[0] + corners[1]) * 0.5f);
        bool placeRight = bounds.xMax - rightCenter.x >= tooltipWidth + 12f;
        float x = placeRight ? rightCenter.x + 8f : leftCenter.x - 8f;
        float y = Mathf.Clamp(rightCenter.y, bounds.yMin + tooltipHeight * 0.5f + 8f, bounds.yMax - tooltipHeight * 0.5f - 8f);
        tooltipRect.pivot = new Vector2(placeRight ? 0f : 1f, 0.5f);
        tooltipRect.sizeDelta = new Vector2(tooltipWidth, tooltipHeight);
        tooltipRect.anchoredPosition = new Vector2(x, y);
        tooltipRect.gameObject.SetActive(true);
        tooltipRect.SetAsLastSibling();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (tooltipRect != null)
            tooltipRect.gameObject.SetActive(false);
    }
}
