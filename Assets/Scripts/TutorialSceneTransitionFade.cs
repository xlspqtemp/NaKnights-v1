using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

/// <summary>Plays the tutorial briefing and closing videos with fades and skip controls.</summary>
public sealed class TutorialSceneTransitionFade : MonoBehaviour
{
    private const int OverlaySortingOrder = 32767;
    private const float FadeToBlackDuration = 0.22f;
    private const float FadeFromBlackDuration = 0.32f;
    private const float VideoPrepareTimeout = 20f;
    private const float TransitionFrameDelay = 0.08f;
    private const string TutorialSceneName = "TutorialScene";
    private const string GameSceneName = "Game";
    private const string BriefingVideoResourcePath = "Tutorial briefing scenes/NaKnights Briefing scene";
    private const string ClosingVideoResourcePath = "Tutorial briefing scenes/Naknights Closing scene";
    private const string SkipButtonFontResourcePath = "BankGothicMediumSDF";
    private const int VideoTextureWidth = 1920;
    private const int VideoTextureHeight = 1080;

    private static TutorialSceneTransitionFade activeTransition;
    private static bool briefingActive;

    private CanvasGroup canvasGroup;
    private RawImage videoImage;
    private Button skipButton;
    private VideoPlayer videoPlayer;
    private RenderTexture videoRenderTexture;
    private bool skipRequested;
    private bool playbackFinished;
    private bool playbackFailed;
    private bool started;

    /// <summary>Indicates that the briefing video is currently gating tutorial startup.</summary>
    public static bool IsBriefingActive => briefingActive;

    /// <summary>Creates a persistent transition overlay, then loads TutorialScene and plays its briefing.</summary>
    public static void LoadTutorialScene()
    {
        if (activeTransition != null)
            return;

        briefingActive = true;
        TutorialSceneTransitionFade transition = CreateTransition();
        transition.StartBriefingTransition();
    }

    /// <summary>Fades out of the tutorial, plays the closing video, then loads Game.</summary>
    public static void PlayClosingSceneAndLoadGame()
    {
        if (activeTransition != null)
            return;

        TutorialSceneTransitionFade transition = CreateTransition();
        transition.StartClosingTransition();
    }

    private static TutorialSceneTransitionFade CreateTransition()
    {
        GameObject transitionObject = new GameObject("TutorialSceneTransitionFade");
        return transitionObject.AddComponent<TutorialSceneTransitionFade>();
    }

    private void Awake()
    {
        if (activeTransition != null && activeTransition != this)
        {
            Destroy(gameObject);
            return;
        }

        activeTransition = this;
        DontDestroyOnLoad(gameObject);
        CreateOverlay();
    }

    private void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= HandleVideoFinished;
            videoPlayer.errorReceived -= HandleVideoError;
            videoPlayer.Stop();
        }

        if (videoRenderTexture != null)
        {
            videoRenderTexture.Release();
            Destroy(videoRenderTexture);
        }

        if (activeTransition == this)
            activeTransition = null;
    }

    private void CreateOverlay()
    {
        GameObject canvasObject = new GameObject("TutorialCinematicCanvas",
            typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CanvasGroup));
        canvasObject.transform.SetParent(transform, false);

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.overrideSorting = true;
        canvas.sortingOrder = OverlaySortingOrder;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasGroup = canvasObject.GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = true;

        GameObject blackImageObject = new GameObject("BlackFade", typeof(RectTransform), typeof(Image));
        blackImageObject.transform.SetParent(canvasObject.transform, false);
        RectTransform blackImageRect = blackImageObject.GetComponent<RectTransform>();
        blackImageRect.anchorMin = Vector2.zero;
        blackImageRect.anchorMax = Vector2.one;
        blackImageRect.offsetMin = Vector2.zero;
        blackImageRect.offsetMax = Vector2.zero;
        Image blackImage = blackImageObject.GetComponent<Image>();
        blackImage.color = Color.black;
        blackImage.raycastTarget = true;

        GameObject videoObject = new GameObject("TutorialVideo", typeof(RectTransform), typeof(RawImage));
        videoObject.transform.SetParent(canvasObject.transform, false);
        RectTransform videoRect = videoObject.GetComponent<RectTransform>();
        videoRect.anchorMin = Vector2.zero;
        videoRect.anchorMax = Vector2.one;
        videoRect.offsetMin = Vector2.zero;
        videoRect.offsetMax = Vector2.zero;
        videoImage = videoObject.GetComponent<RawImage>();
        videoImage.color = Color.white;
        videoImage.raycastTarget = false;
        videoImage.enabled = false;

        CreateSkipButton(canvasObject.transform);
        CreateVideoPlayer();
    }

    private void CreateSkipButton(Transform canvasTransform)
    {
        GameObject buttonObject = new GameObject("SkipVideoButton",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(Outline));
        buttonObject.transform.SetParent(canvasTransform, false);
        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(1f, 0f);
        buttonRect.anchorMax = new Vector2(1f, 0f);
        buttonRect.pivot = new Vector2(1f, 0f);
        buttonRect.anchoredPosition = new Vector2(-20f, 20f);
        buttonRect.sizeDelta = new Vector2(330f, 104f);

        Image buttonImage = buttonObject.GetComponent<Image>();
        buttonImage.color = new Color(0.035f, 0.16f, 0.19f, 0.94f);
        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = buttonImage;
        button.transition = Selectable.Transition.ColorTint;
        button.colors = new ColorBlock
        {
            normalColor = new Color(0.035f, 0.16f, 0.19f, 0.94f),
            highlightedColor = new Color(0.05f, 0.32f, 0.36f, 1f),
            pressedColor = new Color(0.02f, 0.43f, 0.48f, 1f),
            selectedColor = new Color(0.05f, 0.32f, 0.36f, 1f),
            disabledColor = new Color(0.035f, 0.16f, 0.19f, 0.5f),
            colorMultiplier = 1f,
            fadeDuration = 0.1f
        };
        Outline outline = buttonObject.GetComponent<Outline>();
        outline.effectColor = new Color(0.15f, 0.8f, 0.82f, 0.6f);
        outline.effectDistance = new Vector2(2f, 2f);
        button.onClick.AddListener(RequestSkip);

        GameObject labelObject = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        labelObject.transform.SetParent(buttonObject.transform, false);
        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;
        TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
        label.font = Resources.Load<TMP_FontAsset>(SkipButtonFontResourcePath) ?? TMP_Settings.defaultFontAsset;
        label.text = "SKIP";
        label.fontSize = 30f;
        label.fontStyle = FontStyles.Bold;
        label.color = new Color(0.94f, 0.98f, 0.98f, 1f);
        label.alignment = TextAlignmentOptions.Center;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.raycastTarget = false;
        skipButton = button;
    }

    private void CreateVideoPlayer()
    {
        videoRenderTexture = new RenderTexture(VideoTextureWidth, VideoTextureHeight, 0, RenderTextureFormat.ARGB32)
        {
            name = "Tutorial Cinematic Render Texture"
        };
        videoRenderTexture.Create();
        videoPlayer = gameObject.AddComponent<VideoPlayer>();
        videoPlayer.playOnAwake = false;
        videoPlayer.isLooping = false;
        videoPlayer.waitForFirstFrame = true;
        videoPlayer.renderMode = VideoRenderMode.RenderTexture;
        videoPlayer.targetTexture = videoRenderTexture;
        videoPlayer.aspectRatio = VideoAspectRatio.FitInside;
        videoPlayer.audioOutputMode = VideoAudioOutputMode.Direct;
        videoPlayer.loopPointReached += HandleVideoFinished;
        videoPlayer.errorReceived += HandleVideoError;
    }

    private void StartBriefingTransition()
    {
        if (started)
            return;

        started = true;
        StartCoroutine(PlayBriefingThenLoadTutorial());
    }

    private void StartClosingTransition()
    {
        if (started)
            return;

        started = true;
        StartCoroutine(PlayClosingThenLoadGame());
    }

    private IEnumerator PlayBriefingThenLoadTutorial()
    {
        yield return FadeCanvasGroup(1f, FadeToBlackDuration);
        SceneManager.LoadScene(TutorialSceneName);
        yield return null;
        yield return PlayVideo(BriefingVideoResourcePath);
        yield return FadeCanvasGroup(0f, FadeFromBlackDuration);
        canvasGroup.interactable = false;
        briefingActive = false;
        Destroy(gameObject);
    }

    private IEnumerator PlayClosingThenLoadGame()
    {
        yield return FadeCanvasGroup(1f, FadeToBlackDuration);
        yield return PlayVideo(ClosingVideoResourcePath);
        if (videoImage != null)
            videoImage.enabled = false;
        if (skipButton != null)
            skipButton.gameObject.SetActive(false);

        SceneManager.LoadScene(GameSceneName);
        yield return null;
        yield return FadeCanvasGroup(0f, FadeFromBlackDuration);
        canvasGroup.interactable = false;
        Destroy(gameObject);
    }

    private IEnumerator PlayVideo(string resourcePath)
    {
        VideoClip clip = Resources.Load<VideoClip>(resourcePath);
        if (clip == null)
        {
            Debug.LogError("Tutorial video was not found at Resources/" + resourcePath + ".mp4");
            yield break;
        }

        skipRequested = false;
        playbackFinished = false;
        playbackFailed = false;
        videoImage.enabled = false;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        videoPlayer.clip = clip;
        videoPlayer.Prepare();

        float prepareWait = 0f;
        while (!videoPlayer.isPrepared && !playbackFailed && !skipRequested && prepareWait < VideoPrepareTimeout)
        {
            prepareWait += Time.unscaledDeltaTime;
            yield return null;
        }

        if (skipRequested || playbackFailed || !videoPlayer.isPrepared)
        {
            videoPlayer.Stop();
            yield break;
        }

        videoImage.texture = videoRenderTexture;
        videoImage.enabled = true;
        videoPlayer.Play();

        while (!playbackFinished && !playbackFailed && !skipRequested)
            yield return null;

        videoPlayer.Stop();
        videoImage.enabled = false;
        yield return new WaitForSecondsRealtime(TransitionFrameDelay);
    }

    private void RequestSkip()
    {
        skipRequested = true;
    }

    private void HandleVideoFinished(VideoPlayer source)
    {
        playbackFinished = true;
    }

    private void HandleVideoError(VideoPlayer source, string message)
    {
        playbackFailed = true;
        Debug.LogWarning("Tutorial video playback failed: " + message, this);
    }

    private IEnumerator FadeCanvasGroup(float targetAlpha, float duration)
    {
        if (canvasGroup == null)
            yield break;

        float startAlpha = canvasGroup.alpha;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = duration > 0f ? Mathf.Clamp01(elapsed / duration) : 1f;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, progress);
            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
    }
}
