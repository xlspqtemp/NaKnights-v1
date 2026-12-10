using System.Collections.Generic;
using UnityEngine;

/// <summary>Maps supported routine and random events to one-shot Human Snapshot animation states.</summary>
public sealed class HumanSnapshotAnimationDriver : MonoBehaviour
{
    private const float CrossfadeDuration = 0.25f;
    private const float DefaultOrthographicSize = 10.5f;
    private const float SleepingModelRollDegrees = -90f;
    private const float FramingPadding = 1.12f;
    private const float FramingSmoothing = 8f;
    private const string RespiratoryModelScenePath = "/Layers/Respiratory/Layer- Respiratory System";
    private const float SnapshotLungTargetShoulderWidthRatio = 0.72f;
    private const float SnapshotLungForwardOffsetRatio = 0.08f;
    private const float SnapshotLungModelPulseScale = 0.11f;
    private const float SnapshotLungModelPulseSpeed = 3.2f;
    private const float WoundMarkerPulseScale = 0.22f;
    private const float WoundMarkerPulseSpeed = 4f;
    private static readonly int SnapshotLungBaseColorPropertyId = Shader.PropertyToID("_BaseColor");
    private static readonly int SnapshotLungColorPropertyId = Shader.PropertyToID("_Color");
    private static readonly int IdleState = Animator.StringToHash("Base Layer.Breathing Idle");
    private static readonly int SleepingState = Animator.StringToHash("Base Layer.Sleeping Idle");
    private static readonly int WakingUpState = Animator.StringToHash("Base Layer.Getting Up");
    private static readonly int EatingState = Animator.StringToHash("Base Layer.Sitting Drinking");
    private static readonly int WalkingState = Animator.StringToHash("Base Layer.Walking");
    private static readonly int LeisureState = Animator.StringToHash("Base Layer.Gaming");
    private static readonly int ExerciseState = Animator.StringToHash("Base Layer.Jumping Jacks");
    private static readonly int SkippedMealState = Animator.StringToHash("Base Layer.Sitting");
    private static readonly int SmokingState = Animator.StringToHash("Base Layer.Smoking");
    private static readonly int WoundState = Animator.StringToHash("Base Layer.Injured Walking");
    private static readonly int CoughState = Animator.StringToHash("Base Layer.Laying Severe Cough");

    [SerializeField] private Animator characterAnimator;
    [SerializeField] private Camera previewCamera;
    [SerializeField] private Transform cameraTargetPivot;

    private int lastRequestedStateHash = IdleState;
    private Renderer[] characterRenderers;
    private Quaternion characterBaseWorldRotation;
    private float minimumOrthographicSize = DefaultOrthographicSize;
    private bool sleepingPresentation;
    private readonly Dictionary<string, WoundHighlight> woundHighlights =
        new Dictionary<string, WoundHighlight>(System.StringComparer.OrdinalIgnoreCase);
    private Material woundHighlightMaterial;
    private GameObject snapshotLungModel;
    private Renderer[] snapshotLungRenderers;
    private MaterialPropertyBlock snapshotLungPropertyBlock;
    private Vector3 snapshotLungBaseScale = Vector3.one;
    private Transform snapshotSpineOne;
    private Transform snapshotSpineTwo;
    private Transform snapshotLeftShoulder;
    private Transform snapshotRightShoulder;
    private static readonly Color WoundHighlightColor = new Color(1f, 0.025f, 0.035f, 1f);
    private static readonly Color LungQtePulseLowColor = new Color(0.04f, 0.35f, 0.48f, 0.38f);
    private static readonly Color LungQtePulseHighColor = new Color(0.1f, 0.95f, 1f, 0.68f);

    private sealed class WoundHighlight
    {
        public Transform primaryBone;
        public Transform secondaryBone;
        public GameObject markerObject;
        public float markerRadius;
    }

    /// <summary>Returns the Animator that drives the 3D Human Snapshot model.</summary>
    public Animator CharacterAnimator => characterAnimator;

    private void Awake()
    {
        if (characterAnimator == null)
            characterAnimator = GetComponent<Animator>();

        if (GetComponent<ToonMaterialSwapper>() == null)
            gameObject.AddComponent<ToonMaterialSwapper>();

        if (characterAnimator != null)
        {
            characterBaseWorldRotation = characterAnimator.transform.rotation;
            characterRenderers = characterAnimator.GetComponentsInChildren<Renderer>(true);
        }

        GameObject previewCameraObject = GameObject.Find("HumanSnapshotCamera");
        if (previewCamera == null && previewCameraObject != null)
            previewCamera = previewCameraObject.GetComponent<Camera>();

        GameObject cameraTargetObject = GameObject.Find("HumanSnapshotOrbitPivot");
        if (cameraTargetPivot == null && cameraTargetObject != null)
            cameraTargetPivot = cameraTargetObject.transform;

        if (previewCamera != null && previewCamera.orthographic)
            minimumOrthographicSize = previewCamera.orthographicSize;

        BuildWoundHighlights();
        ApplyGameplaySpeed();
    }

    private void OnEnable()
    {
        RoutineSystem.OnRoutineActivityChanged += HandleRoutineActivityChanged;
        RandomEventSystem.OnRandomEventTriggered += HandleRandomEventTriggered;
        GameplaySpeed.OnSpeedChanged += HandleGameplaySpeedChanged;
        ApplyGameplaySpeed();
    }

    private void OnDisable()
    {
        RoutineSystem.OnRoutineActivityChanged -= HandleRoutineActivityChanged;
        RandomEventSystem.OnRandomEventTriggered -= HandleRandomEventTriggered;
        GameplaySpeed.OnSpeedChanged -= HandleGameplaySpeedChanged;
    }

    private void HandleRoutineActivityChanged(RoutineActivity activity)
    {
        sleepingPresentation = activity == RoutineActivity.Sleeping || activity == RoutineActivity.SleepingIn;
        switch (activity)
        {
            case RoutineActivity.Idle:
                PlayState(IdleState);
                break;
            case RoutineActivity.Sleeping:
            case RoutineActivity.SleepingIn:
                PlayState(SleepingState);
                break;
            case RoutineActivity.WakingUp:
                PlayState(WakingUpState);
                break;
            case RoutineActivity.EatingBreakfast:
            case RoutineActivity.EatingLunch:
            case RoutineActivity.EatingDinner:
            case RoutineActivity.EatingJunkFood:
                PlayState(EatingState);
                break;
            case RoutineActivity.WalkingLightActivity:
                PlayState(WalkingState);
                break;
            case RoutineActivity.LeisureTime:
                PlayState(LeisureState);
                break;
            case RoutineActivity.Exercising:
                PlayState(ExerciseState);
                break;
        }
    }

    private void HandleRandomEventTriggered(RandomEventData eventData)
    {
        if (eventData == null)
            return;

        sleepingPresentation = false;
        switch (eventData.eventName)
        {
            case "Skipped a meal":
                PlayState(SkippedMealState);
                break;
            case "Smoked cigarette":
                PlayState(SmokingState);
                break;
            case "Nicked by a sharp object or tripped and scraped knees":
            case "Tripped on a Rock and Got Scratches":
                PlayState(WoundState);
                break;
            case "Inhaled dust/allergen":
            case "Caught a cold from a sick classmate/coworker":
                PlayState(CoughState);
                break;
        }
    }

    private void BuildWoundHighlights()
    {
        if (characterAnimator == null)
            return;

        Transform[] characterBones = characterAnimator.GetComponentsInChildren<Transform>(true);
        woundHighlightMaterial = CreateWoundHighlightMaterial();
        if (woundHighlightMaterial == null)
        {
            Debug.LogWarning("Human Snapshot wound highlights could not create a red marker material.", this);
            return;
        }

        CreateWoundHighlight("Left Hand", FindBone(characterBones, "mixamorig:LeftHand"), null, 0.36f);
        CreateWoundHighlight("Right Hand", FindBone(characterBones, "mixamorig:RightHand"), null, 0.36f);
        CreateWoundHighlight("Left Arm", FindBone(characterBones, "mixamorig:LeftArm"),
            FindBone(characterBones, "mixamorig:LeftForeArm"), 0.46f);
        CreateWoundHighlight("Right Arm", FindBone(characterBones, "mixamorig:RightArm"),
            FindBone(characterBones, "mixamorig:RightForeArm"), 0.46f);
        CreateWoundHighlight("Left Leg", FindBone(characterBones, "mixamorig:LeftUpLeg"),
            FindBone(characterBones, "mixamorig:LeftLeg"), 0.62f);
        CreateWoundHighlight("Right Leg", FindBone(characterBones, "mixamorig:RightUpLeg"),
            FindBone(characterBones, "mixamorig:RightLeg"), 0.62f);
    }

    private void CreateWoundHighlight(string woundPointName, Transform primaryBone,
        Transform secondaryBone, float markerRadius)
    {
        if (primaryBone == null)
        {
            Debug.LogWarning("Human Snapshot is missing the bone needed to mark " + woundPointName + " wounds.", this);
            return;
        }

        GameObject markerObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        markerObject.name = "Human Snapshot Wound QTE Marker - " + woundPointName;
        markerObject.layer = characterAnimator.gameObject.layer;
        markerObject.transform.localScale = Vector3.one * (markerRadius * 2f);
        Collider markerCollider = markerObject.GetComponent<Collider>();
        if (markerCollider != null)
            Destroy(markerCollider);

        Renderer markerRenderer = markerObject.GetComponent<Renderer>();
        markerRenderer.sharedMaterial = woundHighlightMaterial;
        markerRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        markerRenderer.receiveShadows = false;
        markerObject.SetActive(false);

        woundHighlights[woundPointName] = new WoundHighlight
        {
            primaryBone = primaryBone,
            secondaryBone = secondaryBone,
            markerObject = markerObject,
            markerRadius = markerRadius
        };
    }

    private static Transform FindBone(Transform[] characterBones, string boneName)
    {
        for (int index = 0; index < characterBones.Length; index++)
        {
            if (characterBones[index] != null && characterBones[index].name == boneName)
                return characterBones[index];
        }

        return null;
    }

    private static Material CreateWoundHighlightMaterial()
    {
        Shader markerShader = Shader.Find("Universal Render Pipeline/Unlit");
        if (markerShader == null)
            markerShader = Shader.Find("Unlit/Color");
        if (markerShader == null)
            return null;

        Material markerMaterial = new Material(markerShader)
        {
            name = "Human Snapshot Wound QTE Red Marker",
            hideFlags = HideFlags.DontSave
        };
        if (markerMaterial.HasProperty("_BaseColor"))
            markerMaterial.SetColor("_BaseColor", WoundHighlightColor);
        if (markerMaterial.HasProperty("_Color"))
            markerMaterial.SetColor("_Color", WoundHighlightColor);
        return markerMaterial;
    }

    private void UpdateWoundHighlights()
    {
        float woundPulse = (Mathf.Sin(Time.unscaledTime * WoundMarkerPulseSpeed * Mathf.PI * 2f) + 1f) * 0.5f;
        float woundPulseScale = Mathf.Lerp(1f - WoundMarkerPulseScale, 1f + WoundMarkerPulseScale, woundPulse);
        Color woundPulseColor = Color.Lerp(new Color(0.55f, 0.01f, 0.015f, 1f), WoundHighlightColor, woundPulse);
        if (woundHighlightMaterial != null)
        {
            if (woundHighlightMaterial.HasProperty("_BaseColor"))
                woundHighlightMaterial.SetColor("_BaseColor", woundPulseColor);
            if (woundHighlightMaterial.HasProperty("_Color"))
                woundHighlightMaterial.SetColor("_Color", woundPulseColor);
        }

        foreach (WoundHighlight highlight in woundHighlights.Values)
        {
            if (highlight.markerObject != null && highlight.markerObject.activeSelf)
                highlight.markerObject.SetActive(false);
        }

        IReadOnlyList<WoundRepairPoint> woundPoints = WoundRepairPoint.RegisteredWoundPoints;
        for (int index = 0; index < woundPoints.Count; index++)
        {
            WoundRepairPoint woundPoint = woundPoints[index];
            if (woundPoint == null || !woundPoint.IsWoundQteActive ||
                !woundHighlights.TryGetValue(woundPoint.name, out WoundHighlight highlight) ||
                highlight.markerObject == null)
            {
                continue;
            }

            Vector3 woundPosition = highlight.primaryBone.position;
            if (highlight.secondaryBone != null)
                woundPosition = (woundPosition + highlight.secondaryBone.position) * 0.5f;

            woundPosition -= previewCamera.transform.forward * (highlight.markerRadius * 0.75f);
            highlight.markerObject.transform.position = woundPosition;
            highlight.markerObject.transform.localScale = Vector3.one * (highlight.markerRadius * 2f * woundPulseScale);
            highlight.markerObject.SetActive(true);
        }
    }

    private void UpdateSnapshotLungQteModel()
    {
        if (characterAnimator == null)
            return;

        bool shouldShowLungs = LungInfectionResponse.HasAnyPendingOrActiveQte;
        if (snapshotLungModel == null && !shouldShowLungs)
            return;
        if (snapshotLungModel == null)
            BuildSnapshotLungQteModel();
        if (snapshotLungModel == null)
            return;

        if (snapshotLungModel.activeSelf != shouldShowLungs)
            snapshotLungModel.SetActive(shouldShowLungs);
        if (!shouldShowLungs)
            return;

        UpdateSnapshotLungPlacement();
        float pulse = (Mathf.Sin(Time.unscaledTime * SnapshotLungModelPulseSpeed * Mathf.PI * 2f) + 1f) * 0.5f;
        float scaleMultiplier = 1f + pulse * SnapshotLungModelPulseScale;
        snapshotLungModel.transform.localScale = snapshotLungBaseScale * scaleMultiplier;

        if (snapshotLungPropertyBlock == null)
            snapshotLungPropertyBlock = new MaterialPropertyBlock();
        Color pulseColor = Color.Lerp(LungQtePulseLowColor, LungQtePulseHighColor, pulse);
        foreach (Renderer lungRenderer in snapshotLungRenderers)
        {
            if (lungRenderer == null)
                continue;

            lungRenderer.GetPropertyBlock(snapshotLungPropertyBlock);
            snapshotLungPropertyBlock.SetColor(SnapshotLungBaseColorPropertyId, pulseColor);
            snapshotLungPropertyBlock.SetColor(SnapshotLungColorPropertyId, pulseColor);
            lungRenderer.SetPropertyBlock(snapshotLungPropertyBlock);
        }
    }

    private void BuildSnapshotLungQteModel()
    {
        GameObject respiratoryModel = GameObject.Find(RespiratoryModelScenePath);
        if (respiratoryModel == null)
        {
            Debug.LogWarning("Human Snapshot lung QTE model could not find the Respiratory layer model.", this);
            return;
        }

        MeshFilter sourceMeshFilter = respiratoryModel.GetComponent<MeshFilter>();
        MeshRenderer sourceMeshRenderer = respiratoryModel.GetComponent<MeshRenderer>();
        if (sourceMeshFilter == null || sourceMeshFilter.sharedMesh == null || sourceMeshRenderer == null)
        {
            Debug.LogWarning("Human Snapshot lung QTE model requires a respiratory MeshFilter and MeshRenderer.", this);
            return;
        }

        Transform[] characterBones = characterAnimator.GetComponentsInChildren<Transform>(true);
        snapshotSpineOne = FindBone(characterBones, "mixamorig:Spine1");
        snapshotSpineTwo = FindBone(characterBones, "mixamorig:Spine2");
        snapshotLeftShoulder = FindBone(characterBones, "mixamorig:LeftShoulder");
        snapshotRightShoulder = FindBone(characterBones, "mixamorig:RightShoulder");

        snapshotLungModel = new GameObject("Human Snapshot Lung QTE Model", typeof(MeshFilter), typeof(MeshRenderer));
        snapshotLungModel.layer = characterAnimator.gameObject.layer;
        snapshotLungModel.transform.SetParent(characterAnimator.transform, false);
        snapshotLungModel.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        snapshotLungModel.transform.localScale = Vector3.one;

        MeshFilter snapshotMeshFilter = snapshotLungModel.GetComponent<MeshFilter>();
        snapshotMeshFilter.sharedMesh = sourceMeshFilter.sharedMesh;
        MeshRenderer snapshotMeshRenderer = snapshotLungModel.GetComponent<MeshRenderer>();
        snapshotMeshRenderer.sharedMaterials = sourceMeshRenderer.sharedMaterials;
        snapshotMeshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        snapshotMeshRenderer.receiveShadows = false;
        snapshotMeshRenderer.allowOcclusionWhenDynamic = false;

        float shoulderWidth = snapshotLeftShoulder != null && snapshotRightShoulder != null
            ? Vector3.Distance(snapshotLeftShoulder.position, snapshotRightShoulder.position)
            : sourceMeshFilter.sharedMesh.bounds.size.x;
        float requestedWorldWidth = Mathf.Max(0.01f, shoulderWidth * SnapshotLungTargetShoulderWidthRatio);
        float meshWidth = Mathf.Max(0.001f, sourceMeshFilter.sharedMesh.bounds.size.x);
        float parentWorldScale = Mathf.Max(0.001f, characterAnimator.transform.lossyScale.x);
        snapshotLungBaseScale = Vector3.one * (requestedWorldWidth / (meshWidth * parentWorldScale));
        snapshotLungRenderers = new Renderer[] { snapshotMeshRenderer };
        UpdateSnapshotLungPlacement();
        snapshotLungModel.SetActive(false);
    }

    private void UpdateSnapshotLungPlacement()
    {
        if (snapshotLungModel == null || characterAnimator == null)
            return;

        Transform chestBone = snapshotSpineTwo != null ? snapshotSpineTwo : snapshotSpineOne;
        if (chestBone == null)
            return;

        Vector3 chestCenter = snapshotSpineOne != null && snapshotSpineTwo != null
            ? Vector3.Lerp(snapshotSpineOne.position, snapshotSpineTwo.position, 0.55f)
            : chestBone.position;
        Vector3 towardPreviewCamera = previewCamera != null
            ? (previewCamera.transform.position - chestCenter).normalized
            : characterAnimator.transform.forward;
        snapshotLungModel.transform.position = chestCenter + towardPreviewCamera *
            (snapshotLungBaseScale.x * characterAnimator.transform.lossyScale.x *
                SnapshotLungForwardOffsetRatio / SnapshotLungTargetShoulderWidthRatio);
        snapshotLungModel.transform.rotation = characterAnimator.transform.rotation * Quaternion.Euler(90f, 0f, 0f);
    }

    private void OnDestroy()
    {
        foreach (WoundHighlight highlight in woundHighlights.Values)
        {
            if (highlight.markerObject != null)
                Destroy(highlight.markerObject);
        }
        woundHighlights.Clear();

        if (snapshotLungModel != null)
            Destroy(snapshotLungModel);
        snapshotLungRenderers = null;

        if (woundHighlightMaterial != null)
            Destroy(woundHighlightMaterial);
    }


    private void PlayState(int stateHash)
    {
        if (characterAnimator == null || lastRequestedStateHash == stateHash)
            return;

        if (!characterAnimator.HasState(0, stateHash))
        {
            Debug.LogWarning($"Human Snapshot Animator Controller is missing state hash {stateHash}.", this);
            return;
        }

        lastRequestedStateHash = stateHash;
        characterAnimator.CrossFadeInFixedTime(stateHash, CrossfadeDuration, 0);
    }

    private void LateUpdate()
    {
        if (characterAnimator == null || previewCamera == null || cameraTargetPivot == null ||
            characterRenderers == null || characterRenderers.Length == 0)
            return;

        Transform characterTransform = characterAnimator.transform;
        if (sleepingPresentation)
        {
            Vector3 cameraForward = previewCamera.transform.forward;
            Quaternion sleepRoll = Quaternion.AngleAxis(SleepingModelRollDegrees, cameraForward);
            characterTransform.rotation = sleepRoll * characterBaseWorldRotation;
        }
        else
        {
            characterTransform.rotation = characterBaseWorldRotation;
        }

        UpdateSnapshotLungQteModel();
        UpdateWoundHighlights();

        Bounds combinedBounds = default;
        bool hasBounds = false;
        foreach (Renderer characterRenderer in characterRenderers)
        {
            if (characterRenderer == null || !characterRenderer.enabled || !characterRenderer.gameObject.activeInHierarchy)
                continue;

            if (!hasBounds)
            {
                combinedBounds = characterRenderer.bounds;
                hasBounds = true;
            }
            else
            {
                combinedBounds.Encapsulate(characterRenderer.bounds);
            }
        }

        if (!hasBounds)
            return;

        Transform targetParent = cameraTargetPivot.parent;
        Vector3 targetLocalPosition = targetParent != null
            ? targetParent.InverseTransformPoint(combinedBounds.center)
            : combinedBounds.center;
        float blend = 1f - Mathf.Exp(-FramingSmoothing * Time.unscaledDeltaTime);
        cameraTargetPivot.localPosition = Vector3.Lerp(cameraTargetPivot.localPosition, targetLocalPosition, blend);

        if (!previewCamera.orthographic)
            return;

        Vector3 boundsCenterInCamera = previewCamera.transform.InverseTransformPoint(combinedBounds.center);
        float halfWidthInCamera = 0f;
        float halfHeightInCamera = 0f;
        Vector3 min = combinedBounds.min;
        Vector3 max = combinedBounds.max;
        for (int cornerIndex = 0; cornerIndex < 8; cornerIndex++)
        {
            Vector3 worldCorner = new Vector3(
                (cornerIndex & 1) == 0 ? min.x : max.x,
                (cornerIndex & 2) == 0 ? min.y : max.y,
                (cornerIndex & 4) == 0 ? min.z : max.z);
            Vector3 cameraCorner = previewCamera.transform.InverseTransformPoint(worldCorner);
            halfWidthInCamera = Mathf.Max(halfWidthInCamera, Mathf.Abs(cameraCorner.x - boundsCenterInCamera.x));
            halfHeightInCamera = Mathf.Max(halfHeightInCamera, Mathf.Abs(cameraCorner.y - boundsCenterInCamera.y));
        }

        float verticalSize = Mathf.Max(halfHeightInCamera, halfWidthInCamera / Mathf.Max(previewCamera.aspect, 0.01f));
        float targetOrthographicSize = Mathf.Max(minimumOrthographicSize, verticalSize * FramingPadding);
        previewCamera.orthographicSize = Mathf.Lerp(previewCamera.orthographicSize, targetOrthographicSize, blend);
    }

    private void HandleGameplaySpeedChanged()
    {
        ApplyGameplaySpeed();
    }

    private void ApplyGameplaySpeed()
    {
        if (characterAnimator != null)
            characterAnimator.speed = Time.timeScale == 0f ? 0f : 1f;
    }
}
