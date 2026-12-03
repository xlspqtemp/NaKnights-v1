using UnityEngine;

/// <summary>Temporary OnGUI controls for testing TutorialPointer in TutorialScene.</summary>
public sealed class TutorialPointerTester : MonoBehaviour
{
    private const string NeutrophilSlotObjectName = "UnitIcon_1";
    private const string NeutrophilIconChildName = "UnitIcon";
    private const string FastForwardButtonObjectName = "FastForwardButton";
    private const string LayerSelectorObjectName = "LayerSelectionButton";
    private const float OverlayTop = 8f;
    private const float OverlayWidth = 176f;
    private const float OverlayHeight = 182f;
    private const float OverlayRightPadding = 8f;

    [SerializeField] private TutorialPointer tutorialPointer;

    private void Awake()
    {
        if (tutorialPointer == null)
            tutorialPointer = GetComponent<TutorialPointer>();
    }

    private void OnGUI()
    {
        if (tutorialPointer == null)
            return;

        float overlayLeft = Mathf.Max(OverlayRightPadding, Screen.width - OverlayWidth - OverlayRightPadding);
        GUILayout.BeginArea(new Rect(overlayLeft, OverlayTop, OverlayWidth, OverlayHeight),
            "TEMP Pointer Tester", GUI.skin.window);
        if (GUILayout.Button("Point at Neutrophil icon"))
            PointAtNeutrophil();
        if (GUILayout.Button("Point at FF button"))
            PointAtNamedTarget(FastForwardButtonObjectName);
        if (GUILayout.Button("Point at layer selector"))
            PointAtNamedTarget(LayerSelectorObjectName);
        if (GUILayout.Button("Blink Neutrophil"))
            BlinkNeutrophil();
        if (GUILayout.Button("Hide"))
            tutorialPointer.Hide();
        GUILayout.EndArea();
    }

    private void PointAtNeutrophil()
    {
        Transform slot = FindNamedTarget(NeutrophilSlotObjectName);
        Transform icon = slot != null ? slot.Find(NeutrophilIconChildName) : null;
        RectTransform iconRect = icon as RectTransform;
        if (iconRect == null)
        {
            Debug.LogWarning("Tutorial pointer tester could not find " + NeutrophilSlotObjectName + "/" + NeutrophilIconChildName + ".", this);
            return;
        }

        tutorialPointer.PointAt(iconRect);
    }

    private void BlinkNeutrophil()
    {
        Transform slot = FindNamedTarget(NeutrophilSlotObjectName);
        Transform icon = slot != null ? slot.Find(NeutrophilIconChildName) : null;
        RectTransform iconRect = icon as RectTransform;
        if (iconRect == null)
        {
            Debug.LogWarning("Tutorial pointer tester could not find " + NeutrophilSlotObjectName + "/" + NeutrophilIconChildName + ".", this);
            return;
        }

        tutorialPointer.Blink(iconRect);
    }

    private void PointAtNamedTarget(string objectName)
    {
        Transform target = FindNamedTarget(objectName);
        RectTransform targetRect = target as RectTransform;
        if (targetRect == null)
        {
            Debug.LogWarning("Tutorial pointer tester could not find a RectTransform named " + objectName + ".", this);
            return;
        }

        tutorialPointer.PointAt(targetRect);
    }

    private Transform FindNamedTarget(string objectName)
    {
        GameObject targetObject = GameObject.Find(objectName);
        return targetObject != null ? targetObject.transform : null;
    }
}