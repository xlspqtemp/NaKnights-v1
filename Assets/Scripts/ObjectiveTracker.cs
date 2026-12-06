using System;
using System.Collections.ObjectModel;
using UnityEngine;

/// <summary>Metrics used to group completed objective bonuses.</summary>
public enum ObjectiveMetric
{
    Neglect,
    Responsiveness,
    Efficiency,
    Wellness,
    Defense
}

/// <summary>Stores objective completion and difficulty-based bonus points without gameplay hooks.</summary>
public sealed class ObjectiveTracker : MonoBehaviour
{
    /// <summary>One objective definition and its runtime completion state.</summary>
    public sealed class Objective
    {
        public string Id { get; }
        public string DisplayName { get; }
        public ObjectiveMetric Metric { get; }
        public bool Completed { get; private set; }
        public int EasyPoints { get; }
        public int NormalPoints { get; }
        public int HardPoints { get; }

        private Objective(string id, string displayName, ObjectiveMetric metric,
            int easyPoints, int normalPoints, int hardPoints)
        {
            Id = id;
            DisplayName = displayName;
            Metric = metric;
            EasyPoints = easyPoints;
            NormalPoints = normalPoints;
            HardPoints = hardPoints;
        }

        internal void MarkComplete()
        {
            Completed = true;
        }

        internal void ResetCompletion()
        {
            Completed = false;
        }
    }

    private Objective[] objectives;
    private ReadOnlyCollection<Objective> readOnlyObjectives;

    /// <summary>Gets all nine objective definitions and their current completion flags.</summary>
    public IReadOnlyList<Objective> Objectives
    {
        get
        {
            EnsureInitialized();
            return readOnlyObjectives;
        }
    }

    private void Awake()
    {
        EnsureInitialized();
    }

    /// <summary>Marks the objective with the specified ID complete. Returns false when the ID is unknown.</summary>
    public bool Complete(string id)
    {
        Objective objective = FindObjective(id);
        if (objective == null)
            return false;

        objective.MarkComplete();
        return true;
    }

    /// <summary>Returns whether the objective with the specified ID is complete.</summary>
    public bool IsComplete(string id)
    {
        Objective objective = FindObjective(id);
        return objective != null && objective.Completed;
    }

    /// <summary>Gets the objective's points for the current Easy, Normal, or Hard difficulty.</summary>
    /// <remarks>Returns zero for unknown IDs, Medium, or unrecognized difficulty names.</remarks>
    public int GetPoints(string id)
    {
        Objective objective = FindObjective(id);
        if (objective == null)
            return 0;

        DifficultyStats difficulty = DifficultySettings.CurrentStats;
        if (difficulty == null)
            return 0;

        if (string.Equals(difficulty.difficultyName, "Easy", StringComparison.OrdinalIgnoreCase))
            return objective.EasyPoints;
        if (string.Equals(difficulty.difficultyName, "Normal", StringComparison.OrdinalIgnoreCase))
            return objective.NormalPoints;
        if (string.Equals(difficulty.difficultyName, "Hard", StringComparison.OrdinalIgnoreCase))
            return objective.HardPoints;

        return 0;
    }

    /// <summary>Totals completed objective points for the specified metric at the current difficulty.</summary>
    public int GetBonusForMetric(ObjectiveMetric metric)
    {
        EnsureInitialized();
        int bonus = 0;
        foreach (Objective objective in objectives)
        {
            if (objective.Completed && objective.Metric == metric)
                bonus += GetPoints(objective.Id);
        }

        return bonus;
    }

    /// <summary>Totals points for all completed objectives at the current difficulty.</summary>
    public int GetTotalBonus()
    {
        EnsureInitialized();
        int bonus = 0;
        foreach (Objective objective in objectives)
        {
            if (objective.Completed)
                bonus += GetPoints(objective.Id);
        }

        return bonus;
    }

    /// <summary>Clears all completion flags. Call this when a new run begins.</summary>
    public void Reset()
    {
        EnsureInitialized();
        foreach (Objective objective in objectives)
            objective.ResetCompletion();
    }

    private Objective FindObjective(string id)
    {
        EnsureInitialized();
        if (string.IsNullOrWhiteSpace(id))
            return null;

        foreach (Objective objective in objectives)
        {
            if (string.Equals(objective.Id, id, StringComparison.OrdinalIgnoreCase))
                return objective;
        }

        return null;
    }

    private void EnsureInitialized()
    {
        if (objectives != null)
            return;

        objectives = new[]
        {
            new Objective("clear-3-bacteria", "Clear 3 bacteria", ObjectiveMetric.Neglect, 1, 1, 2),
            new Objective("contain-a-viral", "Contain a viral", ObjectiveMetric.Neglect, 1, 2, 2),
            new Objective("respond-within-20-seconds", "Respond within 20s", ObjectiveMetric.Responsiveness, 1, 2, 2),
            new Objective("deploy-killer-t-on-viral", "Deploy killer T on a viral", ObjectiveMetric.Efficiency, 1, 2, 2),
            new Objective("tag-a-bacteria-with-b-cell", "Tag a bacteria with B cell", ObjectiveMetric.Efficiency, 1, 2, 2),
            new Objective("day-with-no-wellness-drain", "Day with no wellness drain", ObjectiveMetric.Wellness, 1, 2, 3),
            new Objective("prevent-barrier-breaches", "Prevent barrier breaches", ObjectiveMetric.Defense, 2, 2, 3),
            new Objective("digestive-barrier-above-70-for-a-full-day", "Digestive barrier above 70 for a full day", ObjectiveMetric.Defense, 1, 1, 2),
            new Objective("restore-a-damaged-barrier", "Restore a damaged barrier", ObjectiveMetric.Defense, 1, 1, 2)
        };
        readOnlyObjectives = Array.AsReadOnly(objectives);
    }
}
