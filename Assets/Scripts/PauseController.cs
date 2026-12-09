using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Controls the HUD pause overlay and pause-to-main-menu navigation.
/// </summary>
public class PauseController : MonoBehaviour
{
    private const float HudIconScale = 1.5f;
    private const float AndroidPauseMenuScale = 2f;
    private const float PauseTutorialButtonY = -10f;
    private const float PauseSettingsButtonY = -70f;
    private const float PauseRestartButtonY = -130f;
    private const float PauseMainMenuButtonY = -190f;
    private const string PauseMenuFontResourcePath = "BankGothicMediumSDF";
    private static readonly Color PauseButtonColor = new Color(0.08f, 0.22f, 0.27f, 1f);
    private static readonly Color PauseButtonHighlightColor = new Color(0.15f, 0.5f, 0.6f, 1f);

    [SerializeField] private GameObject pausePanel;
    private GameObject pauseRaycastBlocker;
    private DayCounterUI dayCounter;
    private HumanSnapshotAnimationDriver humanSnapshotAnimationDriver;
    private Button pauseTutorialButton;

    private bool isPaused;

    /// <summary>Gets whether the gameplay pause overlay is currently active.</summary>
    public bool IsPaused => isPaused;

    private void Awake()
    {
        CreatePauseRaycastBlocker();
        if (pauseRaycastBlocker != null)
            pauseRaycastBlocker.SetActive(false);
    }

    private void Start()
    {
        Transform pauseCard = pausePanel != null ? pausePanel.transform.Find("PauseCard") : null;
        RectTransform pauseCardRect = pauseCard as RectTransform;
        if (pauseCardRect != null && Application.platform == RuntimePlatform.Android)
            pauseCardRect.localScale = Vector3.one * AndroidPauseMenuScale;

        Transform hudCanvas = GameObject.Find("HUDCanvas")?.transform;
        RectTransform pauseButtonRect = hudCanvas != null
            ? hudCanvas.Find("PauseButton") as RectTransform
            : null;
        if (pauseButtonRect != null)
        {
            pauseButtonRect.sizeDelta *= HudIconScale;
            TextMeshProUGUI pauseIconLabel = pauseButtonRect.GetComponentInChildren<TextMeshProUGUI>(true);
            if (pauseIconLabel != null)
                pauseIconLabel.fontSize *= HudIconScale;
        }

        SlideshowManualScreen.AddGameMenuEntry(hudCanvas, pauseButtonRect);
        if (hudCanvas != null && pauseButtonRect != null)
        {
            MapLegendUI mapLegendUI = hudCanvas.GetComponent<MapLegendUI>();
            if (mapLegendUI == null)
                mapLegendUI = hudCanvas.gameObject.AddComponent<MapLegendUI>();
            mapLegendUI.Initialize(hudCanvas, pauseButtonRect);
        }

        CreatePauseMenuTutorialButton();
    }

    private void CreatePauseMenuTutorialButton()
    {
        if (TutorialConfig.IsTutorialModeActive || pausePanel == null)
            return;

        Transform pauseCard = pausePanel.transform.Find("PauseCard");
        if (pauseCard == null)
            return;

        Transform resumeButton = pauseCard.Find("ResumeButton");
        Transform settingsButton = pauseCard.Find("SettingsButton");
        Transform restartButton = pauseCard.Find("RestartButton");
        Transform mainMenuButton = pauseCard.Find("MainMenuButton");
        if (resumeButton == null || settingsButton == null || restartButton == null || mainMenuButton == null)
            return;

        (settingsButton as RectTransform).anchoredPosition = new Vector2(0f, PauseSettingsButtonY);
        (restartButton as RectTransform).anchoredPosition = new Vector2(0f, PauseRestartButtonY);
        (mainMenuButton as RectTransform).anchoredPosition = new Vector2(0f, PauseMainMenuButtonY);

        Transform existingButton = pauseCard.Find("PauseManualButton");
        if (existingButton == null)
            existingButton = pauseCard.Find("PauseTutorialButton");
        if (existingButton != null)
            Destroy(existingButton.gameObject);

        GameObject buttonObject = new GameObject("PauseTutorialButton",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(pauseCard, false);
        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
        buttonRect.pivot = new Vector2(0.5f, 0.5f);
        buttonRect.anchoredPosition = new Vector2(0f, PauseTutorialButtonY);
        buttonRect.sizeDelta = new Vector2(260f, 48f);

        Image buttonImage = buttonObject.GetComponent<Image>();
        Image resumeImage = resumeButton.GetComponent<Image>();
        if (resumeImage != null)
        {
            buttonImage.sprite = resumeImage.sprite;
            buttonImage.type = resumeImage.type;
        }
        buttonImage.color = PauseButtonColor;
        buttonImage.raycastTarget = true;

        pauseTutorialButton = buttonObject.GetComponent<Button>();
        pauseTutorialButton.targetGraphic = buttonImage;
        pauseTutorialButton.transition = Selectable.Transition.ColorTint;
        pauseTutorialButton.colors = new ColorBlock
        {
            normalColor = PauseButtonColor,
            highlightedColor = PauseButtonHighlightColor,
            pressedColor = new Color(0.04f, 0.12f, 0.16f, 1f),
            selectedColor = PauseButtonHighlightColor,
            disabledColor = new Color(PauseButtonColor.r, PauseButtonColor.g, PauseButtonColor.b, 0.5f),
            colorMultiplier = 1f,
            fadeDuration = 0.1f
        };
        pauseTutorialButton.navigation = new Navigation { mode = Navigation.Mode.None };
        pauseTutorialButton.onClick.AddListener(OpenTutorialFromPause);

        GameObject labelObject = new GameObject("Label",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        labelObject.transform.SetParent(buttonObject.transform, false);
        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
        label.font = Resources.Load<TMP_FontAsset>(PauseMenuFontResourcePath) ?? TMP_Settings.defaultFontAsset;
        label.fontSize = 16f;
        label.fontStyle = FontStyles.Bold;
        label.alignment = TextAlignmentOptions.Center;
        label.color = new Color(0.82f, 0.95f, 1f, 1f);
        label.text = "TUTORIAL";
        label.raycastTarget = false;
        buttonRect.SetSiblingIndex(settingsButton.GetSiblingIndex());
        ApplyPauseMenuFont(pauseCard);
    }


    private static void ApplyPauseMenuFont(Transform pauseCard)
    {
        TMP_FontAsset pauseMenuFont = Resources.Load<TMP_FontAsset>(PauseMenuFontResourcePath);
        if (pauseMenuFont == null || pauseCard == null)
            return;

        TextMeshProUGUI[] pauseMenuLabels = pauseCard.GetComponentsInChildren<TextMeshProUGUI>(true);
        for (int index = 0; index < pauseMenuLabels.Length; index++)
        {
            if (pauseMenuLabels[index] != null)
                pauseMenuLabels[index].font = pauseMenuFont;
        }
    }

    /// <summary>Starts TutorialScene while preserving this unfinished gameplay session for return.</summary>
    public void OpenTutorialFromPause()
    {
        if (TutorialConfig.IsTutorialModeActive)
            return;

        if (!RunPersistence.QueueCurrentRunForTutorialResume())
        {
            Debug.LogWarning("[Tutorial] Could not preserve the active run, so the tutorial was not opened.");
            return;
        }

        LeaderboardManager.MarkTutorialStartedForActiveSession();
        SetPaused(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        TutorialSceneTransitionFade.LoadTutorialScene();
    }

    private void OnDestroy()
    {
        if (pauseTutorialButton != null)
            pauseTutorialButton.onClick.RemoveListener(OpenTutorialFromPause);
    }



    private void CreatePauseRaycastBlocker()
    {
        if (pausePanel == null || pausePanel.transform.parent == null)
            return;

        Transform panelParent = pausePanel.transform.parent;
        Transform existingBlocker = panelParent.Find("PauseRaycastBlocker");
        if (existingBlocker != null)
        {
            pauseRaycastBlocker = existingBlocker.gameObject;
        }
        else
        {
            pauseRaycastBlocker = new GameObject("PauseRaycastBlocker", typeof(RectTransform),
                typeof(CanvasRenderer), typeof(Image));
            pauseRaycastBlocker.transform.SetParent(panelParent, false);
        }

        pauseRaycastBlocker.layer = pausePanel.layer;
        RectTransform blockerRect = pauseRaycastBlocker.GetComponent<RectTransform>();
        blockerRect.anchorMin = Vector2.zero;
        blockerRect.anchorMax = Vector2.one;
        blockerRect.offsetMin = Vector2.zero;
        blockerRect.offsetMax = Vector2.zero;
        blockerRect.localScale = Vector3.one;
        blockerRect.SetSiblingIndex(pausePanel.transform.GetSiblingIndex());

        Image blockerImage = pauseRaycastBlocker.GetComponent<Image>();
        if (blockerImage == null)
            blockerImage = pauseRaycastBlocker.AddComponent<Image>();
        blockerImage.color = new Color(0f, 0f, 0f, 0f);
        blockerImage.raycastTarget = true;
    }

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape))
            return;

        InfectionSpawner infectionSpawner = FindFirstObjectByType<InfectionSpawner>();
        if (infectionSpawner != null && infectionSpawner.IsAwaitingInfectionTargetSelection)
            return;

        GameObject tutorialPanelObject = GameObject.Find("TutorialPanel");
        if (tutorialPanelObject != null && tutorialPanelObject.activeInHierarchy)
            return;

        if (isPaused && (pausePanel == null || !pausePanel.activeInHierarchy))
            return;

        TogglePause();
    }

    /// <summary>
    /// Toggles the game between paused and running states.
    /// </summary>
    public void TogglePause()
    {
        SetPaused(!isPaused);
    }

    /// <summary>Sets the pause state explicitly for overlays that use the existing pause system.</summary>
    public void SetPaused(bool paused)
    {
        isPaused = paused;
        Time.timeScale = isPaused ? 0f : GameplaySpeed.ResumeTimeScale;

        if (dayCounter == null)
            dayCounter = FindFirstObjectByType<DayCounterUI>();
        if (dayCounter != null)
            dayCounter.SetActive(!isPaused);

        if (humanSnapshotAnimationDriver == null)
            humanSnapshotAnimationDriver = FindFirstObjectByType<HumanSnapshotAnimationDriver>();
        if (humanSnapshotAnimationDriver != null && humanSnapshotAnimationDriver.CharacterAnimator != null)
            humanSnapshotAnimationDriver.CharacterAnimator.speed = isPaused ? 0f : 1f;

        if (pauseRaycastBlocker != null)
        {
            pauseRaycastBlocker.SetActive(isPaused);
            if (isPaused && pausePanel != null)
            {
                pauseRaycastBlocker.transform.SetSiblingIndex(pausePanel.transform.GetSiblingIndex());
                pausePanel.transform.SetAsLastSibling();
            }
        }

        if (pausePanel != null)
            pausePanel.SetActive(isPaused);
    }

    /// <summary>
    /// Clears run-local state and reloads the current gameplay scene from its configured start state.
    /// </summary>
    public void RestartGame()
    {
        SetPaused(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (ConsoleLogUI.Instance != null)
            ConsoleLogUI.Instance.ClearLog();

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    /// <summary>
    /// Resumes time before returning to the main menu.
    /// </summary>
    public void LoadMainMenu()
    {
        RunPersistence.SaveActiveRun();
        SetPaused(false);
        SceneManager.LoadScene("MainMenu");
    }
}
