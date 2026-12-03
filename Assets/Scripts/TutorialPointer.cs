using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Displays one non-interactive arrow pointer and optional target blink in the tutorial scene.</summary>
public sealed class TutorialPointer : MonoBehaviour
{
    private const string ArrowResourcePath = "UI/Arrow for tutorial";
    private const string OverlayCanvasObjectName = "TutorialPointerOverlayCanvas";
    private const int OverlaySortingOrder = 32767;
    private const float ArrowSize = 68f;
    private const float TargetGap = 10f;
    private const float ScreenEdgePadding = 8f;
    private const float BobAmplitude = 5f;
    private const float BobFrequency = 2.2f;
    private const float BlinkDuration = 1.2f;
    private const float BlinkFrequency = 9f;
    private const float BlinkScaleAmount = 0.045f;
    private const float SpritePixelsPerUnit = 100f;
    private const int ArrowSheetColumns = 4;
    private const int ArrowSheetRows = 4;
    private const int ArrowCellColumn = 1;
    private const int ArrowCellRowFromBottom = 2;

    [SerializeField] private TutorialPointerDirection defaultDirection = TutorialPointerDirection.Auto;
    [SerializeField] private Color blinkColor = new Color(0.25f, 0.95f, 1f, 1f);

    private readonly Vector3[] targetWorldCorners = new Vector3[4];
    private readonly Vector2[] targetScreenCorners = new Vector2[4];
    private readonly List<Graphic> blinkGraphics = new List<Graphic>();
    private readonly List<Color> originalBlinkColors = new List<Color>();
    private RectTransform rectTarget;
    private Transform worldTarget;
    private TutorialPointerDirection requestedDirection;
    private TutorialPointerDirection resolvedDirection;
    private Canvas overlayCanvas;
    private CanvasGroup overlayCanvasGroup;
    private RectTransform overlayRect;
    private RectTransform arrowRect;
    private Image arrowImage;
    private Sprite arrowSprite;
    private RectTransform blinkTarget;
    private Vector3 originalBlinkScale;
    private float blinkStartTime;
    private bool isBlinking;

    private void Awake()
    {
        requestedDirection = defaultDirection;
        CreateOverlay();
    }

    private void LateUpdate()
    {
        UpdatePointer();
        UpdateBlink();
    }

    private void OnDisable()
    {
        StopBlink(true);
        if (arrowImage != null)
            arrowImage.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (arrowSprite != null)
            Destroy(arrowSprite);
        if (overlayCanvas != null)
            Destroy(overlayCanvas.gameObject);
    }

    /// <summary>Points the arrow at a UI element and follows it while it moves.</summary>
    public void PointAt(RectTransform target, TutorialPointerDirection direction = TutorialPointerDirection.Auto)
    {
        StopBlink(true);
        rectTarget = target;
        worldTarget = null;
        requestedDirection = direction;
        if (arrowImage != null)
            arrowImage.gameObject.SetActive(target != null);
    }

    /// <summary>Points the arrow at a world object using the main camera's screen projection.</summary>
    public void PointAt(Transform target, TutorialPointerDirection direction = TutorialPointerDirection.Auto)
    {
        StopBlink(true);
        worldTarget = target;
        rectTarget = null;
        requestedDirection = direction;
        if (arrowImage != null)
            arrowImage.gameObject.SetActive(target != null);
    }

    /// <summary>Flashes and gently scales a UI target without leaving altered appearance behind.</summary>
    public void Blink(RectTransform target)
    {
        StopBlink(true);
        if (target == null || !target.gameObject.activeInHierarchy)
            return;

        blinkTarget = target;
        originalBlinkScale = target.localScale;
        Graphic[] targetGraphics = target.GetComponentsInChildren<Graphic>(true);
        for (int index = 0; index < targetGraphics.Length; index++)
        {
            Graphic graphic = targetGraphics[index];
            if (graphic == null)
                continue;

            blinkGraphics.Add(graphic);
            originalBlinkColors.Add(graphic.color);
        }

        blinkStartTime = Time.unscaledTime;
        isBlinking = true;
    }

    /// <summary>Hides the arrow, stops target blinking, and restores the target appearance.</summary>
    public void Hide()
    {
        rectTarget = null;
        worldTarget = null;
        requestedDirection = defaultDirection;
        StopBlink(true);
        if (arrowImage != null)
            arrowImage.gameObject.SetActive(false);
    }

    private void CreateOverlay()
    {
        GameObject canvasObject = new GameObject(OverlayCanvasObjectName,
            typeof(RectTransform), typeof(Canvas), typeof(CanvasGroup));
        overlayCanvas = canvasObject.GetComponent<Canvas>();
        overlayCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        overlayCanvas.sortingOrder = OverlaySortingOrder;
        overlayCanvas.overrideSorting = true;
        overlayCanvasGroup = canvasObject.GetComponent<CanvasGroup>();
        overlayCanvasGroup.interactable = false;
        overlayCanvasGroup.blocksRaycasts = false;
        overlayCanvasGroup.ignoreParentGroups = true;
        overlayRect = canvasObject.GetComponent<RectTransform>();
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.pivot = new Vector2(0.5f, 0.5f);
        overlayRect.anchoredPosition = Vector2.zero;
        overlayRect.sizeDelta = Vector2.zero;

        GameObject arrowObject = new GameObject("TutorialPointerArrow",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        arrowObject.transform.SetParent(canvasObject.transform, false);
        arrowRect = arrowObject.GetComponent<RectTransform>();
        arrowRect.anchorMin = new Vector2(0.5f, 0.5f);
        arrowRect.anchorMax = new Vector2(0.5f, 0.5f);
        arrowRect.pivot = new Vector2(0.5f, 0.5f);
        arrowRect.sizeDelta = new Vector2(ArrowSize, ArrowSize);
        arrowImage = arrowObject.GetComponent<Image>();
        arrowImage.raycastTarget = false;
        arrowImage.preserveAspect = true;
        arrowSprite = CreateArrowSprite();
        arrowImage.sprite = arrowSprite;
        arrowObject.SetActive(false);
    }

    private Sprite CreateArrowSprite()
    {
        Texture2D arrowTexture = Resources.Load<Texture2D>(ArrowResourcePath);
        if (arrowTexture == null)
        {
            Debug.LogWarning("Tutorial pointer arrow texture was not found at Resources/" + ArrowResourcePath + ".png", this);
            return null;
        }

        Rect arrowCell = new Rect(
            arrowTexture.width * ArrowCellColumn / (float)ArrowSheetColumns,
            arrowTexture.height * ArrowCellRowFromBottom / (float)ArrowSheetRows,
            arrowTexture.width / (float)ArrowSheetColumns,
            arrowTexture.height / (float)ArrowSheetRows);
        Sprite createdSprite = Sprite.Create(arrowTexture, arrowCell, new Vector2(0.5f, 0.5f), SpritePixelsPerUnit,
            0, SpriteMeshType.FullRect);
        createdSprite.name = "TutorialPointerArrowFromResources";
        return createdSprite;
    }

    private void UpdatePointer()
    {
        if (arrowRect == null || arrowImage == null)
            return;

        if (rectTarget != null)
        {
            if (!rectTarget.gameObject.activeInHierarchy)
            {
                arrowImage.gameObject.SetActive(false);
                return;
            }

            rectTarget.GetWorldCorners(targetWorldCorners);
            Canvas targetCanvas = rectTarget.GetComponentInParent<Canvas>();
            Camera uiCamera = targetCanvas != null && targetCanvas.renderMode != RenderMode.ScreenSpaceOverlay
                ? targetCanvas.worldCamera
                : null;
            for (int index = 0; index < targetWorldCorners.Length; index++)
                targetScreenCorners[index] = RectTransformUtility.WorldToScreenPoint(uiCamera, targetWorldCorners[index]);
            PlaceArrow(BuildScreenBounds(targetScreenCorners));
            return;
        }

        if (worldTarget != null)
        {
            if (!worldTarget.gameObject.activeInHierarchy)
            {
                arrowImage.gameObject.SetActive(false);
                return;
            }

            Camera mainCamera = Camera.main;
            if (mainCamera == null)
            {
                arrowImage.gameObject.SetActive(false);
                return;
            }

            Vector3 projectedTarget = mainCamera.WorldToScreenPoint(worldTarget.position);
            if (projectedTarget.z <= 0f)
            {
                arrowImage.gameObject.SetActive(false);
                return;
            }

            Rect screenBounds = new Rect(projectedTarget.x, projectedTarget.y, 0f, 0f);
            PlaceArrow(screenBounds);
            return;
        }

        arrowImage.gameObject.SetActive(false);
    }

    private Rect BuildScreenBounds(Vector2[] screenCorners)
    {
        float minimumX = screenCorners[0].x;
        float maximumX = screenCorners[0].x;
        float minimumY = screenCorners[0].y;
        float maximumY = screenCorners[0].y;
        for (int index = 1; index < screenCorners.Length; index++)
        {
            minimumX = Mathf.Min(minimumX, screenCorners[index].x);
            maximumX = Mathf.Max(maximumX, screenCorners[index].x);
            minimumY = Mathf.Min(minimumY, screenCorners[index].y);
            maximumY = Mathf.Max(maximumY, screenCorners[index].y);
        }

        return Rect.MinMaxRect(minimumX, minimumY, maximumX, maximumY);
    }

    private void PlaceArrow(Rect targetBounds)
    {
        resolvedDirection = requestedDirection == TutorialPointerDirection.Auto
            ? FindRoomiestDirection(targetBounds)
            : requestedDirection;

        Vector2 center = targetBounds.center;
        Vector2 arrowPosition;
        Vector2 bobAxis;
        float rotation;
        switch (resolvedDirection)
        {
            case TutorialPointerDirection.Up:
                arrowPosition = new Vector2(center.x, targetBounds.yMax + TargetGap + ArrowSize * 0.5f);
                bobAxis = Vector2.up;
                rotation = -90f;
                break;
            case TutorialPointerDirection.Down:
                arrowPosition = new Vector2(center.x, targetBounds.yMin - TargetGap - ArrowSize * 0.5f);
                bobAxis = Vector2.down;
                rotation = 90f;
                break;
            case TutorialPointerDirection.Left:
                arrowPosition = new Vector2(targetBounds.xMin - TargetGap - ArrowSize * 0.5f, center.y);
                bobAxis = Vector2.left;
                rotation = 0f;
                break;
            default:
                arrowPosition = new Vector2(targetBounds.xMax + TargetGap + ArrowSize * 0.5f, center.y);
                bobAxis = Vector2.right;
                rotation = 180f;
                break;
        }

        float bobOffset = Mathf.Sin(Time.unscaledTime * BobFrequency) * BobAmplitude;
        arrowPosition += bobAxis * bobOffset;
        float halfArrow = ArrowSize * 0.5f + ScreenEdgePadding;
        arrowPosition.x = Mathf.Clamp(arrowPosition.x, halfArrow, Mathf.Max(halfArrow, Screen.width - halfArrow));
        arrowPosition.y = Mathf.Clamp(arrowPosition.y, halfArrow, Mathf.Max(halfArrow, Screen.height - halfArrow));
        if (!arrowImage.gameObject.activeSelf)
            arrowImage.gameObject.SetActive(true);
        arrowRect.localRotation = Quaternion.Euler(0f, 0f, rotation);
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(overlayRect, arrowPosition, null, out Vector2 localPosition))
            arrowRect.anchoredPosition = localPosition;
    }

    private TutorialPointerDirection FindRoomiestDirection(Rect targetBounds)
    {
        float spaceUp = Screen.height - targetBounds.yMax;
        float spaceDown = targetBounds.yMin;
        float spaceLeft = targetBounds.xMin;
        float spaceRight = Screen.width - targetBounds.xMax;
        TutorialPointerDirection bestDirection = TutorialPointerDirection.Up;
        float bestSpace = spaceUp;

        if (spaceDown > bestSpace)
        {
            bestSpace = spaceDown;
            bestDirection = TutorialPointerDirection.Down;
        }
        if (spaceLeft > bestSpace)
        {
            bestSpace = spaceLeft;
            bestDirection = TutorialPointerDirection.Left;
        }
        if (spaceRight > bestSpace)
            bestDirection = TutorialPointerDirection.Right;

        return bestDirection;
    }

    private void UpdateBlink()
    {
        if (!isBlinking)
            return;

        if (blinkTarget == null || !blinkTarget.gameObject.activeInHierarchy || Time.unscaledTime - blinkStartTime >= BlinkDuration)
        {
            StopBlink(true);
            return;
        }

        float elapsed = Time.unscaledTime - blinkStartTime;
        float pulse = 0.5f + 0.5f * Mathf.Sin(elapsed * BlinkFrequency * Mathf.PI * 2f);
        for (int index = 0; index < blinkGraphics.Count; index++)
        {
            Graphic graphic = blinkGraphics[index];
            if (graphic != null)
                graphic.color = Color.Lerp(originalBlinkColors[index], blinkColor, pulse * 0.82f);
        }
        blinkTarget.localScale = originalBlinkScale * (1f + pulse * BlinkScaleAmount);
    }

    private void StopBlink(bool restoreOriginalAppearance)
    {
        if (restoreOriginalAppearance)
        {
            for (int index = 0; index < blinkGraphics.Count; index++)
            {
                if (blinkGraphics[index] != null)
                    blinkGraphics[index].color = originalBlinkColors[index];
            }
            if (blinkTarget != null)
                blinkTarget.localScale = originalBlinkScale;
        }

        blinkGraphics.Clear();
        originalBlinkColors.Clear();
        blinkTarget = null;
        isBlinking = false;
    }
}