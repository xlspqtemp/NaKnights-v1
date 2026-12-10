using System;
using System.Collections.Generic;

/// <summary>Tracks the visibility and per-layer rotation of contextual gameplay hints.</summary>
public static class GameplayHints
{
    public static event Action StateChanged;

    private const int HardDifficultyIndex = 3;
    private static readonly Dictionary<int, int> NextHintIndexesByLayer = new Dictionary<int, int>();

    /// <summary>Gets whether contextual hints are allowed for the active difficulty and scene.</summary>
    public static bool AreHintsAllowed =>
        DifficultySettings.ActiveRunDifficultyIndex != HardDifficultyIndex &&
        !TutorialConfig.IsTutorialModeActive;

    /// <summary>Gets whether a single contextual hint is currently displayed.</summary>
    public static bool IsVisible { get; private set; }

    /// <summary>Gets the layer whose hint is currently displayed.</summary>
    public static int VisibleLayer { get; private set; } = -1;

    /// <summary>Gets the index of the currently displayed hint within its layer roster.</summary>
    public static int VisibleHintIndex { get; private set; } = -1;

    /// <summary>Returns whether a contextual hint is currently displayed.</summary>
    public static bool AreEnabled => IsVisible;

    /// <summary>Toggles the current hint off or displays the next hint in the selected layer's roster.</summary>
    /// <param name="layerNumber">The currently selected system layer.</param>
    /// <param name="hintCount">The number of hints available for that layer.</param>
    /// <returns>True when a hint is visible after the toggle.</returns>
    public static bool Cycle(int layerNumber, int hintCount)
    {
        if (!AreHintsAllowed)
        {
            if (IsVisible)
            {
                IsVisible = false;
                StateChanged?.Invoke();
            }
            return false;
        }

        if (IsVisible)
        {
            int visibleLayerHintCount = layerNumber == VisibleLayer ? hintCount : 0;
            if (visibleLayerHintCount > 0)
                NextHintIndexesByLayer[VisibleLayer] = (VisibleHintIndex + 1) % visibleLayerHintCount;
            IsVisible = false;
            StateChanged?.Invoke();
            return false;
        }

        if (hintCount <= 0)
            return false;

        if (!NextHintIndexesByLayer.TryGetValue(layerNumber, out int nextHintIndex))
            nextHintIndex = 0;

        VisibleLayer = layerNumber;
        VisibleHintIndex = nextHintIndex % hintCount;
        IsVisible = true;
        StateChanged?.Invoke();
        return true;
    }

    /// <summary>Hides the current hint without advancing its layer's roster.</summary>
    public static void HideForLayerChange()
    {
        if (!IsVisible)
            return;

        IsVisible = false;
        StateChanged?.Invoke();
    }

    /// <summary>Clears hint visibility and cycle positions when a gameplay scene is loaded.</summary>
    public static void ResetForScene()
    {
        NextHintIndexesByLayer.Clear();
        IsVisible = false;
        VisibleLayer = -1;
        VisibleHintIndex = -1;
        StateChanged?.Invoke();
    }
}
