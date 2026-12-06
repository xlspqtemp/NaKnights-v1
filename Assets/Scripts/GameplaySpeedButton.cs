using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Creates and updates the in-game fast-forward button beside the Day Counter.</summary>
public sealed class GameplaySpeedButton : MonoBehaviour
{
    private const string FastForwardIconResourcePath = "UI/FF icon button";
    private const string BankGothicFontResourcePath = "BankGothicMediumSDF";
    private static readonly Color AccentColor = new Color(0.1f, 0.75f, 0.88f, 1f);
    private static readonly Color IconGlowColor = new Color(0.08f, 0.9f, 1f, 1f);
    private const float ButtonWidth = 56f;
    private const float ButtonHeight = 44f;
    private const float ButtonScale = 1.5f;
    private const float ButtonGap = 8f;

    private Button speedButton;
    private RectTransform dayCounterRect;
    private RectTransform canvasRect;
    private RectTransform speedButtonRect;
    private readonly Vector3[] dayCounterCorners = new Vector3[4];
    private TextMeshProUGUI speedLabel;
    private Image speedIconImage;
    private Image speedIconGlowImage;
    private RectTransform speedIconRect;

    private void OnEnable()
    {
        GameplaySpeed.OnSpeedChanged += RefreshLabel;
    }

    private void Start()
    {
        CreateButton();
        RefreshLabel();
    }

    private void OnDisable()
    {
        GameplaySpeed.OnSpeedChanged -= RefreshLabel;
    }

    private void LateUpdate()
    {
        PositionButton();
        UpdateIconGlow();
    }

    private void OnDestroy()
    {
        if (speedButton != null)
            speedButton.onClick.RemoveListener(GameplaySpeed.Cycle);
    }

    private void CreateButton()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        dayCounterRect = transform as RectTransform;
        if (canvas == null || dayCounterRect == null)
        {
            Debug.LogWarning("GameplaySpeedButton requires a Day Counter RectTransform under a Canvas.", this);
            enabled = false;
            return;
        }

        canvasRect = canvas.transform as RectTransform;
        if (canvasRect == null)
        {
            Debug.LogWarning("GameplaySpeedButton could not find the Canvas RectTransform.", this);
            enabled = false;
            return;
        }

        GameObject buttonObject = new GameObject("FastForwardButton", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        speedButtonRect = buttonObject.GetComponent<RectTransform>();
        speedButtonRect.SetParent(canvasRect, false);
        speedButtonRect.anchorMin = new Vector2(0f, 1f);
        speedButtonRect.anchorMax = new Vector2(0f, 1f);
        speedButtonRect.pivot = new Vector2(0f, 1f);
        speedButtonRect.sizeDelta = new Vector2(ButtonWidth * ButtonScale, ButtonHeight * ButtonScale);
        PositionButton();

        Image background = buttonObject.GetComponent<Image>();
        background.color = new Color(0f, 0f, 0f, 0f);
        background.raycastTarget = true;

        speedButton = buttonObject.GetComponent<Button>();
        speedButton.targetGraphic = background;
        speedButton.transition = Selectable.Transition.None;
        speedButton.onClick.AddListener(GameplaySpeed.Cycle);

        CreateFastForwardIcon(speedButtonRect);
        CreateText("SpeedModeLabel", speedButtonRect, "1x", 14f * ButtonScale, FontStyles.Bold,
            new Vector2(0f, 0.04f), new Vector2(1f, 0.34f), AccentColor, out speedLabel);
    }

    private void PositionButton()
    {
        if (dayCounterRect == null || canvasRect == null || speedButtonRect == null)
            return;

        dayCounterRect.GetWorldCorners(dayCounterCorners);
        Vector3 panelTopRight = canvasRect.InverseTransformPoint(dayCounterCorners[2]);
        Rect canvasBounds = canvasRect.rect;
        speedButtonRect.anchoredPosition = new Vector2(
            panelTopRight.x - canvasBounds.xMin + ButtonGap,
            panelTopRight.y - canvasBounds.yMax - dayCounterRect.rect.height * 0.5f + ButtonHeight * ButtonScale * 0.5f);
    }
    private void CreateFastForwardIcon(RectTransform parent)
    {
        Sprite iconSprite = Resources.Load<Sprite>(FastForwardIconResourcePath);
        if (iconSprite == null)
        {
            Debug.LogWarning("Fast-forward icon was not found at Resources/" + FastForwardIconResourcePath + ".png", this);
            CreateText("FastForwardSymbol", parent, ">>", 21f * ButtonScale, FontStyles.Bold,
                new Vector2(0f, 0.36f), new Vector2(1f, 1f), IconGlowColor, out _);
            return;
        }

        GameObject glowObject = new GameObject("FastForwardIconGlow",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        glowObject.transform.SetParent(parent, false);
        RectTransform glowRect = glowObject.GetComponent<RectTransform>();
        glowRect.anchorMin = new Vector2(0.5f, 1f);
        glowRect.anchorMax = new Vector2(0.5f, 1f);
        glowRect.pivot = new Vector2(0.5f, 1f);
        glowRect.anchoredPosition = new Vector2(0f, -1f);
        glowRect.sizeDelta = new Vector2(48f, 34f) * ButtonScale;
        speedIconGlowImage = glowObject.GetComponent<Image>();
        speedIconGlowImage.sprite = iconSprite;
        speedIconGlowImage.color = new Color(IconGlowColor.r, IconGlowColor.g, IconGlowColor.b, 0.24f);
        speedIconGlowImage.preserveAspect = true;
        speedIconGlowImage.raycastTarget = false;

        GameObject iconObject = new GameObject("FastForwardIcon",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        iconObject.transform.SetParent(parent, false);
        speedIconRect = iconObject.GetComponent<RectTransform>();
        speedIconRect.anchorMin = new Vector2(0.5f, 1f);
        speedIconRect.anchorMax = new Vector2(0.5f, 1f);
        speedIconRect.pivot = new Vector2(0.5f, 1f);
        speedIconRect.anchoredPosition = new Vector2(0f, -2f);
        speedIconRect.sizeDelta = new Vector2(38f, 27f) * ButtonScale;

        speedIconImage = iconObject.GetComponent<Image>();
        speedIconImage.sprite = iconSprite;
        speedIconImage.color = Color.white;
        speedIconImage.preserveAspect = true;
        speedIconImage.raycastTarget = false;
    }

    private void UpdateIconGlow()
    {
        if (speedIconGlowImage == null || speedIconImage == null || speedIconRect == null)
            return;

        bool isActive = GameplaySpeed.SelectedMultiplier > 1f && !GameplaySpeed.IsQTEActive;
        float pulse = isActive ? (Mathf.Sin(Time.unscaledTime * 6f) + 1f) * 0.5f : 0f;
        float glowAlpha = isActive ? Mathf.Lerp(0.48f, 0.95f, pulse) : 0.24f;
        float iconScale = isActive ? Mathf.Lerp(1f, 1.08f, pulse) : 1f;
        speedIconGlowImage.color = new Color(IconGlowColor.r, IconGlowColor.g, IconGlowColor.b, glowAlpha);
        speedIconImage.color = Color.Lerp(Color.white, IconGlowColor, isActive ? 0.2f + pulse * 0.2f : 0f);
        speedIconRect.localScale = Vector3.one * iconScale;
    }



    private void CreateText(
        string objectName,
        RectTransform parent,
        string textValue,
        float fontSize,
        FontStyles fontStyle,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Color textColor,
        out TextMeshProUGUI label)
    {
        GameObject labelObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        labelObject.transform.SetParent(parent, false);
        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.anchorMin = anchorMin;
        labelRect.anchorMax = anchorMax;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        label = labelObject.GetComponent<TextMeshProUGUI>();
        label.font = Resources.Load<TMP_FontAsset>(BankGothicFontResourcePath) ?? TMP_Settings.defaultFontAsset;
        label.fontSize = fontSize;
        label.fontStyle = fontStyle;
        label.alignment = TextAlignmentOptions.Center;
        label.color = textColor;
        label.text = textValue;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.raycastTarget = false;
    }

    private void RefreshLabel()
    {
        if (speedLabel == null)
            return;

        speedLabel.text = $"{GameplaySpeed.Multiplier:0.#}x";
        speedLabel.color = AccentColor;
        UpdateIconGlow();
    }
}
