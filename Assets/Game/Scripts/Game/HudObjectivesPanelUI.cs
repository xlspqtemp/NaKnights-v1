using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Builds the Objectives HUD button and its gameplay objective panel.</summary>
public sealed class HudObjectivesPanelUI : MonoBehaviour
{
    private const string ObjectivesIconResourcePath = "UI/Objectives icon";
    private const string FontResourcePath = "BankGothicMediumSDF";
    private const string ButtonObjectName = "ObjectivesIconButton";
    private const string PanelObjectName = "ObjectivesPanel";
    private const float IconButtonSize = 72f;
    private const float IconButtonSpacing = 116f;
    private const float PanelWidthRatio = 0.65f;
    private const float PanelHeightRatio = 0.27f;
    private const float PanelTopRatio = 0.08f;
    private const float PanelMinimumWidth = 540f;
    private const float PanelMaximumWidth = 1120f;
    private const float PanelMinimumHeight = 184f;
    private const float PanelMaximumHeight = 320f;
    private const float ObjectiveBulletSize = 28f;
    private static readonly Color PanelColor = new Color(0.005f, 0.035f, 0.052f, 0.91f);
    private static readonly Color ObjectiveTextColor = new Color(0.0f, 0.94f, 0.55f, 1f);
    private static readonly Color ObjectiveBulletColor = new Color(0.0f, 0.86f, 0.88f, 1f);
    private static readonly Color ObjectiveRedColor = new Color(0.96f, 0.12f, 0.16f, 1f);
    private static readonly Color ObjectiveAmberColor = new Color(1f, 0.65f, 0.08f, 1f);
    private static readonly Color ObjectiveGreenColor = new Color(0.0f, 0.86f, 0.42f, 1f);
    private static readonly string[] ObjectiveLabels =
    {
        "PROTECT THE BODY'S WELLNESS",
        "MAINTAIN BARRIERS",
        "CLEAR INFECTIONS BEFORE THEY ESCALATE"
    };

    private RectTransform canvasRect;
    private RectTransform codexButtonRect;
    private RectTransform objectivesButtonRect;
    private RectTransform objectivesPanelRect;
    private ObjectiveStatus objectiveStatus;
    private readonly Image[] objectiveBulletImages = new Image[3];
    private Sprite bulletSprite;

    /// <summary>Creates the Objectives icon beneath the Codex icon and prepares its panel.</summary>
    public void Initialize(RectTransform targetCanvas, RectTransform targetCodexButton)
    {
        canvasRect = targetCanvas;
        codexButtonRect = targetCodexButton;
        if (canvasRect == null || codexButtonRect == null)
            return;

        Transform previousButton = canvasRect.Find(ButtonObjectName);
        if (previousButton != null)
            Destroy(previousButton.gameObject);
        Transform previousPanel = canvasRect.Find(PanelObjectName);
        if (previousPanel != null)
            Destroy(previousPanel.gameObject);

        CreateObjectivesButton();
        CreateObjectivesPanel();
        UpdateButtonPosition();
        objectiveStatus = canvasRect.GetComponent<ObjectiveStatus>();
        if (objectiveStatus != null)
        {
            objectiveStatus.StatusRefreshed += UpdateObjectiveColors;
            UpdateObjectiveColors();
        }
    }

    private void OnDestroy()
    {
        if (objectiveStatus != null)
            objectiveStatus.StatusRefreshed -= UpdateObjectiveColors;
    }

    private void Update()
    {
        if (objectivesPanelRect != null && objectivesPanelRect.gameObject.activeSelf && Input.GetKeyDown(KeyCode.Escape))
            objectivesPanelRect.gameObject.SetActive(false);
    }

    private void LateUpdate()
    {
        UpdateButtonPosition();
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
        button.onClick.AddListener(ToggleObjectivesPanel);

        HudHoverTooltip tooltip = buttonObject.AddComponent<HudHoverTooltip>();
        tooltip.Initialize(canvasRect, objectivesButtonRect, "Objectives");
    }

    private void CreateObjectivesPanel()
    {
        GameObject panelObject = new GameObject(PanelObjectName,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panelObject.transform.SetParent(canvasRect, false);
        objectivesPanelRect = panelObject.GetComponent<RectTransform>();
        objectivesPanelRect.anchorMin = new Vector2(0.5f, 1f);
        objectivesPanelRect.anchorMax = new Vector2(0.5f, 1f);
        objectivesPanelRect.pivot = new Vector2(0.5f, 1f);
        objectivesPanelRect.anchoredPosition = new Vector2(0f, -canvasRect.rect.height * PanelTopRatio);
        objectivesPanelRect.sizeDelta = new Vector2(
            Mathf.Clamp(canvasRect.rect.width * PanelWidthRatio, PanelMinimumWidth, PanelMaximumWidth),
            Mathf.Clamp(canvasRect.rect.height * PanelHeightRatio, PanelMinimumHeight, PanelMaximumHeight));

        Image panelImage = panelObject.GetComponent<Image>();
        panelImage.color = PanelColor;
        panelImage.raycastTarget = true;
        panelObject.SetActive(false);

        TMP_FontAsset font = Resources.Load<TMP_FontAsset>(FontResourcePath) ?? TMP_Settings.defaultFontAsset;
        for (int index = 0; index < ObjectiveLabels.Length; index++)
        {
            float rowPosition = 0.22f + index * 0.28f;
            GameObject bulletObject = new GameObject("Objective Bullet " + index,
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            bulletObject.transform.SetParent(panelObject.transform, false);
            RectTransform bulletRect = bulletObject.GetComponent<RectTransform>();
            bulletRect.anchorMin = new Vector2(0f, 1f);
            bulletRect.anchorMax = new Vector2(0f, 1f);
            bulletRect.pivot = new Vector2(0.5f, 0.5f);
            bulletRect.anchoredPosition = new Vector2(objectivesPanelRect.sizeDelta.x * 0.12f,
                -objectivesPanelRect.sizeDelta.y * rowPosition);
            bulletRect.sizeDelta = new Vector2(ObjectiveBulletSize, ObjectiveBulletSize);
            Image bulletImage = bulletObject.GetComponent<Image>();
            bulletImage.sprite = GetBulletSprite();
            bulletImage.color = ObjectiveBulletColor;
            bulletImage.raycastTarget = false;
            objectiveBulletImages[index] = bulletImage;

            GameObject labelObject = new GameObject("Objective Label " + index,
                typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            labelObject.transform.SetParent(panelObject.transform, false);
            RectTransform labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0f, 1f);
            labelRect.anchorMax = new Vector2(0f, 1f);
            labelRect.pivot = new Vector2(0f, 0.5f);
            labelRect.anchoredPosition = new Vector2(objectivesPanelRect.sizeDelta.x * 0.17f,
                -objectivesPanelRect.sizeDelta.y * rowPosition);
            labelRect.sizeDelta = new Vector2(objectivesPanelRect.sizeDelta.x * 0.79f, 48f);

            TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
            label.font = font;
            label.fontSize = 22f;
            label.enableAutoSizing = true;
            label.fontSizeMin = 14f;
            label.fontSizeMax = 24f;
            label.fontStyle = FontStyles.Bold;
            label.color = ObjectiveTextColor;
            label.alignment = TextAlignmentOptions.MidlineLeft;
            label.text = ObjectiveLabels[index];
            label.raycastTarget = false;
        }
    }

    private void UpdateObjectiveColors()
    {
        if (objectiveStatus == null)
            return;

        if (objectiveBulletImages[0] != null)
        {
            objectiveBulletImages[0].color = objectiveStatus.CurrentWellness < 50f
                ? ObjectiveRedColor
                : objectiveStatus.CurrentWellness < 70f ? ObjectiveAmberColor : ObjectiveGreenColor;
        }

        if (objectiveBulletImages[1] != null)
        {
            objectiveBulletImages[1].color = objectiveStatus.DigestiveBarrierIntact && objectiveStatus.RespiratoryBarrierIntact
                ? ObjectiveGreenColor
                : ObjectiveRedColor;
        }

        if (objectiveBulletImages[2] != null)
        {
            objectiveBulletImages[2].color = objectiveStatus.TimeEscalatedInfectionCount > 0
                ? ObjectiveRedColor
                : objectiveStatus.PendingInfectionCount >= 3 ? ObjectiveAmberColor : ObjectiveGreenColor;
        }
    }

    private void ToggleObjectivesPanel()
    {
        if (objectivesPanelRect == null)
            return;

        bool shouldOpen = !objectivesPanelRect.gameObject.activeSelf;
        objectivesPanelRect.gameObject.SetActive(shouldOpen);
        if (shouldOpen)
            objectivesPanelRect.SetAsLastSibling();
    }

    private void UpdateButtonPosition()
    {
        if (objectivesButtonRect == null || codexButtonRect == null)
            return;

        objectivesButtonRect.anchoredPosition = codexButtonRect.anchoredPosition +
            new Vector2(0f, -IconButtonSpacing);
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

    private Sprite GetBulletSprite()
    {
        if (bulletSprite != null)
            return bulletSprite;

        const int textureSize = 32;
        Texture2D texture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false)
        {
            name = "Objectives Bullet Texture",
            hideFlags = HideFlags.HideAndDontSave
        };
        Color32[] pixels = new Color32[textureSize * textureSize];
        float center = (textureSize - 1) * 0.5f;
        float radiusSquared = center * center;
        for (int y = 0; y < textureSize; y++)
        {
            for (int x = 0; x < textureSize; x++)
            {
                float deltaX = x - center;
                float deltaY = y - center;
                pixels[y * textureSize + x] = deltaX * deltaX + deltaY * deltaY <= radiusSquared
                    ? new Color32(255, 255, 255, 255)
                    : new Color32(0, 0, 0, 0);
            }
        }
        texture.SetPixels32(pixels);
        texture.Apply(false, true);
        bulletSprite = Sprite.Create(texture, new Rect(0f, 0f, textureSize, textureSize),
            new Vector2(0.5f, 0.5f), 100f);
        bulletSprite.name = "Objectives Bullet Sprite";
        bulletSprite.hideFlags = HideFlags.HideAndDontSave;
        return bulletSprite;
    }
}
