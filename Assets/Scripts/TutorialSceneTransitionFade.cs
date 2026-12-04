using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Fades to black before loading TutorialScene, then reveals its welcome step.</summary>
public sealed class TutorialSceneTransitionFade : MonoBehaviour
{
    private const int OverlaySortingOrder = 32767;
    private const float FadeToBlackDuration = 0.16f;
    private const float FadeFromBlackDuration = 0.28f;
    private const float WelcomeReadyTimeout = 10f;
    private const float RevealSettleDuration = 0.12f;
    private const string TutorialSceneName = "TutorialScene";

    private CanvasGroup canvasGroup;
    private bool started;

    /// <summary>Creates a persistent black overlay and loads the requested scene through it.</summary>
    public static void LoadTutorialScene()
    {
        GameObject transitionObject = new GameObject("TutorialSceneTransitionFade");
        TutorialSceneTransitionFade transition = transitionObject.AddComponent<TutorialSceneTransitionFade>();
        transition.StartTransition();
    }

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        CreateOverlay();
    }

    private void StartTransition()
    {
        if (started)
            return;

        started = true;
        StartCoroutine(TransitionToTutorialScene());
    }

    private void CreateOverlay()
    {
        GameObject canvasObject = new GameObject("TutorialSceneTransitionCanvas",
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
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;

        GameObject blackImageObject = new GameObject("BlackFade", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        blackImageObject.transform.SetParent(canvasObject.transform, false);
        RectTransform blackImageRect = blackImageObject.GetComponent<RectTransform>();
        blackImageRect.anchorMin = Vector2.zero;
        blackImageRect.anchorMax = Vector2.one;
        blackImageRect.offsetMin = Vector2.zero;
        blackImageRect.offsetMax = Vector2.zero;
        Image blackImage = blackImageObject.GetComponent<Image>();
        blackImage.color = Color.black;
        blackImage.raycastTarget = true;
    }

    private IEnumerator TransitionToTutorialScene()
    {
        yield return FadeCanvasGroup(1f, FadeToBlackDuration);
        SceneManager.LoadScene(TutorialSceneName);

        float waited = 0f;
        while (waited < WelcomeReadyTimeout && !IsWelcomeStepReady())
        {
            waited += Time.unscaledDeltaTime;
            yield return null;
        }

        if (IsWelcomeStepReady())
            yield return new WaitForSecondsRealtime(RevealSettleDuration);

        yield return FadeCanvasGroup(0f, FadeFromBlackDuration);
        Destroy(gameObject);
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

    private static bool IsWelcomeStepReady()
    {
        if (SceneManager.GetActiveScene().name != TutorialSceneName)
            return false;

        TutorialFlowManager flowManager = FindFirstObjectByType<TutorialFlowManager>();
        return flowManager != null && flowManager.CurrentStep is TutorialFlowMessageStep &&
            flowManager.CurrentStep.MessagePosition == TutorialFlowMessagePosition.Center;
    }
}
