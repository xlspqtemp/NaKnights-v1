using LootLocker;
using LootLocker.Requests;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Displays the active account and provides a safe LootLocker logout from the main menu.</summary>
public sealed class MainMenuAccountUI : MonoBehaviour
{
    private const string LoginSceneName = "LoginGuest";
    private const string AccountIconResourcePath = "UI/Account icon";
    private const string BankGothicFontResourcePath = "BankGothicMediumSDF";
    private const float AccountButtonSize = 78f;
    private const float AccountButtonInset = 52f;
    private const float AccountPanelGap = 16f;
    private const float MenuWidth = 326f;
    private const float MenuHeight = 173f;
    private static readonly Color PanelColor = new Color(0.008f, 0.035f, 0.045f, 0.98f);
    private static readonly Color ButtonColor = new Color(0.025f, 0.3f, 0.34f, 0.98f);
    private static readonly Color ButtonHighlightColor = new Color(0.04f, 0.48f, 0.52f, 1f);
    private static readonly Color AccentColor = new Color(0.12f, 0.82f, 0.86f, 1f);
    private static readonly Color TextColor = new Color(0.92f, 0.97f, 0.97f, 1f);
    private static readonly Color MutedTextColor = new Color(0.65f, 0.77f, 0.79f, 1f);

    private RectTransform canvasRect;
    private GameObject accountPanel;
    private TextMeshProUGUI accountNameLabel;
    private TextMeshProUGUI statusLabel;
    private Button logoutButton;
    private bool logoutInProgress;

    /// <summary>Creates the top-right account control on the supplied main-menu canvas.</summary>
    public void Initialize(Canvas menuCanvas)
    {
        if (menuCanvas == null)
            return;

        canvasRect = menuCanvas.transform as RectTransform;
        if (canvasRect == null || canvasRect.Find("MainMenuAccountButton") != null)
            return;

        Texture2D accountTexture = Resources.Load<Texture2D>(AccountIconResourcePath);
        if (accountTexture == null)
        {
            Debug.LogWarning("Account icon was not found at Resources/" + AccountIconResourcePath + ".png");
            return;
        }

        BuildAccountButton(accountTexture);
        BuildAccountPanel();
        RefreshAccountName();
    }

    private void BuildAccountButton(Texture2D accountTexture)
    {
        GameObject buttonObject = new GameObject("MainMenuAccountButton",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage), typeof(Button));
        buttonObject.transform.SetParent(canvasRect, false);
        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        SetTopRightRect(buttonRect, -AccountButtonInset, -AccountButtonInset,
            new Vector2(AccountButtonSize, AccountButtonSize));

        RawImage icon = buttonObject.GetComponent<RawImage>();
        icon.texture = accountTexture;
        icon.color = Color.white;
        icon.raycastTarget = true;

        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = icon;
        button.transition = Selectable.Transition.ColorTint;
        button.colors = new ColorBlock
        {
            normalColor = Color.white,
            highlightedColor = new Color(0.74f, 1f, 1f, 1f),
            pressedColor = new Color(0.55f, 0.9f, 0.94f, 1f),
            selectedColor = new Color(0.82f, 1f, 1f, 1f),
            disabledColor = new Color(0.6f, 0.6f, 0.6f, 0.5f),
            colorMultiplier = 1f,
            fadeDuration = 0.12f
        };
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        button.onClick.AddListener(ToggleAccountPanel);

        HudHoverTooltip tooltip = buttonObject.AddComponent<HudHoverTooltip>();
        tooltip.Initialize(canvasRect, buttonRect, "Account");
    }

    private void BuildAccountPanel()
    {
        accountPanel = new GameObject("MainMenuAccountPanel", typeof(RectTransform), typeof(Image), typeof(Outline));
        accountPanel.transform.SetParent(canvasRect, false);
        RectTransform panelRect = accountPanel.GetComponent<RectTransform>();
        SetTopRightRect(panelRect,
            -(AccountButtonInset + AccountButtonSize + AccountPanelGap), -AccountButtonInset,
            new Vector2(MenuWidth, MenuHeight));

        Image panelImage = accountPanel.GetComponent<Image>();
        panelImage.color = PanelColor;
        panelImage.raycastTarget = true;
        Outline outline = accountPanel.GetComponent<Outline>();
        outline.effectColor = AccentColor;
        outline.effectDistance = new Vector2(2f, -2f);
        outline.useGraphicAlpha = true;

        CreateText("AccountPanelTitle", "ACCOUNT", 16, FontStyles.Bold,
            AccentColor, new Vector2(0f, 18f), new Vector2(232f, 24f), panelRect);
        accountNameLabel = CreateText("AccountName", "", 20, FontStyles.Bold,
            TextColor, new Vector2(0f, 59f), new Vector2(MenuWidth - 24f, 30f), panelRect);
        accountNameLabel.enableAutoSizing = true;
        accountNameLabel.fontSizeMin = 9f;
        accountNameLabel.fontSizeMax = 20f;
        accountNameLabel.textWrappingMode = TextWrappingModes.NoWrap;
        accountNameLabel.overflowMode = TextOverflowModes.Overflow;
        logoutButton = CreateButton(panelRect, "LogoutButton", "LOG OUT", 180f, 34f,
            new Vector2(0f, -61f), HandleLogoutClicked);
        statusLabel = CreateText("AccountStatus", "", 11, FontStyles.Normal,
            MutedTextColor, new Vector2(0f, -81f), new Vector2(MenuWidth - 28f, 16f), panelRect);
        accountPanel.SetActive(false);
    }

    private void ToggleAccountPanel()
    {
        if (accountPanel == null || logoutInProgress)
            return;

        bool shouldOpen = !accountPanel.activeSelf;
        if (shouldOpen)
        {
            RefreshAccountName();
            statusLabel.text = string.Empty;
            accountPanel.transform.SetAsLastSibling();
            accountPanel.SetActive(true);
        }
        else
        {
            accountPanel.SetActive(false);
        }
    }

    private void RefreshAccountName()
    {
        if (accountNameLabel == null)
            return;

        if (LeaderboardManager.IsActiveGuestSession())
        {
            accountNameLabel.text = "Guest";
            return;
        }

        string playerUlid = LootLockerSDKManager.GetDefaultPlayerUlid();
        LootLockerPlayerData playerData = string.IsNullOrWhiteSpace(playerUlid)
            ? null
            : LootLockerSDKManager.GetPlayerDataForPlayerWithUlid(playerUlid);
        if (playerData == null || string.IsNullOrWhiteSpace(playerData.SessionToken))
        {
            accountNameLabel.text = "Not signed in";
            return;
        }

        string accountEmail = playerData.WhiteLabelEmail;
        if (!string.IsNullOrWhiteSpace(accountEmail))
        {
            accountNameLabel.text = accountEmail.Trim();
            return;
        }

        accountNameLabel.text = string.IsNullOrWhiteSpace(playerData.Name)
            ? "Account"
            : playerData.Name.Trim();
    }

    private void HandleLogoutClicked()
    {
        if (logoutInProgress)
            return;

        string playerUlid = LootLockerSDKManager.GetDefaultPlayerUlid();
        LootLockerPlayerData playerData = string.IsNullOrWhiteSpace(playerUlid)
            ? null
            : LootLockerSDKManager.GetPlayerDataForPlayerWithUlid(playerUlid);
        bool hasActiveSession = playerData != null &&
            !string.IsNullOrWhiteSpace(playerData.SessionToken) &&
            LootLockerSDKManager.GetActivePlayerUlids() != null &&
            LootLockerSDKManager.GetActivePlayerUlids().Contains(playerUlid);

        if (!hasActiveSession)
        {
            LeaderboardManager.ClearLocalGuestSession();
            SceneManager.LoadScene(LoginSceneName);
            return;
        }

        logoutInProgress = true;
        logoutButton.interactable = false;
        statusLabel.text = "Signing out...";
        LootLockerSDKManager.EndSession(response =>
        {
            if (this == null)
                return;

            if (response == null || !response.success)
            {
                logoutInProgress = false;
                logoutButton.interactable = true;
                statusLabel.text = "Couldn't sign out. Check your connection and retry.";
                Debug.LogWarning("Account logout failed: " +
                    (response != null && response.errorData != null ? response.errorData.message : "No response from LootLocker."));
                return;
            }

            LeaderboardManager.ClearLocalGuestSession();
            SceneManager.LoadScene(LoginSceneName);
        }, true, playerUlid);
    }

    private Button CreateButton(Transform parent, string objectName, string label, float width, float height,
        Vector2 anchoredPosition, UnityEngine.Events.UnityAction onClick)
    {
        GameObject buttonObject = new GameObject(objectName,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        SetCenteredRect(buttonRect, anchoredPosition, new Vector2(width, height));

        Image buttonImage = buttonObject.GetComponent<Image>();
        buttonImage.color = ButtonColor;
        buttonImage.raycastTarget = true;
        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = buttonImage;
        button.transition = Selectable.Transition.ColorTint;
        button.colors = new ColorBlock
        {
            normalColor = ButtonColor,
            highlightedColor = ButtonHighlightColor,
            pressedColor = new Color(0.02f, 0.2f, 0.23f, 1f),
            selectedColor = ButtonHighlightColor,
            disabledColor = new Color(ButtonColor.r, ButtonColor.g, ButtonColor.b, 0.5f),
            colorMultiplier = 1f,
            fadeDuration = 0.1f
        };
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        button.onClick.AddListener(onClick);
        CreateText("Label", label, 18, FontStyles.Bold, TextColor,
            Vector2.zero, new Vector2(width - 16f, height - 8f), buttonRect);
        return button;
    }

    private static TextMeshProUGUI CreateText(string objectName, string value, float fontSize,
        FontStyles fontStyle, Color color, Vector2 anchoredPosition, Vector2 size, Transform parent)
    {
        GameObject textObject = new GameObject(objectName,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);
        RectTransform textRect = textObject.GetComponent<RectTransform>();
        SetCenteredRect(textRect, anchoredPosition, size);

        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        text.font = Resources.Load<TMP_FontAsset>(BankGothicFontResourcePath) ?? TMP_Settings.defaultFontAsset;
        text.fontSize = fontSize;
        text.fontStyle = fontStyle;
        text.color = color;
        text.alignment = TextAlignmentOptions.Center;
        text.verticalAlignment = VerticalAlignmentOptions.Middle;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.overflowMode = TextOverflowModes.Ellipsis;
        text.raycastTarget = false;
        text.text = value;
        return text;
    }

    private static void SetTopRightRect(RectTransform rect, float x, float y, Vector2 size)
    {
        rect.anchorMin = Vector2.one;
        rect.anchorMax = Vector2.one;
        rect.pivot = Vector2.one;
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = size;
    }

    private static void SetCenteredRect(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }
}
