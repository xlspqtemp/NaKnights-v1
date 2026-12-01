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
    private const string HudCanvasName = "HUDCanvas";
    private const string SelectorObjectName = "LayerSelectionButton";
    private const string ControlsObjectName = "SystemLayerButtons";
    private const string SelectedLayerArrowObjectName = "SelectedLayerArrow";
    private const string BracketedSelectedLayerArrowObjectName = "[SelectedLayerArrow]";
    private const string CirculatoryNoUnitsMessageObjectName = "CirculatoryNoUnitsMessage";
    private const string CirculatoryNoUnitsMessageText = "you have no units! train some in lymphatic.";
    private const string CirculatoryBarrierIntegrityMessageObjectName = "CirculatoryBarrierIntegrityMessage";
    private const float MinimumWellnessNoticeGap = 30f;
    private const float BarrierAlertNoticeGap = 12f;
    private const float BarrierNoticeSlideSpeed = 720f;
    private const float CirculatoryBarrierIntegrityMessageWidth = 960f;
    private const float CirculatoryBarrierIntegritySingleLineHeight = 54f;
    private const float CirculatoryBarrierIntegrityMultiLineHeight = 82f;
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
    private const float LayerIndicatorHeight = 22f;
    private const float LayerIndicatorQteRightOffset = 146f;
    private const float LayerIndicatorBarrierRightOffset = 92f;
    private const float LayerIndicatorThreatRightOffset = 48f;
    private const int LayerShapeTextureWidth = 256;
    private const int LayerShapeTextureHeight = 64;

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
    private static readonly Color SelectedLayerPointerColor = new Color(0.08f, 0.9f, 1f, 1f);
    private static Color SelectedLayerRowColor = new Color(0.08f, 0.78f, 0.9f, 0.4f);
    private static Color SelectedLayerTextColor = new Color(0.22f, 0.92f, 1f, 1f);
    private const string DigestiveBarrierAlertTextColor = "#FFB347";
    private const string RespiratoryBarrierAlertTextColor = "#36E9FF";
    private static readonly Vector3[] WellnessRectCorners = new Vector3[4];

    private static Button[] layerButtons;
    private static Image[] layerButtonBackgrounds;
    private static TextMeshProUGUI[] layerButtonLabels;
    private static TextMeshProUGUI selectedLayerArrow;
    private static TextMeshProUGUI[] layerButtonQteLabels;
    private static Image[] layerButtonQteBackgrounds;
    private static TextMeshProUGUI[] layerButtonBarrierLabels;
    private static Image[] layerButtonBarrierBackgrounds;
    private static TextMeshProUGUI[] layerButtonThreatLabels;
    private static Image[] layerButtonThreatBackgrounds;
    private static Sprite[] layerShapeSprites;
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
    private static int digestiveBarrierAlertSeverity;
    private static int respiratoryBarrierAlertSeverity;
    private static Vector2 circulatoryNoUnitsMessageBasePosition;
    private static float circulatoryNoUnitsCurrentPopupOffset;
    private static float circulatoryNoUnitsTargetPopupOffset;
    private static float nextCirculatoryUnitCountCheckTime;
    private static bool hasLivingCirculatoryUnits;
    private static Image[] layerButtonInfoBackgrounds;
    private static Outline[] layerButtonOutlines;
    private static RectTransform layerRowsRoot;
    private static HashSet<string>[] activeThreatKeys;
    private static RandomEventIconHistoryUI randomEventIconHistoryUI;
    private static readonly Dictionary<string, int> ActiveThreatLayers = new Dictionary<string, int>();
    private static int selectedLayer = 1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void RegisterSceneLoaded()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        RandomEventSystem.OnRandomEventTriggered -= HandleRandomEventTriggered;
        ActiveThreatLayers.Clear();
        QTETracker.ClearAll();
        activeThreatKeys = null;
        layerButtons = null;
        layerButtonBackgrounds = null;
        layerButtonLabels = null;
        selectedLayerArrow = null;
        layerButtonQteLabels = null;
        layerButtonQteBackgrounds = null;
        layerButtonBarrierLabels = null;
        layerButtonBarrierBackgrounds = null;
        layerButtonThreatLabels = null;
        layerButtonThreatBackgrounds = null;
        layerShapeSprites = null;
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
        digestiveBarrierAlertSeverity = 0;
        respiratoryBarrierAlertSeverity = 0;
        circulatoryNoUnitsMessageBasePosition = Vector2.zero;
        circulatoryNoUnitsCurrentPopupOffset = 0f;
        circulatoryNoUnitsTargetPopupOffset = 0f;
        nextCirculatoryUnitCountCheckTime = 0f;
        hasLivingCirculatoryUnits = false;
        AdaptiveResponsePopup.PathogenAppearanceVisibilityChanged -= HandlePathogenAppearanceVisibilityChanged;
        layerButtonInfoBackgrounds = null;
        layerButtonOutlines = null;
        layerRowsRoot = null;
        randomEventIconHistoryUI = null;
        if (scene.name != GameSceneName)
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
        layerRowsRoot.anchoredPosition = new Vector2(0f, -80f);
        layerRowsRoot.sizeDelta = new Vector2(400f, 4f * 58f + 3f * 12f);
        CanvasGroup rowsCanvasGroup = layerRowsRoot.gameObject.AddComponent<CanvasGroup>();
        rowsCanvasGroup.alpha = 1f;
        rowsCanvasGroup.interactable = true;
        rowsCanvasGroup.blocksRaycasts = true;
        LayerSelectionDropdownController dropdown = toggleObject.AddComponent<LayerSelectionDropdownController>();
        dropdown.Initialize(layerRowsRoot, rowsCanvasGroup, toggleLabel, toggleButton);

        string[] labels = { "Respiratory", "Digestive", "Circulatory", "Lymphatic" };
        string[] descriptions =
        {
            "The respiratory system brings oxygen into the body and expels carbon dioxide through the process of breathing.",
            "The digestive system breaks down food into nutrients that the body can absorb for energy, growth, and repair while eliminating waste.",
            "The circulatory system uses the heart and blood vessels to pump oxygen, nutrients, and hormones to cells throughout the body.",
            "The lymphatic system maintains fluid balance and defends the body against infections by filtering pathogens and transporting lymph fluid."
        };
        int[] layerNumbers = LayerNumbers;
        layerButtons = new Button[labels.Length];
        layerButtonBackgrounds = new Image[labels.Length];
        layerButtonLabels = new TextMeshProUGUI[labels.Length];
        layerButtonQteLabels = new TextMeshProUGUI[labels.Length];
        layerButtonQteBackgrounds = new Image[labels.Length];
        layerButtonBarrierLabels = new TextMeshProUGUI[labels.Length];
        layerButtonBarrierBackgrounds = new Image[labels.Length];
        layerButtonThreatLabels = new TextMeshProUGUI[labels.Length];
        layerButtonThreatBackgrounds = new Image[labels.Length];
        layerButtonInfoBackgrounds = new Image[labels.Length];
        layerButtonOutlines = new Outline[labels.Length];
        activeThreatKeys = new HashSet<string>[labels.Length];
        layerShapeSprites = new Sprite[labels.Length * 2];

        for (int index = 0; index < labels.Length; index++)
        {
            activeThreatKeys[index] = new HashSet<string>();
            RectTransform rowRect = CreateRectObject("LayerButtonRow_" + labels[index], layerRowsRoot);
            Button layerButton = CreateButton("Select" + labels[index] + "Button", rowRect, out Image layerBackground);
            layerBackground.sprite = CreateLayerShapeSprite(index, LayerNumbers[index] == selectedLayer);
            layerBackground.type = Image.Type.Simple;
            layerBackground.preserveAspect = false;
            layerBackground.color = Color.white;
            layerButton.transition = Selectable.Transition.None;
            Outline layerOutline = layerButton.gameObject.AddComponent<Outline>();
            layerOutline.effectColor = LayerAccentColors[index];
            layerOutline.effectDistance = new Vector2(5f, -5f);
            layerOutline.useGraphicAlpha = true;
            layerOutline.enabled = false;

            layerButtonLabels[index] = CreateLabel("LayerButtonLabel", layerButton.transform as RectTransform,
                labels[index].ToUpperInvariant(), 13f, TextAlignmentOptions.MidlineLeft);
            RectTransform layerLabelRect = layerButtonLabels[index].rectTransform;
            layerLabelRect.anchorMin = new Vector2(0f, 1f);
            layerLabelRect.anchorMax = new Vector2(0f, 1f);
            layerLabelRect.pivot = new Vector2(0f, 1f);
            layerLabelRect.anchoredPosition = new Vector2(34f, -8f);
            layerLabelRect.sizeDelta = new Vector2(170f, 22f);
            layerButtonLabels[index].alignment = TextAlignmentOptions.TopLeft;
            layerButtonLabels[index].enableAutoSizing = true;
            layerButtonLabels[index].fontSizeMin = 11f;
            layerButtonLabels[index].fontSizeMax = 16f;

            CreateLayerStatusBadge(rowRect, "LayerQTEIndicator", "QTE", 36f, LayerIndicatorQteRightOffset,
                QTELabelColor, out layerButtonQteLabels[index], out layerButtonQteBackgrounds[index]);
            CreateLayerStatusBadge(rowRect, "LayerBarrierIndicator", "!", 48f, LayerIndicatorBarrierRightOffset,
                new Color(1f, 0.56f, 0.08f, 1f), out layerButtonBarrierLabels[index],
                out layerButtonBarrierBackgrounds[index]);
            CreateLayerStatusBadge(rowRect, "LayerThreatIndicator", "EVT", 38f, LayerIndicatorThreatRightOffset,
                new Color(1f, 0.18f, 0.16f, 1f), out layerButtonThreatLabels[index],
                out layerButtonThreatBackgrounds[index]);
            int layerNumber = layerNumbers[index];
            layerButton.onClick.AddListener(() => SelectLayer(layerNumber));

            GameObject infoObject = new GameObject("LayerInfoButton", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            infoObject.transform.SetParent(rowRect, false);
            RectTransform infoRect = infoObject.GetComponent<RectTransform>();
            infoRect.anchorMin = new Vector2(1f, 0.5f);
            infoRect.anchorMax = new Vector2(1f, 0.5f);
            infoRect.pivot = new Vector2(1f, 0.5f);
            infoRect.sizeDelta = new Vector2(22f, 24f);
            infoRect.anchoredPosition = new Vector2(-10f, 0f);

            Image infoBackground = infoObject.GetComponent<Image>();
            infoBackground.sprite = GetLayerIndicatorSprite();
            infoBackground.type = Image.Type.Sliced;
            infoBackground.color = LayerIndicatorBackgroundColor;
            infoBackground.raycastTarget = true;
            Button infoButton = infoObject.GetComponent<Button>();
            infoButton.targetGraphic = infoBackground;
            infoButton.transition = Selectable.Transition.None;
            TextMeshProUGUI infoLabel = CreateLabel("InfoIndicator", infoRect, "i", 13f, TextAlignmentOptions.Center);
            infoLabel.rectTransform.offsetMin = Vector2.zero;
            infoLabel.rectTransform.offsetMax = Vector2.zero;
            layerButtonInfoBackgrounds[index] = infoBackground;

            GameObject tooltipObject = CreateTooltip(canvasRect, descriptions[index]);
            LayerInfoTooltip tooltip = infoObject.AddComponent<LayerInfoTooltip>();
            tooltip.Initialize(canvasRect, infoRect, tooltipObject.GetComponent<RectTransform>());

            layerButtons[index] = layerButton;
            layerButtonBackgrounds[index] = layerBackground;
            layerButtonOutlines[index] = layerOutline;
        }

        RectTransform initialArrowRow = layerButtons[0].transform.parent as RectTransform;
        selectedLayerArrow = CreateLabel(SelectedLayerArrowObjectName, initialArrowRow, "◀", 30f, TextAlignmentOptions.Center);
        selectedLayerArrow.color = SelectedLayerPointerColor;
        selectedLayerArrow.raycastTarget = false;
        ConfigureSelectedLayerArrowRect(selectedLayerArrow.rectTransform);
        selectedLayerArrow.gameObject.SetActive(true);
        toggleObject.transform.SetAsLastSibling();

        rootObject.AddComponent<LayerEventGlowAnimator>();
        return rootRect;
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
        label.color = SelectedLayerTextColor;
        label.alignment = TextAlignmentOptions.Center;
        label.textWrappingMode = TextWrappingModes.NoWrap;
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
        messageRect.sizeDelta = new Vector2(CirculatoryBarrierIntegrityMessageWidth, CirculatoryBarrierIntegritySingleLineHeight);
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
        circulatoryBarrierIntegrityMessageLabel.fontSize = 18f;
        circulatoryBarrierIntegrityMessageLabel.fontStyle = FontStyles.Bold;
        circulatoryBarrierIntegrityMessageLabel.alignment = TextAlignmentOptions.Center;
        circulatoryBarrierIntegrityMessageLabel.textWrappingMode = TextWrappingModes.NoWrap;
        circulatoryBarrierIntegrityMessageLabel.richText = true;
        circulatoryBarrierIntegrityMessageLabel.raycastTarget = false;
        messageObject.SetActive(false);
        circulatoryBarrierIntegrityMessage = messageObject;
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
                new Vector2(CirculatoryBarrierIntegrityMessageWidth, messageHeight);
        }

        bool shouldShow = selectedLayer == 2 && alertCount > 0;
        if (circulatoryBarrierIntegrityMessage.activeSelf != shouldShow)
            circulatoryBarrierIntegrityMessage.SetActive(shouldShow);
    }

    private static void UpdateCirculatoryBarrierIntegrityMessagePosition()
    {
        if (circulatoryBarrierIntegrityMessageRect == null || circulatoryHudCanvasRect == null)
            return;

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
        if (alertSeverity >= 2)
            messageBuilder.Append(" has been breached! restore barrier immediately!");
        else
            messageBuilder.Append(" integrity compromised, need action!");
        messageBuilder.Append("</color>");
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
        badgeRect.anchorMin = new Vector2(1f, 0.5f);
        badgeRect.anchorMax = new Vector2(1f, 0.5f);
        badgeRect.pivot = new Vector2(1f, 0.5f);
        badgeRect.sizeDelta = new Vector2(badgeWidth, LayerIndicatorHeight);
        badgeRect.anchoredPosition = new Vector2(-rightOffset, 0f);

        background = badgeObject.GetComponent<Image>();
        background.sprite = GetLayerIndicatorSprite();
        background.type = Image.Type.Sliced;
        background.color = LayerIndicatorBackgroundColor;
        background.raycastTarget = false;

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
        label.fontSize = 10f;
        label.fontStyle = FontStyles.Bold;
        label.color = labelColor;
        label.alignment = TextAlignmentOptions.Center;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.text = labelText;
        label.raycastTarget = false;
        label.margin = new Vector4(2f, 0f, 2f, 0f);
        badgeObject.SetActive(false);
    }

    private static Sprite CreateLayerShapeSprite(int layerIndex, bool isSelected)
    {
        if (layerShapeSprites == null || layerIndex < 0 || layerIndex >= LayerAccentColors.Length)
            return null;

        int cacheIndex = layerIndex * 2 + (isSelected ? 1 : 0);
        if (layerShapeSprites[cacheIndex] != null)
            return layerShapeSprites[cacheIndex];

        Color accent = isSelected
            ? LayerAccentColors[layerIndex]
            : new Color(0.42f, 0.46f, 0.5f, 1f);
        Texture2D texture = new Texture2D(LayerShapeTextureWidth, LayerShapeTextureHeight,
            TextureFormat.RGBA32, false)
        {
            name = "Layer Parallelogram " + layerIndex + (isSelected ? " Selected" : " Neutral"),
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp,
            hideFlags = HideFlags.HideAndDontSave
        };
        Color32[] pixels = new Color32[LayerShapeTextureWidth * LayerShapeTextureHeight];
        for (int y = 0; y < LayerShapeTextureHeight; y++)
        {
            float vertical = y / (float)(LayerShapeTextureHeight - 1);
            float leftEdge = 38f - 31f * vertical;
            float rightEdge = 248f - 48f * vertical;
            for (int x = 0; x < LayerShapeTextureWidth; x++)
            {
                bool inside = x >= leftEdge && x <= rightEdge && y >= 3 && y < LayerShapeTextureHeight - 3;
                if (!inside)
                    continue;

                float edgeDistance = Mathf.Min(x - leftEdge, rightEdge - x, y - 3f,
                    LayerShapeTextureHeight - 4f - y);
                Color pixelColor = Color.black;
                float patternPosition = Mathf.Repeat(x + y * 0.75f, 58f);
                bool patternLine = patternPosition < 1.8f && y > 7 && y < LayerShapeTextureHeight - 7;
                if (patternLine)
                    pixelColor = new Color(accent.r, accent.g, accent.b, isSelected ? 1f : 0.55f);
                float borderThickness = isSelected ? 8f : 3.2f;
                if (edgeDistance < borderThickness)
                    pixelColor = accent;
                pixels[y * LayerShapeTextureWidth + x] = pixelColor;
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply(false, true);
        Sprite sprite = Sprite.Create(texture,
            new Rect(0f, 0f, LayerShapeTextureWidth, LayerShapeTextureHeight),
            new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        sprite.name = "Layer Parallelogram Sprite " + layerIndex + (isSelected ? " Selected" : " Neutral");
        layerShapeSprites[cacheIndex] = sprite;
        return sprite;
    }

    private static Sprite GetLayerShapeSprite(int layerIndex, bool isSelected)
    {
        int cacheIndex = layerIndex * 2 + (isSelected ? 1 : 0);
        return layerShapeSprites != null && cacheIndex >= 0 && cacheIndex < layerShapeSprites.Length
            ? layerShapeSprites[cacheIndex] ?? CreateLayerShapeSprite(layerIndex, isSelected)
            : null;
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
        digestiveBarrierWarningBadgeRect.anchorMin = new Vector2(1f, 0.5f);
        digestiveBarrierWarningBadgeRect.anchorMax = new Vector2(1f, 0.5f);
        digestiveBarrierWarningBadgeRect.pivot = new Vector2(0.5f, 0.5f);
        digestiveBarrierWarningBadgeRect.sizeDelta = new Vector2(DigestiveBarrierWarningBadgeSize, DigestiveBarrierWarningBadgeSize);
        digestiveBarrierWarningBadgeRect.anchoredPosition = new Vector2(DigestiveBarrierWarningBadgeRightOffset, 0f);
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
    }

    private static void RefreshLayerButtonVisuals(float unscaledTime)
    {
        RefreshCirculatoryNoUnitsMessage(unscaledTime);
        if (layerButtonBackgrounds == null || layerButtonOutlines == null || activeThreatKeys == null)
            return;

        float arrowAlpha = Mathf.Lerp(0.5f, 1f, (Mathf.Sin(unscaledTime * 3.5f) + 1f) * 0.5f);
        for (int index = 0; index < layerButtonBackgrounds.Length; index++)
        {
            Image background = layerButtonBackgrounds[index];
            Outline outline = layerButtonOutlines[index];
            if (background == null || outline == null)
                continue;

            bool isSelected = LayerNumbers[index] == selectedLayer;
            Sprite selectedStateSprite = GetLayerShapeSprite(index, isSelected);
            if (selectedStateSprite != null && background.sprite != selectedStateSprite)
                background.sprite = selectedStateSprite;
            bool hasThreat = activeThreatKeys[index] != null && activeThreatKeys[index].Count > 0;
            bool hasNoCirculatoryUnits = LayerNumbers[index] == 2 && !hasLivingCirculatoryUnits;
            bool hasActiveQte = QTETracker.HasActiveQTE(index);
            int barrierSeverity = GetBarrierSeverityForLayer(index);
            SetLayerBadge(layerButtonQteLabels[index], layerButtonQteBackgrounds[index], hasActiveQte,
                "QTE", QTELabelColor);
            string barrierText = barrierSeverity >= 2 ? "BREACH" : "LOW";
            Color barrierColor = barrierSeverity >= 2
                ? new Color(1f, 0.18f, 0.16f, 1f)
                : new Color(1f, 0.58f, 0.12f, 1f);
            SetLayerBadge(layerButtonBarrierLabels[index], layerButtonBarrierBackgrounds[index],
                barrierSeverity > 0, barrierText, barrierColor);
            SetLayerBadge(layerButtonThreatLabels[index], layerButtonThreatBackgrounds[index],
                hasThreat || hasNoCirculatoryUnits,
                hasNoCirculatoryUnits ? "NO UNIT" : activeThreatKeys[index].Count > 1 ? "EVT+" : "EVT",
                hasNoCirculatoryUnits ? new Color(1f, 0.58f, 0.12f, 1f) : new Color(1f, 0.26f, 0.2f, 1f));

            if (layerButtonLabels != null && layerButtonLabels[index] != null)
                layerButtonLabels[index].color = isSelected ? LayerAccentColors[index] : LabelColor;
            if (layerButtonInfoBackgrounds != null && layerButtonInfoBackgrounds[index] != null)
                layerButtonInfoBackgrounds[index].color = isSelected ? LayerAccentColors[index] : InfoButtonColor;

            background.color = Color.white;
            outline.enabled = isSelected;
            if (isSelected)
            {
                outline.effectColor = LayerAccentColors[index];
                outline.effectDistance = new Vector2(5f, -5f);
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

        selectedLayer = layerNumber;
        RefreshCirculatoryBarrierIntegrityMessage();
        if (randomEventIconHistoryUI != null)
            randomEventIconHistoryUI.SetSelectedLayer(layerNumber);
        RefreshLayerButtonVisuals(Time.unscaledTime);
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
    private const float LayerRowHeight = 58f;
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
            ? availableWidth
            : Mathf.Clamp(availableWidth * 0.34f, 450f, 480f);
        float controlsRowHeight = LayerRowHeight;
        float controlsGapY = LayerRowGap;
        float snapshotScale;

        if (!controlsBelow)
        {
            float availableSideHeight = Mathf.Max(1f, consoleTopFromCanvasTop - controlsTop - margin);
            float availableRowsHeight = availableSideHeight - LayerToggleHeight - LayerToggleGap - controlsGapY * 3f;
            float rowHeight = Mathf.Min(56f, availableRowsHeight / 4f);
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

/// <summary>Expands or collapses the body-system buttons beneath the persistent Layers toggle.</summary>
public sealed class LayerSelectionDropdownController : MonoBehaviour
{
    private const float TransitionDuration = 0.22f;
    private const float CollapsedSlideDistance = 54f;

    private RectTransform rowsRect;
    private CanvasGroup rowsCanvasGroup;
    private TextMeshProUGUI toggleLabel;
    private Button toggleButton;
    private Vector2 transitionStartPosition;
    private Vector2 expandedPosition;
    private Vector2 transitionTargetPosition;
    private float transitionStartAlpha;
    private float transitionTargetAlpha;
    private float transitionElapsed;
    private bool isExpanded = true;
    private bool isTransitioning;

    /// <summary>Gets whether the system layer list is currently expanded.</summary>
    public bool IsExpanded => isExpanded;

    /// <summary>Raised when the system layer list is expanded or collapsed.</summary>
    public event Action<bool> ExpandedStateChanged;

    internal void Initialize(RectTransform layerRows, CanvasGroup rowsGroup, TextMeshProUGUI label, Button button)
    {
        rowsRect = layerRows;
        rowsCanvasGroup = rowsGroup;
        toggleLabel = label;
        toggleButton = button;


        expandedPosition = rowsRect != null ? rowsRect.anchoredPosition : Vector2.zero;
        if (toggleButton != null)
            toggleButton.onClick.AddListener(Toggle);
        UpdateToggleLabel();
    }

    internal void SetExpandedPosition(Vector2 position)
    {
        expandedPosition = position;
        if (rowsRect == null)
            return;

        transitionTargetPosition = isExpanded
            ? expandedPosition
            : expandedPosition + Vector2.up * CollapsedSlideDistance;
        if (!isTransitioning)
            rowsRect.anchoredPosition = transitionTargetPosition;
    }

    private void Toggle()
    {
        if (rowsRect == null || rowsCanvasGroup == null)
            return;

        isExpanded = !isExpanded;
        ExpandedStateChanged?.Invoke(isExpanded);
        transitionStartPosition = rowsRect.anchoredPosition;
        transitionStartAlpha = rowsCanvasGroup.alpha;
        transitionTargetPosition = isExpanded ? expandedPosition : expandedPosition + Vector2.up * CollapsedSlideDistance;
        transitionTargetAlpha = isExpanded ? 1f : 0f;
        transitionElapsed = 0f;
        isTransitioning = true;
        rowsCanvasGroup.interactable = false;
        rowsCanvasGroup.blocksRaycasts = false;


        UpdateToggleLabel();
    }

    private void Update()
    {
        if (!isTransitioning || rowsRect == null || rowsCanvasGroup == null)
            return;

        transitionElapsed += Time.unscaledDeltaTime;
        float progress = TransitionDuration > 0f ? Mathf.Clamp01(transitionElapsed / TransitionDuration) : 1f;
        float easedProgress = Mathf.SmoothStep(0f, 1f, progress);
        rowsRect.anchoredPosition = Vector2.Lerp(transitionStartPosition, transitionTargetPosition, easedProgress);
        rowsCanvasGroup.alpha = Mathf.Lerp(transitionStartAlpha, transitionTargetAlpha, easedProgress);
        if (progress < 1f)
            return;

        isTransitioning = false;
        rowsCanvasGroup.interactable = isExpanded;
        rowsCanvasGroup.blocksRaycasts = isExpanded;
    }

    private void UpdateToggleLabel()
    {
        if (toggleLabel != null)
            toggleLabel.text = isExpanded ? "Layers  −" : "Layers  +";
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
