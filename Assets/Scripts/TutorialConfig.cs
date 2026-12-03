using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Scene-local switch for suppressing automatic game systems in tutorial scenes.</summary>
public sealed class TutorialConfig : MonoBehaviour
{
    public bool isTutorial = true;

    /// <summary>Returns true only when the active scene has tutorial mode enabled.</summary>
    public static bool IsTutorialModeActive
    {
        get
        {
            TutorialConfig config = FindFirstObjectByType<TutorialConfig>();
            return config != null && config.gameObject.scene == SceneManager.GetActiveScene() && config.isTutorial;
        }
    }
}
