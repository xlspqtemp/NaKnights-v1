using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

/// <summary>Displays live infections in a fixed HUD panel.</summary>
[DefaultExecutionOrder(-100)]
public sealed class PendingInfectionsPanel : MonoBehaviour
{
    public enum RowStatus
    {
        Pending,
        Ongoing,
        Tagged,
        Contained,
        Resolved,
        Failed
    }

    private enum InfectionSortMode
    {
        Newest,
        Oldest,
        Severity,
        Category
    }

    private const string PanelPrefabResourcePath = "PendingInfectionsPanel";
    private const string RowPrefabResourcePath = "PendingInfectionRow";
    private const string GameplaySceneName = "Game";
    private const string FontResourcePath = "BankGothicMediumSDF";
    private const string WhiteSwatchResourcePath = "HUDWhiteSwatch";
    private const string SidePanelTextureResourcePath = "UI/Multipurpose side panel";
    private const string ExpandedPreferenceKey = "pendingPanelExpanded";
    private const string SortPreferenceKey = "pendingPanelSortMode";
    private const string SidePanelToggleObjectName = "Pending Infections Side Panel Toggle";
    private const float PanelWidth = 360f;
    private const float PanelHeight = 320f;
    private const float PanelRightInset = 18f;
    private const float PanelTopOffset = 92f;
    private const float SidePanelTabWidth = 52f;
    private const float SidePanelTabHeight = 148f;
    private const float SidePanelTabScale = 1.8345f;
    private const float SidePanelOpenEdgeGap = 8f;
    private const float PanelSlideDuration = 0.25f;
    private const float PanelHiddenOffset = PanelWidth + PanelRightInset;
    private const float HeaderHeight = 40f;
    private const float SortControlHeight = 34f;
    private const float SortMenuHeight = 132f;
    private const float SortOptionHeight = 28f;
    private const float RowHeight = 38f;
    private const float RowSpacing = 6f;
    private const int MaximumRows = 5;
    private const float RowSlideSpeed = 480f;
    private const float ResolvedFlashDuration = 0.5f;
    private const float ResolvedFadeDuration = 0.8f;
    private static readonly Color PanelColor = new Color(0.025f, 0.045f, 0.065f, 0.94f);
    private static readonly Color DefaultRowColor = new Color(0.055f, 0.09f, 0.115f, 0.98f);
    private static readonly Color OngoingRowColor = new Color(0.035f, 0.24f, 0.29f, 0.98f);
    private static readonly Color AccentColor = new Color(0.18f, 0.83f, 0.78f, 1f);
    private static readonly Color EmptyStateColor = new Color(0.55f, 0.68f, 0.72f, 1f);
    private static readonly Color TaggedColor = new Color(1f, 0.843f, 0f, 1f);
    private static readonly Color BacterialColor = new Color(0.95f, 0.2f, 0.18f, 1f);
    private static readonly Color ViralColor = new Color(0.2f, 0.55f, 1f, 1f);
    private static readonly Color FungalColor = new Color(0.3f, 0.85f, 0.35f, 1f);
    private static readonly Color AllergenColor = new Color(0.96f, 0.97f, 1f, 1f);
    private static readonly Color ParasiteColor = new Color(1f, 0.78f, 0.04f, 1f);
    private static readonly Color MutatedColor = new Color(0.72f, 0.12f, 1f, 1f);
    private static readonly Color ResolvedColor = new Color(0.18f, 0.85f, 0.42f, 1f);
    private static readonly Color SortControlColor = new Color(0.035f, 0.09f, 0.13f, 0.98f);
    private static readonly Color SortMenuColor = new Color(0.012f, 0.028f, 0.04f, 0.99f);
    private static readonly Color SortOptionColor = new Color(0.035f, 0.09f, 0.13f, 1f);
    private static readonly Color SortSelectedColor = new Color(0.035f, 0.3f, 0.33f, 1f);
    private static Sprite sidePanelToggleSprite;

    [SerializeField] private GameObject rowPrefab;
    [SerializeField] private TMP_FontAsset panelFont;
    [SerializeField] private Sprite whiteSwatchSprite;
    [SerializeField] private Color failedColor = new Color(0.95f, 0.2f, 0.18f, 0.98f);

    /// <summary>Raised when a live infection row is clicked, even if camera focus is currently blocked.</summary>
    public event System.Action<InfectionSpawner.InfectionMarker> OnRowClickedPublic;

    private sealed class RowView
    {
        public InfectionSpawner.InfectionMarker marker;
        public string displayName;
        public InfectionPathogenType pathogenType;
        public InfectionSeverityStage severityStage;
        public bool isMutated;
        public RowStatus status;
        public GameObject rootObject;
        public CanvasGroup canvasGroup;
        public CanvasGroup visualCanvasGroup;
        public RectTransform visualRect;
        public Image backgroundImage;
        public Button button;
        public Image swatchImage;
        public TextMeshProUGUI nameLabel;
        public TextMeshProUGUI statusLabel;
        public float targetY;
        public float resolvedElapsed;
    }

    private readonly List<RowView> rows = new List<RowView>();
    private RectTransform panelContainerRect;
    private RectTransform panelRect;
    private RectTransform contentRect;
    private Canvas rootCanvas;
    private CanvasGroup layerVisibilityGroup;
    private Button sidePanelToggleButton;
    private RectTransform sidePanelToggleRect;
    private Image sidePanelToggleImage;
    private Button sortButton;
    private TextMeshProUGUI sortButtonLabel;
    private GameObject sortMenuObject;
    private Image[] sortOptionImages;
    private InfectionSortMode sortMode = InfectionSortMode.Newest;
    private TextMeshProUGUI emptyStateLabel;
    private InfectionSpawner infectionSpawner;
    private Coroutine panelSlideCoroutine;
    private bool isCollapsed;
    private bool isLayerVisible;
    private bool tutorialPresentationActive;
    private bool tutorialWasCollapsed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void RegisterSceneLoadedHandler()
    {
        SceneManager.sceneLoaded -= EnsurePanelForScene;
        SceneManager.sceneLoaded += EnsurePanelForScene;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void EnsurePanelExists()
    {
        EnsurePanelForScene(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private static void EnsurePanelForScene(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != GameplaySceneName ||
            Object.FindFirstObjectByType<PendingInfectionsPanel>() != null)
            return;

        GameObject panelPrefab = Resources.Load<GameObject>(PanelPrefabResourcePath);
        if (panelPrefab != null)
            Instantiate(panelPrefab);
    }

    private void Awake()
    {
        isCollapsed = PlayerPrefs.GetInt(ExpandedPreferenceKey, 0) == 0;
        sortMode = (InfectionSortMode)Mathf.Clamp(PlayerPrefs.GetInt(SortPreferenceKey, (int)InfectionSortMode.Newest),
            (int)InfectionSortMode.Newest, (int)InfectionSortMode.Category);
        ResolveResources();
        if (SceneManager.GetActiveScene().name == GameplaySceneName)
            TryBuildPanel();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;
        if (SceneManager.GetActiveScene().name != GameplaySceneName)
        {
            infectionSpawner = null;
            return;
        }

        infectionSpawner = Object.FindFirstObjectByType<InfectionSpawner>();
        ResolveResources();
        TryBuildPanel();
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        infectionSpawner = null;
        panelSlideCoroutine = null;
        ClearAll();
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ClearAll();
        if (panelSlideCoroutine != null)
            StopCoroutine(panelSlideCoroutine);
        panelSlideCoroutine = null;

        if (scene.name != GameplaySceneName)
        {
            infectionSpawner = null;
            if (panelContainerRect != null)
                panelContainerRect.gameObject.SetActive(false);
            return;
        }

        infectionSpawner = Object.FindFirstObjectByType<InfectionSpawner>();
        ResolveResources();
        if (panelContainerRect == null)
            TryBuildPanel();
        else
            panelContainerRect.gameObject.SetActive(true);
        SyncRows();
    }

    private void Update()
    {
        if (SceneManager.GetActiveScene().name != GameplaySceneName)
        {
            if (panelContainerRect != null)
                panelContainerRect.gameObject.SetActive(false);
            return;
        }

        if (panelContainerRect != null && !panelContainerRect.gameObject.activeSelf)
            panelContainerRect.gameObject.SetActive(true);

        ResolveResources();
        if (infectionSpawner == null)
            infectionSpawner = Object.FindFirstObjectByType<InfectionSpawner>();
        if (panelRect == null && !TryBuildPanel())
            return;

        SyncRows();
        UpdateRows(GameplaySpeed.DeltaTime);
        if (panelSlideCoroutine == null)
            UpdateSidePanelTogglePosition();
    }

    /// <summary>Updates layer visibility while allowing the side tab to open the list on demand.</summary>
    public void SetLayerVisible(bool isVisible)
    {
        isLayerVisible = isVisible;
        if (layerVisibilityGroup == null && panelContainerRect != null)
            layerVisibilityGroup = panelContainerRect.GetComponent<CanvasGroup>();
        if (layerVisibilityGroup == null)
            return;

        bool shouldBeVisible = isLayerVisible || tutorialPresentationActive || !isCollapsed;
        layerVisibilityGroup.alpha = shouldBeVisible ? 1f : 0f;
        layerVisibilityGroup.interactable = shouldBeVisible;
        layerVisibilityGroup.blocksRaycasts = shouldBeVisible;
    }

    /// <summary>Shows the side-panel tab only on layers where it can be used.</summary>
    public void SetSidePanelToggleAvailable(bool isAvailable)
    {
        if (sidePanelToggleRect != null && sidePanelToggleRect.gameObject.activeSelf != isAvailable)
            sidePanelToggleRect.gameObject.SetActive(isAvailable);
    }


    /// <summary>Temporarily reveals and expands this panel for its tutorial step without changing the saved user preference.</summary>
    public void SetTutorialPresentation(bool enabled)
    {
        if (enabled)
        {
            if (!tutorialPresentationActive)
                tutorialWasCollapsed = isCollapsed;
            tutorialPresentationActive = true;
            isCollapsed = false;
        }
        else
        {
            if (tutorialPresentationActive)
                isCollapsed = tutorialWasCollapsed;
            tutorialPresentationActive = false;
        }

        if (panelSlideCoroutine != null)
            StopCoroutine(panelSlideCoroutine);
        panelSlideCoroutine = null;
        ApplyPanelCollapsedState();
        if (layerVisibilityGroup != null)
        {
            bool shouldBeVisible = isLayerVisible || tutorialPresentationActive || !isCollapsed;
            layerVisibilityGroup.alpha = shouldBeVisible ? 1f : 0f;
            layerVisibilityGroup.interactable = shouldBeVisible;
            layerVisibilityGroup.blocksRaycasts = shouldBeVisible;
        }
        SyncRows();
    }

    /// <summary>Adds a standalone row; live infection rows are synchronized from InfectionSpawner.</summary>
    public void AddRow(string displayName, bool isBacterial)
    {
        CreateRow(null, displayName, isBacterial ? InfectionPathogenType.Bacterial : InfectionPathogenType.Viral);
    }

    private void AddLiveRow(InfectionSpawner.InfectionMarker marker)
    {
        if (marker == null || marker.infection == null)
            return;

        CreateRow(marker, marker.infection.displayName, marker.infection.pathogenType);
    }

    private void CreateRow(InfectionSpawner.InfectionMarker marker, string displayName, InfectionPathogenType pathogenType)
    {
        if (string.IsNullOrWhiteSpace(displayName) || rows.Count >= MaximumRows)
            return;
        if (panelRect == null && !TryBuildPanel())
            return;

        GameObject rowObject = rowPrefab != null ? Instantiate(rowPrefab, contentRect, false) : new GameObject("Pending Infection Row");
        if (rowObject.transform.parent != contentRect)
            rowObject.transform.SetParent(contentRect, false);
        rowObject.name = $"Pending Infection Row - {displayName}";

        CanvasGroup canvasGroup = rowObject.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = rowObject.AddComponent<CanvasGroup>();
        canvasGroup.alpha = 1f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        RowView row = new RowView
        {
            marker = marker,
            displayName = displayName,
            pathogenType = pathogenType,
            severityStage = marker != null && marker.infection != null
                ? marker.infection.severityStage
                : InfectionSeverityStage.Mild,
            isMutated = marker != null && marker.wasBarrierMutated,
            status = RowStatus.Pending,
            rootObject = rowObject,
            canvasGroup = canvasGroup
        };
        CreateRowVisuals(row);
        row.button.onClick.AddListener(() => HandleRowClicked(row));
        rows.Add(row);
        ApplyRowStatusVisuals(row);
        ReflowRows();
    }

    private void HandleRowClicked(RowView row)
    {
        if (row == null || row.marker == null)
            return;

        OnRowClickedPublic?.Invoke(row.marker);
        if (row.marker.isRemoving || !CanFocusInfection())
            return;

        CameraScript cameraController = Object.FindFirstObjectByType<CameraScript>();
        if (cameraController != null)
            cameraController.FocusOnWorldPosition(row.marker.worldPosition);
    }

    private bool CanFocusInfection()
    {
        if (Time.timeScale <= 0f)
            return false;

        if (infectionSpawner == null)
            infectionSpawner = Object.FindFirstObjectByType<InfectionSpawner>();
        if (infectionSpawner != null && infectionSpawner.IsAwaitingInfectionTargetSelection)
            return false;

        GameplayTutorial tutorial = Object.FindFirstObjectByType<GameplayTutorial>();
        if (tutorial != null)
        {
            Transform tutorialOverlay = tutorial.transform.Find("GameplayTutorialOverlay");
            if (tutorialOverlay != null && tutorialOverlay.gameObject.activeInHierarchy)
                return false;
        }

        return true;
    }

    private void SyncRows()
    {
        if (infectionSpawner == null)
        {
            if (emptyStateLabel != null)
            {
                emptyStateLabel.text = "WAITING FOR INFECTION DATA";
                emptyStateLabel.gameObject.SetActive(true);
            }
            return;
        }

        if (emptyStateLabel != null)
            emptyStateLabel.text = "NO ACTIVE INFECTIONS YET";
        IReadOnlyList<InfectionSpawner.InfectionMarker> activeInfections = infectionSpawner.ActiveInfections;
        List<InfectionSpawner.InfectionMarker> orderedInfections = new List<InfectionSpawner.InfectionMarker>();
        HashSet<InfectionSpawner.InfectionMarker> allActiveMarkers = new HashSet<InfectionSpawner.InfectionMarker>();
        foreach (InfectionSpawner.InfectionMarker marker in activeInfections)
        {
            if (marker == null || marker.isRemoving || marker.infection == null)
                continue;

            orderedInfections.Add(marker);
            allActiveMarkers.Add(marker);
        }

        orderedInfections.Sort((left, right) => CompareMarkers(left, right, activeInfections));
        int displayedCount = 0;
        foreach (InfectionSpawner.InfectionMarker marker in orderedInfections)
        {
            if (displayedCount >= MaximumRows)
                break;

            displayedCount++;
            RowView row = FindRow(marker);
            if (row == null)
            {
                if (rows.Count >= MaximumRows)
                    continue;

                AddLiveRow(marker);
                row = FindRow(marker);
            }

            if (row == null || row.status == RowStatus.Resolved)
                continue;

            bool visualsChanged = row.isMutated != marker.wasBarrierMutated ||
                row.pathogenType != marker.infection.pathogenType ||
                row.severityStage != marker.infection.severityStage;
            row.isMutated = marker.wasBarrierMutated;
            row.pathogenType = marker.infection.pathogenType;
            row.severityStage = marker.infection.severityStage;
            if (visualsChanged)
                ApplyRowStatusVisuals(row);

            SetRowStatus(row, marker.isTagged
                ? RowStatus.Tagged
                : marker.isContained
                    ? RowStatus.Contained
                    : infectionSpawner.IsSquadDispatchedTo(marker) ? RowStatus.Ongoing : RowStatus.Pending);
        }



        foreach (RowView row in rows)
        {
            if (row.status == RowStatus.Resolved || row.status == RowStatus.Failed)
                continue;

            if (row.marker == null || row.marker.isRemoving || !allActiveMarkers.Contains(row.marker))
                MarkRemovedRow(row);
        }

        rows.Sort(CompareRows);
        ReflowRows();
        if (emptyStateLabel != null)
            emptyStateLabel.gameObject.SetActive(rows.Count == 0);
    }

    private int CompareMarkers(InfectionSpawner.InfectionMarker left,
        InfectionSpawner.InfectionMarker right,
        IReadOnlyList<InfectionSpawner.InfectionMarker> originalOrder)
    {
        if (left == right)
            return 0;

        int leftOrder = GetOriginalOrder(left, originalOrder);
        int rightOrder = GetOriginalOrder(right, originalOrder);
        int comparison = 0;
        switch (sortMode)
        {
            case InfectionSortMode.Oldest:
                comparison = leftOrder.CompareTo(rightOrder);
                break;
            case InfectionSortMode.Severity:
                comparison = right.infection.severityStage.CompareTo(left.infection.severityStage);
                break;
            case InfectionSortMode.Category:
                comparison = string.Compare(left.infection.pathogenType.ToString(),
                    right.infection.pathogenType.ToString(), System.StringComparison.Ordinal);
                if (comparison == 0)
                    comparison = right.infection.severityStage.CompareTo(left.infection.severityStage);
                break;
            default:
                comparison = rightOrder.CompareTo(leftOrder);
                break;
        }

        if (comparison != 0)
            return comparison;
        return rightOrder.CompareTo(leftOrder);
    }

    private int CompareRows(RowView left, RowView right)
    {
        if (left == right)
            return 0;
        IReadOnlyList<InfectionSpawner.InfectionMarker> activeInfections = infectionSpawner != null
            ? infectionSpawner.ActiveInfections
            : null;
        int leftOrder = GetOriginalOrder(left.marker, activeInfections);
        int rightOrder = GetOriginalOrder(right.marker, activeInfections);
        bool leftIsActive = leftOrder != int.MaxValue;
        bool rightIsActive = rightOrder != int.MaxValue;
        if (leftIsActive != rightIsActive)
            return leftIsActive ? -1 : 1;

        if (leftIsActive)
            return CompareMarkers(left.marker, right.marker, activeInfections);
        return string.Compare(left.displayName, right.displayName, System.StringComparison.Ordinal);
    }

    private static int GetOriginalOrder(InfectionSpawner.InfectionMarker marker,
        IReadOnlyList<InfectionSpawner.InfectionMarker> originalOrder)
    {
        if (marker == null || originalOrder == null)
            return int.MaxValue;

        for (int index = 0; index < originalOrder.Count; index++)
        {
            if (originalOrder[index] == marker)
                return index;
        }

        return int.MaxValue;
    }


    private RowView FindRow(InfectionSpawner.InfectionMarker marker)
    {
        foreach (RowView row in rows)
        {
            if (row.marker == marker)
                return row;
        }

        return null;
    }

    private void SetRowStatus(RowView row, RowStatus status)
    {
        if (row == null || row.status == RowStatus.Resolved || row.status == RowStatus.Failed || row.status == status)
            return;

        row.status = status;
        if (status == RowStatus.Resolved || status == RowStatus.Failed)
        {
            row.resolvedElapsed = 0f;
            row.canvasGroup.interactable = false;
            row.canvasGroup.blocksRaycasts = false;
            row.visualCanvasGroup.interactable = false;
            row.visualCanvasGroup.blocksRaycasts = false;
        }
        ApplyRowStatusVisuals(row);
    }

    private void MarkRemovedRow(RowView row)
    {
        if (row == null || row.status == RowStatus.Resolved || row.status == RowStatus.Failed)
            return;

        bool wasSquadCleared = row.marker != null && (row.marker.resolutionPending || row.marker.isContained);
        RowStatus removalStatus = wasSquadCleared ? RowStatus.Resolved : RowStatus.Failed;
        Debug.Log($"[PendingPanel] Row {row.displayName} removed as {removalStatus}.", this);
        SetRowStatus(row, removalStatus);
    }

    private void ResolveRow(RowView row)
    {
        SetRowStatus(row, RowStatus.Resolved);
    }

    /// <summary>Changes the status of rows with the specified display name.</summary>
    public void SetRowStatus(string displayName, RowStatus status)
    {
        foreach (RowView row in rows)
        {
            if (row.displayName == displayName)
                SetRowStatus(row, status);
        }
    }

    /// <summary>Starts the resolved flash and fade before removing matching rows.</summary>
    public void ResolveRow(string displayName)
    {
        foreach (RowView row in rows)
        {
            if (row.displayName == displayName)
                ResolveRow(row);
        }
    }

    /// <summary>Immediately clears all runtime rows from the panel.</summary>
    public void ClearAll()
    {
        foreach (RowView row in rows)
        {
            if (row.rootObject != null)
                Destroy(row.rootObject);
            if (row.visualRect != null)
                Destroy(row.visualRect.gameObject);
        }

        rows.Clear();
    }

    private void ResolveResources()
    {
        if (rowPrefab == null)
            rowPrefab = Resources.Load<GameObject>(RowPrefabResourcePath);
        if (panelFont == null)
            panelFont = Resources.Load<TMP_FontAsset>(FontResourcePath);
        if (whiteSwatchSprite == null)
            whiteSwatchSprite = Resources.Load<Sprite>(WhiteSwatchResourcePath);
        if (sidePanelToggleSprite == null)
        {
            Texture2D sidePanelTexture = Resources.Load<Texture2D>(SidePanelTextureResourcePath);
            if (sidePanelTexture != null)
            {
                sidePanelToggleSprite = Sprite.Create(sidePanelTexture,
                    new Rect(0f, 0f, sidePanelTexture.width, sidePanelTexture.height),
                    new Vector2(0.5f, 0.5f), 100f);
            }
        }
    }

    private bool TryBuildPanel()
    {
        if (SceneManager.GetActiveScene().name != GameplaySceneName)
            return false;
        if (panelRect != null)
            return true;

        GameObject hudCanvasObject = GameObject.Find("HUDCanvas");
        if (hudCanvasObject != null)
        {
            Canvas hudCanvas = hudCanvasObject.GetComponent<Canvas>();
            if (hudCanvas != null && hudCanvas.isActiveAndEnabled &&
                hudCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
                rootCanvas = hudCanvas;
        }

        Canvas[] canvases = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
        if (rootCanvas == null)
        {
            foreach (Canvas candidate in canvases)
            {
                if (candidate != null && candidate.isActiveAndEnabled &&
                    candidate.renderMode == RenderMode.ScreenSpaceOverlay)
                {
                    rootCanvas = candidate;
                    break;
                }
            }
        }
        if (rootCanvas == null)
        {
            foreach (Canvas candidate in canvases)
            {
                if (candidate != null && candidate.isActiveAndEnabled)
                {
                    rootCanvas = candidate;
                    break;
                }
            }
        }
        if (rootCanvas == null)
            return false;

        GameObject panelObject = CreateUiObject("Pending Infections Panel", rootCanvas.transform);
        panelContainerRect = panelObject.GetComponent<RectTransform>();
        panelContainerRect.anchorMin = Vector2.one;
        panelContainerRect.anchorMax = Vector2.one;
        panelContainerRect.pivot = Vector2.one;
        panelContainerRect.anchoredPosition = new Vector2(-PanelRightInset, -PanelTopOffset);
        panelContainerRect.sizeDelta = new Vector2(PanelWidth, PanelHeight);

        Image containerImage = panelObject.GetComponent<Image>();
        containerImage.color = Color.clear;
        containerImage.raycastTarget = false;
        layerVisibilityGroup = panelObject.GetComponent<CanvasGroup>();
        if (layerVisibilityGroup == null)
            layerVisibilityGroup = panelObject.AddComponent<CanvasGroup>();
        layerVisibilityGroup.alpha = isLayerVisible || tutorialPresentationActive || !isCollapsed ? 1f : 0f;
        layerVisibilityGroup.interactable = isLayerVisible || tutorialPresentationActive || !isCollapsed;
        layerVisibilityGroup.blocksRaycasts = isLayerVisible || tutorialPresentationActive || !isCollapsed;

        GameObject panelBodyObject = CreateUiObject("Pending Infections Panel Body", panelContainerRect);
        panelRect = panelBodyObject.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.one;
        panelRect.anchorMax = Vector2.one;
        panelRect.pivot = Vector2.one;
        panelRect.anchoredPosition = Vector2.zero;
        panelRect.sizeDelta = new Vector2(PanelWidth, PanelHeight);

        Image panelImage = panelBodyObject.GetComponent<Image>();
        panelImage.sprite = whiteSwatchSprite;
        panelImage.color = PanelColor;
        panelImage.raycastTarget = false;
        Outline panelOutline = panelBodyObject.AddComponent<Outline>();
        panelOutline.effectColor = AccentColor;
        panelOutline.effectDistance = new Vector2(1.5f, -1.5f);
        panelOutline.useGraphicAlpha = true;

        TextMeshProUGUI header = CreateText("Pending Infections Header", panelRect, "PENDING INFECTIONS", 17f,
            FontStyles.Bold, AccentColor, TextAlignmentOptions.Left);
        header.rectTransform.anchorMin = new Vector2(0f, 1f);
        header.rectTransform.anchorMax = new Vector2(1f, 1f);
        header.rectTransform.pivot = new Vector2(0.5f, 1f);
        header.rectTransform.anchoredPosition = new Vector2(0f, -8f);
        header.rectTransform.sizeDelta = new Vector2(-20f, HeaderHeight - 8f);

        GameObject accentObject = CreateUiObject("Header Accent", panelRect);
        RectTransform accentRect = accentObject.GetComponent<RectTransform>();
        accentRect.anchorMin = new Vector2(0f, 1f);
        accentRect.anchorMax = new Vector2(1f, 1f);
        accentRect.pivot = new Vector2(0.5f, 1f);
        accentRect.anchoredPosition = new Vector2(0f, -HeaderHeight);
        accentRect.sizeDelta = new Vector2(-20f, 2f);
        Image accentImage = accentObject.GetComponent<Image>();
        accentImage.sprite = whiteSwatchSprite;
        accentImage.color = AccentColor;
        accentImage.raycastTarget = false;

        GameObject contentObject = new GameObject("Pending Infection Rows", typeof(RectTransform));
        contentObject.transform.SetParent(panelRect, false);
        contentRect = contentObject.GetComponent<RectTransform>();
        contentRect.anchorMin = Vector2.zero;
        contentRect.anchorMax = Vector2.one;
        contentRect.pivot = new Vector2(0.5f, 1f);
        contentRect.offsetMin = new Vector2(10f, 10f);
        contentRect.offsetMax = new Vector2(-10f, -(HeaderHeight + SortControlHeight + 12f));

        emptyStateLabel = CreateText("Pending Infection Empty State", contentRect,
            "NO ACTIVE INFECTIONS YET", 13f, FontStyles.Normal, EmptyStateColor, TextAlignmentOptions.Center);
        emptyStateLabel.rectTransform.anchorMin = Vector2.zero;


        emptyStateLabel.rectTransform.anchorMax = Vector2.one;
        emptyStateLabel.rectTransform.offsetMin = Vector2.zero;
        emptyStateLabel.rectTransform.offsetMax = Vector2.zero;
        emptyStateLabel.gameObject.SetActive(true);
        CreateSortControls(panelRect);
        CreateSidePanelToggle();
        ApplyPanelCollapsedState();

        return true;
    }

    private void CreateSortControls(RectTransform parent)
    {
        GameObject sortControlObject = CreateUiObject("Infection Sort Control", parent);
        RectTransform sortControlRect = sortControlObject.GetComponent<RectTransform>();
        sortControlRect.anchorMin = new Vector2(0f, 1f);
        sortControlRect.anchorMax = Vector2.one;
        sortControlRect.pivot = new Vector2(0.5f, 1f);
        sortControlRect.anchoredPosition = new Vector2(0f, -HeaderHeight - 4f);
        sortControlRect.sizeDelta = new Vector2(-20f, SortControlHeight - 4f);



        Image sortControlImage = sortControlObject.GetComponent<Image>();
        sortControlImage.sprite = whiteSwatchSprite;
        sortControlImage.color = SortControlColor;
        sortControlImage.raycastTarget = true;
        Outline sortControlOutline = sortControlObject.AddComponent<Outline>();
        sortControlOutline.effectColor = AccentColor;
        sortControlOutline.effectDistance = new Vector2(1f, -1f);
        sortControlOutline.useGraphicAlpha = true;

        sortButton = sortControlObject.AddComponent<Button>();
        sortButton.targetGraphic = sortControlImage;
        sortButton.transition = Selectable.Transition.None;
        sortButton.onClick.AddListener(ToggleSortMenu);
        sortButtonLabel = CreateText("Infection Sort Label", sortControlObject.transform,
            GetSortModeLabel(sortMode), 13f, FontStyles.Bold, AccentColor, TextAlignmentOptions.Left);
        sortButtonLabel.rectTransform.anchorMin = Vector2.zero;
        sortButtonLabel.rectTransform.anchorMax = Vector2.one;
        sortButtonLabel.rectTransform.offsetMin = new Vector2(9f, 1f);
        sortButtonLabel.rectTransform.offsetMax = new Vector2(-8f, -1f);

        sortMenuObject = CreateUiObject("Infection Sort Menu", parent);
        RectTransform menuRect = sortMenuObject.GetComponent<RectTransform>();
        menuRect.anchorMin = new Vector2(0f, 1f);
        menuRect.anchorMax = Vector2.one;
        menuRect.pivot = new Vector2(0.5f, 1f);
        menuRect.anchoredPosition = new Vector2(0f, -HeaderHeight - SortControlHeight - 4f);
        menuRect.sizeDelta = new Vector2(-20f, SortMenuHeight);

        Image menuImage = sortMenuObject.GetComponent<Image>();
        menuImage.sprite = whiteSwatchSprite;
        menuImage.color = SortMenuColor;
        menuImage.raycastTarget = true;
        Outline menuOutline = sortMenuObject.AddComponent<Outline>();
        menuOutline.effectColor = AccentColor;
        menuOutline.effectDistance = new Vector2(1f, -1f);
        menuOutline.useGraphicAlpha = true;

        sortOptionImages = new Image[(int)InfectionSortMode.Category + 1];
        for (int index = 0; index < sortOptionImages.Length; index++)
        {
            InfectionSortMode optionMode = (InfectionSortMode)index;
            GameObject optionObject = CreateUiObject("Sort Option - " + optionMode, sortMenuObject.transform);
            RectTransform optionRect = optionObject.GetComponent<RectTransform>();
            optionRect.anchorMin = new Vector2(0f, 1f);
            optionRect.anchorMax = Vector2.one;
            optionRect.pivot = new Vector2(0.5f, 1f);
            optionRect.anchoredPosition = new Vector2(0f, -6f - index * (SortOptionHeight + 2f));
            optionRect.sizeDelta = new Vector2(-12f, SortOptionHeight);

            Image optionImage = optionObject.GetComponent<Image>();
            optionImage.sprite = whiteSwatchSprite;
            optionImage.color = optionMode == sortMode ? SortSelectedColor : SortOptionColor;
            optionImage.raycastTarget = true;
            sortOptionImages[index] = optionImage;
            Button optionButton = optionObject.AddComponent<Button>();
            optionButton.targetGraphic = optionImage;
            optionButton.transition = Selectable.Transition.None;
            optionButton.onClick.AddListener(() => SetSortMode(optionMode));

            TextMeshProUGUI optionLabel = CreateText("Sort Option Label", optionObject.transform,
                GetSortOptionLabel(optionMode), 12f, FontStyles.Bold, Color.white, TextAlignmentOptions.Left);
            optionLabel.rectTransform.anchorMin = Vector2.zero;
            optionLabel.rectTransform.anchorMax = Vector2.one;
            optionLabel.rectTransform.offsetMin = new Vector2(9f, 1f);
            optionLabel.rectTransform.offsetMax = new Vector2(-6f, -1f);
        }

        sortMenuObject.SetActive(false);
    }

    private void CreateSidePanelToggle()
    {
        if (rootCanvas == null)
            return;

        Transform existingToggle = rootCanvas.transform.Find(SidePanelToggleObjectName);
        if (existingToggle != null)
            Destroy(existingToggle.gameObject);

        GameObject toggleObject = new GameObject(SidePanelToggleObjectName,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        toggleObject.transform.SetParent(rootCanvas.transform, false);
        sidePanelToggleRect = toggleObject.GetComponent<RectTransform>();
        sidePanelToggleRect.anchorMin = new Vector2(1f, 0.5f);
        sidePanelToggleRect.anchorMax = new Vector2(1f, 0.5f);
        sidePanelToggleRect.pivot = new Vector2(1f, 0.5f);
        sidePanelToggleRect.sizeDelta = new Vector2(SidePanelTabWidth, SidePanelTabHeight);

        sidePanelToggleImage = toggleObject.GetComponent<Image>();
        sidePanelToggleImage.sprite = sidePanelToggleSprite;
        sidePanelToggleImage.color = Color.white;
        sidePanelToggleImage.preserveAspect = true;
        sidePanelToggleImage.raycastTarget = true;
        if (sidePanelToggleImage.sprite == null)
            Debug.LogWarning("Pending infections side panel texture was not found: " + SidePanelTextureResourcePath);

        sidePanelToggleButton = toggleObject.GetComponent<Button>();
        sidePanelToggleButton.targetGraphic = sidePanelToggleImage;
        sidePanelToggleButton.transition = Selectable.Transition.None;
        sidePanelToggleButton.onClick.AddListener(TogglePanelCollapsed);
        toggleObject.transform.SetAsLastSibling();
        UpdateSidePanelToggleVisual();
    }

    private float GetSidePanelToggleTargetX(bool collapsed)
    {
        float panelLeftEdge = -PanelRightInset - PanelWidth;
        float scaledTabWidth = SidePanelTabWidth * SidePanelTabScale;
        return collapsed
            ? -PanelRightInset
            : panelLeftEdge - SidePanelOpenEdgeGap - scaledTabWidth;
    }

    private void UpdateSidePanelTogglePosition()
    {
        if (sidePanelToggleRect == null || rootCanvas == null)
            return;

        RectTransform canvasRect = rootCanvas.transform as RectTransform;
        if (canvasRect == null)
            return;

        float centerY = canvasRect.rect.height * 0.5f - PanelTopOffset - PanelHeight * 0.5f;
        sidePanelToggleRect.anchoredPosition = new Vector2(
            GetSidePanelToggleTargetX(isCollapsed), centerY);
    }

    private void UpdateSidePanelToggleVisual()
    {
        if (sidePanelToggleRect == null)
            return;

        float tabScale = SidePanelTabScale * (isCollapsed ? 1f : -1f);
        sidePanelToggleRect.localScale = new Vector3(tabScale, SidePanelTabScale, 1f);
        UpdateSidePanelTogglePosition();
    }

    private void ToggleSortMenu()
    {
        if (sortMenuObject != null)
            sortMenuObject.SetActive(!sortMenuObject.activeSelf);
    }

    private void SetSortMode(InfectionSortMode nextMode)
    {
        sortMode = nextMode;
        PlayerPrefs.SetInt(SortPreferenceKey, (int)sortMode);
        PlayerPrefs.Save();
        if (sortButtonLabel != null)
            sortButtonLabel.text = GetSortModeLabel(sortMode);
        if (sortOptionImages != null)
        {
            for (int index = 0; index < sortOptionImages.Length; index++)
            {
                if (sortOptionImages[index] != null)
                    sortOptionImages[index].color = index == (int)sortMode ? SortSelectedColor : SortOptionColor;
            }
        }
        if (sortMenuObject != null)
            sortMenuObject.SetActive(false);
        SyncRows();
    }

    private static string GetSortModeLabel(InfectionSortMode mode)
    {
        return "SORT BY: " + GetSortOptionLabel(mode) + "  ▼";
    }

    private static string GetSortOptionLabel(InfectionSortMode mode)
    {
        switch (mode)
        {
            case InfectionSortMode.Oldest:
                return "OLDEST FIRST";
            case InfectionSortMode.Severity:
                return "SEVERITY: HIGH TO LOW";
            case InfectionSortMode.Category:
                return "CATEGORY: A TO Z";
            default:
                return "NEWEST FIRST";
        }
    }


    private void TogglePanelCollapsed()
    {
        GameplaySfxManager.Instance?.PlayPendingInfectionsPanelClick();
        isCollapsed = !isCollapsed;
        UpdateSidePanelToggleVisual();
        if (layerVisibilityGroup != null)
        {
            bool shouldBeVisible = isLayerVisible || tutorialPresentationActive || !isCollapsed;
            layerVisibilityGroup.alpha = shouldBeVisible ? 1f : 0f;
            layerVisibilityGroup.interactable = shouldBeVisible;
            layerVisibilityGroup.blocksRaycasts = shouldBeVisible;
        }
        if (panelSlideCoroutine != null)
            StopCoroutine(panelSlideCoroutine);
        panelSlideCoroutine = StartCoroutine(AnimatePanelSlide(isCollapsed ? PanelHiddenOffset : 0f));
        PlayerPrefs.SetInt(ExpandedPreferenceKey, isCollapsed ? 0 : 1);
        PlayerPrefs.Save();
        SyncRows();
    }

    private void ApplyPanelCollapsedState()
    {
        if (panelRect != null)
            panelRect.anchoredPosition = new Vector2(isCollapsed ? PanelHiddenOffset : 0f, 0f);
        UpdateSidePanelToggleVisual();
    }

    private IEnumerator AnimatePanelSlide(float targetX)
    {
        if (panelRect == null)
            yield break;

        float startX = panelRect.anchoredPosition.x;
        float startTabX = sidePanelToggleRect != null ? sidePanelToggleRect.anchoredPosition.x : 0f;
        float targetTabX = GetSidePanelToggleTargetX(isCollapsed);
        float elapsed = 0f;
        while (elapsed < PanelSlideDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(elapsed / PanelSlideDuration);
            float easedProgress = 1f - Mathf.Pow(1f - progress, 2f);
            Vector2 position = panelRect.anchoredPosition;
            position.x = Mathf.Lerp(startX, targetX, easedProgress);
            panelRect.anchoredPosition = position;
            if (sidePanelToggleRect != null)
            {
                Vector2 tabPosition = sidePanelToggleRect.anchoredPosition;
                tabPosition.x = Mathf.Lerp(startTabX, targetTabX, easedProgress);
                sidePanelToggleRect.anchoredPosition = tabPosition;
            }
            yield return null;
        }

        Vector2 finalPosition = panelRect.anchoredPosition;
        finalPosition.x = targetX;
        panelRect.anchoredPosition = finalPosition;
        UpdateSidePanelTogglePosition();
        panelSlideCoroutine = null;
    }

    private void CreateRowVisuals(RowView row)
    {
        GameObject visualObject = CreateUiObject("Row Visual", contentRect);
        row.visualRect = visualObject.GetComponent<RectTransform>();
        row.visualRect.anchorMin = new Vector2(0f, 1f);
        row.visualRect.anchorMax = new Vector2(1f, 1f);
        row.visualRect.pivot = new Vector2(0.5f, 1f);
        row.visualRect.anchoredPosition = new Vector2(0f, row.targetY);
        row.visualRect.sizeDelta = new Vector2(0f, RowHeight);
        row.visualCanvasGroup = visualObject.AddComponent<CanvasGroup>();
        row.visualCanvasGroup.interactable = true;
        row.visualCanvasGroup.blocksRaycasts = true;

        row.backgroundImage = visualObject.GetComponent<Image>();
        row.backgroundImage.sprite = whiteSwatchSprite;
        row.backgroundImage.raycastTarget = true;
        row.button = visualObject.AddComponent<Button>();
        row.button.targetGraphic = row.backgroundImage;
        row.button.transition = Selectable.Transition.None;

        GameObject swatchObject = CreateUiObject("Pathogen Color Swatch", visualObject.transform);
        RectTransform swatchRect = swatchObject.GetComponent<RectTransform>();
        swatchRect.anchorMin = new Vector2(0f, 0.5f);
        swatchRect.anchorMax = new Vector2(0f, 0.5f);
        swatchRect.pivot = new Vector2(0f, 0.5f);
        swatchRect.anchoredPosition = new Vector2(10f, 0f);
        swatchRect.sizeDelta = new Vector2(19f, 19f);
        row.swatchImage = swatchObject.GetComponent<Image>();
        row.swatchImage.sprite = whiteSwatchSprite;
        row.swatchImage.raycastTarget = false;

        row.nameLabel = CreateText("Pathogen Name", visualObject.transform, row.displayName, 14f,
            FontStyles.Normal, Color.white, TextAlignmentOptions.Left);
        row.nameLabel.rectTransform.anchorMin = new Vector2(0f, 0f);
        row.nameLabel.rectTransform.anchorMax = new Vector2(0.7f, 1f);
        row.nameLabel.rectTransform.offsetMin = new Vector2(38f, 2f);
        row.nameLabel.rectTransform.offsetMax = new Vector2(-2f, -2f);
        row.nameLabel.textWrappingMode = TextWrappingModes.NoWrap;
        row.nameLabel.overflowMode = TextOverflowModes.Ellipsis;

        row.statusLabel = CreateText("Infection Status", visualObject.transform, "Pending", 12f,
            FontStyles.Bold, Color.white, TextAlignmentOptions.Right);
        row.statusLabel.rectTransform.anchorMin = new Vector2(0.7f, 0f);
        row.statusLabel.rectTransform.anchorMax = Vector2.one;
        row.statusLabel.rectTransform.offsetMin = new Vector2(0f, 2f);
        row.statusLabel.rectTransform.offsetMax = new Vector2(-10f, -2f);
        row.statusLabel.textWrappingMode = TextWrappingModes.NoWrap;
    }

    private GameObject CreateUiObject(string objectName, Transform parent)
    {
        GameObject uiObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        uiObject.transform.SetParent(parent, false);
        return uiObject;
    }

    private TextMeshProUGUI CreateText(string objectName, Transform parent, string value, float fontSize,
        FontStyles fontStyle, Color color, TextAlignmentOptions alignment)
    {
        GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);
        TextMeshProUGUI label = textObject.GetComponent<TextMeshProUGUI>();
        label.font = panelFont != null ? panelFont : TMP_Settings.defaultFontAsset;
        label.fontSize = fontSize;
        label.fontStyle = fontStyle;
        label.color = color;
        label.alignment = alignment;
        label.raycastTarget = false;
        label.text = value;
        return label;
    }

    private static Color GetPathogenColor(InfectionPathogenType pathogenType)
    {
        switch (pathogenType)
        {
            case InfectionPathogenType.Viral:
                return ViralColor;
            case InfectionPathogenType.Fungal:
                return FungalColor;
            case InfectionPathogenType.Allergen:
                return AllergenColor;
            case InfectionPathogenType.Parasite:
                return ParasiteColor;
            default:
                return BacterialColor;
        }
    }

    private void ApplyRowStatusVisuals(RowView row)
    {
        if (row == null || row.backgroundImage == null || row.swatchImage == null || row.nameLabel == null || row.statusLabel == null)
            return;

        Color pathogenColor = row.isMutated ? MutatedColor : GetPathogenColor(row.pathogenType);
        row.nameLabel.color = row.isMutated ? MutatedColor : Color.white;

        switch (row.status)
        {
            case RowStatus.Ongoing:
                row.statusLabel.text = "Ongoing";
                row.backgroundImage.color = OngoingRowColor;
                row.swatchImage.color = pathogenColor;
                row.statusLabel.color = AccentColor;
                break;
            case RowStatus.Tagged:
                row.statusLabel.text = "TAGGED";
                row.backgroundImage.color = DefaultRowColor;
                row.swatchImage.color = TaggedColor;
                row.statusLabel.color = TaggedColor;
                break;
            case RowStatus.Contained:
                row.statusLabel.text = "CONTAINED";
                row.backgroundImage.color = OngoingRowColor;
                row.swatchImage.color = pathogenColor;
                row.statusLabel.color = AccentColor;
                break;
            case RowStatus.Resolved:
                row.statusLabel.text = "Resolved";
                row.backgroundImage.color = ResolvedColor;
                row.swatchImage.color = pathogenColor;
                row.statusLabel.color = Color.white;
                break;
            case RowStatus.Failed:
                row.statusLabel.text = "Failed";
                row.backgroundImage.color = failedColor;
                row.swatchImage.color = pathogenColor;
                row.statusLabel.color = Color.white;
                break;
            default:
                row.statusLabel.text = "Pending";
                row.backgroundImage.color = DefaultRowColor;
                row.swatchImage.color = pathogenColor;
                row.statusLabel.color = Color.white;
                break;
        }
    }



    private void UpdateRows(float gameplayDeltaTime)
    {
        for (int index = rows.Count - 1; index >= 0; index--)
        {
            RowView row = rows[index];
            if (row.rootObject == null)
            {
                rows.RemoveAt(index);
                continue;
            }

            if (gameplayDeltaTime > 0f)
            {
                Vector2 currentPosition = row.visualRect.anchoredPosition;
                Vector2 targetPosition = new Vector2(0f, row.targetY);
                row.visualRect.anchoredPosition = Vector2.MoveTowards(currentPosition, targetPosition, RowSlideSpeed * gameplayDeltaTime);

                if (row.status == RowStatus.Resolved || row.status == RowStatus.Failed)
                {
                    row.resolvedElapsed += gameplayDeltaTime;
                    if (row.resolvedElapsed >= ResolvedFlashDuration)
                    {
                        float fadeProgress = Mathf.Clamp01((row.resolvedElapsed - ResolvedFlashDuration) / ResolvedFadeDuration);
                        row.canvasGroup.alpha = 1f - fadeProgress;
                    }
                    if (row.resolvedElapsed >= ResolvedFlashDuration + ResolvedFadeDuration)
                    {
                        Destroy(row.rootObject);
                        Destroy(row.visualRect.gameObject);
                        rows.RemoveAt(index);
                        ReflowRows();
                        continue;
                    }
                }

                row.visualCanvasGroup.alpha = row.canvasGroup.alpha;
            }
        }
    }

    private void ReflowRows()
    {
        for (int index = 0; index < rows.Count; index++)
            rows[index].targetY = -index * (RowHeight + RowSpacing);
    }
}
