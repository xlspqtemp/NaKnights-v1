using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Builds the Codex Cell Units hex grid and 3D unit detail view.</summary>
public sealed class CodexCellUnitsPageUI : MonoBehaviour
{
    private const string PreviewResourceFolder = "CodexUnits/";
    private const float HexTextureWidth = 256f;
    private const float HexTextureHeight = 224f;
    private const float HexSizeIncrease = 1.5f;
    private const float GridTopClearance = 64f;
    private const float GridBottomClearance = 20f;
    private const float PreviewTextureWidth = 640f;
    private const float PreviewTextureHeight = 960f;
    private const float PreviewFieldOfView = 34f;
    private const float PreviewFramePadding = 1.12f;
    private const float PreviewModelZoomMultiplier = 2f;
    private const float RotationSensitivity = 0.45f;
    private static readonly Color DetailBackdropColor = new Color(0f, 0f, 0f, 0.9f);
    private static readonly Color HexFill = new Color(0.005f, 0.09f, 0.095f, 0.96f);
    private static readonly Color HexOutline = new Color(0.001f, 0.008f, 0.012f, 1f);
    private static readonly Color HoverCyan = new Color(0.02f, 0.9f, 1f, 1f);
    private static readonly Color PanelColor = new Color(0.0f, 0.34f, 0.32f, 0.98f);
    private static readonly Color PanelInnerColor = new Color(0.0f, 0.22f, 0.21f, 0.97f);
    private static Sprite normalHexSprite;
    private static Sprite hoveredHexSprite;
    private const int NeutrophilVariant = 0;
    private static readonly string[] InnateVariantNames = { "NEUTROPHIL", "BASOPHIL", "EOSINOPHIL" };
    private static readonly string[] InnateVariantDescriptions =
    {
        "The most abundant white blood cell and the first to arrive at an infection. It swallows bacteria and fungi through phagocytosis and dies within a day or so, which is why pus is largely made of dead neutrophils. In the game, it's your fast, short-lived first responder against bacteria and fungi.",
        "The rarest white blood cell, it releases histamine and other chemicals that trigger inflammation and bring more immune cells to the scene. This is also the cell behind the sneezing and itching of allergic reactions. In the game, it's your pick for allergens, where the goal is calming an overreaction rather than killing an invader.",
        "A granulocyte that specializes in parasites like worms, which are too large to swallow. Instead, it releases toxic chemicals directly onto the parasite to damage it. In the game, it's your best match against parasites such as Pinworm and Giardia."
    };
    private static readonly Color[] InnateVariantColors =
    {
        Color.white,
        new Color(0.53f, 0.42f, 1f, 1f),
        new Color(1f, 0.34f, 0.18f, 1f)
    };
    private static readonly int BaseColorPropertyId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorPropertyId = Shader.PropertyToID("_Color");
    private static readonly int TintPropertyId = Shader.PropertyToID("_Tint");
    private static readonly UnitDefinition[] Units =
    {
        new UnitDefinition("WBC", "WBCAnimatedPreview", "WBC HEADSHOT ICON", "Neutrophil", "Idle", Vector3.zero, 1f, new Vector3(0f, 180f, 0f),
            InnateVariantDescriptions[NeutrophilVariant]),
        new UnitDefinition("B CELL", "BCellAnimatedPreview", "B cell headshot icon", "BCell", "Idle", Vector3.zero, 1f, new Vector3(0f, 180f, 0f),
            "The cell that produces antibodies, proteins that latch onto a specific pathogen and tag it so other cells can destroy it (opsonization). It takes days to ramp up, but memory B cells remain afterward so the next response is faster. In the game, it's your specialist against bacteria that tags them for destruction."),
        new UnitDefinition("KILLER T CELL", "KillerTCellAnimatedRig", "Killet t cell headshot icon", "KillerTCell", "Idle", new Vector3(0f, 0.1f, 0f), 1.8f, new Vector3(0f, 180f, 0f),
            "A specialized cell that finds your own cells that have been infected by a virus and destroys them. Each killer T cell recognizes only one specific antigen, like a key that fits a single lock. In the game, you train one from a collected antigen, and it clears only its matching virus."),
        new UnitDefinition("MACROPHAGE", "MacrophageAnimatedPreview", "Macrophage Headshot icon", "Macrophage", "Warrior idle", Vector3.zero, 1f, new Vector3(0f, 180f, 0f),
            "A large, long-lived cell that engulfs pathogens and cleans up dead cells and debris. It also sends chemical signals that call other immune cells in and shows pieces of the pathogen to T cells. In the game, it's a tougher, more versatile fighter than the neutrophil and is needed to contain viruses."),
        new UnitDefinition("PLATELET", "PlateletDrone", "Platelet drone icon", "PlateletDrone", "Weaving", new Vector3(0f, 0.05f, 0f), 1.3f, new Vector3(0f, 180f, 0f),
            "Platelets are not whole cells but small fragments of larger cells made in the bone marrow. When you're injured, they rush to the wound, stick together to form a plug, and start clotting to stop bleeding and block pathogens from getting in. In the game, they deploy automatically as drones to the wound repair QTE."),
        new UnitDefinition("DENDRITIC", "Dendritic", "Dentritic icon", "Dendritic", "Scene", new Vector3(0f, 0.1f, 0f), 1.5f, new Vector3(0f, 180f, 0f),
            "A scout cell that samples pathogens at the infection site, then carries pieces of them (antigens) to the lymph nodes. There it shows them to T cells, which is how the body learns exactly what to hunt. In the game, it's the cell doing the 2-3 day research after you contain a virus, which rewards you with an antigen.")
    };

    private sealed class UnitDefinition
    {
        public readonly string Label;
        public readonly string PrefabResource;
        public readonly string IconResource;
        public readonly string ControllerResource;
        public readonly string IdleState;
        public readonly Vector3 PositionOffset;
        public readonly float Scale;
        public readonly Vector3 Rotation;
        public readonly string Description;

        public UnitDefinition(string label, string prefabResource, string iconResource, string controllerResource,
            string idleState, Vector3 positionOffset, float scale, Vector3 rotation, string description)
        {
            Label = label;
            PrefabResource = prefabResource;
            IconResource = iconResource;
            ControllerResource = controllerResource;
            IdleState = idleState;
            PositionOffset = positionOffset;
            Scale = scale;
            Rotation = rotation;
            Description = description;
        }
    }

    private RectTransform pageRect;
    private GameObject detailRoot;
    private RectTransform detailRect;
    private TextMeshProUGUI unitTitle;
    private TextMeshProUGUI unitDescriptionHeader;
    private TextMeshProUGUI unitDescription;
    private RectTransform modelPanelRect;
    private RectTransform infoPanelRect;
    private RectTransform variantSelectorRect;
    private readonly Button[] innateVariantButtons = new Button[3];
    private readonly Image[] innateVariantButtonImages = new Image[3];
    private readonly TextMeshProUGUI[] innateVariantButtonLabels = new TextMeshProUGUI[3];
    private MaterialPropertyBlock modelTintPropertyBlock;
    private int selectedInnateVariant = NeutrophilVariant;
    private float detailPanelWidth;
    private float detailPanelHeight;
    private float detailPanelPad;
    private float detailHeaderHeight;
    private float detailModelWidth;
    private float detailInfoX;
    private float detailInfoWidth;
    private float detailCloseHeight;
    private GameObject modelHost;
    private Camera previewCamera;
    private RenderTexture previewTexture;
    private RawImage previewImage;
    private GameObject currentModel;
    private int selectedUnitIndex;
    private float canvasWidth;
    private float canvasHeight;
    private float sidebarWidth;
    private bool draggingModel;
    private Vector2 previousPointerPosition;
    private readonly List<Button> unitButtons = new List<Button>();
    private readonly List<Image> hexBackgrounds = new List<Image>();

    /// <summary>Initializes the Cell Units interface for the given Codex canvas.</summary>
    public void Initialize(RectTransform codexRoot, float width, float height, float sidebar)
    {
        pageRect = codexRoot;
        canvasWidth = width;
        canvasHeight = height;
        sidebarWidth = sidebar;
        modelTintPropertyBlock = new MaterialPropertyBlock();
        BuildGrid();
        BuildDetailView();
    }

    /// <summary>Returns to the unit grid and closes any open model detail view.</summary>
    public void ResetDetailView()
    {
        if (detailRoot != null && detailRoot.activeSelf)
            HideUnitDetail();
    }

    private void BuildGrid()
    {
        unitButtons.Clear();
        hexBackgrounds.Clear();
        float contentLeft = sidebarWidth + 22f;
        float contentWidth = canvasWidth - contentLeft - 22f;
        float desiredCellWidth = Mathf.Min(contentWidth / 3.4f, canvasHeight * 0.28f) * HexSizeIncrease;
        float cellHeightRatio = HexTextureHeight / HexTextureWidth;
        float maxCellWidthByHeight = Mathf.Max(1f,
            (canvasHeight - GridTopClearance - GridBottomClearance) / (3f * cellHeightRatio));
        float maxCellWidthByWidth = Mathf.Max(1f, contentWidth / 2.5f);
        float cellWidth = Mathf.Min(desiredCellWidth, maxCellWidthByHeight, maxCellWidthByWidth);
        float cellHeight = cellWidth * cellHeightRatio;
        float startX = contentLeft + (contentWidth - cellWidth * 2.5f) * 0.5f - cellWidth * 0.25f;
        float gridHeight = cellHeight * 3f;
        float startY = Mathf.Max(GridTopClearance, (canvasHeight - gridHeight) * 0.5f);
        Vector2[] offsets =
        {
            new Vector2(1f, 0f), new Vector2(0.25f, 0.5f), new Vector2(1.75f, 0.5f),
            new Vector2(0.25f, 1.5f), new Vector2(1.75f, 1.5f), new Vector2(1f, 2f)
        };

        for (int index = 0; index < Units.Length; index++)
        {
            int unitIndex = index;
            float x = startX + offsets[index].x * cellWidth;
            float y = startY + offsets[index].y * cellHeight;
            GameObject hexObject = new GameObject("Cell Unit Hex " + Units[index].Label,
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(EventTrigger));
            hexObject.transform.SetParent(pageRect, false);
            RectTransform hexRect = hexObject.GetComponent<RectTransform>();
            SetTopLeftRect(hexRect, x, y, cellWidth, cellHeight);
            Image hexImage = hexObject.GetComponent<Image>();
            hexImage.sprite = CreateHexSprite(false);
            hexImage.type = Image.Type.Simple;
            hexImage.preserveAspect = false;
            hexImage.raycastTarget = true;
            Button hexButton = hexObject.GetComponent<Button>();
            hexButton.targetGraphic = hexImage;
            hexButton.transition = Selectable.Transition.None;
            hexButton.onClick.AddListener(() => ShowUnitDetail(unitIndex));
            AddHoverEvents(hexObject, hexImage);

            Image icon = CreateImage(hexObject.transform, "Unit Icon", "UI/" + Units[index].IconResource);
            RectTransform iconRect = icon.rectTransform;
            iconRect.anchorMin = new Vector2(0.5f, 0.5f);
            iconRect.anchorMax = new Vector2(0.5f, 0.5f);
            iconRect.pivot = new Vector2(0.5f, 0.5f);
            iconRect.anchoredPosition = Vector2.zero;
            iconRect.sizeDelta = new Vector2(cellWidth * 0.55f, cellHeight * 0.55f);
            icon.preserveAspect = true;
            icon.raycastTarget = false;
            unitButtons.Add(hexButton);
            hexBackgrounds.Add(hexImage);
        }
    }

    private void BuildDetailView()
    {
        detailRoot = new GameObject("Cell Unit Detail Overlay", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        detailRoot.transform.SetParent(pageRect, false);
        detailRect = detailRoot.GetComponent<RectTransform>();
        SetFullRect(detailRect);
        Image backdrop = detailRoot.GetComponent<Image>();
        backdrop.color = DetailBackdropColor;
        backdrop.raycastTarget = true;

        float panelWidth = Mathf.Min(canvasWidth - 40f, canvasWidth * 0.84f);
        float panelHeight = Mathf.Min(canvasHeight - 40f, canvasHeight * 0.88f);
        float panelX = (canvasWidth - panelWidth) * 0.5f;
        float panelY = (canvasHeight - panelHeight) * 0.5f;
        GameObject panel = CreateImageObject("Cell Unit Detail Panel", detailRoot.transform);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        SetTopLeftRect(panelRect, panelX, panelY, panelWidth, panelHeight);
        panel.GetComponent<Image>().color = PanelColor;

        float pad = Mathf.Max(8f, panelWidth * 0.008f);
        float headerHeight = Mathf.Clamp(panelHeight * 0.14f, 56f, 94f);
        float modelWidth = panelWidth * 0.29f;
        detailPanelWidth = panelWidth;
        detailPanelHeight = panelHeight;
        detailPanelPad = pad;
        detailHeaderHeight = headerHeight;
        detailModelWidth = modelWidth;
        detailCloseHeight = Mathf.Clamp(panelHeight * 0.09f, 52f, 76f);
        detailInfoX = modelWidth + pad * 1.5f;
        detailInfoWidth = panelWidth - detailInfoX - pad;

        unitTitle = CreateText(panel.transform, "Cell Unit Name", string.Empty, 46f, Color.white, TextAlignmentOptions.Left, FontStyles.Bold);
        TMP_FontAsset bankGothicFont = Resources.Load<TMP_FontAsset>("BankGothicMediumSDF");
        if (bankGothicFont != null)
            unitTitle.font = bankGothicFont;
        SetTopLeftRect(unitTitle.rectTransform, pad, 4f, modelWidth, headerHeight - 8f);

        GameObject modelPanel = CreateImageObject("Unit Model Preview Panel", panel.transform);
        modelPanelRect = modelPanel.GetComponent<RectTransform>();
        modelPanel.GetComponent<Image>().color = PanelInnerColor;
        GameObject infoPanel = CreateImageObject("Unit Information Panel", panel.transform);
        infoPanelRect = infoPanel.GetComponent<RectTransform>();
        infoPanel.GetComponent<Image>().color = PanelInnerColor;
        SetDetailBodyLayout(false);

        unitDescriptionHeader = CreateText(infoPanel.transform, "Unit Description Header",
            "CELL PROFILE", 24f, new Color(0.22f, 0.83f, 0.82f, 1f),
            TextAlignmentOptions.TopLeft, FontStyles.Bold);
        SetTopLeftRect(unitDescriptionHeader.rectTransform, 36f, 32f, detailInfoWidth - 72f, 38f);
        unitDescription = CreateText(infoPanel.transform, "Unit Description", string.Empty, 30f,
            Color.white, TextAlignmentOptions.TopLeft, FontStyles.Normal);
        unitDescription.textWrappingMode = TextWrappingModes.Normal;
        unitDescription.lineSpacing = 8f;
        unitDescription.enableAutoSizing = true;
        unitDescription.fontSizeMin = 19f;
        unitDescription.fontSizeMax = 30f;
        if (bankGothicFont != null)
            unitDescription.font = bankGothicFont;
        SetTopLeftRect(unitDescription.rectTransform, 36f, 84f, detailInfoWidth - 72f,
            infoPanelRect.rect.height - 116f);
        CreateInnateVariantSelector(panel.transform, panelWidth, headerHeight, pad, bankGothicFont);

        float closeWidth = Mathf.Clamp(panelWidth * 0.23f, 160f, 230f);
        float closeHeight = detailCloseHeight;

        modelHost = new GameObject("Codex Unit Preview World");
        modelHost.transform.SetParent(detailRoot.transform, false);
        GameObject previewSurface = new GameObject("Unit Model Render", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
        previewSurface.transform.SetParent(modelPanel.transform, false);
        RectTransform previewRect = previewSurface.GetComponent<RectTransform>();
        previewRect.anchorMin = Vector2.zero;
        previewRect.anchorMax = Vector2.one;
        previewRect.offsetMin = new Vector2(4f, 4f);
        previewRect.offsetMax = new Vector2(-4f, -4f);
        previewImage = previewSurface.GetComponent<RawImage>();
        previewImage.raycastTarget = true;
        AddModelDragEvents(previewSurface);
        modelPanel.transform.SetAsLastSibling();
        CreatePreviewCamera();

        Button nextButton = CreateButton(panel.transform, "Next Cell Unit", "▶", Color.clear, 48f);
        RectTransform nextRect = nextButton.GetComponent<RectTransform>();
        SetTopLeftRect(nextRect, panelWidth - 88f, 4f, 76f, headerHeight - 8f);
        nextButton.onClick.AddListener(ShowNextUnit);
        Button closeButton = CreateButton(panel.transform, "Cell Unit Detail Close", "CLOSE", new Color(0.91f, 0.035f, 0.09f, 1f), 20f);
        TextMeshProUGUI closeLabel = closeButton.GetComponentInChildren<TextMeshProUGUI>();
        if (closeLabel != null && bankGothicFont != null)
            closeLabel.font = bankGothicFont;
        SetTopLeftRect(closeButton.GetComponent<RectTransform>(), panelWidth - closeWidth - pad,
            panelHeight - closeHeight - 4f, closeWidth, closeHeight);
        closeButton.onClick.AddListener(HideUnitDetail);
        detailRoot.SetActive(false);
        previewCamera.enabled = false;
    }

    private void CreateInnateVariantSelector(Transform panel, float panelWidth, float headerHeight, float pad,
        TMP_FontAsset bankGothicFont)
    {
        GameObject selectorObject = new GameObject("WBC Subtype Selector", typeof(RectTransform));
        selectorObject.transform.SetParent(panel, false);
        variantSelectorRect = selectorObject.GetComponent<RectTransform>();
        float selectorWidth = panelWidth - pad * 2f;
        float gap = 12f;
        float buttonWidth = (selectorWidth - gap * 2f) / InnateVariantNames.Length;

        for (int index = 0; index < InnateVariantNames.Length; index++)
        {
            int variantIndex = index;
            Button variantButton = CreateButton(variantSelectorRect, "WBC Variant " + InnateVariantNames[index],
                InnateVariantNames[index], InnateVariantColors[index], 20f);
            RectTransform buttonRect = variantButton.GetComponent<RectTransform>();
            SetTopLeftRect(buttonRect, index * (buttonWidth + gap), 0f, buttonWidth, 46f);
            TextMeshProUGUI buttonLabel = variantButton.GetComponentInChildren<TextMeshProUGUI>();
            if (buttonLabel != null && bankGothicFont != null)
                buttonLabel.font = bankGothicFont;
            innateVariantButtonLabels[index] = buttonLabel;
            variantButton.onClick.AddListener(() => SelectInnateVariant(variantIndex));
            innateVariantButtons[index] = variantButton;
            innateVariantButtonImages[index] = variantButton.GetComponent<Image>();
        }

        variantSelectorRect.gameObject.SetActive(false);
    }

    private void SetDetailBodyLayout(bool showVariantSelector)
    {
        if (modelPanelRect == null || infoPanelRect == null)
            return;

        float selectorHeight = showVariantSelector ? 58f : 0f;
        float bodyY = detailHeaderHeight + selectorHeight;
        float bodyHeight = detailPanelHeight - bodyY - detailCloseHeight - 20f;
        SetTopLeftRect(modelPanelRect, detailPanelPad, bodyY, detailModelWidth, bodyHeight);
        SetTopLeftRect(infoPanelRect, detailInfoX, bodyY, detailInfoWidth, bodyHeight);

        if (unitDescriptionHeader != null)
            SetTopLeftRect(unitDescriptionHeader.rectTransform, 36f, 32f, detailInfoWidth - 72f, 38f);
        if (unitDescription != null)
            SetTopLeftRect(unitDescription.rectTransform, 36f, 84f, detailInfoWidth - 72f,
                Mathf.Max(1f, bodyHeight - 116f));
        if (variantSelectorRect != null)
        {
            SetTopLeftRect(variantSelectorRect, detailPanelPad, detailHeaderHeight + 6f,
                detailPanelWidth - detailPanelPad * 2f, 46f);
            variantSelectorRect.gameObject.SetActive(showVariantSelector);
        }
    }

    private void SelectInnateVariant(int variantIndex)
    {
        selectedInnateVariant = Mathf.Clamp(variantIndex, 0, InnateVariantNames.Length - 1);
        RefreshInnateVariantSelection();
        ApplyInnateVariantModelTint();
    }

    private void RefreshInnateVariantSelection()
    {
        if (selectedUnitIndex != 0 || unitTitle == null || unitDescription == null)
            return;

        unitTitle.text = InnateVariantNames[selectedInnateVariant];
        unitDescription.text = InnateVariantDescriptions[selectedInnateVariant];
        for (int index = 0; index < innateVariantButtonImages.Length; index++)
        {
            Image buttonImage = innateVariantButtonImages[index];
            if (buttonImage == null)
                continue;

            Color selectedColor = InnateVariantColors[index];
            bool isSelected = index == selectedInnateVariant;
            buttonImage.color = isSelected ? selectedColor :
                Color.Lerp(selectedColor, new Color(0.005f, 0.06f, 0.08f, 1f), 0.55f);
            if (innateVariantButtonLabels[index] != null)
                innateVariantButtonLabels[index].color = isSelected && selectedColor.maxColorComponent > 0.96f
                    ? new Color(0.005f, 0.06f, 0.08f, 1f)
                    : Color.white;
        }
    }

    private void ApplyInnateVariantModelTint()
    {
        if (selectedUnitIndex != 0 || currentModel == null)
            return;

        Color tint = InnateVariantColors[selectedInnateVariant];
        foreach (Renderer renderer in currentModel.GetComponentsInChildren<Renderer>(true))
        {
            Material[] materials = renderer.sharedMaterials;
            for (int materialIndex = 0; materialIndex < materials.Length; materialIndex++)
            {
                Material material = materials[materialIndex];
                if (material == null)
                    continue;

                renderer.GetPropertyBlock(modelTintPropertyBlock, materialIndex);
                if (material.HasProperty(BaseColorPropertyId))
                {
                    modelTintPropertyBlock.SetColor(BaseColorPropertyId,
                        material.GetColor(BaseColorPropertyId) * tint);
                    renderer.SetPropertyBlock(modelTintPropertyBlock, materialIndex);
                }
                else if (material.HasProperty(ColorPropertyId))
                {
                    modelTintPropertyBlock.SetColor(ColorPropertyId,
                        material.GetColor(ColorPropertyId) * tint);
                    renderer.SetPropertyBlock(modelTintPropertyBlock, materialIndex);
                }
                else if (material.HasProperty(TintPropertyId))
                {
                    modelTintPropertyBlock.SetColor(TintPropertyId,
                        material.GetColor(TintPropertyId) * tint);
                    renderer.SetPropertyBlock(modelTintPropertyBlock, materialIndex);
                }
            }
        }
    }

    private void CreatePreviewCamera()
    {
        GameObject cameraObject = new GameObject("Codex Unit Preview Camera", typeof(Camera));
        cameraObject.transform.SetParent(modelHost.transform, false);
        cameraObject.transform.localPosition = new Vector3(0f, 1.15f, -4.8f);
        cameraObject.transform.localRotation = Quaternion.Euler(10f, 0f, 0f);
        previewCamera = cameraObject.GetComponent<Camera>();
        previewCamera.clearFlags = CameraClearFlags.SolidColor;
        previewCamera.backgroundColor = new Color(0.0f, 0.22f, 0.21f, 1f);
        previewCamera.fieldOfView = PreviewFieldOfView;
        previewCamera.nearClipPlane = 0.03f;
        previewCamera.farClipPlane = 80f;
        previewCamera.depth = 20f;
        previewCamera.cullingMask = 1 << 31;
        previewCamera.allowHDR = true;
        previewCamera.allowMSAA = true;
        previewTexture = new RenderTexture((int)PreviewTextureWidth, (int)PreviewTextureHeight, 16, RenderTextureFormat.ARGB32)
        {
            name = "Codex Unit Preview Render Texture",
            hideFlags = HideFlags.DontSave
        };
        previewTexture.Create();
        previewCamera.targetTexture = previewTexture;
        previewImage.texture = previewTexture;
        CreatePreviewLight("Codex Unit Key Light", new Vector3(34f, -28f, 0f), 1.4f);
        CreatePreviewLight("Codex Unit Fill Light", new Vector3(-24f, 150f, 0f), 0.8f);
    }

    private void CreatePreviewLight(string lightName, Vector3 rotation, float intensity)
    {
        GameObject lightObject = new GameObject(lightName, typeof(Light));
        lightObject.transform.SetParent(modelHost.transform, false);
        lightObject.transform.localRotation = Quaternion.Euler(rotation);
        Light previewLight = lightObject.GetComponent<Light>();
        previewLight.type = LightType.Directional;
        previewLight.intensity = intensity;
        previewLight.cullingMask = 1 << 31;
    }

    private void ShowUnitDetail(int unitIndex)
    {
        selectedUnitIndex = Mathf.Clamp(unitIndex, 0, Units.Length - 1);
        if (previewCamera != null)
            previewCamera.enabled = true;
        bool isInnateUnit = selectedUnitIndex == 0;
        SetDetailBodyLayout(isInnateUnit);
        unitTitle.text = isInnateUnit ? InnateVariantNames[selectedInnateVariant] : Units[selectedUnitIndex].Label;
        if (unitDescription != null)
            unitDescription.text = isInnateUnit
                ? InnateVariantDescriptions[selectedInnateVariant]
                : Units[selectedUnitIndex].Description;
        detailRoot.SetActive(true);
        detailRoot.transform.SetAsLastSibling();
        pageRect.SetAsLastSibling();
        detailRoot.transform.SetAsLastSibling();
        RefreshInnateVariantSelection();
        SpawnPreviewModel();
    }

    private void ShowNextUnit()
    {
        ShowUnitDetail((selectedUnitIndex + 1) % Units.Length);
    }

    private void HideUnitDetail()
    {
        if (currentModel != null)
        {
            Destroy(currentModel);
            currentModel = null;
        }
        if (previewCamera != null)
            previewCamera.enabled = false;
        detailRoot.SetActive(false);
    }

    private void SpawnPreviewModel()
    {
        if (currentModel != null)
            Destroy(currentModel);
        UnitDefinition unit = Units[selectedUnitIndex];
        GameObject prefab = Resources.Load<GameObject>(PreviewResourceFolder + unit.PrefabResource);
        if (prefab == null)
        {
            Debug.LogWarning("Codex unit preview prefab not found in Resources: " + unit.PrefabResource);
            return;
        }

        currentModel = Instantiate(prefab, modelHost.transform);
        currentModel.name = unit.Label + " Codex Preview Model";
        currentModel.layer = 31;
        foreach (Transform child in currentModel.GetComponentsInChildren<Transform>(true))
            child.gameObject.layer = 31;
        RemovePreviewGameplayComponents(currentModel);
        Transform modelTransform = currentModel.transform;
        modelTransform.localPosition = unit.PositionOffset;
        modelTransform.localRotation = Quaternion.Euler(unit.Rotation);
        modelTransform.localScale = Vector3.one * unit.Scale;
        RuntimeAnimatorController controller = Resources.Load<RuntimeAnimatorController>(PreviewResourceFolder + unit.ControllerResource);
        Animator[] animators = currentModel.GetComponentsInChildren<Animator>(true);
        int idleStateHash = Animator.StringToHash("Base Layer." + unit.IdleState);
        foreach (Animator animator in animators)
        {
            if (controller != null)
                animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            animator.speed = 1f;
            animator.enabled = true;
            animator.Rebind();
            foreach (AnimatorControllerParameter parameter in animator.parameters)
            {
                if (parameter.type == AnimatorControllerParameterType.Trigger)
                    animator.ResetTrigger(parameter.name);
                else if (parameter.type == AnimatorControllerParameterType.Bool)
                    animator.SetBool(parameter.name, false);
            }
            if (animator.runtimeAnimatorController != null && animator.HasState(0, idleStateHash))
            {
                float idlePreviewTime = unit.Label == "MACROPHAGE" ? 0.15f : 0f;
                animator.Play(idleStateHash, 0, idlePreviewTime);
            }
            else
                Debug.LogWarning("Codex unit idle state is unavailable: " + unit.Label + " / " + unit.IdleState);
            animator.Update(0.1f);
        }
        StartCoroutine(InitializePreviewIdle(currentModel, idleStateHash));
        FitCameraToModel(currentModel);
        ApplyInnateVariantModelTint();
    }

    private IEnumerator InitializePreviewIdle(GameObject preview, int idleStateHash)
    {
        yield return null;
        if (preview == null || preview != currentModel)
            yield break;

        Animator[] animators = preview.GetComponentsInChildren<Animator>(true);
        foreach (Animator animator in animators)
        {
            if (!animator.enabled || animator.runtimeAnimatorController == null || !animator.HasState(0, idleStateHash))
                continue;
            foreach (AnimatorControllerParameter parameter in animator.parameters)
            {
                if (parameter.type == AnimatorControllerParameterType.Trigger)
                    animator.ResetTrigger(parameter.name);
                else if (parameter.type == AnimatorControllerParameterType.Bool)
                    animator.SetBool(parameter.name, false);
            }
            float idlePreviewTime = animator.runtimeAnimatorController.name == "MacrophageController" ? 0.15f : 0f;
            animator.Play(idleStateHash, 0, idlePreviewTime);
            animator.Update(0.1f);
        }
        yield return null;
        if (preview != null && preview == currentModel)
            FitCameraToModel(preview);
    }

    private void RemovePreviewGameplayComponents(GameObject preview)
    {
        foreach (Behaviour behaviour in preview.GetComponentsInChildren<Behaviour>(true))
        {
            if (!(behaviour is Animator))
                Destroy(behaviour);
        }
        foreach (Collider collider in preview.GetComponentsInChildren<Collider>(true))
            Destroy(collider);
        foreach (Rigidbody body in preview.GetComponentsInChildren<Rigidbody>(true))
            Destroy(body);
    }

    private void FitCameraToModel(GameObject preview)
    {
        Renderer[] renderers = preview.GetComponentsInChildren<Renderer>(true);
        bool hasVisibleRenderer = false;
        Bounds bounds = new Bounds();
        foreach (Renderer renderer in renderers)
        {
            if (!renderer.enabled || !renderer.gameObject.activeInHierarchy)
                continue;
            if (!hasVisibleRenderer)
            {
                bounds = renderer.bounds;
                hasVisibleRenderer = true;
            }
            else
            {
                bounds.Encapsulate(renderer.bounds);
            }
        }
        if (!hasVisibleRenderer)
        {
            Debug.LogWarning("Codex unit model has no active renderers: " + preview.name);
            return;
        }

        Vector3 center = bounds.center;
        float radius = Mathf.Max(bounds.extents.magnitude, 0.15f);
        float verticalHalfAngle = PreviewFieldOfView * Mathf.Deg2Rad * 0.5f;
        float aspect = PreviewTextureWidth / PreviewTextureHeight;
        float horizontalHalfAngle = Mathf.Atan(Mathf.Tan(verticalHalfAngle) * aspect);
        float limitingHalfAngle = Mathf.Min(verticalHalfAngle, horizontalHalfAngle);
        float cameraDistance = radius * PreviewFramePadding /
            Mathf.Sin(limitingHalfAngle) / PreviewModelZoomMultiplier;
        previewCamera.transform.position = center + Vector3.back * cameraDistance;
        previewCamera.transform.LookAt(center, Vector3.up);
        previewCamera.nearClipPlane = Mathf.Max(0.01f, cameraDistance - radius * 1.5f);
        previewCamera.farClipPlane = cameraDistance + radius * 2f;
    }

    private void RotateModel(Vector2 pointerDelta)
    {
        if (currentModel != null)
            currentModel.transform.Rotate(Vector3.up, -pointerDelta.x * RotationSensitivity, Space.World);
    }

    private void BeginModelDrag(PointerEventData eventData)
    {
        draggingModel = true;
        previousPointerPosition = eventData.position;
    }

    private void EndModelDrag()
    {
        draggingModel = false;
    }

    private void Update()
    {
        if (draggingModel && currentModel != null && Input.GetMouseButton(0))
        {
            Vector2 currentPointerPosition = Input.mousePosition;
            RotateModel(currentPointerPosition - previousPointerPosition);
            previousPointerPosition = currentPointerPosition;
        }
        else if (draggingModel)
        {
            EndModelDrag();
        }
    }

    private void AddModelDragEvents(GameObject target)
    {
        EventTrigger trigger = target.GetComponent<EventTrigger>();
        if (trigger == null)
            trigger = target.AddComponent<EventTrigger>();
        trigger.triggers = new List<EventTrigger.Entry>();
        EventTrigger.Entry pointerDown = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
        pointerDown.callback.AddListener(data => BeginModelDrag((PointerEventData)data));
        trigger.triggers.Add(pointerDown);
        EventTrigger.Entry pointerUp = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
        pointerUp.callback.AddListener(_ => EndModelDrag());
        trigger.triggers.Add(pointerUp);
        EventTrigger.Entry pointerExit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
        pointerExit.callback.AddListener(_ => EndModelDrag());
        trigger.triggers.Add(pointerExit);
    }

    private void AddHoverEvents(GameObject target, Image background)
    {
        EventTrigger trigger = target.GetComponent<EventTrigger>();
        trigger.triggers = new List<EventTrigger.Entry>();
        EventTrigger.Entry enter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
        enter.callback.AddListener(_ => background.sprite = CreateHexSprite(true));
        trigger.triggers.Add(enter);
        EventTrigger.Entry exit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
        exit.callback.AddListener(_ => background.sprite = CreateHexSprite(false));
        trigger.triggers.Add(exit);
    }

    private Sprite CreateHexSprite(bool hovered)
    {
        if (hovered && hoveredHexSprite != null)
            return hoveredHexSprite;
        if (!hovered && normalHexSprite != null)
            return normalHexSprite;
        int width = (int)HexTextureWidth;
        int height = (int)HexTextureHeight;
        Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
        {
            name = hovered ? "Codex Unit Hex Cyan Hover" : "Codex Unit Hex Dark Outline",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp,
            hideFlags = HideFlags.DontSave
        };
        Color32[] pixels = new Color32[width * height];
        const float OutlineWidth = 9f;
        const float AntialiasWidth = 1f;
        float slope = 0.5f * width / height;
        float normal = Mathf.Sqrt(1f + slope * slope);
        Color edgeColor = hovered ? HoverCyan : HexOutline;
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float px = x + 0.5f;
                float py = y + 0.5f;
                float edgeDistance = Mathf.Min(py, 0.75f * width + slope * py - px,
                    1.25f * width - slope * py - px, height - py,
                    px - slope * py + 0.25f * width, px + slope * py - 0.25f * width) / normal;
                if (edgeDistance < -AntialiasWidth)
                    continue;
                Color color = edgeDistance < OutlineWidth ? edgeColor : HexFill;
                color.a *= Mathf.Clamp01(edgeDistance + AntialiasWidth);
                pixels[y * width + x] = color;
            }
        }
        texture.SetPixels32(pixels);
        texture.Apply(false, true);
        Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        if (hovered)
            hoveredHexSprite = sprite;
        else
            normalHexSprite = sprite;
        return sprite;
    }

    private Image CreateImage(Transform parent, string objectName, string resourcePath)
    {
        GameObject imageObject = CreateImageObject(objectName, parent);
        Image image = imageObject.GetComponent<Image>();
        image.sprite = LoadSprite(resourcePath);
        image.preserveAspect = true;
        image.raycastTarget = false;
        if (image.sprite == null)
            Debug.LogWarning("Codex unit icon was not found: " + resourcePath);
        return image;
    }

    private GameObject CreateImageObject(string objectName, Transform parent)
    {
        GameObject imageObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        imageObject.transform.SetParent(parent, false);
        return imageObject;
    }

    private Button CreateButton(Transform parent, string objectName, string label, Color color, float fontSize)
    {
        GameObject buttonObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        Image image = buttonObject.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = true;
        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;
        TextMeshProUGUI text = CreateText(buttonObject.transform, "Label", label, fontSize, Color.white,
            TextAlignmentOptions.Center, FontStyles.Bold);
        SetFullRect(text.rectTransform);
        return button;
    }

    private TextMeshProUGUI CreateText(Transform parent, string objectName, string value, float fontSize,
        Color color, TextAlignmentOptions alignment, FontStyles style)
    {
        GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);
        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        text.font = TMP_Settings.defaultFontAsset;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = alignment;
        text.fontStyle = style;
        text.text = value;
        text.enableAutoSizing = true;
        text.fontSizeMin = Mathf.Max(9f, fontSize * 0.55f);
        text.fontSizeMax = fontSize;
        text.raycastTarget = false;
        return text;
    }

    private static Sprite LoadSprite(string resourcePath)
    {
        Texture2D texture = Resources.Load<Texture2D>(resourcePath);
        if (texture == null)
            return Resources.Load<Sprite>(resourcePath);
        return Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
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
