using UnityEngine;

/// <summary>Displays the active click or wait step's message without changing the existing flow overlay.</summary>
public sealed class TutorialFlowStepMessageOverlay : MonoBehaviour
{
    private const float PanelWidth = 640f;
    private const float PanelHeight = 58f;
    private const float VerticalScreenPosition = 0.34f;
    private const float ScreenEdgePadding = 12f;
    private const int FontSize = 20;

    private string message;

    /// <summary>Shows the supplied step message.</summary>
    public void ShowMessage(string text)
    {
        message = text;
    }

    /// <summary>Hides the step message.</summary>
    public void ClearMessage()
    {
        message = null;
    }

    private void OnGUI()
    {
        if (string.IsNullOrEmpty(message) || Event.current.type != EventType.Repaint)
            return;

        float left = Mathf.Max(ScreenEdgePadding, (Screen.width - PanelWidth) * 0.5f);
        float top = Mathf.Clamp(Screen.height * VerticalScreenPosition, ScreenEdgePadding,
            Mathf.Max(ScreenEdgePadding, Screen.height - PanelHeight - ScreenEdgePadding));
        Rect messageRect = new Rect(left, top, PanelWidth, PanelHeight);
        GUI.Box(messageRect, GUIContent.none);
        GUIStyle labelStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = FontSize,
            wordWrap = true
        };
        GUI.Label(messageRect, message, labelStyle);
    }
}