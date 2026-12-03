using UnityEngine;

/// <summary>Temporary OnGUI controls for testing the TutorialFlowManager.</summary>
public sealed class TutorialFlowDebugOverlay : MonoBehaviour
{
    private const float OverlayLeft = 12f;
    private const float OverlayTop = 12f;
    private const float OverlayWidth = 390f;
    private const float OverlayHeight = 250f;

    [SerializeField] private TutorialFlowManager tutorialFlowManager;

    private void Awake()
    {
        if (tutorialFlowManager == null)
            tutorialFlowManager = GetComponent<TutorialFlowManager>();
    }

    private void OnGUI()
    {
        if (tutorialFlowManager == null)
            return;

        GUILayout.BeginArea(new Rect(OverlayLeft, OverlayTop, OverlayWidth, OverlayHeight), "Tutorial Flow Debug (Temporary)", GUI.skin.window);
        TutorialFlowChapter chapter = tutorialFlowManager.CurrentChapter;
        TutorialFlowMessageStep messageStep = tutorialFlowManager.CurrentStep as TutorialFlowMessageStep;
        GUILayout.Label("Chapter: " + (chapter != null ? chapter.Name : "None"));
        GUILayout.Label("Step: " + (messageStep != null ? messageStep.Text : "None"));

        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Next"))
            tutorialFlowManager.Next();
        if (GUILayout.Button("Back"))
            tutorialFlowManager.Back();
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Skip Chapter"))
            tutorialFlowManager.SkipChapter();
        if (GUILayout.Button("Skip All"))
            tutorialFlowManager.SkipAll();
        GUILayout.EndHorizontal();
        GUILayout.EndArea();
    }
}