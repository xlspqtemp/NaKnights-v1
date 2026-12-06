using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Displays the three most recent icon-backed random events with gameplay countdowns.</summary>
public sealed class RandomEventIconHistoryUI : MonoBehaviour
{
    private const string IconRowObjectName = "RandomEventIconRow";
    private const string CountdownFontResourcePath = "BankGothicMediumSDF";
    private const int MaximumDisplayedEvents = 3;
    private const float IconSize = 94f;
    private const float SlotHeight = 112f;
    private const float StackWidth = 118f;
    private const float RightEdgeOffset = 24f;
    private const float TopEdgeOffset = 120f;
    private const float DefaultEventDurationSeconds = 5f;
    private const float RespiratoryEventDurationSeconds = 5f;
    private const float CountdownBarWidth = 48f;
    private const float CountdownBarHeight = 3f;
    private const float EventNamePanelWidth = 220f;
    private const float EventNamePanelHeight = 32f;

    private static readonly Dictionary<string, Sprite> IconSpriteCache = new Dictionary<string, Sprite>();
    private static readonly Color ActiveIconColor = Color.white;
    private static readonly Color ExpiredIconColor = new Color(0.3f, 0.34f, 0.37f, 0.55f);
    private static readonly Color ActiveCountdownColor = new Color(0.08f, 1f, 1f, 1f);
    private static readonly Color InactiveCountdownColor = new Color(0.42f, 0.47f, 0.5f, 0.72f);
    private static readonly Color CountdownTrackColor = new Color(0.02f, 0.07f, 0.08f, 0.85f);

    private readonly List<RandomEventEntry> recentEvents = new List<RandomEventEntry>(MaximumDisplayedEvents);
    private RectTransform iconRowRect;
    private int selectedLayer = 1;

    /// <summary>Gets the UI transform for the newest event icon when one is visible.</summary>
    public RectTransform LatestEventIconTransform => recentEvents.Count > 0 && recentEvents[0].iconImage != null
        ? recentEvents[0].iconImage.rectTransform
        : null;

    private sealed class RandomEventEntry
    {
        public string iconResource;
        public string eventName;
        public string qteId;
        public float durationSeconds;
        public float remainingSeconds;
        public bool wasQteActive;
        public Image iconImage;
        public CanvasGroup canvasGroup;
        public Image countdownFill;
        public TextMeshProUGUI countdownLabel;
        public GameObject eventNamePanel;
        public float displayedSlot = -1f;
    }

    private void OnEnable()
    {
        RandomEventSystem.OnRandomEventTriggered -= HandleRandomEventTriggered;
        RandomEventSystem.OnRandomEventTriggered += HandleRandomEventTriggered;
    }

    private void OnDisable()
    {
        RandomEventSystem.OnRandomEventTriggered -= HandleRandomEventTriggered;
    }

    private void Update()
    {
        float gameplayDelta = GameplaySpeed.DeltaTime;
        for (int index = 0; index < recentEvents.Count; index++)
        {
            RandomEventEntry entry = recentEvents[index];
            bool qteIsActive = GameplaySpeed.IsQTEActiveFor(entry.qteId);
            if (qteIsActive)
            {
                entry.wasQteActive = true;
                if (entry.remainingSeconds > 0f)
                    entry.remainingSeconds = Mathf.Max(0f, entry.remainingSeconds - gameplayDelta);
            }
            else if (entry.wasQteActive)
            {
                entry.remainingSeconds = 0f;
                entry.wasQteActive = false;
            }
            else if (entry.remainingSeconds > 0f)
            {
                entry.remainingSeconds = Mathf.Max(0f, entry.remainingSeconds - gameplayDelta);
            }

            RefreshEntryVisuals(entry, index);
        }
    }

    /// <summary>Creates the right-edge event stack on the gameplay HUD.</summary>
    public void Initialize(RectTransform canvasRect, RectTransform wellnessBarRect)
    {
        if (canvasRect == null)
            return;

        Transform existingRow = canvasRect.Find(IconRowObjectName);
        if (existingRow != null && existingRow != transform)
            Destroy(existingRow.gameObject);

        GameObject rowObject = new GameObject(IconRowObjectName, typeof(RectTransform));
        rowObject.transform.SetParent(canvasRect, false);
        iconRowRect = rowObject.GetComponent<RectTransform>();
        iconRowRect.anchorMin = new Vector2(1f, 1f);
        iconRowRect.anchorMax = new Vector2(1f, 1f);
        iconRowRect.pivot = new Vector2(1f, 1f);
        iconRowRect.sizeDelta = new Vector2(StackWidth, SlotHeight * MaximumDisplayedEvents);
        iconRowRect.anchoredPosition = new Vector2(-RightEdgeOffset, -TopEdgeOffset);
        iconRowRect.gameObject.SetActive(IsEventLayer(selectedLayer));

        if (recentEvents.Count == 0 && RandomEventSystem.CurrentEvent != null)
            AddEvent(RandomEventSystem.CurrentEvent);

        for (int index = 0; index < recentEvents.Count; index++)
        {
            CreateEntryVisuals(recentEvents[index]);
            RefreshEntryVisuals(recentEvents[index], index);
        }
    }

    /// <summary>Shows the recent-event stack only while Respiratory or Digestive is selected.</summary>
    public void SetSelectedLayer(int layerNumber)
    {
        selectedLayer = layerNumber;
        if (iconRowRect != null)
            iconRowRect.gameObject.SetActive(IsEventLayer(selectedLayer));
    }

    private static bool IsEventLayer(int layerNumber)
    {
        return layerNumber == 3 || layerNumber == 4;
    }

    private void HandleRandomEventTriggered(RandomEventData eventData)
    {
        AddEvent(eventData);
    }

    private void AddEvent(RandomEventData eventData)
    {
        if (eventData == null ||
            (eventData.eventType != RandomEventType.Digestive && eventData.eventType != RandomEventType.Respiratory))
        {
            return;
        }

        string iconResource = GetIconResource(eventData);
        if (string.IsNullOrEmpty(iconResource))
            return;

        float durationSeconds = ResolveDurationSeconds(eventData);
        string qteId = eventData.triggersQTE ? eventData.eventName : null;
        bool qteIsActive = GameplaySpeed.IsQTEActiveFor(qteId);
        RandomEventEntry entry = new RandomEventEntry
        {
            iconResource = iconResource,
            eventName = eventData.eventName,
            qteId = qteId,
            durationSeconds = durationSeconds,
            remainingSeconds = eventData.triggersQTE && !qteIsActive ? 0f : durationSeconds,
            wasQteActive = qteIsActive
        };

        if (recentEvents.Count == MaximumDisplayedEvents)
        {
            DestroyEntryVisuals(recentEvents[recentEvents.Count - 1]);
            recentEvents.RemoveAt(recentEvents.Count - 1);
        }

        recentEvents.Insert(0, entry);
        if (iconRowRect == null)
            return;

        CreateEntryVisuals(entry);
        for (int index = 0; index < recentEvents.Count; index++)
            RefreshEntryVisuals(recentEvents[index], index);
    }

    private static float ResolveDurationSeconds(RandomEventData eventData)
    {
        if (eventData.eventType == RandomEventType.Respiratory)
            return RespiratoryEventDurationSeconds;
        return DefaultEventDurationSeconds;
    }

    private string GetIconResource(RandomEventData eventData)
    {
        switch (eventData.eventName)
        {
            case "Ate expired/spoiled food": return "UI/Ate expired food icon";
            case "Junk food binge": return "UI/Junkfood binge icon";
            case "Accidentally Drank Contaminated Water": return "UI/Accidentally drank contaminated water icon";
            case "Accidentally Ate Spoiled Food": return "UI/Accidentally ate spoiled food icon";
            case "Inhaled dust/allergen": return "UI/Inhaled dust allergen icon";
            case "Caught a cold from a sick classmate/coworker": return "UI/Caught cold from sick coworker icon";
            case "Came Into Contact With Someone Who Was Sick": return "UI/Came into contact with someone who was sick icon";
            case "Smoked cigarette": return "UI/Smoking cigarrete icon";
            default: return null;
        }
    }

    private void CreateEntryVisuals(RandomEventEntry entry)
    {
        if (entry == null || iconRowRect == null || entry.iconImage != null)
            return;

        Sprite iconSprite = LoadIconSprite(entry.iconResource);
        if (iconSprite == null)
            return;

        GameObject iconObject = new GameObject("RandomEventIcon", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(CanvasGroup));
        iconObject.transform.SetParent(iconRowRect, false);

        RectTransform iconRect = iconObject.GetComponent<RectTransform>();
        iconRect.anchorMin = new Vector2(0.5f, 1f);
        iconRect.anchorMax = new Vector2(0.5f, 1f);
        iconRect.pivot = new Vector2(0.5f, 1f);
        iconRect.sizeDelta = new Vector2(IconSize, IconSize);

        entry.iconImage = iconObject.GetComponent<Image>();
        entry.iconImage.sprite = iconSprite;
        entry.iconImage.preserveAspect = true;
        entry.iconImage.raycastTarget = true;
        entry.canvasGroup = iconObject.GetComponent<CanvasGroup>();
        entry.canvasGroup.interactable = true;
        entry.canvasGroup.blocksRaycasts = true;

        Button iconButton = iconObject.GetComponent<Button>();
        iconButton.targetGraphic = entry.iconImage;
        iconButton.transition = Selectable.Transition.None;
        entry.eventNamePanel = CreateEventNamePanel(iconObject.transform, entry.eventName);
        iconButton.onClick.AddListener(() =>
        {
            if (entry.eventNamePanel != null)
                entry.eventNamePanel.SetActive(!entry.eventNamePanel.activeSelf);
        });

        CreateCountdownVisuals(iconObject.transform, entry);
    }

    private static GameObject CreateEventNamePanel(Transform iconTransform, string eventName)
    {
        GameObject panelObject = new GameObject("EventNamePanel", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(Image));
        panelObject.transform.SetParent(iconTransform, false);

        RectTransform panelRect = panelObject.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0f, 0.5f);
        panelRect.anchorMax = new Vector2(0f, 0.5f);
        panelRect.pivot = new Vector2(1f, 0.5f);
        panelRect.anchoredPosition = new Vector2(-IconSize * 0.5f - 8f, 0f);
        panelRect.sizeDelta = new Vector2(EventNamePanelWidth, EventNamePanelHeight);

        Image panelImage = panelObject.GetComponent<Image>();
        panelImage.color = new Color(0.008f, 0.025f, 0.035f, 0.9f);
        panelImage.raycastTarget = false;

        GameObject labelObject = new GameObject("EventName", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        labelObject.transform.SetParent(panelRect, false);
        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = new Vector2(9f, 2f);
        labelRect.offsetMax = new Vector2(-9f, -2f);

        TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
        label.font = Resources.Load<TMP_FontAsset>(CountdownFontResourcePath) ?? TMP_Settings.defaultFontAsset;
        label.fontSize = 13f;
        label.fontStyle = FontStyles.Bold;
        label.color = new Color(0.78f, 0.96f, 0.98f, 1f);
        label.alignment = TextAlignmentOptions.Right;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.overflowMode = TextOverflowModes.Ellipsis;
        label.text = eventName.ToUpperInvariant();
        label.raycastTarget = false;
        panelObject.SetActive(false);
        return panelObject;
    }

    private static void CreateCountdownVisuals(Transform iconTransform, RandomEventEntry entry)
    {
        GameObject trackObject = new GameObject("CountdownTrack", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(Image));
        trackObject.transform.SetParent(iconTransform, false);
        RectTransform trackRect = trackObject.GetComponent<RectTransform>();
        trackRect.anchorMin = new Vector2(0.5f, 0f);
        trackRect.anchorMax = new Vector2(0.5f, 0f);
        trackRect.pivot = new Vector2(0.5f, 0f);
        trackRect.anchoredPosition = new Vector2(0f, 5f);
        trackRect.sizeDelta = new Vector2(CountdownBarWidth, CountdownBarHeight);
        Image trackImage = trackObject.GetComponent<Image>();
        trackImage.color = CountdownTrackColor;
        trackImage.raycastTarget = false;

        GameObject fillObject = new GameObject("CountdownFill", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(Image));
        fillObject.transform.SetParent(trackRect, false);
        RectTransform fillRect = fillObject.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;
        entry.countdownFill = fillObject.GetComponent<Image>();
        entry.countdownFill.color = ActiveCountdownColor;
        entry.countdownFill.type = Image.Type.Filled;
        entry.countdownFill.fillMethod = Image.FillMethod.Horizontal;
        entry.countdownFill.fillOrigin = (int)Image.OriginHorizontal.Left;
        entry.countdownFill.raycastTarget = false;

        GameObject labelObject = new GameObject("CountdownLabel", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        labelObject.transform.SetParent(iconTransform, false);
        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.anchorMin = new Vector2(0.5f, 0f);
        labelRect.anchorMax = new Vector2(0.5f, 0f);
        labelRect.pivot = new Vector2(0.5f, 0f);
        labelRect.anchoredPosition = new Vector2(0f, -12f);
        labelRect.sizeDelta = new Vector2(56f, 16f);
        entry.countdownLabel = labelObject.GetComponent<TextMeshProUGUI>();
        entry.countdownLabel.font = Resources.Load<TMP_FontAsset>(CountdownFontResourcePath) ?? TMP_Settings.defaultFontAsset;
        entry.countdownLabel.fontSize = 10f;
        entry.countdownLabel.fontStyle = FontStyles.Bold;
        entry.countdownLabel.alignment = TextAlignmentOptions.Center;
        entry.countdownLabel.textWrappingMode = TextWrappingModes.NoWrap;
        entry.countdownLabel.raycastTarget = false;
    }

    private static void RefreshEntryVisuals(RandomEventEntry entry, int slotIndex)
    {
        if (entry == null || entry.iconImage == null)
            return;

        RectTransform iconRect = entry.iconImage.rectTransform;
        float targetY = -slotIndex * SlotHeight;
        if (entry.displayedSlot != slotIndex)
        {
            entry.displayedSlot = slotIndex;
            iconRect.anchoredPosition = new Vector2(0f, targetY);
        }

        bool qteIsActive = GameplaySpeed.IsQTEActiveFor(entry.qteId);
        bool isActive = entry.remainingSeconds > 0f || qteIsActive;
        entry.iconImage.color = isActive ? ActiveIconColor : ExpiredIconColor;
        if (entry.canvasGroup != null)
            entry.canvasGroup.alpha = 1f;
        if (entry.countdownFill != null)
        {
            entry.countdownFill.fillAmount = entry.durationSeconds > 0f
                ? Mathf.Clamp01(entry.remainingSeconds / entry.durationSeconds)
                : 0f;
            entry.countdownFill.color = isActive ? ActiveCountdownColor : InactiveCountdownColor;
        }

        if (entry.countdownLabel != null)
        {
            entry.countdownLabel.text = !isActive
                ? "DONE"
                : entry.remainingSeconds > 0f
                    ? Mathf.CeilToInt(entry.remainingSeconds) + "s"
                    : "LIVE";
            entry.countdownLabel.color = isActive ? ActiveCountdownColor : InactiveCountdownColor;
        }
    }

    private static void DestroyEntryVisuals(RandomEventEntry entry)
    {
        if (entry == null || entry.iconImage == null)
            return;
        Destroy(entry.iconImage.gameObject);
        entry.iconImage = null;
        entry.canvasGroup = null;
        entry.countdownFill = null;
        entry.countdownLabel = null;
        entry.eventNamePanel = null;
    }

    private Sprite LoadIconSprite(string resourcePath)
    {
        if (IconSpriteCache.TryGetValue(resourcePath, out Sprite cachedSprite))
            return cachedSprite;

        Texture2D iconTexture = Resources.Load<Texture2D>(resourcePath);
        if (iconTexture == null)
        {
            Debug.LogWarning("Random event icon texture was not found at Resources/" + resourcePath + ".png");
            return null;
        }

        Sprite iconSprite = Sprite.Create(iconTexture, new Rect(0f, 0f, iconTexture.width, iconTexture.height),
            new Vector2(0.5f, 0.5f), 100f);
        iconSprite.name = resourcePath + " Runtime Sprite";
        IconSpriteCache.Add(resourcePath, iconSprite);
        return iconSprite;
    }
}
