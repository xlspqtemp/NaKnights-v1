using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Displays adaptive-response and pathogen notifications in a compact shared HUD stack.</summary>
[RequireComponent(typeof(CanvasGroup), typeof(AudioSource))]
public sealed class AdaptiveResponsePopup : MonoBehaviour
{
    private const float FadeInDuration = 0.3f;
    private const float HoldDuration = 3f;
    private const float FadeOutDuration = 0.5f;
    private const float MessageLifetime = FadeInDuration + HoldDuration + FadeOutDuration;
    private const float StackGap = 8f;
    private const float MinimumWellnessGap = 30f;
    private const float HudSfxVolume = 0.65f;
    private const string BankGothicResourcePath = "BankGothicMediumSDF";
    private const string BacterialIconResourcePath = "UI/Red bacteria icon";
    private const string ViralIconResourcePath = "UI/Blue virus icon";
    private const string FungalIconResourcePath = "UI/Neon_Circuit_Mushroom_Emblem-removebg-preview";
    private const string AllergenIconResourcePath = "UI/Allergen icon";
    private const string ParasiteIconResourcePath = "UI/Parasite icon";
    private const float PathogenIconSize = 58f;
    private static readonly Dictionary<InfectionPathogenType, Sprite> PathogenIconCache = new Dictionary<InfectionPathogenType, Sprite>();
    private static readonly Vector2 PopupSize = new Vector2(700f, 72f);
    private static readonly Color BackgroundColor = new Color(0.025f, 0.045f, 0.065f, 0.96f);
    private static readonly Color AccentColor = new Color(0.15f, 0.78f, 0.8f, 1f);

    [SerializeField] private AudioClip resolvedSoundClip;

    /// <summary>Raised when a pathogen-appearance popup becomes visible or fully closes.</summary>
    public static event System.Action<bool> PathogenAppearanceVisibilityChanged;

    /// <summary>Gets whether any adaptive-response or pathogen message is currently displayed.</summary>
    public static bool IsPopupVisible { get; private set; }

    /// <summary>Gets the total height occupied by the currently visible notification stack.</summary>
    public static float PopupHeight { get; private set; }


    /// <summary>Gets the number of messages currently occupying the shared notification stack.</summary>
    public static int VisibleMessageCount { get; private set; }

    /// <summary>Gets whether a pathogen-appearance message is currently displayed.</summary>
    public static bool IsPathogenAppearanceVisible { get; private set; }

    private sealed class PopupMessage
    {
        public string title;
        public string subtitle;
        public string message;
        public Sprite icon;
        public bool isPathogenAppearance;
        public float elapsed;
        public RectTransform rowRect;
        public CanvasGroup canvasGroup;
        public TextMeshProUGUI titleLabel;
        public TextMeshProUGUI subtitleLabel;
        public TextMeshProUGUI messageLabel;
        public Image pathogenIconImage;

        public PopupMessage(string title, string subtitle)
        {
            this.title = title;
            this.subtitle = subtitle;
        }

        public PopupMessage(string message, Sprite icon, bool isPathogenAppearance = false)
        {
            this.message = message;
            this.icon = icon;
            this.isPathogenAppearance = isPathogenAppearance;
        }

        public bool IsInlineMessage => !string.IsNullOrEmpty(message);
    }

    private readonly List<PopupMessage> visibleMessages = new List<PopupMessage>(2);
    private CanvasGroup popupCanvasGroup;
    private AudioSource audioSource;
    private RectTransform popupRect;

    /// <summary>Builds the HUD popup stack, positions it below the wellness bar, and configures its resolve sound.</summary>
    public void Initialize(Canvas hudCanvas, float wellnessGap)
    {
        if (hudCanvas == null || !(hudCanvas.transform is RectTransform canvasRect))
            return;

        popupCanvasGroup = GetComponent<CanvasGroup>();
        audioSource = GetComponent<AudioSource>();
        popupRect = transform as RectTransform;
        if (popupCanvasGroup == null || audioSource == null || popupRect == null)
            return;

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
        audioSource.volume = 1f;
        popupCanvasGroup.alpha = 1f;
        popupCanvasGroup.interactable = false;
        popupCanvasGroup.blocksRaycasts = false;

        popupRect.anchorMin = new Vector2(0.5f, 1f);
        popupRect.anchorMax = new Vector2(0.5f, 1f);
        popupRect.pivot = new Vector2(0.5f, 1f);
        popupRect.sizeDelta = new Vector2(PopupSize.x, GetStackHeight());
        PositionBelowWellnessBar(popupRect, canvasRect, wellnessGap);
        RefreshStackLayout();
    }

    /// <summary>Queues a pathogen-appearance message using its matching HUD icon.</summary>
    public void ShowPathogenAppeared(string pathogenName, InfectionPathogenType pathogenType)
    {
        if (!IsCirculatoryLayerSelected())
            return;

        string resolvedName = string.IsNullOrWhiteSpace(pathogenName) ? "Pathogen" : pathogenName;
        EnqueuePathogenAppearanceMessage("A " + resolvedName + " has appeared!", LoadPathogenIcon(pathogenType));
    }

    /// <summary>Queues a pathogen-clearance or containment message in the shared notification stack.</summary>
    public void ShowPathogenResolution(string pathogenName, InfectionPathogenType pathogenType, bool isContained)
    {
        if (!IsCirculatoryLayerSelected())
            return;

        string resolvedName = string.IsNullOrWhiteSpace(pathogenName) ? "Pathogen" : pathogenName;
        string resolution = isContained ? "contained" : "cleared";
        EnqueueMessage(resolvedName + " is " + resolution + "!", LoadPathogenIcon(pathogenType));
    }

    /// <summary>Queues the antigen collection message using the same icon-first HUD popup.</summary>
    public void ShowAntigenCollected(string pathogenName, InfectionPathogenType pathogenType)
    {
        string resolvedName = string.IsNullOrWhiteSpace(pathogenName) ? "Pathogen" : pathogenName;
        EnqueueMessage("A " + resolvedName + " antigen has been collected!", LoadPathogenIcon(pathogenType));
    }

    /// <summary>Queues an adaptive-response resolution message and plays its HUD sound once when shown.</summary>
    public void Show(string displayName)
    {
        string resolvedName = string.IsNullOrWhiteSpace(displayName) ? "Viral infection" : displayName;
        EnqueueMessage(new PopupMessage("ADAPTIVE RESPONSE CLEARED", $"{resolvedName} resolved by the body. Good work, soldier."));
    }

    /// <summary>Queues a viral antigen collection message using the shared icon-first HUD popup.</summary>
    public void ShowAntigenCollected(string virusName)
    {
        ShowAntigenCollected(virusName, InfectionPathogenType.Viral);
    }

    private static bool IsCirculatoryLayerSelected()
    {
        CameraScript cameraController = FindFirstObjectByType<CameraScript>();
        return cameraController != null && cameraController.SelectedLayer == 2;
    }

    private void EnqueueMessage(PopupMessage message)
    {
        if (visibleMessages.Count >= 2)
            RemoveMessageAt(0);

        visibleMessages.Add(message);
        CreatePopupRow(message);
        RefreshStackLayout();
        if (resolvedSoundClip != null && audioSource != null)
            audioSource.PlayOneShot(resolvedSoundClip, HudSfxVolume);
    }

    private void EnqueueMessage(string message, Sprite icon)
    {
        EnqueueMessage(new PopupMessage(message, icon));
    }

    private void EnqueuePathogenAppearanceMessage(string message, Sprite icon)
    {
        EnqueueMessage(new PopupMessage(message, icon, true));
    }

    private void RemoveMessageAt(int index)
    {
        PopupMessage message = visibleMessages[index];
        if (message.rowRect != null)
        {
            message.rowRect.gameObject.SetActive(false);
            Destroy(message.rowRect.gameObject);
        }
        visibleMessages.RemoveAt(index);
    }

    private void RefreshStackLayout()
    {
        if (popupRect != null)
        {
            popupRect.sizeDelta = new Vector2(PopupSize.x, GetStackHeight());
            for (int index = 0; index < visibleMessages.Count; index++)
            {
                PopupMessage message = visibleMessages[index];
                if (message.rowRect != null)
                    message.rowRect.anchoredPosition = new Vector2(0f, -index * (PopupSize.y + StackGap));
            }
        }

        bool hasVisibleMessages = visibleMessages.Count > 0;
        VisibleMessageCount = visibleMessages.Count;
        IsPopupVisible = hasVisibleMessages;
        PopupHeight = hasVisibleMessages ? GetStackHeight() : 0f;

        bool hasPathogenAppearance = false;
        for (int index = 0; index < visibleMessages.Count; index++)
        {
            if (!visibleMessages[index].isPathogenAppearance)
                continue;
            hasPathogenAppearance = true;
            break;
        }
        SetPathogenAppearanceVisible(hasPathogenAppearance);

        if (hasVisibleMessages)
        {
            if (!gameObject.activeSelf)
                gameObject.SetActive(true);
        }
        else if (gameObject.activeSelf)
        {
            gameObject.SetActive(false);
        }
    }

    private float GetStackHeight()
    {
        int rowCount = Mathf.Min(2, visibleMessages.Count);
        return rowCount == 0 ? 0f : rowCount * PopupSize.y + (rowCount - 1) * StackGap;
    }

    private static void SetPathogenAppearanceVisible(bool isVisible)
    {
        if (IsPathogenAppearanceVisible == isVisible)
            return;

        IsPathogenAppearanceVisible = isVisible;
        PathogenAppearanceVisibilityChanged?.Invoke(isVisible);
    }

    private void OnDisable()
    {
        IsPopupVisible = false;
        VisibleMessageCount = 0;
        PopupHeight = 0f;
        SetPathogenAppearanceVisible(false);
    }

    private static Sprite LoadPathogenIcon(InfectionPathogenType pathogenType)
    {
        if (PathogenIconCache.TryGetValue(pathogenType, out Sprite cachedIcon))
            return cachedIcon;

        string resourcePath;
        switch (pathogenType)
        {
            case InfectionPathogenType.Viral: resourcePath = ViralIconResourcePath; break;
            case InfectionPathogenType.Fungal: resourcePath = FungalIconResourcePath; break;
            case InfectionPathogenType.Allergen: resourcePath = AllergenIconResourcePath; break;
            case InfectionPathogenType.Parasite: resourcePath = ParasiteIconResourcePath; break;
            default: resourcePath = BacterialIconResourcePath; break;
        }

        Sprite icon = Resources.Load<Sprite>(resourcePath);
        if (icon == null)
        {
            Texture2D texture = Resources.Load<Texture2D>(resourcePath);
            if (texture != null)
            {
                icon = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f), 100f);
                icon.name = resourcePath + " HUD Sprite";
            }
        }

        if (icon == null)
            Debug.LogWarning("Pathogen message icon was not found at Resources/" + resourcePath + ".png");
        else
            PathogenIconCache[pathogenType] = icon;
        return icon;
    }

    private void Update()
    {
        if (visibleMessages.Count == 0 || popupCanvasGroup == null)
            return;

        bool stackChanged = false;
        for (int index = visibleMessages.Count - 1; index >= 0; index--)
        {
            PopupMessage message = visibleMessages[index];
            message.elapsed += Time.unscaledDeltaTime;
            if (message.elapsed >= MessageLifetime)
            {
                RemoveMessageAt(index);
                stackChanged = true;
                continue;
            }

            float timeRemaining = MessageLifetime - message.elapsed;
            if (message.elapsed < FadeInDuration)
                message.canvasGroup.alpha = message.elapsed / FadeInDuration;
            else if (timeRemaining < FadeOutDuration)
                message.canvasGroup.alpha = timeRemaining / FadeOutDuration;
            else
                message.canvasGroup.alpha = 1f;
        }

        if (stackChanged)
            RefreshStackLayout();
    }

    private void CreatePopupRow(PopupMessage message)
    {
        GameObject rowObject = new GameObject("Notification Card",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(CanvasGroup));
        rowObject.transform.SetParent(transform, false);
        message.rowRect = rowObject.GetComponent<RectTransform>();
        message.rowRect.anchorMin = new Vector2(0.5f, 1f);
        message.rowRect.anchorMax = new Vector2(0.5f, 1f);
        message.rowRect.pivot = new Vector2(0.5f, 1f);
        message.rowRect.sizeDelta = PopupSize;
        message.canvasGroup = rowObject.GetComponent<CanvasGroup>();
        message.canvasGroup.alpha = 0f;
        message.canvasGroup.interactable = false;
        message.canvasGroup.blocksRaycasts = false;

        Image backgroundImage = rowObject.GetComponent<Image>();
        backgroundImage.color = BackgroundColor;
        backgroundImage.raycastTarget = false;

        GameObject accentObject = new GameObject("Cyan Accent", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        accentObject.transform.SetParent(message.rowRect, false);
        RectTransform accentRect = accentObject.GetComponent<RectTransform>();
        accentRect.anchorMin = new Vector2(0f, 0f);
        accentRect.anchorMax = new Vector2(0f, 1f);
        accentRect.pivot = new Vector2(0f, 0.5f);
        accentRect.anchoredPosition = Vector2.zero;
        accentRect.sizeDelta = new Vector2(5f, 0f);
        Image accentImage = accentObject.GetComponent<Image>();
        accentImage.color = AccentColor;
        accentImage.raycastTarget = false;

        message.titleLabel = CreateLabel(message.rowRect, "Title", new Vector2(0f, 0.5f), Vector2.one,
            new Vector2(18f, 0f), new Vector2(-14f, -4f), 18f, FontStyles.Bold, AccentColor,
            TextAlignmentOptions.MidlineLeft, false);
        message.subtitleLabel = CreateLabel(message.rowRect, "Subtitle", Vector2.zero, new Vector2(1f, 0.5f),
            new Vector2(18f, 4f), new Vector2(-14f, 0f), 14f, FontStyles.Normal, Color.white,
            TextAlignmentOptions.MidlineLeft, true);

        GameObject pathogenIconObject = new GameObject("Pathogen Icon", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(Image));
        pathogenIconObject.transform.SetParent(message.rowRect, false);
        RectTransform pathogenIconRect = pathogenIconObject.GetComponent<RectTransform>();
        pathogenIconRect.anchorMin = new Vector2(0f, 0.5f);
        pathogenIconRect.anchorMax = new Vector2(0f, 0.5f);
        pathogenIconRect.pivot = new Vector2(0f, 0.5f);
        pathogenIconRect.anchoredPosition = new Vector2(18f, 0f);
        pathogenIconRect.sizeDelta = new Vector2(PathogenIconSize, PathogenIconSize);
        message.pathogenIconImage = pathogenIconObject.GetComponent<Image>();
        message.pathogenIconImage.preserveAspect = true;
        message.pathogenIconImage.raycastTarget = false;

        message.messageLabel = CreateLabel(message.rowRect, "Pathogen Message", Vector2.zero, Vector2.one,
            new Vector2(92f, 0f), new Vector2(-18f, 0f), 20f, FontStyles.Bold, Color.white,
            TextAlignmentOptions.MidlineLeft, false);

        bool showInlineMessage = message.IsInlineMessage;
        message.titleLabel.gameObject.SetActive(!showInlineMessage);
        message.subtitleLabel.gameObject.SetActive(!showInlineMessage);
        message.messageLabel.gameObject.SetActive(showInlineMessage);
        pathogenIconObject.SetActive(showInlineMessage && message.icon != null);
        if (showInlineMessage)
        {
            message.messageLabel.text = message.message;
            message.pathogenIconImage.sprite = message.icon;
        }
        else
        {
            message.titleLabel.text = message.title;
            message.subtitleLabel.text = message.subtitle;
        }
    }

    private TextMeshProUGUI CreateLabel(RectTransform parent, string objectName, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 offsetMin, Vector2 offsetMax, float fontSize, FontStyles fontStyle, Color color,
        TextAlignmentOptions alignment, bool wrap)
    {
        GameObject labelObject = new GameObject(objectName,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        labelObject.transform.SetParent(parent, false);
        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.anchorMin = anchorMin;
        labelRect.anchorMax = anchorMax;
        labelRect.offsetMin = offsetMin;
        labelRect.offsetMax = offsetMax;
        TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
        label.font = Resources.Load<TMP_FontAsset>(BankGothicResourcePath) ?? TMP_Settings.defaultFontAsset;
        label.fontSize = fontSize;
        label.fontStyle = fontStyle;
        label.color = color;
        label.alignment = alignment;
        label.textWrappingMode = wrap ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
        label.raycastTarget = false;
        return label;
    }

    private static void PositionBelowWellnessBar(RectTransform popupRect, RectTransform canvasRect, float wellnessGap)
    {
        float wellnessBottomLocalY = float.PositiveInfinity;
        RectTransform wellnessBarRect = canvasRect.Find("GameProgressBar") as RectTransform;
        RectTransform wellnessValueRect = canvasRect.Find("ProgressValueLabel") as RectTransform;
        if (wellnessBarRect != null)
            wellnessBottomLocalY = GetBottomEdgeCanvasLocalY(wellnessBarRect, canvasRect);
        if (wellnessValueRect != null)
            wellnessBottomLocalY = Mathf.Min(wellnessBottomLocalY, GetBottomEdgeCanvasLocalY(wellnessValueRect, canvasRect));

        float verticalGap = Mathf.Max(MinimumWellnessGap, wellnessGap);
        float yFromCanvasTop = verticalGap;
        if (!float.IsPositiveInfinity(wellnessBottomLocalY))
            yFromCanvasTop = wellnessBottomLocalY - canvasRect.rect.yMax - verticalGap;
        popupRect.anchoredPosition = new Vector2(0f, yFromCanvasTop);
    }

    private static float GetBottomEdgeCanvasLocalY(RectTransform targetRect, RectTransform canvasRect)
    {
        Vector3[] corners = new Vector3[4];
        targetRect.GetWorldCorners(corners);
        float bottomLeftY = canvasRect.InverseTransformPoint(corners[0]).y;
        float bottomRightY = canvasRect.InverseTransformPoint(corners[3]).y;
        return Mathf.Min(bottomLeftY, bottomRightY);
    }
}
