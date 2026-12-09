using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Displays ten batch slots and the command controls for the selected lymphatic batch.</summary>
[DisallowMultipleComponent]
public sealed class LymphaticBatchConsoleUI : MonoBehaviour
{
    private const string PanelName = "UnitBatchConsolePanel";
    private const string NeutrophilVariantPanelName = "NeutrophilVariantSelectionPanel";
    private const int MaximumSlots = 10;
    private const int NeutrophilVariantCount = 3;
    private const string TCellUnitName = "T Cell";
    private const string BCellUnitName = "B Cell";
    private const string MacrophageUnitName = "Macrophage";
    private const string NeutrophilUnitName = "Neutrophil";
    private const string EosinophilVariantName = "EOSINOPHIL";
    private const string BasophilVariantName = "BASOPHIL";
    private const string EosinophilDisplayName = "Eosinophil";
    private const string BasophilDisplayName = "Basophil";
    private const float IconSize = 144f;
    private const float NeutrophilVariantLongPressDuration = 0.5f;
    private const int NoActivePointerId = int.MinValue;
    private const float FollowZoom = 18f;
    private const float MinimumProgressEstimateSeconds = 0.05f;
    private const string FontResourcePath = "BankGothicMediumSDF";

    private const string FollowCommandIconResourcePath = "UI/Follow command icon White";
    private const string AbortCommandIconResourcePath = "UI/Abort target icon Yellow";
    private const string DestroyCommandIconResourcePath = "UI/Destroy batches icon";
    private const string BCellIconResourcePath = "UI/B cell headshot icon";
    private const string TCellIconResourcePath = "UI/Killet t cell headshot icon";
    private const string MacrophageIconResourcePath = "UI/Macrophage Headshot icon";
    private const string NeutrophilIconResourcePath = "UI/WBC HEADSHOT ICON";
    private const float BatchPanelWidth = 1580f;
    private const float BatchPanelHeight = 300f;
    private const float BatchPanelLeft = 104f;
    private const float BatchPanelBottom = 64f;
    private const float SlotHorizontalSpacing = 152f;
    private const float RoundedSlotTextureSize = 128f;
    private const float RoundedSlotCornerRadius = 22f;
    private const float RoundedSlotBorderThickness = 4f;
    private const float CommandButtonSize = 64f;
    private const float CommandButtonBottom = 160f;
    private static readonly Color DisabledActionButtonColor = new Color(0.045f, 0.05f, 0.055f, 1f);
    private static readonly Color DisabledActionIconColor = new Color(0.36f, 0.39f, 0.42f, 0.72f);
    private static readonly Color FollowActionIconColor = Color.white;
    private static readonly Color AbortActionIconColor = new Color(1f, 0.82f, 0.12f, 1f);
    private static readonly Color DestroyActionIconColor = new Color(1f, 0.18f, 0.16f, 1f);
    private static Sprite solidColorSprite;
    private static Sprite roundedSlotSprite;
    private static Sprite followCommandIconSprite;
    private static Sprite abortCommandIconSprite;
    private static Sprite destroyCommandIconSprite;
    private static Sprite bCellIconSprite;
    private static Sprite tCellIconSprite;
    private static Sprite macrophageIconSprite;
    private static Sprite neutrophilIconSprite;
    private static readonly Dictionary<string, Sprite> IconSprites = new Dictionary<string, Sprite>();

    private static readonly Color PanelColor = new Color(0.012f, 0.035f, 0.047f, 0.96f);
    private static readonly Color AccentColor = new Color(0.12f, 0.84f, 0.91f, 1f);
    private static readonly Color MainTextColor = new Color(0.9f, 0.96f, 0.97f, 1f);
    private static readonly Color MutedTextColor = new Color(0.55f, 0.74f, 0.78f, 1f);
    private static readonly Color SelectedOutlineColor = new Color(0.72f, 0.79f, 0.83f, 0.95f);

    private static readonly Color ActiveSlotColor = new Color(0.035f, 0.095f, 0.12f, 1f);
    private static readonly Color SelectedSlotColor = new Color(0.06f, 0.32f, 0.36f, 1f);
    private static readonly Color FollowingSlotColor = new Color(0.08f, 0.3f, 0.15f, 1f);
    private static readonly Color FollowingIndicatorColor = new Color(0.3f, 0.95f, 0.42f, 1f);
    private static readonly Color ReadyColor = new Color(0.25f, 0.9f, 0.4f, 1f);
    private static readonly Color ClearedReadySlotColor = new Color(0.08f, 0.38f, 0.2f, 1f);
    private static readonly Color BusyUnitIconColor = new Color(0.48f, 0.52f, 0.55f, 0.78f);
    private static readonly Color BusyLabelColor = new Color(0.1f, 0.9f, 1f, 1f);
    private static readonly Color MobilizingColor = new Color(0.25f, 0.65f, 1f, 1f);
    private static readonly Color WorkingColor = new Color(1f, 0.32f, 0.28f, 1f);
    private static readonly Color VariantOverlayColor = new Color(0.005f, 0.014f, 0.022f, 0.86f);
    private static readonly Color NeutrophilIconColor = new Color(0.38f, 0.95f, 1f, 1f);
    private static readonly Color EosinophilIconColor = new Color(1f, 0.34f, 0.18f, 1f);
    private static readonly Color BasophilIconColor = new Color(0.53f, 0.42f, 1f, 1f);
    private static readonly Color EosinophilModelTint = new Color(1f, 0.28f, 0.14f, 1f);
    private static readonly Color BasophilModelTint = new Color(0.48f, 0.32f, 1f, 1f);

    private sealed class NeutrophilVariantOption
    {
        public readonly string Name;
        public readonly string IconLetter;
        public readonly Color IconColor;

        public NeutrophilVariantOption(string name, string iconLetter, Color iconColor)
        {
            Name = name;
            IconLetter = iconLetter;
            IconColor = iconColor;
        }
    }

    private static readonly NeutrophilVariantOption[] NeutrophilVariantOptions =
    {
        new NeutrophilVariantOption("NEUTROPHIL", "N", NeutrophilIconColor),
        new NeutrophilVariantOption("EOSINOPHIL", "E", EosinophilIconColor),
        new NeutrophilVariantOption("BASOPHIL", "B", BasophilIconColor)
    };

    private sealed class BatchSlot
    {
        public Button Button;
        public Image Background;
        public Outline SelectionOutline;
        public Image Icon;
        public TextMeshProUGUI BusyLabel;
        public bool ClearedReady;
        public TextMeshProUGUI NameLabel;
        public TextMeshProUGUI StatusLabel;
        public TextMeshProUGUI TravelTimeLabel;
        public Image TravelTimeProgressFill;
        public RectTransform TravelTimeProgressFillRect;
        public RectTransform TravelTimeProgressRoot;
        public float TravelTimeProgressWidth;
        public float InitialTravelTimeEstimate;
        public float RemainingTravelTimeEstimate;
        public LymphaticBatchGroup TrackedBatch;
        public bool WasMobilizing;
        public bool IsLongPressPending;
        public bool SuppressNextClick;
        public int LongPressPointerId = NoActivePointerId;
        public float LongPressStartTime;
    }

    private readonly BatchSlot[] slots = new BatchSlot[MaximumSlots];
    private Canvas hudCanvas;
    private LymphaticBatchSpawner batchSpawner;
    private InfectionSpawner infectionSpawner;
    private CameraScript cameraScript;
    private RectTransform panelRect;
    private CanvasGroup panelCanvasGroup;
    private GameObject neutrophilVariantPanelRoot;
    private readonly Image[] neutrophilVariantRowBackgrounds = new Image[NeutrophilVariantCount];
    private int selectedNeutrophilVariantIndex = -1;
    private string selectedNeutrophilVariantName;
    private TextMeshProUGUI selectionHintLabel;
    private Button followButton;
    private Button abortButton;
    private Button destroyButton;
    private Image followButtonBackground;
    private Image abortButtonBackground;
    private Image destroyButtonBackground;
    private Image followButtonIcon;
    private Image abortButtonIcon;
    private Image destroyButtonIcon;
    private TextMeshProUGUI followButtonLabel;
    private int selectedBatchId = -1;
    private bool awaitingTargetSelection;
    private bool isFollowingBatch;
    private int followedBatchId = -1;
    private bool layerAvailable;

    /// <summary>Gets whether a selected ready batch is awaiting an infection target click.</summary>
    public bool IsAwaitingTargetSelection => awaitingTargetSelection;

    private void Start()
    {
        if (hudCanvas == null)
        {
            hudCanvas = GetComponent<Canvas>();
            if (hudCanvas == null)
                hudCanvas = GetComponentInParent<Canvas>();
        }

        if (batchSpawner == null)
            batchSpawner = FindFirstObjectByType<LymphaticBatchSpawner>();
        if (infectionSpawner == null)
            infectionSpawner = FindFirstObjectByType<InfectionSpawner>();
        if (cameraScript == null)
            cameraScript = FindFirstObjectByType<CameraScript>();

        if (panelRect == null && hudCanvas != null)
            BuildPanel(hudCanvas.transform);
        SubscribeToInfections();
    }

    private void Update()
    {
        if (batchSpawner == null)
            batchSpawner = FindFirstObjectByType<LymphaticBatchSpawner>();
        if (infectionSpawner == null)
            infectionSpawner = FindFirstObjectByType<InfectionSpawner>();
        if (cameraScript == null)
            cameraScript = FindFirstObjectByType<CameraScript>();
        SubscribeToInfections();
        ProcessLongPresses();
        RefreshSlots();
    }

    private void OnDisable()
    {
        ResetSlotPressStates(true);
        if (infectionSpawner != null)
        {
            infectionSpawner.OnInfectionTargetClicked -= HandleInfectionTargetClicked;
            infectionSpawner.OnDeploymentTargetSelectionCancelled -= HandleDeploymentTargetSelectionCancelled;
        }
        if (isFollowingBatch && cameraScript != null)
            cameraScript.ClearFollowTarget();
        isFollowingBatch = false;
        followedBatchId = -1;
        if (infectionSpawner != null)
            infectionSpawner.SetBatchDeploymentTargetSelectionPrompt(false);
    }

    /// <summary>Initializes the panel with the active HUD canvas and lymphatic batch manager.</summary>
    public void Initialize(Canvas canvas, LymphaticBatchSpawner spawner)
    {
        hudCanvas = canvas;
        batchSpawner = spawner;
        if (hudCanvas != null && panelRect == null)
            BuildPanel(hudCanvas.transform);
        if (infectionSpawner == null)
            infectionSpawner = FindFirstObjectByType<InfectionSpawner>();
        if (cameraScript == null)
            cameraScript = FindFirstObjectByType<CameraScript>();
        SubscribeToInfections();
    }

    private void BuildPanel(Transform parent)
    {
        Transform existing = parent.Find(PanelName);
        if (existing != null)
            Destroy(existing.gameObject);

        GameObject panelObject = new GameObject(PanelName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(CanvasGroup));
        panelObject.transform.SetParent(parent, false);
        panelRect = panelObject.GetComponent<RectTransform>();
        SetRect(panelRect, Vector2.zero, Vector2.zero, Vector2.zero,
            new Vector2(BatchPanelLeft, BatchPanelBottom), new Vector2(BatchPanelWidth, BatchPanelHeight));
        Image panelImage = panelObject.GetComponent<Image>();
        panelImage.color = new Color(1f, 1f, 1f, 0f);
        panelImage.raycastTarget = false;
        panelCanvasGroup = panelObject.GetComponent<CanvasGroup>();
        panelCanvasGroup.alpha = 0f;
        panelCanvasGroup.interactable = false;
        panelCanvasGroup.blocksRaycasts = false;
        panelObject.transform.SetAsLastSibling();

        for (int index = 0; index < MaximumSlots; index++)
            slots[index] = CreateSlot(index);

        followButton = CreateActionButton("Follow", FollowCommandIconResourcePath, panelRect, 12f, out followButtonLabel);
        followButtonBackground = followButton.GetComponent<Image>();
        followButtonIcon = followButton.transform.Find("Icon")?.GetComponent<Image>();
        followButton.onClick.AddListener(ToggleFollow);
        followButton.onClick.AddListener(() => GameplaySfxManager.Instance?.PlayCommandClick());
        AttachHoverTooltip(followButton, "Follow");
        abortButton = CreateActionButton("Abort Target", AbortCommandIconResourcePath, panelRect, 90f, out _);
        abortButtonBackground = abortButton.GetComponent<Image>();
        abortButtonIcon = abortButton.transform.Find("Icon")?.GetComponent<Image>();
        abortButton.onClick.AddListener(AbortSelectedBatch);
        abortButton.onClick.AddListener(() => GameplaySfxManager.Instance?.PlayCommandClick());
        AttachHoverTooltip(abortButton, "Abort Target");
        destroyButton = CreateActionButton("Destroy Batch", DestroyCommandIconResourcePath, panelRect, 168f, out _);
        destroyButtonBackground = destroyButton.GetComponent<Image>();
        destroyButtonIcon = destroyButton.transform.Find("Icon")?.GetComponent<Image>();
        destroyButton.onClick.AddListener(DestroySelectedBatch);
        destroyButton.onClick.AddListener(() => GameplaySfxManager.Instance?.PlayCommandClick());
        AttachHoverTooltip(destroyButton, "Destroy Batch");
        BuildNeutrophilVariantPanel(parent);
    }

    private void BuildNeutrophilVariantPanel(Transform parent)
    {
        Transform existing = parent.Find(NeutrophilVariantPanelName);
        if (existing != null)
            Destroy(existing.gameObject);

        neutrophilVariantPanelRoot = new GameObject(NeutrophilVariantPanelName,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        neutrophilVariantPanelRoot.transform.SetParent(parent, false);
        RectTransform overlayRect = neutrophilVariantPanelRoot.GetComponent<RectTransform>();
        SetRect(overlayRect, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        Image overlayImage = neutrophilVariantPanelRoot.GetComponent<Image>();
        overlayImage.sprite = GetSolidColorSprite();
        overlayImage.color = VariantOverlayColor;
        overlayImage.raycastTarget = true;
        neutrophilVariantPanelRoot.transform.SetAsLastSibling();

        GameObject dialogObject = new GameObject("VariantDialog",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        dialogObject.transform.SetParent(neutrophilVariantPanelRoot.transform, false);
        RectTransform dialogRect = dialogObject.GetComponent<RectTransform>();
        SetRect(dialogRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(610f, 410f));
        Image dialogImage = dialogObject.GetComponent<Image>();
        dialogImage.sprite = GetSolidColorSprite();
        dialogImage.color = PanelColor;
        dialogImage.raycastTarget = true;

        CreateAccentBar("TopAccent", dialogRect, new Vector2(0f, 1f), new Vector2(1f, 1f),
            new Vector2(0.5f, 1f), Vector2.zero, new Vector2(0f, 4f), AccentColor);
        CreateText("VariantPanelTitle", dialogRect, "SELECT NEUTROPHIL VARIANT", 20f, MainTextColor,
            TextAlignmentOptions.MidlineLeft, new Vector2(0f, 1f), new Vector2(1f, 1f),
            new Vector2(0f, 1f), new Vector2(24f, -20f), new Vector2(-142f, 32f));
        CreateVariantBackButton(dialogRect);
        CreateAccentBar("HeaderDivider", dialogRect, new Vector2(0f, 1f), new Vector2(1f, 1f),
            new Vector2(0.5f, 1f), new Vector2(0f, -62f), new Vector2(-48f, 1f),
            new Color(AccentColor.r, AccentColor.g, AccentColor.b, 0.42f));

        for (int index = 0; index < NeutrophilVariantCount; index++)
            CreateNeutrophilVariantRow(dialogRect, index);

        CreateText("VariantPanelFooter", dialogRect, "INNATE CELL VARIANT SELECTION", 9f, MutedTextColor,
            TextAlignmentOptions.MidlineLeft, new Vector2(0f, 0f), new Vector2(1f, 0f),
            new Vector2(0f, 0f), new Vector2(24f, 12f), new Vector2(-48f, 20f));
        neutrophilVariantPanelRoot.SetActive(false);
    }

    private void CreateVariantBackButton(RectTransform parent)
    {
        GameObject buttonObject = new GameObject("BackButton",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        SetRect(buttonRect, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f),
            new Vector2(-22f, -18f), new Vector2(96f, 34f));
        Image background = buttonObject.GetComponent<Image>();
        background.sprite = GetSolidColorSprite();
        background.color = ActiveSlotColor;
        background.raycastTarget = true;
        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = background;
        button.transition = Selectable.Transition.ColorTint;
        button.colors = CreateButtonColors(ActiveSlotColor, SelectedSlotColor);
        button.onClick.AddListener(CloseNeutrophilVariantPanel);
        CreateText("BackLabel", buttonRect, "BACK", 11f, AccentColor, TextAlignmentOptions.Center,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
    }

    private void CreateNeutrophilVariantRow(RectTransform parent, int index)
    {
        NeutrophilVariantOption option = NeutrophilVariantOptions[index];
        GameObject rowObject = new GameObject("VariantRow_" + option.Name,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        rowObject.transform.SetParent(parent, false);
        RectTransform rowRect = rowObject.GetComponent<RectTransform>();
        SetRect(rowRect, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 1f),
            new Vector2(24f, -84f - index * 92f), new Vector2(-48f, 78f));
        Image rowBackground = rowObject.GetComponent<Image>();
        rowBackground.sprite = GetSolidColorSprite();
        rowBackground.color = ActiveSlotColor;
        rowBackground.raycastTarget = true;
        Button rowButton = rowObject.GetComponent<Button>();
        rowButton.targetGraphic = rowBackground;
        rowButton.transition = Selectable.Transition.ColorTint;
        rowButton.colors = CreateButtonColors(ActiveSlotColor, SelectedSlotColor);
        int rowIndex = index;
        rowButton.onClick.AddListener(() => DeployNeutrophilVariant(rowIndex));
        neutrophilVariantRowBackgrounds[index] = rowBackground;

        GameObject iconObject = new GameObject("VariantIcon_" + option.Name,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        iconObject.transform.SetParent(rowRect, false);
        RectTransform iconRect = iconObject.GetComponent<RectTransform>();
        SetRect(iconRect, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
            new Vector2(14f, 0f), new Vector2(54f, 54f));
        Image iconImage = iconObject.GetComponent<Image>();
        iconImage.sprite = GetSolidColorSprite();
        iconImage.color = option.IconColor;
        iconImage.raycastTarget = false;
        CreateText("VariantIconLetter", iconRect, option.IconLetter, 28f, MainTextColor,
            TextAlignmentOptions.Center, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
            Vector2.zero, Vector2.zero);

        CreateText("VariantName", rowRect, option.Name, 17f, MainTextColor,
            TextAlignmentOptions.MidlineLeft, new Vector2(0f, 0.5f), new Vector2(1f, 0.5f),
            new Vector2(0f, 0.5f), new Vector2(84f, 7f), new Vector2(-110f, 28f));
        CreateText("VariantType", rowRect, "INNATE CELL", 9f, MutedTextColor,
            TextAlignmentOptions.MidlineLeft, new Vector2(0f, 0.5f), new Vector2(1f, 0.5f),
            new Vector2(0f, 0.5f), new Vector2(84f, -15f), new Vector2(-110f, 18f));
        CreateAccentBar("VariantAccent_" + option.Name, rowRect, new Vector2(0f, 0f), new Vector2(0f, 1f),
            new Vector2(0f, 0.5f), Vector2.zero, new Vector2(4f, 0f), option.IconColor);
    }

    private void ShowNeutrophilVariantPanel()
    {
        if (neutrophilVariantPanelRoot == null)
            return;

        selectedNeutrophilVariantIndex = -1;
        selectedNeutrophilVariantName = null;
        RefreshNeutrophilVariantSelection();
        panelCanvasGroup.interactable = false;
        panelCanvasGroup.blocksRaycasts = false;
        neutrophilVariantPanelRoot.SetActive(true);
        neutrophilVariantPanelRoot.transform.SetAsLastSibling();
    }

    private void CloseNeutrophilVariantPanel()
    {
        ResetSlotPressStates(true);
        if (neutrophilVariantPanelRoot != null)
            neutrophilVariantPanelRoot.SetActive(false);

        selectedNeutrophilVariantIndex = -1;
        selectedBatchId = -1;
        selectedNeutrophilVariantName = null;
        awaitingTargetSelection = false;
        if (panelCanvasGroup != null)
        {
            panelCanvasGroup.interactable = layerAvailable;
            panelCanvasGroup.blocksRaycasts = layerAvailable;
        }
        RefreshSlots();
    }

    private void SelectNeutrophilVariantShell(int index)
    {
        if (index < 0 || index >= NeutrophilVariantOptions.Length)
            return;

        selectedNeutrophilVariantIndex = index;
        RefreshNeutrophilVariantSelection();
    }

    private void DeployNeutrophilVariant(int index)
    {
        if (!layerAvailable || index < 0 || index >= NeutrophilVariantOptions.Length || selectedBatchId < 1)
            return;

        LymphaticBatchGroup batch = batchSpawner != null ? batchSpawner.GetBatch(selectedBatchId) : null;
        if (batch == null || batch.Status != LymphaticBatchGroup.BatchStatus.Ready ||
            !string.Equals(batch.UnitType, "Neutrophil", StringComparison.OrdinalIgnoreCase))
            return;

        NeutrophilVariantOption option = NeutrophilVariantOptions[index];
        ResetSlotPressStates(true);
        selectedNeutrophilVariantIndex = index;
        selectedNeutrophilVariantName = option.Name;
        neutrophilVariantPanelRoot.SetActive(false);
        panelCanvasGroup.interactable = layerAvailable;
        panelCanvasGroup.blocksRaycasts = layerAvailable;
        awaitingTargetSelection = true;
        if (selectionHintLabel != null)
            selectionHintLabel.text = option.Name + " selected — choose an infection to deploy.";
        RefreshSlots();
    }

    private void ProcessLongPresses()
    {
        if (!layerAvailable)
        {
            ResetSlotPressStates(false);
            return;
        }

        for (int index = 0; index < slots.Length; index++)
        {
            BatchSlot slot = slots[index];
            if (slot == null || !slot.IsLongPressPending)
                continue;

            if (Time.unscaledTime - slot.LongPressStartTime < NeutrophilVariantLongPressDuration)
                continue;

            slot.IsLongPressPending = false;
            if (OpenNeutrophilVariantPanelForBatch(index + 1))
            {
                slot.SuppressNextClick = true;
                ResetOtherPendingLongPresses(index);
                break;
            }
        }
    }

    private void ResetOtherPendingLongPresses(int activeSlotIndex)
    {
        for (int index = 0; index < slots.Length; index++)
        {
            if (index != activeSlotIndex && slots[index] != null)
                CancelLongPress(slots[index]);
        }
    }

    private void HandleBatchSlotPointerDown(int slotIndex, BaseEventData eventData)
    {
        PointerEventData pointerEvent = eventData as PointerEventData;
        if (!layerAvailable || pointerEvent == null || pointerEvent.button != PointerEventData.InputButton.Left ||
            !CanChooseNeutrophilVariant(slotIndex + 1))
            return;

        BatchSlot slot = slots[slotIndex];
        slot.SuppressNextClick = false;
        slot.LongPressPointerId = pointerEvent.pointerId;
        slot.LongPressStartTime = Time.unscaledTime;
        slot.IsLongPressPending = true;
    }

    private void HandleBatchSlotPointerUp(int slotIndex, BaseEventData eventData)
    {
        PointerEventData pointerEvent = eventData as PointerEventData;
        BatchSlot slot = slots[slotIndex];
        if (pointerEvent == null || slot.LongPressPointerId != pointerEvent.pointerId)
            return;

        CancelLongPress(slot);
    }

    private void HandleBatchSlotPointerExit(int slotIndex, BaseEventData eventData)
    {
        PointerEventData pointerEvent = eventData as PointerEventData;
        BatchSlot slot = slots[slotIndex];
        if (pointerEvent != null && slot.LongPressPointerId == pointerEvent.pointerId)
            CancelLongPress(slot);
    }

    private void HandleBatchSlotBeginDrag(int slotIndex, BaseEventData eventData)
    {
        PointerEventData pointerEvent = eventData as PointerEventData;
        BatchSlot slot = slots[slotIndex];
        if (pointerEvent != null && slot.LongPressPointerId == pointerEvent.pointerId)
            CancelLongPress(slot);
    }

    private void HandleBatchSlotPointerClick(int slotIndex, BaseEventData eventData)
    {
        PointerEventData pointerEvent = eventData as PointerEventData;
        if (pointerEvent == null || pointerEvent.button != PointerEventData.InputButton.Right)
            return;

        OpenNeutrophilVariantPanelForBatch(slotIndex + 1);
    }

    private bool OpenNeutrophilVariantPanelForBatch(int batchId)
    {
        if (!CanChooseNeutrophilVariant(batchId))
            return false;

        selectedBatchId = batchId;
        awaitingTargetSelection = false;
        selectedNeutrophilVariantName = null;
        ShowNeutrophilVariantPanel();
        RefreshSlots();
        return true;
    }

    private bool CanChooseNeutrophilVariant(int batchId)
    {
        LymphaticBatchGroup batch = batchSpawner != null ? batchSpawner.GetBatch(batchId) : null;
        return layerAvailable && batch != null && batch.Status == LymphaticBatchGroup.BatchStatus.Ready &&
            string.Equals(batch.UnitType, "Neutrophil", StringComparison.OrdinalIgnoreCase);
    }

    private static void AddPointerEvent(EventTrigger trigger, EventTriggerType eventType,
        UnityEngine.Events.UnityAction<BaseEventData> callback)
    {
        EventTrigger.Entry entry = new EventTrigger.Entry { eventID = eventType };
        entry.callback.AddListener(callback);
        trigger.triggers.Add(entry);
    }

    private static void CancelLongPress(BatchSlot slot)
    {
        slot.IsLongPressPending = false;
        slot.LongPressPointerId = NoActivePointerId;
    }

    private void ResetSlotPressStates(bool clearSuppressedClicks)
    {
        for (int index = 0; index < slots.Length; index++)
        {
            BatchSlot slot = slots[index];
            if (slot == null)
                continue;

            CancelLongPress(slot);
            if (clearSuppressedClicks)
                slot.SuppressNextClick = false;
        }
    }

    private void RefreshNeutrophilVariantSelection()
    {
        for (int index = 0; index < neutrophilVariantRowBackgrounds.Length; index++)
        {
            Image rowBackground = neutrophilVariantRowBackgrounds[index];
            if (rowBackground != null)
                rowBackground.color = index == selectedNeutrophilVariantIndex ? SelectedSlotColor : ActiveSlotColor;
        }
    }

    private static Sprite GetSolidColorSprite()
    {
        if (solidColorSprite == null)
            solidColorSprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f));
        return solidColorSprite;
    }

    private Color GetBatchIconColor(int batchId, LymphaticBatchGroup batch)
    {
        if (batch == null || !string.Equals(batch.UnitType, NeutrophilUnitName, StringComparison.OrdinalIgnoreCase))
            return Color.white;

        string variant = batchId == selectedBatchId && !string.IsNullOrWhiteSpace(selectedNeutrophilVariantName)
            ? selectedNeutrophilVariantName
            : batch.InnateCellVariant;
        if (string.Equals(variant, EosinophilVariantName, StringComparison.OrdinalIgnoreCase))
            return EosinophilModelTint;
        if (string.Equals(variant, BasophilVariantName, StringComparison.OrdinalIgnoreCase))
            return BasophilModelTint;
        return Color.white;
    }

    private string GetBatchDisplayName(int batchId, LymphaticBatchGroup batch)
    {
        if (batch == null || !string.Equals(batch.UnitType, NeutrophilUnitName, StringComparison.OrdinalIgnoreCase))
            return batch != null ? batch.DisplayName : string.Empty;

        string variant = batchId == selectedBatchId && !string.IsNullOrWhiteSpace(selectedNeutrophilVariantName)
            ? selectedNeutrophilVariantName
            : batch.InnateCellVariant;
        if (string.Equals(variant, EosinophilVariantName, StringComparison.OrdinalIgnoreCase))
            return EosinophilDisplayName;
        if (string.Equals(variant, BasophilVariantName, StringComparison.OrdinalIgnoreCase))
            return BasophilDisplayName;
        if (string.Equals(variant, NeutrophilUnitName, StringComparison.OrdinalIgnoreCase))
            return NeutrophilUnitName;

        return batch.DisplayName;
    }

    private static Sprite LoadIconSprite(string resourcePath)
    {
        if (IconSprites.TryGetValue(resourcePath, out Sprite cachedSprite) && cachedSprite != null)
            return cachedSprite;

        Sprite sprite = Resources.Load<Sprite>(resourcePath);
        if (sprite == null)
        {
            Texture2D texture = Resources.Load<Texture2D>(resourcePath);
            if (texture != null)
                sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
        }

        if (sprite != null)
            IconSprites[resourcePath] = sprite;
        return sprite;
    }

    private static Sprite GetRoundedSlotSprite()
    {
        if (roundedSlotSprite != null)
            return roundedSlotSprite;

        int textureSize = Mathf.RoundToInt(RoundedSlotTextureSize);
        Texture2D texture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false)
        {
            name = "RuntimeRoundedBatchSlotTexture",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp,
            hideFlags = HideFlags.HideAndDontSave
        };
        Color32[] pixels = new Color32[textureSize * textureSize];
        Color32 fillColor = new Color32(12, 14, 18, 255);
        Color32 borderColor = new Color32(84, 98, 108, 255);
        float halfSize = textureSize * 0.5f;
        float innerHalfSize = halfSize - RoundedSlotCornerRadius;

        for (int y = 0; y < textureSize; y++)
        {
            for (int x = 0; x < textureSize; x++)
            {
                float qx = Mathf.Abs(x + 0.5f - halfSize) - innerHalfSize;
                float qy = Mathf.Abs(y + 0.5f - halfSize) - innerHalfSize;
                float outsideX = Mathf.Max(qx, 0f);
                float outsideY = Mathf.Max(qy, 0f);
                float distance = Mathf.Sqrt(outsideX * outsideX + outsideY * outsideY) +
                    Mathf.Min(Mathf.Max(qx, qy), 0f) - RoundedSlotCornerRadius;
                Color32 pixelColor;
                if (distance <= -RoundedSlotBorderThickness)
                    pixelColor = fillColor;
                else if (distance <= 0f)
                    pixelColor = borderColor;
                else
                {
                    byte alpha = (byte)Mathf.RoundToInt(Mathf.Clamp01(0.5f - distance) * 255f);
                    pixelColor = new Color32(borderColor.r, borderColor.g, borderColor.b, alpha);
                }

                pixels[y * textureSize + x] = pixelColor;
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply(false, false);
        roundedSlotSprite = Sprite.Create(texture, new Rect(0f, 0f, textureSize, textureSize),
            new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect,
            new Vector4(RoundedSlotCornerRadius, RoundedSlotCornerRadius,
                RoundedSlotCornerRadius, RoundedSlotCornerRadius));
        roundedSlotSprite.name = "RuntimeRoundedBatchSlot";
        roundedSlotSprite.hideFlags = HideFlags.HideAndDontSave;
        return roundedSlotSprite;
    }

    private static Sprite GetUnitIcon(string unitType)
    {
        if (string.IsNullOrWhiteSpace(unitType))
            return null;

        switch (unitType.Trim().ToUpperInvariant())
        {
            case "B CELL":
                if (bCellIconSprite == null)
                    bCellIconSprite = Resources.Load<Sprite>(BCellIconResourcePath);
                return bCellIconSprite;
            case "T CELL":
            case "KILLER T CELL":
                if (tCellIconSprite == null)
                    tCellIconSprite = Resources.Load<Sprite>(TCellIconResourcePath);
                return tCellIconSprite;
            case "MACROPHAGE":
                if (macrophageIconSprite == null)
                    macrophageIconSprite = Resources.Load<Sprite>(MacrophageIconResourcePath);
                return macrophageIconSprite;
            case "NEUTROPHIL":
                if (neutrophilIconSprite == null)
                    neutrophilIconSprite = Resources.Load<Sprite>(NeutrophilIconResourcePath);
                return neutrophilIconSprite;
            default:
                return null;
        }
    }

    private BatchSlot CreateSlot(int index)
    {
        float slotLeft = index * SlotHorizontalSpacing;
        GameObject iconObject = new GameObject("BatchIcon_" + (index + 1), typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        iconObject.transform.SetParent(panelRect, false);
        RectTransform iconRect = iconObject.GetComponent<RectTransform>();
        SetRect(iconRect, Vector2.zero, Vector2.zero, Vector2.zero,
            new Vector2(slotLeft, 0f), new Vector2(IconSize, IconSize));
        Image background = iconObject.GetComponent<Image>();
        background.sprite = GetRoundedSlotSprite();
        background.type = Image.Type.Sliced;
        background.color = Color.white;
        background.preserveAspect = false;
        background.raycastTarget = true;
        Outline selectionOutline = iconObject.AddComponent<Outline>();
        selectionOutline.effectColor = SelectedOutlineColor;
        selectionOutline.effectDistance = new Vector2(2f, -2f);
        selectionOutline.useGraphicAlpha = true;
        selectionOutline.enabled = false;
        GameObject unitIconObject = new GameObject("UnitIcon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        unitIconObject.transform.SetParent(iconObject.transform, false);
        RectTransform unitIconRect = unitIconObject.GetComponent<RectTransform>();
        SetRect(unitIconRect, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero,
            new Vector2(-IconSize * 0.24f, -IconSize * 0.24f));
        Image unitIcon = unitIconObject.GetComponent<Image>();
        unitIcon.preserveAspect = true;
        unitIcon.raycastTarget = false;
        unitIcon.enabled = false;
        TextMeshProUGUI busyLabel = CreateText("BusyLabel_" + (index + 1), iconObject.transform, "BUSY", 20f,
            BusyLabelColor, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(112f, 34f));
        busyLabel.fontStyle = FontStyles.Bold;
        busyLabel.gameObject.SetActive(false);

        GameObject progressRootObject = new GameObject("ArrivalProgressBar",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        progressRootObject.transform.SetParent(iconObject.transform, false);
        RectTransform progressRootRect = progressRootObject.GetComponent<RectTransform>();
        SetRect(progressRootRect, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(0.5f, 0f), new Vector2(0f, 12f), new Vector2(IconSize - 28f, 9f));
        Image progressBackground = progressRootObject.GetComponent<Image>();
        progressBackground.sprite = GetSolidColorSprite();
        progressBackground.color = new Color(0.015f, 0.045f, 0.025f, 0.98f);
        progressBackground.raycastTarget = false;

        GameObject progressFillObject = new GameObject("Fill",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        progressFillObject.transform.SetParent(progressRootObject.transform, false);
        RectTransform progressFillRect = progressFillObject.GetComponent<RectTransform>();
        SetRect(progressFillRect, new Vector2(0f, 0f), new Vector2(0f, 1f),
            new Vector2(0f, 0.5f), Vector2.zero, new Vector2(0f, 9f));
        Image progressFill = progressFillObject.GetComponent<Image>();
        progressFill.sprite = GetSolidColorSprite();
        progressFill.color = new Color(0.22f, 0.95f, 0.36f, 1f);
        progressFill.type = Image.Type.Simple;
        progressFill.raycastTarget = false;
        progressRootRect.gameObject.SetActive(false);

        Button button = iconObject.GetComponent<Button>();
        button.targetGraphic = background;
        button.transition = Selectable.Transition.None;
        button.colors = CreateButtonColors(Color.white, SelectedSlotColor);
        int slotIndex = index;
        button.onClick.AddListener(() => SelectSlot(slotIndex));
        EventTrigger pointerClickTrigger = iconObject.AddComponent<EventTrigger>();
        AddPointerEvent(pointerClickTrigger, EventTriggerType.PointerClick,
            eventData => HandleBatchSlotPointerClick(slotIndex, eventData));
        AddPointerEvent(pointerClickTrigger, EventTriggerType.PointerDown,
            eventData => HandleBatchSlotPointerDown(slotIndex, eventData));
        AddPointerEvent(pointerClickTrigger, EventTriggerType.PointerUp,
            eventData => HandleBatchSlotPointerUp(slotIndex, eventData));
        AddPointerEvent(pointerClickTrigger, EventTriggerType.PointerExit,
            eventData => HandleBatchSlotPointerExit(slotIndex, eventData));
        AddPointerEvent(pointerClickTrigger, EventTriggerType.BeginDrag,
            eventData => HandleBatchSlotBeginDrag(slotIndex, eventData));

        TextMeshProUGUI travelLabel = CreateText("TravelTime_" + (index + 1), panelRect, string.Empty, 9f, MobilizingColor,
            TextAlignmentOptions.Center, Vector2.zero, Vector2.zero, new Vector2(0.5f, 0f),
            new Vector2(slotLeft + IconSize * 0.5f, IconSize - 7f), new Vector2(92f, 18f));
        TextMeshProUGUI nameLabel = CreateText("BatchName_" + (index + 1), panelRect, string.Empty, 8f, MainTextColor,
            TextAlignmentOptions.Center, Vector2.zero, Vector2.zero, new Vector2(0.5f, 1f),
            new Vector2(slotLeft + IconSize * 0.5f, -7f), new Vector2(96f, 18f));
        TextMeshProUGUI statusLabel = CreateText("BatchStatus_" + (index + 1), panelRect, string.Empty, 8f, MutedTextColor,
            TextAlignmentOptions.Center, Vector2.zero, Vector2.zero, new Vector2(0.5f, 1f),
            new Vector2(slotLeft + IconSize * 0.5f, -23f), new Vector2(96f, 16f));

        return new BatchSlot
        {
            Button = button,
            Background = background,
            SelectionOutline = selectionOutline,
            Icon = unitIcon,
            BusyLabel = busyLabel,
            TravelTimeProgressFill = progressFill,
            TravelTimeProgressFillRect = progressFillRect,
            TravelTimeProgressRoot = progressRootRect,
            TravelTimeProgressWidth = IconSize - 28f,
            NameLabel = nameLabel,
            StatusLabel = statusLabel,
            TravelTimeLabel = travelLabel
        };
    }

    /// <summary>Shows the batch console only on the circulatory layer and clears selection when leaving it.</summary>
    public void SetLayerAvailable(bool isAvailable)
    {
        layerAvailable = isAvailable;
        if (panelCanvasGroup != null)
        {
            panelCanvasGroup.alpha = isAvailable ? 1f : 0f;
            panelCanvasGroup.interactable = isAvailable;
            panelCanvasGroup.blocksRaycasts = isAvailable;
        }

        if (isAvailable)
            return;

        ResetSlotPressStates(true);
        if (neutrophilVariantPanelRoot != null)
            neutrophilVariantPanelRoot.SetActive(false);
        selectedNeutrophilVariantIndex = -1;
        selectedNeutrophilVariantName = null;
        awaitingTargetSelection = false;
        selectedBatchId = -1;
        if (infectionSpawner != null)
            infectionSpawner.SetBatchDeploymentTargetSelectionPrompt(false);
        if (isFollowingBatch && cameraScript != null)
            cameraScript.ClearFollowTarget();
        isFollowingBatch = false;
        followedBatchId = -1;
    }

    private void SubscribeToInfections()
    {
        if (infectionSpawner == null)
            return;
        infectionSpawner.OnInfectionTargetClicked -= HandleInfectionTargetClicked;
        infectionSpawner.OnInfectionTargetClicked += HandleInfectionTargetClicked;
        infectionSpawner.OnDeploymentTargetSelectionCancelled -= HandleDeploymentTargetSelectionCancelled;
        infectionSpawner.OnDeploymentTargetSelectionCancelled += HandleDeploymentTargetSelectionCancelled;
    }

    private void RefreshSlots()
    {
        if (panelRect == null || batchSpawner == null)
            return;

        if (isFollowingBatch)
        {
            LymphaticBatchGroup followedBatch = batchSpawner.GetBatch(followedBatchId);
            if (followedBatch == null || followedBatch.Status != LymphaticBatchGroup.BatchStatus.Mobilizing)
            {
                if (cameraScript != null)
                    cameraScript.ClearFollowTarget();
                isFollowingBatch = false;
                followedBatchId = -1;
            }
        }

        for (int index = 0; index < MaximumSlots; index++)
        {
            int batchId = index + 1;
            BatchSlot slot = slots[index];
            LymphaticBatchGroup batch = batchSpawner.GetBatch(batchId);
            bool isOccupied = batch != null;
            bool isSelected = isOccupied && batchId == selectedBatchId;
            bool isFollowed = isOccupied && isFollowingBatch && batchId == followedBatchId;
            slot.Button.interactable = isOccupied;
            bool isBusy = isOccupied && batch.Status != LymphaticBatchGroup.BatchStatus.Ready;
            slot.Background.color = isOccupied && slot.ClearedReady && batch.Status == LymphaticBatchGroup.BatchStatus.Ready
                ? ClearedReadySlotColor
                : Color.white;
            slot.SelectionOutline.enabled = isSelected || isFollowed;
            slot.SelectionOutline.effectColor = isFollowed ? FollowingIndicatorColor : SelectedOutlineColor;
            slot.Icon.sprite = isOccupied ? GetUnitIcon(batch.UnitType) : null;
            slot.Icon.enabled = slot.Icon.sprite != null;
            slot.Icon.color = isBusy
                ? BusyUnitIconColor
                : isOccupied ? GetBatchIconColor(batchId, batch) : Color.white;
            if (slot.BusyLabel != null)
                slot.BusyLabel.gameObject.SetActive(isBusy && slot.Icon.enabled);
            bool isMobilizing = isOccupied && batch.Status == LymphaticBatchGroup.BatchStatus.Mobilizing;
            if (isMobilizing)
            {
                float remainingTravelTime = batchSpawner.EstimateTravelTime(batch);
                if (!slot.WasMobilizing || slot.TrackedBatch != batch)
                {
                    slot.TrackedBatch = batch;
                    slot.InitialTravelTimeEstimate = 0f;
                    slot.RemainingTravelTimeEstimate = 0f;
                    slot.TravelTimeProgressFillRect.sizeDelta = new Vector2(0f, 9f);
                }

                slot.WasMobilizing = true;
                slot.TravelTimeProgressRoot.gameObject.SetActive(true);
                if (slot.InitialTravelTimeEstimate <= MinimumProgressEstimateSeconds &&
                    remainingTravelTime > MinimumProgressEstimateSeconds)
                {
                    slot.InitialTravelTimeEstimate = remainingTravelTime;
                    slot.RemainingTravelTimeEstimate = remainingTravelTime;
                }
                else if (slot.InitialTravelTimeEstimate > MinimumProgressEstimateSeconds)
                {
                    float elapsedGameplayTime = Mathf.Max(0f, Time.deltaTime);
                    slot.RemainingTravelTimeEstimate = Mathf.Max(0f,
                        slot.RemainingTravelTimeEstimate - elapsedGameplayTime);
                    if (remainingTravelTime > MinimumProgressEstimateSeconds)
                    {
                        slot.RemainingTravelTimeEstimate = Mathf.Min(slot.RemainingTravelTimeEstimate,
                            remainingTravelTime);
                    }

                    float remainingRatio = Mathf.Clamp01(
                        slot.RemainingTravelTimeEstimate / slot.InitialTravelTimeEstimate);
                    const float MinimumVisibleProgressRatio = 0.025f;
                    remainingRatio = Mathf.Max(MinimumVisibleProgressRatio, remainingRatio);
                    slot.TravelTimeProgressFillRect.sizeDelta = new Vector2(
                        slot.TravelTimeProgressWidth * remainingRatio, 9f);
                }
                slot.TravelTimeLabel.text = FormatTravelTime(remainingTravelTime);
            }
            else
            {
                slot.WasMobilizing = false;
                slot.TrackedBatch = null;
                slot.InitialTravelTimeEstimate = 0f;
                slot.RemainingTravelTimeEstimate = 0f;
                slot.TravelTimeProgressFillRect.sizeDelta = new Vector2(0f, 9f);
                slot.TravelTimeProgressRoot.gameObject.SetActive(false);
                slot.TravelTimeLabel.text = string.Empty;
            }

            slot.NameLabel.enabled = false;
            slot.StatusLabel.enabled = false;
            slot.TravelTimeLabel.enabled = false;

            if (!isOccupied)
            {
                slot.ClearedReady = false;
                if (slot.BusyLabel != null)
                    slot.BusyLabel.gameObject.SetActive(false);
                slot.NameLabel.text = string.Empty;
                slot.StatusLabel.text = string.Empty;
                slot.TravelTimeLabel.text = string.Empty;
                continue;
            }

            slot.NameLabel.text = GetBatchDisplayName(batchId, batch);
            slot.NameLabel.color = isFollowed ? FollowingIndicatorColor : MainTextColor;
            slot.StatusLabel.text = batch.Status.ToString();
            slot.StatusLabel.color = isFollowed ? FollowingIndicatorColor : GetStatusColor(batch.Status);
        }

        LymphaticBatchGroup selectedBatch = batchSpawner.GetBatch(selectedBatchId);
        if (selectedBatch == null)
        {
            selectedBatchId = -1;
            awaitingTargetSelection = false;
        }
        else if (awaitingTargetSelection && selectedBatch.Status != LymphaticBatchGroup.BatchStatus.Ready)
        {
            awaitingTargetSelection = false;
        }

        bool isAwaitingDeploymentTarget = layerAvailable && awaitingTargetSelection && selectedBatch != null &&
            selectedBatch.Status == LymphaticBatchGroup.BatchStatus.Ready;
        if (infectionSpawner != null)
            infectionSpawner.SetBatchDeploymentTargetSelectionPrompt(isAwaitingDeploymentTarget);

        bool isSelectedBatchFollowed = isFollowingBatch && followedBatchId == selectedBatchId;
        bool canFollowSelectedBatch = layerAvailable && selectedBatch != null &&
            selectedBatch.HasEnteredCirculatorySystem && selectedBatch.Status == LymphaticBatchGroup.BatchStatus.Mobilizing;
        bool canAbortSelectedBatch = layerAvailable && selectedBatch != null &&
            selectedBatch.Status != LymphaticBatchGroup.BatchStatus.Ready;
        bool hasSelectedBatch = layerAvailable && selectedBatch != null;

        followButton.interactable = canFollowSelectedBatch;
        abortButton.interactable = canAbortSelectedBatch;
        destroyButton.interactable = hasSelectedBatch;
        followButtonLabel.text = isSelectedBatchFollowed ? "UNFOLLOW" : "FOLLOW";
        followButtonLabel.color = isSelectedBatchFollowed ? FollowingIndicatorColor : MainTextColor;
        followButton.colors = isSelectedBatchFollowed
            ? CreateButtonColors(FollowingSlotColor, FollowingIndicatorColor)
            : CreateButtonColors(ActiveSlotColor, SelectedSlotColor);

        SetActionButtonVisuals(followButtonBackground, followButtonIcon, canFollowSelectedBatch,
            isSelectedBatchFollowed ? FollowingSlotColor : ActiveSlotColor, FollowActionIconColor);
        SetActionButtonVisuals(abortButtonBackground, abortButtonIcon, canAbortSelectedBatch,
            ActiveSlotColor, AbortActionIconColor);
        SetActionButtonVisuals(destroyButtonBackground, destroyButtonIcon, hasSelectedBatch,
            ActiveSlotColor, DestroyActionIconColor);

        if (selectionHintLabel != null)
        {
            if (awaitingTargetSelection && !string.IsNullOrEmpty(selectedNeutrophilVariantName))
                selectionHintLabel.text = selectedNeutrophilVariantName + " selected — choose an infection icon or pending infection.";
            else if (awaitingTargetSelection)
                selectionHintLabel.text = "Batch " + selectedBatchId + " selected — choose an infection icon or pending infection.";
            else if (selectedBatch != null && selectedBatch.Status != LymphaticBatchGroup.BatchStatus.Ready)
                selectionHintLabel.text = "Batch " + selectedBatchId + " selected — follow, abort target, or destroy.";
            else if (selectedBatch != null)
                selectionHintLabel.text = "Batch " + selectedBatchId + " selected — select an infection to mobilize.";
            else
                selectionHintLabel.text = "Select a ready batch, then choose an infection.";
        }
    }

    /// <summary>Marks a batch slot green after its assigned infection has been successfully cleared.</summary>
    public void MarkBatchClearedReady(int batchId)
    {
        int slotIndex = batchId - 1;
        if (slotIndex < 0 || slotIndex >= slots.Length)
            return;

        slots[slotIndex].ClearedReady = true;
        RefreshSlots();
    }

    private void SelectSlot(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < slots.Length && slots[slotIndex].SuppressNextClick)
        {
            slots[slotIndex].SuppressNextClick = false;
            return;
        }

        if (!layerAvailable)
            return;

        int batchId = slotIndex + 1;
        LymphaticBatchGroup batch = batchSpawner != null ? batchSpawner.GetBatch(batchId) : null;
        if (batch == null)
            return;

        selectedBatchId = batchId;
        selectedNeutrophilVariantName = null;
        awaitingTargetSelection = batch.Status == LymphaticBatchGroup.BatchStatus.Ready;
        RefreshSlots();
    }

    private bool HandleDeploymentCompatibility(LymphaticBatchGroup batch,
        InfectionSpawner.InfectionMarker marker, out string blockReason)
    {
        blockReason = null;
        if (batch == null || marker == null || marker.infection == null)
            return true;

        bool isMacrophageBatch = string.Equals(batch.UnitType, MacrophageUnitName, StringComparison.OrdinalIgnoreCase);
        if (isMacrophageBatch &&
            (marker.infection.pathogenType == InfectionPathogenType.Allergen ||
             marker.infection.pathogenType == InfectionPathogenType.Parasite))
        {
            blockReason = marker.infection.pathogenType == InfectionPathogenType.Allergen
                ? "[Deployment] Blocked: Macrophages cannot target Allergens."
                : "[Deployment] Blocked: Macrophages cannot target Parasites.";
            batch.GroupLeader.GetComponent<MacrophageVoiceLines>()?.PlayInvalidDeployment();
            return false;
        }

        bool isAdaptiveCell = string.Equals(batch.UnitType, TCellUnitName, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(batch.UnitType, BCellUnitName, StringComparison.OrdinalIgnoreCase);
        if (isAdaptiveCell)
        {
            string trainedAntigen = batch.PathogenVariant?.Trim();
            string targetInfectionName = marker.infection.displayName?.Trim();
            if (string.IsNullOrWhiteSpace(trainedAntigen) ||
                !string.Equals(trainedAntigen, targetInfectionName, StringComparison.OrdinalIgnoreCase))
            {
                blockReason = "[Deployment] Blocked: T-Cell/B-Cell antigen mismatch.";
                if (string.Equals(batch.UnitType, TCellUnitName, StringComparison.OrdinalIgnoreCase))
                    batch.GroupLeader.GetComponent<KillerTCellVoiceLines>()?.PlayInvalidDeployment();
                else if (string.Equals(batch.UnitType, BCellUnitName, StringComparison.OrdinalIgnoreCase))
                    batch.GroupLeader.GetComponent<BCellVoiceLines>()?.PlayInvalidDeployment();
                return false;
            }
        }

        bool isWbcBatch = string.Equals(batch.UnitType, NeutrophilUnitName, StringComparison.OrdinalIgnoreCase);
        if (isWbcBatch)
        {
            if (string.Equals(selectedNeutrophilVariantName, EosinophilVariantName, StringComparison.OrdinalIgnoreCase) &&
                marker.infection.pathogenType != InfectionPathogenType.Parasite)
            {
                blockReason = "[Deployment] Blocked: Eosinophils can only target Parasites.";
                batch.GroupLeader.GetComponent<WbcVoiceLines>()?.PlayInvalidDeployment();
                return false;
            }

            if (string.Equals(selectedNeutrophilVariantName, BasophilVariantName, StringComparison.OrdinalIgnoreCase) &&
                marker.infection.pathogenType != InfectionPathogenType.Allergen)
            {
                blockReason = "[Deployment] Blocked: Basophils can only target Allergens.";
                batch.GroupLeader.GetComponent<WbcVoiceLines>()?.PlayInvalidDeployment();
                return false;
            }

            bool isStandardNeutrophil = string.IsNullOrWhiteSpace(selectedNeutrophilVariantName) ||
                string.Equals(selectedNeutrophilVariantName, "NEUTROPHIL", StringComparison.OrdinalIgnoreCase);
            if (isStandardNeutrophil &&
                (marker.infection.pathogenType == InfectionPathogenType.Allergen ||
                 marker.infection.pathogenType == InfectionPathogenType.Parasite))
            {
                blockReason = marker.infection.pathogenType == InfectionPathogenType.Allergen
                    ? "[Deployment] Blocked: Neutrophils cannot target Allergens."
                    : "[Deployment] Blocked: Neutrophils cannot target Parasites.";
                batch.GroupLeader.GetComponent<WbcVoiceLines>()?.PlayInvalidDeployment();
                return false;
            }
        }

        return true;
    }

    private void HandleInfectionTargetClicked(InfectionSpawner.InfectionMarker marker)
    {
        if (!layerAvailable || neutrophilVariantPanelRoot != null && neutrophilVariantPanelRoot.activeSelf ||
            !awaitingTargetSelection || selectedBatchId < 1 || batchSpawner == null || marker == null)
            return;

        LymphaticBatchGroup selectedBatch = batchSpawner.GetBatch(selectedBatchId);
        if (!HandleDeploymentCompatibility(selectedBatch, marker, out string blockReason))
        {
            Debug.LogWarning(blockReason, this);
            if (ConsoleLogUI.Instance != null)
                ConsoleLogUI.Instance.Log(blockReason, ConsoleLogUI.LogType.Warning);
            return;
        }

        string failureReason = null;
        bool dispatched;
        if (selectedNeutrophilVariantName != null)
            dispatched = infectionSpawner != null && infectionSpawner.DispatchNeutrophilVariantBatch(selectedBatchId, selectedNeutrophilVariantName, marker, out failureReason);
        else
            dispatched = batchSpawner.DispatchBatch(selectedBatchId, marker, out failureReason);

        if (!dispatched)
        {
            if (ConsoleLogUI.Instance != null)
            {
                string message = string.IsNullOrWhiteSpace(failureReason)
                    ? "Batch " + selectedBatchId + " could not reach the selected infection."
                    : failureReason;
                ConsoleLogUI.Instance.Log(message, ConsoleLogUI.LogType.Warning);
            }
            return;
        }

        string deployedUnitType = selectedBatch != null ? selectedBatch.UnitType : "Unknown";
        if (selectedBatch != null && string.Equals(deployedUnitType, NeutrophilUnitName, StringComparison.OrdinalIgnoreCase))
        {
            if (string.Equals(selectedBatch.InnateCellVariant, EosinophilVariantName, StringComparison.OrdinalIgnoreCase))
                deployedUnitType = EosinophilDisplayName;
            else if (string.Equals(selectedBatch.InnateCellVariant, BasophilVariantName, StringComparison.OrdinalIgnoreCase))
                deployedUnitType = BasophilDisplayName;
        }
        RunStats.RecordDeployment(deployedUnitType, marker, selectedBatch != null ? selectedBatch.Members : null);
        infectionSpawner?.AccelerateContainedViralAfterSupportDeployment(marker, deployedUnitType);
        infectionSpawner?.NotifyInfectionResponded(marker);
        int deployedBatchId = selectedBatchId;
        if (deployedBatchId > 0 && deployedBatchId <= slots.Length)
            slots[deployedBatchId - 1].ClearedReady = false;

        string deployedVariant = selectedNeutrophilVariantName;
        awaitingTargetSelection = false;
        selectedNeutrophilVariantName = null;
        if (ConsoleLogUI.Instance != null)
        {
            string deploymentMessage = deployedVariant == null
                ? "Batch " + selectedBatchId + " mobilizing to " + marker.infection.displayName + "."
                : deployedVariant + " batch " + selectedBatchId + " mobilizing to " + marker.infection.displayName + ".";
            ConsoleLogUI.Instance.Log(deploymentMessage, ConsoleLogUI.LogType.Success);
        }
        RefreshSlots();
    }

    private void HandleDeploymentTargetSelectionCancelled()
    {
        if (!awaitingTargetSelection)
            return;

        awaitingTargetSelection = false;
        selectedBatchId = -1;
        selectedNeutrophilVariantIndex = -1;
        selectedNeutrophilVariantName = null;
        if (neutrophilVariantPanelRoot != null)
            neutrophilVariantPanelRoot.SetActive(false);
        RefreshSlots();
    }


    private void ToggleFollow()
    {
        LymphaticBatchGroup batch = batchSpawner != null ? batchSpawner.GetBatch(selectedBatchId) : null;
        if (batch == null || !batch.HasEnteredCirculatorySystem || cameraScript == null)
            return;

        if (isFollowingBatch && followedBatchId == batch.BatchId)
        {
            cameraScript.ClearFollowTarget();
            isFollowingBatch = false;
            followedBatchId = -1;
            RefreshSlots();
            return;
        }

        Transform unitTransform = GetFirstLiveUnit(batch);
        if (unitTransform == null)
            return;

        cameraScript.SetFollowTarget(unitTransform, FollowZoom);
        isFollowingBatch = true;
        followedBatchId = batch.BatchId;
        RefreshSlots();
    }

    private void AbortSelectedBatch()
    {
        if (batchSpawner == null || !batchSpawner.AbortBatch(selectedBatchId))
            return;

        awaitingTargetSelection = false;
        if (selectedBatchId > 0 && selectedBatchId <= slots.Length)
            slots[selectedBatchId - 1].ClearedReady = false;
        if (ConsoleLogUI.Instance != null)
            ConsoleLogUI.Instance.Log("Batch " + selectedBatchId + " target aborted; batch is ready for reassignment.", ConsoleLogUI.LogType.Info);
        RefreshSlots();
    }

    private void DestroySelectedBatch()
    {
        if (batchSpawner == null || !batchSpawner.DestroyBatch(selectedBatchId))
            return;

        if (isFollowingBatch && followedBatchId == selectedBatchId && cameraScript != null)
        {
            cameraScript.ClearFollowTarget();
            isFollowingBatch = false;
            followedBatchId = -1;
        }

        int destroyedBatchId = selectedBatchId;
        selectedBatchId = -1;
        awaitingTargetSelection = false;
        if (ConsoleLogUI.Instance != null)
            ConsoleLogUI.Instance.Log("Batch " + destroyedBatchId + " destroyed; batch slot released.", ConsoleLogUI.LogType.Warning);
        RefreshSlots();
    }

    private static Transform GetFirstLiveUnit(LymphaticBatchGroup batch)
    {
        foreach (GameObject member in batch.Members)
        {
            if (member != null && member.activeInHierarchy)
                return member.transform;
        }

        return null;
    }

    private static Color GetStatusColor(LymphaticBatchGroup.BatchStatus status)
    {
        switch (status)
        {
            case LymphaticBatchGroup.BatchStatus.Ready: return ReadyColor;
            case LymphaticBatchGroup.BatchStatus.Mobilizing: return MobilizingColor;
            case LymphaticBatchGroup.BatchStatus.Working: return WorkingColor;
            default: return MutedTextColor;
        }
    }

    private static string FormatTravelTime(float seconds)
    {
        int roundedSeconds = Mathf.Max(0, Mathf.CeilToInt(seconds));
        return string.Format("{0:00}:{1:00}", roundedSeconds / 60, roundedSeconds % 60);
    }

    private Button CreateActionButton(string label, string iconResourcePath, RectTransform parent, float left,
        out TextMeshProUGUI buttonLabel)
    {
        GameObject buttonObject = new GameObject("BatchAction_" + label.Replace(" ", string.Empty),
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        SetRect(rect, Vector2.zero, Vector2.zero, Vector2.zero,
            new Vector2(left, CommandButtonBottom), new Vector2(CommandButtonSize, CommandButtonSize));

        Image background = buttonObject.GetComponent<Image>();
        background.sprite = GetSolidColorSprite();
        background.color = new Color(0.025f, 0.03f, 0.035f, 1f);
        background.raycastTarget = true;

        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = background;
        button.transition = Selectable.Transition.None;
        button.colors = CreateButtonColors(background.color, SelectedSlotColor);

        GameObject iconObject = new GameObject("Icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        iconObject.transform.SetParent(buttonObject.transform, false);
        RectTransform iconRect = iconObject.GetComponent<RectTransform>();
        SetRect(iconRect, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero,
            new Vector2(-14f, -14f));
        Image iconImage = iconObject.GetComponent<Image>();
        iconImage.sprite = LoadIconSprite(iconResourcePath);
        iconImage.color = Color.white;
        iconImage.preserveAspect = true;
        iconImage.raycastTarget = false;

        buttonLabel = CreateText("Label", rect, label.ToUpperInvariant(), 9f, MainTextColor, TextAlignmentOptions.Center,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        buttonLabel.gameObject.SetActive(false);
        return button;
    }

    private void AttachHoverTooltip(Button button, string label)
    {
        if (button == null || hudCanvas == null)
            return;

        HudHoverTooltip hoverTooltip = button.GetComponent<HudHoverTooltip>();
        if (hoverTooltip == null)
            hoverTooltip = button.gameObject.AddComponent<HudHoverTooltip>();
        hoverTooltip.Initialize(hudCanvas.transform as RectTransform, button.transform as RectTransform, label);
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
        rect.localRotation = Quaternion.identity;
    }

    private static GameObject CreateUiObject(string objectName, Transform parent, bool withImage)
    {
        GameObject uiObject = withImage
            ? new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image))
            : new GameObject(objectName, typeof(RectTransform));
        uiObject.transform.SetParent(parent, false);
        return uiObject;
    }

    private static TextMeshProUGUI CreateText(string objectName, Transform parent, string value, float fontSize,
        Color color, TextAlignmentOptions alignment, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
        Vector2 anchoredPosition, Vector2 sizeDelta)
    {
        GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        SetRect(rect, anchorMin, anchorMax, pivot, anchoredPosition, sizeDelta);
        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        text.text = value;
        text.font = Resources.Load<TMP_FontAsset>(FontResourcePath) ?? TMP_Settings.defaultFontAsset;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = alignment;
        text.enableAutoSizing = true;
        text.fontSizeMin = Mathf.Max(7f, fontSize - 2f);
        text.fontSizeMax = fontSize;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.raycastTarget = false;
        return text;
    }

    private static void CreateAccentBar(string objectName, RectTransform parent, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 pivot, Vector2 anchoredPosition, Vector2 sizeDelta, Color color)
    {
        GameObject barObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        barObject.transform.SetParent(parent, false);
        RectTransform rect = barObject.GetComponent<RectTransform>();
        SetRect(rect, anchorMin, anchorMax, pivot, anchoredPosition, sizeDelta);
        Image image = barObject.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
    }

    private static void SetActionButtonVisuals(Image background, Image icon, bool isInteractable,
        Color activeBackgroundColor, Color activeIconColor)
    {
        if (background != null)
            background.color = isInteractable ? activeBackgroundColor : DisabledActionButtonColor;
        if (icon != null)
            icon.color = isInteractable ? activeIconColor : DisabledActionIconColor;
    }


    private static ColorBlock CreateButtonColors(Color normalColor, Color highlightedColor)
    {
        return new ColorBlock
        {
            normalColor = normalColor,
            highlightedColor = highlightedColor,
            pressedColor = highlightedColor,
            selectedColor = highlightedColor,
            disabledColor = new Color(normalColor.r, normalColor.g, normalColor.b, 0.5f),
            colorMultiplier = 1f,
            fadeDuration = 0.08f
        };
    }
}
