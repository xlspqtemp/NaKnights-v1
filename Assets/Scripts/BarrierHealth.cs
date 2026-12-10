using UnityEngine;
using UnityEngine.Serialization;

/// <summary>Tracks the remaining protective barrier for a body system.</summary>
public sealed class BarrierHealth : MonoBehaviour
{
    private const float MaximumBarrier = 100f;
    private const float DebugBarrierAdjustment = 10f;
    private const string DigestiveOrdersContainerPath = "/Event Handlers/HUDCanvas/DigestiveOrdersContainer";
    private const string RespiratoryOrdersContainerPath = "/Event Handlers/HUDCanvas/RespiratoryOrdersContainer";

    private static int lastDebugBarrierShortcutFrame = -1;

    public AudioClip breachSfx;
    [SerializeField] private AudioSource breachAudioSource;

    [FormerlySerializedAs("CurrentBarrier")]
    [SerializeField] private float currentBarrier = MaximumBarrier;

    public float CurrentBarrier
    {
        get => currentBarrier;
        set
        {
            if (currentBarrier == value)
                return;

            float previousBarrier = currentBarrier;
            currentBarrier = value;
            OnBarrierValueChanged?.Invoke(previousBarrier, currentBarrier);
        }
    }

    public bool IsBreached { get; private set; }

    /// <summary>Raised when positive damage actually reduces this barrier's current value.</summary>
    public event System.Action<float> OnBarrierDamaged;

    /// <summary>Raised when restoration actually increases the current barrier value.</summary>
    public event System.Action<float> OnBarrierRestored;

    /// <summary>Raised when the barrier transitions from unbreached to breached.</summary>
    public event System.Action OnBarrierBreached;

    /// <summary>Raised when the current barrier value changes, with its previous and new values.</summary>
    public event System.Action<float, float> OnBarrierValueChanged;

    public AudioClip BreachSfx => breachSfx;

    private void Awake()
    {
        CurrentBarrier = Mathf.Clamp(CurrentBarrier, 0f, MaximumBarrier);
        if (breachAudioSource == null)
            breachAudioSource = GetComponent<AudioSource>();
        if (breachAudioSource == null)
            breachAudioSource = gameObject.AddComponent<AudioSource>();

        breachAudioSource.playOnAwake = false;
        breachAudioSource.loop = true;
        breachAudioSource.spatialBlend = 0f;
        RefreshBreachState();
    }

    private void Update()
    {
        RefreshBreachState();
        RefreshBreachAudio();
        HandleDebugBarrierShortcuts();
    }

    private void HandleDebugBarrierShortcuts()
    {
        if (lastDebugBarrierShortcutFrame == Time.frameCount)
            return;
        lastDebugBarrierShortcutFrame = Time.frameCount;

        bool controlHeld = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
        if (!controlHeld)
            return;

        bool decreasePressed = Input.GetKeyDown(KeyCode.Minus) || Input.GetKeyDown(KeyCode.KeypadMinus);
        bool shiftHeld = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        bool increasePressed = (shiftHeld && Input.GetKeyDown(KeyCode.Equals)) || Input.GetKeyDown(KeyCode.KeypadPlus);
        if (!decreasePressed && !increasePressed)
            return;

        float adjustment = decreasePressed ? -DebugBarrierAdjustment : DebugBarrierAdjustment;
        BarrierHealth[] activeBarriers = FindObjectsByType<BarrierHealth>(FindObjectsSortMode.None);
        foreach (BarrierHealth barrier in activeBarriers)
            barrier.AdjustBarrier(adjustment);
    }

    private void AdjustBarrier(float amount)
    {
        float previousBarrier = CurrentBarrier;
        CurrentBarrier = Mathf.Clamp(CurrentBarrier + amount, 0f, MaximumBarrier);
        float appliedChange = CurrentBarrier - previousBarrier;

        if (appliedChange < 0f)
            OnBarrierDamaged?.Invoke(-appliedChange);
        else if (appliedChange > 0f)
            OnBarrierRestored?.Invoke(appliedChange);

        RefreshBreachState();
    }

    private void OnDisable()
    {
        if (breachAudioSource != null && breachAudioSource.isPlaying)
            breachAudioSource.Stop();
    }

    /// <summary>Reduces the barrier by difficulty-scaled damage and updates its breach state.</summary>
    public void TakeDamage(float amount)
    {
        float previousBarrier = CurrentBarrier;
        DifficultyStats difficultyStats = DifficultySettings.CurrentStats;
        float damageMultiplier = difficultyStats != null
            ? Mathf.Max(0f, difficultyStats.barrierDamageMultiplier)
            : 1f;
        if (amount > 0f)
            CurrentBarrier = Mathf.Clamp(CurrentBarrier - amount * damageMultiplier, 0f, MaximumBarrier);

        float appliedDamage = previousBarrier - CurrentBarrier;
        if (appliedDamage > 0f)
            OnBarrierDamaged?.Invoke(appliedDamage);

        RefreshBreachState();
    }

    /// <summary>Restores the barrier without exceeding its maximum value.</summary>
    public void RestoreBarrier(float amount)
    {
        float previousBarrier = CurrentBarrier;
        if (amount > 0f)
            CurrentBarrier = Mathf.Clamp(CurrentBarrier + amount, 0f, MaximumBarrier);

        float restoredAmount = CurrentBarrier - previousBarrier;
        if (restoredAmount > 0f)
            OnBarrierRestored?.Invoke(restoredAmount);

        RefreshBreachState();
    }

    private void RefreshBreachState()
    {
        bool isCurrentlyBreached = CurrentBarrier <= 0f;
        if (isCurrentlyBreached && !IsBreached)
        {
            IsBreached = true;
            OnBarrierBreached?.Invoke();
            Debug.LogWarning($"[Barrier] {name} Barrier has been breached! Next day pathogens will be severely mutated.", this);
        }
        else if (!isCurrentlyBreached)
        {
            IsBreached = false;
        }
    }

    private void RefreshBreachAudio()
    {
        bool shouldPlay = IsBreached && breachSfx != null && IsLayerVisible();
        if (!shouldPlay)
        {
            if (breachAudioSource.isPlaying)
                breachAudioSource.Stop();
            return;
        }

        if (breachAudioSource.clip != breachSfx)
        {
            breachAudioSource.Stop();
            breachAudioSource.clip = breachSfx;
        }

        if (!breachAudioSource.isPlaying)
            breachAudioSource.Play();
    }

    private bool IsLayerVisible()
    {
        string ordersContainerPath = gameObject.name == "Digestive"
            ? DigestiveOrdersContainerPath
            : gameObject.name == "Respiratory" ? RespiratoryOrdersContainerPath : null;
        if (ordersContainerPath == null)
            return false;

        GameObject ordersContainer = GameObject.Find(ordersContainerPath);
        CanvasGroup canvasGroup = ordersContainer != null ? ordersContainer.GetComponent<CanvasGroup>() : null;
        return canvasGroup != null && canvasGroup.alpha > 0.5f;
    }
}
