using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

/// <summary>Coordinates distance-aware gameplay sound effects and state-driven audio loops.</summary>
[DisallowMultipleComponent]
public sealed class GameplaySfxManager : MonoBehaviour
{
    private const float DefaultMinimumDistance = 2f;
    private const float DefaultMaximumDistance = 20f;
    private const float DefaultWorldVolume = 0.8f;
    private const float ZoomedInAudibleRadius = 18f;
    private const float ZoomedOutAudibleRadius = 8f;
    private const float MinimumOrthographicSizeForAudio = 2f;
    private const float MaximumOrthographicSizeForAudio = 150f;
    private const int LymphaticLayerNumber = 1;
    private const int CirculatoryLayerNumber = 2;
    private const int DigestiveLayerNumber = 3;
    private const int RespiratoryLayerNumber = 4;

    [Header("Combat")]
    [SerializeField] private AudioClip pathogenDamageClipOne;
    [SerializeField] private AudioClip pathogenDamageClipTwo;
    [SerializeField] private AudioClip unitsAttackingClip;

    [Header("UI and Activities")]
    [SerializeField] private AudioClip pendingInfectionsPanelClip;
    [SerializeField] private AudioClip hemostasisClip;
    [SerializeField] private AudioClip macrophageTrainingClip;
    [SerializeField] private AudioClip lymphocyteTrainingClip;
    [SerializeField] private AudioClip opsonizationClip;
    [SerializeField] private AudioClip digestiveWindingClip;
    [SerializeField] private AudioClip respiratoryCoughClip;

    [Header("UI Feedback")]
    [SerializeField] private AudioClip sideIconClickClip;
    [SerializeField] private AudioClip commandClickClip;
    [SerializeField] private AudioClip closeButtonClickClip;
    [SerializeField] private AudioClip victoryOutcomeClip;
    [SerializeField] private AudioClip lossOutcomeClip;

    [Header("3D Audio")]
    [SerializeField, Min(0f)] private float minimumDistance = DefaultMinimumDistance;
    [SerializeField, Min(0.1f)] private float maximumDistance = DefaultMaximumDistance;
    [SerializeField, Range(0f, 1f)] private float worldVolume = DefaultWorldVolume;

    private static GameplaySfxManager instance;
    private readonly Dictionary<InfectionSpawner.InfectionMarker, CombatLoopState> combatLoops =
        new Dictionary<InfectionSpawner.InfectionMarker, CombatLoopState>();
    private readonly Dictionary<string, AudioSource> activityLoopSources = new Dictionary<string, AudioSource>();
    private readonly Dictionary<string, GameObject> activityLoopEmitters = new Dictionary<string, GameObject>();
    private readonly List<AudioSource> worldAudioSources = new List<AudioSource>();
    private readonly Dictionary<AudioSource, int> sourceLayerRestrictions = new Dictionary<AudioSource, int>();
    private readonly Dictionary<AudioSource, float> sourceBaseVolumes = new Dictionary<AudioSource, float>();
    private readonly HashSet<Button> registeredCloseButtons = new HashSet<Button>();
    private AudioSource uiAudioSource;
    private AudioSource outcomeAudioSource;
    private AudioSource pendingInfectionsAudioSource;
    private AudioSource respiratoryCoughAudioSource;
    private AudioMixerGroup outputMixerGroup;
    private float nextCloseButtonScanTime;
    private bool combatAudioSuppressed;

    /// <summary>Gets the active gameplay SFX manager, if one is present in the loaded scene.</summary>
    public static GameplaySfxManager Instance => instance;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            enabled = false;
            return;
        }

        instance = this;
        uiAudioSource = GetComponent<AudioSource>();
        if (uiAudioSource == null)
            uiAudioSource = gameObject.AddComponent<AudioSource>();
        uiAudioSource.playOnAwake = false;
        uiAudioSource.loop = false;
        outcomeAudioSource = gameObject.AddComponent<AudioSource>();
        outcomeAudioSource.playOnAwake = false;
        outcomeAudioSource.loop = false;
        outcomeAudioSource.spatialBlend = 0f;
        ResolveOutputMixerGroup();
        if (uiAudioSource.outputAudioMixerGroup == null && outputMixerGroup != null)
            uiAudioSource.outputAudioMixerGroup = outputMixerGroup;
        outcomeAudioSource.outputAudioMixerGroup = outputMixerGroup;
        pendingInfectionsAudioSource = ConfigureWorldSource(gameObject.AddComponent<AudioSource>(),
            pendingInfectionsPanelClip, false, CirculatoryLayerNumber, false);
        respiratoryCoughAudioSource = ConfigureWorldSource(gameObject.AddComponent<AudioSource>(),
            respiratoryCoughClip, false, RespiratoryLayerNumber, false);
        pendingInfectionsAudioSource.volume = 1f;
        respiratoryCoughAudioSource.volume = 1f;
        sourceBaseVolumes[pendingInfectionsAudioSource] = 1f;
        sourceBaseVolumes[respiratoryCoughAudioSource] = 1f;
    }

    private void Update()
    {
        RegisterCloseButtonSounds();
        ApplyZoomAwareWorldVolumes();
        if (combatLoops.Count == 0)
            return;

        List<InfectionSpawner.InfectionMarker> resolvedMarkers = null;
        foreach (KeyValuePair<InfectionSpawner.InfectionMarker, CombatLoopState> entry in combatLoops)
        {
            InfectionSpawner.InfectionMarker marker = entry.Key;
            CombatLoopState state = entry.Value;
            if (marker == null || marker.isRemoving || marker.isContained || marker.resolutionPending || state.emitter == null)
            {
                if (resolvedMarkers == null)
                    resolvedMarkers = new List<InfectionSpawner.InfectionMarker>();
                resolvedMarkers.Add(marker);
                continue;
            }

            if (state.followTarget != null && state.followTarget.gameObject.activeInHierarchy)
                state.emitter.transform.position = state.followTarget.position;
            if (state.pathogenDamageSource != null && !state.pathogenDamageSource.isPlaying)
                PlayNextPathogenDamageClip(state);
        }

        if (resolvedMarkers == null)
            return;

        foreach (InfectionSpawner.InfectionMarker marker in resolvedMarkers)
            StopCombatLoops(marker);
    }

    private void OnDestroy()
    {
        foreach (InfectionSpawner.InfectionMarker marker in new List<InfectionSpawner.InfectionMarker>(combatLoops.Keys))
            StopCombatLoops(marker);

        foreach (string key in new List<string>(activityLoopSources.Keys))
            StopActivityLoop(key);

        StopLossOutcomeLoop();
        foreach (Button closeButton in registeredCloseButtons)
        {
            if (closeButton != null)
                closeButton.onClick.RemoveListener(PlayCloseButtonClick);
        }
        registeredCloseButtons.Clear();

        if (instance == this)
            instance = null;
    }

    /// <summary>Plays the opening sound for one of the designated gameplay HUD side icons.</summary>
    public void PlaySideIconClick()
    {
        if (sideIconClickClip != null && uiAudioSource != null)
            uiAudioSource.PlayOneShot(sideIconClickClip);
    }
    /// <summary>Plays the command click sound for Follow, Abort Target, and Destroy Batch.</summary>
    public void PlayCommandClick()
    {
        if (commandClickClip != null && uiAudioSource != null)
            uiAudioSource.PlayOneShot(commandClickClip);
    }



    /// <summary>Plays the shared sound used by gameplay close and back buttons.</summary>
    public void PlayCloseButtonClick()
    {
        if (closeButtonClickClip != null && uiAudioSource != null)
            uiAudioSource.PlayOneShot(closeButtonClickClip);
    }

    /// <summary>Plays the result sound once for wins or loops the loss sound until dismissed.</summary>
    public void PlayRunOutcomeSound(bool isVictory)
    {
        StopLossOutcomeLoop();
        if (isVictory)
        {
            if (victoryOutcomeClip != null && uiAudioSource != null)
                uiAudioSource.PlayOneShot(victoryOutcomeClip);
            return;
        }

        if (lossOutcomeClip == null || outcomeAudioSource == null)
            return;

        outcomeAudioSource.clip = lossOutcomeClip;
        outcomeAudioSource.loop = true;
        outcomeAudioSource.Play();
    }

    /// <summary>Stops the looping loss sound when the player advances from the loss screen.</summary>
    public void StopLossOutcomeLoop()
    {
        if (outcomeAudioSource == null)
            return;

        outcomeAudioSource.Stop();
        outcomeAudioSource.loop = false;
        outcomeAudioSource.clip = null;
    }

    private void RegisterCloseButtonSounds()
    {
        if (Time.unscaledTime < nextCloseButtonScanTime)
            return;

        nextCloseButtonScanTime = Time.unscaledTime + 0.5f;
        Button[] buttons = FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (Button button in buttons)
        {
            if (button == null || registeredCloseButtons.Contains(button) || !IsCloseButton(button))
                continue;

            ButtonSFX existingButtonSfx = button.GetComponent<ButtonSFX>();
            if (existingButtonSfx != null && closeButtonClickClip != null)
                existingButtonSfx.SetClickClip(closeButtonClickClip);
            else if (existingButtonSfx == null)
                button.onClick.AddListener(PlayCloseButtonClick);
            registeredCloseButtons.Add(button);
        }
    }

    private static bool IsCloseButton(Button button)
    {
        if (button.gameObject.name.IndexOf("close", System.StringComparison.OrdinalIgnoreCase) >= 0)
            return true;

        TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
        if (label == null)
            return false;

        string labelText = label.text.Trim();
        return labelText.Equals("CLOSE", System.StringComparison.OrdinalIgnoreCase) ||
               labelText.Equals("BACK", System.StringComparison.OrdinalIgnoreCase) ||
               labelText == "X" || labelText == "×";
    }

    /// <summary>Stops current combat loops and blocks new combat loops during a scene transition.</summary>
    public void SuppressCombatAudio()
    {
        combatAudioSuppressed = true;
        foreach (InfectionSpawner.InfectionMarker marker in new List<InfectionSpawner.InfectionMarker>(combatLoops.Keys))
            StopCombatLoops(marker);
    }

    /// <summary>Starts the pathogen-damage and unit-attack loops at the struck pathogen.</summary>
    public void StartCombatLoops(InfectionSpawner.InfectionMarker marker, GameObject attacker, GameObject pathogen)
    {
        if (combatAudioSuppressed || marker == null || attacker == null || pathogen == null ||
            marker.isContained || marker.isRemoving || marker.resolutionPending)
            return;

        if (combatLoops.TryGetValue(marker, out CombatLoopState existingState) && existingState.emitter != null)
        {
            existingState.followTarget = pathogen.transform;
            existingState.emitter.transform.position = pathogen.transform.position;
            return;
        }

        if (existingState != null)
            StopCombatLoops(marker);

        GameObject emitter = new GameObject("Gameplay Combat SFX");
        emitter.transform.SetParent(transform, false);
        emitter.transform.position = pathogen.transform.position;

        AudioSource damageSource = null;
        AudioClip firstDamageClip = pathogenDamageClipOne != null ? pathogenDamageClipOne : pathogenDamageClipTwo;
        if (firstDamageClip != null)
        {
            damageSource = ConfigureWorldSource(emitter.AddComponent<AudioSource>(), firstDamageClip, false,
                CirculatoryLayerNumber, true);
            damageSource.Play();
        }

        AudioSource attackSource = null;
        if (unitsAttackingClip != null)
        {
            attackSource = ConfigureWorldSource(emitter.AddComponent<AudioSource>(), unitsAttackingClip, true,
                CirculatoryLayerNumber, true);
            attackSource.Play();
        }

        if (damageSource == null && attackSource == null)
        {
            Destroy(emitter);
            return;
        }

        combatLoops[marker] = new CombatLoopState
        {
            emitter = emitter,
            followTarget = pathogen.transform,
            pathogenDamageSource = damageSource,
            unitAttackSource = attackSource,
            nextDamageClipIndex = firstDamageClip == pathogenDamageClipOne ? 1 : 0
        };
    }

    /// <summary>Stops both combat loops associated with an infection.</summary>
    public void StopCombatLoops(InfectionSpawner.InfectionMarker marker)
    {
        if (marker == null || !combatLoops.TryGetValue(marker, out CombatLoopState state))
            return;

        combatLoops.Remove(marker);
        if (state.pathogenDamageSource != null)
            state.pathogenDamageSource.Stop();
        if (state.unitAttackSource != null)
            state.unitAttackSource.Stop();
        if (state.emitter != null)
            Destroy(state.emitter);
    }

    /// <summary>Plays the Pending Infections panel sound on the Circulatory layer at reduced volume.</summary>
    public void PlayPendingInfectionsPanelClick()
    {
        if (IsSelectedLayer(CirculatoryLayerNumber) && pendingInfectionsAudioSource != null && pendingInfectionsPanelClip != null)
            pendingInfectionsAudioSource.PlayOneShot(pendingInfectionsPanelClip, 0.6f);
    }

    /// <summary>Plays the digestive barrier winding sound only while the Digestive layer is selected.</summary>
    public void SetDigestiveWindLoop(bool isWinding, Transform anchor)
    {
        const string key = "digestive-winding";
        if (isWinding && IsSelectedLayer(DigestiveLayerNumber))
            StartActivityLoop(key, digestiveWindingClip, anchor, Vector3.zero, DigestiveLayerNumber, false);
        else
            StopActivityLoop(key);
    }

    /// <summary>Plays the cough sound only for a valid cough action on the Respiratory layer.</summary>
    public void PlayRespiratoryCough()
    {
        if (IsSelectedLayer(RespiratoryLayerNumber) && respiratoryCoughAudioSource != null && respiratoryCoughClip != null)
            respiratoryCoughAudioSource.PlayOneShot(respiratoryCoughClip);
    }

    /// <summary>Starts the lymphatic training loop while the Lymphatic layer is selected.</summary>
    public void StartTrainingLoop(int nodeIndex, string unitType, Vector3 worldPosition)
    {
        AudioClip clip = string.Equals(unitType, "Macrophage", System.StringComparison.OrdinalIgnoreCase)
            ? macrophageTrainingClip
            : lymphocyteTrainingClip;
        StartActivityLoop(GetTrainingLoopKey(nodeIndex, unitType), clip, null, worldPosition,
            LymphaticLayerNumber, false);
    }

    /// <summary>Stops the training loop for a completed or failed training slot.</summary>
    public void StopTrainingLoop(int nodeIndex, string unitType)
    {
        StopActivityLoop(GetTrainingLoopKey(nodeIndex, unitType));
    }

    /// <summary>Starts the positional Hemostasis loop while the Circulatory layer is selected.</summary>
    public void StartWoundRepairLoop(WoundRepairPoint woundPoint)
    {
        if (woundPoint != null)
            StartActivityLoop("wound:" + woundPoint.GetInstanceID(), hemostasisClip, woundPoint.transform,
                Vector3.zero, CirculatoryLayerNumber, true);
    }

    /// <summary>Stops the Hemostasis loop for the specified wound.</summary>
    public void StopWoundRepairLoop(WoundRepairPoint woundPoint)
    {
        if (woundPoint != null)
            StopActivityLoop("wound:" + woundPoint.GetInstanceID());
    }

    /// <summary>Starts the positional opsonization loop while the Lymphatic layer is selected.</summary>
    public void StartOpsonizationLoop(InfectionSpawner.InfectionMarker marker, Transform tagger)
    {
        if (marker != null && tagger != null)
            StartActivityLoop(GetOpsonizationLoopKey(marker), opsonizationClip, tagger, Vector3.zero,
                LymphaticLayerNumber, true);
    }

    /// <summary>Stops the opsonization loop after tagging finishes or aborts.</summary>
    public void StopOpsonizationLoop(InfectionSpawner.InfectionMarker marker)
    {
        if (marker != null)
            StopActivityLoop(GetOpsonizationLoopKey(marker));
    }

    private void PlayNextPathogenDamageClip(CombatLoopState state)
    {
        AudioClip nextClip = state.nextDamageClipIndex == 0 ? pathogenDamageClipOne : pathogenDamageClipTwo;
        if (nextClip == null)
        {
            state.nextDamageClipIndex = 1 - state.nextDamageClipIndex;
            nextClip = state.nextDamageClipIndex == 0 ? pathogenDamageClipOne : pathogenDamageClipTwo;
        }

        if (nextClip == null || state.pathogenDamageSource == null)
            return;

        state.pathogenDamageSource.clip = nextClip;
        state.pathogenDamageSource.Play();
        state.nextDamageClipIndex = nextClip == pathogenDamageClipOne ? 1 : 0;
    }

    private void StartActivityLoop(string key, AudioClip clip, Transform anchor, Vector3 worldPosition,
        int onlyLayer, bool spatial)
    {
        if (clip == null || string.IsNullOrEmpty(key))
            return;

        if (activityLoopSources.TryGetValue(key, out AudioSource existingSource) && existingSource != null && existingSource.isPlaying)
            return;

        StopActivityLoop(key);
        GameObject emitter = new GameObject("Gameplay SFX - " + key);
        if (anchor != null)
        {
            emitter.transform.SetParent(anchor, false);
            emitter.transform.localPosition = Vector3.zero;
        }
        else
        {
            emitter.transform.SetParent(transform, false);
            emitter.transform.position = worldPosition;
        }

        AudioSource source = ConfigureWorldSource(emitter.AddComponent<AudioSource>(), clip, true, onlyLayer, spatial);
        source.Play();
        activityLoopSources[key] = source;
        activityLoopEmitters[key] = emitter;
    }

    private void StopActivityLoop(string key)
    {
        if (activityLoopSources.TryGetValue(key, out AudioSource source))
        {
            if (source != null)
                source.Stop();
            activityLoopSources.Remove(key);
        }

        if (activityLoopEmitters.TryGetValue(key, out GameObject emitter))
        {
            if (emitter != null)
                Destroy(emitter);
            activityLoopEmitters.Remove(key);
        }
    }

    private AudioSource ConfigureWorldSource(AudioSource source, AudioClip clip, bool loop, int onlyLayer, bool spatial)
    {
        source.clip = clip;
        source.playOnAwake = false;
        source.loop = loop;
        source.volume = worldVolume;
        source.spatialBlend = spatial ? 1f : 0f;
        source.rolloffMode = AudioRolloffMode.Logarithmic;
        Camera listenerCamera = Camera.main;
        float listenerDistance = spatial && listenerCamera != null
            ? Vector3.Distance(source.transform.position, listenerCamera.transform.position)
            : 0f;
        source.minDistance = Mathf.Max(minimumDistance, listenerDistance + 2f);
        source.maxDistance = source.minDistance + Mathf.Max(0.1f, maximumDistance);
        worldAudioSources.Add(source);
        sourceLayerRestrictions[source] = onlyLayer;
        sourceBaseVolumes[source] = worldVolume;
        ResolveOutputMixerGroup();
        if (source.outputAudioMixerGroup == null && outputMixerGroup != null)
            source.outputAudioMixerGroup = outputMixerGroup;
        return source;
    }

    private void ApplyZoomAwareWorldVolumes()
    {
        Camera listenerCamera = Camera.main;
        CameraScript cameraScript = FindFirstObjectByType<CameraScript>();
        int selectedLayer = cameraScript != null ? cameraScript.SelectedLayer : -1;
        float zoom = listenerCamera != null && listenerCamera.orthographic
            ? Mathf.InverseLerp(MinimumOrthographicSizeForAudio, MaximumOrthographicSizeForAudio,
                listenerCamera.orthographicSize)
            : 0f;
        float audibleRadius = Mathf.Lerp(ZoomedInAudibleRadius, ZoomedOutAudibleRadius, zoom);

        for (int index = worldAudioSources.Count - 1; index >= 0; index--)
        {
            AudioSource source = worldAudioSources[index];
            if (source == null)
            {
                worldAudioSources.RemoveAt(index);
                sourceLayerRestrictions.Remove(source);
                sourceBaseVolumes.Remove(source);
                continue;
            }

            sourceLayerRestrictions.TryGetValue(source, out int onlyLayer);
            sourceBaseVolumes.TryGetValue(source, out float baseVolume);
            if (onlyLayer > 0 && selectedLayer != onlyLayer)
            {
                source.volume = 0f;
                continue;
            }

            if (source.spatialBlend < 0.5f || listenerCamera == null)
            {
                source.volume = baseVolume;
                continue;
            }

            Vector3 offset = source.transform.position - listenerCamera.transform.position;
            float horizontalDistance = Vector3.Dot(offset, listenerCamera.transform.right);
            float verticalDistance = Vector3.Dot(offset, listenerCamera.transform.up);
            float viewPlaneDistance = Mathf.Sqrt(horizontalDistance * horizontalDistance + verticalDistance * verticalDistance);
            float normalizedDistance = Mathf.Clamp01(viewPlaneDistance / Mathf.Max(0.1f, audibleRadius));
            float proximityAttenuation = 1f - normalizedDistance * normalizedDistance;
            source.volume = baseVolume * proximityAttenuation;
        }
    }

    private void ResolveOutputMixerGroup()
    {
        if (outputMixerGroup != null)
            return;

        AudioSource[] sources = FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (AudioSource source in sources)
        {
            if (source != null && source.outputAudioMixerGroup != null)
            {
                outputMixerGroup = source.outputAudioMixerGroup;
                return;
            }
        }
    }

    private static bool IsSelectedLayer(int layerNumber)
    {
        CameraScript cameraScript = FindFirstObjectByType<CameraScript>();
        return cameraScript != null && cameraScript.SelectedLayer == layerNumber;
    }

    private static string GetTrainingLoopKey(int nodeIndex, string unitType)
    {
        return "training:" + nodeIndex + ":" + unitType;
    }

    private static string GetOpsonizationLoopKey(InfectionSpawner.InfectionMarker marker)
    {
        return "opsonization:" + marker.GetHashCode();
    }

    private sealed class CombatLoopState
    {
        public GameObject emitter;
        public Transform followTarget;
        public AudioSource pathogenDamageSource;
        public AudioSource unitAttackSource;
        public int nextDamageClipIndex;
    }
}
