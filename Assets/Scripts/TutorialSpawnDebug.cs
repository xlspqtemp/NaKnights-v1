using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Temporary F9 tester for tutorial bacterial infection spawning.</summary>
public sealed class TutorialSpawnDebug : MonoBehaviour
{
    private const string TutorialSceneName = "TutorialScene";
    private const KeyCode SpawnKey = KeyCode.F9;

    [SerializeField] private string profileName = "Staph";

    /// <summary>Gets the most recent marker created by the F9 tutorial spawn test.</summary>
    public InfectionSpawner.InfectionMarker LastSpawnedMarker { get; private set; }

    private void Update()
    {
        if (!Input.GetKeyDown(SpawnKey))
            return;

        if (!string.Equals(SceneManager.GetActiveScene().name, TutorialSceneName, System.StringComparison.Ordinal) ||
            !TutorialConfig.IsTutorialModeActive)
        {
            return;
        }

        InfectionSpawner infectionSpawner = FindFirstObjectByType<InfectionSpawner>();
        if (infectionSpawner == null)
        {
            Debug.LogWarning("TutorialSpawnDebug could not find InfectionSpawner.", this);
            return;
        }

        InfectionSpawner.InfectionMarker marker = infectionSpawner.SpawnTutorialBacterialInfection(profileName);
        LastSpawnedMarker = marker;
        if (marker != null)
        {
            Debug.Log($"TutorialSpawnDebug spawned {marker.infection.displayName} at {marker.worldPosition}.", this);
        }
    }
}
