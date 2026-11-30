using UnityEngine;

/// <summary>Spawns the cyan CFXR2 ground-hit effect at a gameplay target or unit location.</summary>
public static class CFXR2GroundHitEffect
{
    private const string EffectResourcePath = "CombatEffects/CFXR2 Ground Hit";
    private const float EffectCleanupDelaySeconds = 2f;
    private static readonly Color CyanEffectColor = new Color(0f, 0.92f, 1f, 1f);

    /// <summary>Plays the cyan ground-hit effect at the target's visible center.</summary>
    public static void PlayAtTarget(GameObject target)
    {
        if (target == null)
            return;

        Vector3 effectPosition = GetTargetGroundPoint(target);
        PlayAtPosition(effectPosition, Quaternion.identity);
    }

    /// <summary>Plays the cyan ground-hit effect at a world-space position and rotation.</summary>
    public static void PlayAtPosition(Vector3 position, Quaternion rotation)
    {
        GameObject effectPrefab = Resources.Load<GameObject>(EffectResourcePath);
        if (effectPrefab == null)
        {
            Debug.LogWarning($"[CFXR2GroundHitEffect] Effect prefab was not found at Resources/{EffectResourcePath}.");
            return;
        }

        GameObject effect = Object.Instantiate(effectPrefab, position, rotation);
        effect.name = "CFXR2 Ground Hit Cyan";

        ParticleSystem[] particleSystems = effect.GetComponentsInChildren<ParticleSystem>(true);
        float longestParticleLifetime = 0f;
        foreach (ParticleSystem particleSystem in particleSystems)
        {
            if (particleSystem == null)
                continue;

            ParticleSystem.MainModule main = particleSystem.main;
            main.startColor = new ParticleSystem.MinMaxGradient(CyanEffectColor);
            longestParticleLifetime = Mathf.Max(longestParticleLifetime,
                main.duration + main.startDelay.constantMax + main.startLifetime.constantMax);
        }

        GraphicsQualityEffects.ApplyTo(effect);
        Object.Destroy(effect, Mathf.Max(EffectCleanupDelaySeconds, longestParticleLifetime + 0.5f));
    }

    private static Vector3 GetTargetGroundPoint(GameObject target)
    {
        Collider targetCollider = target.GetComponentInChildren<Collider>();
        if (targetCollider != null)
        {
            Vector3 colliderGroundPoint = targetCollider.bounds.center;
            colliderGroundPoint.y = targetCollider.bounds.min.y;
            return colliderGroundPoint;
        }

        Renderer targetRenderer = target.GetComponentInChildren<Renderer>();
        if (targetRenderer != null)
        {
            Vector3 rendererGroundPoint = targetRenderer.bounds.center;
            rendererGroundPoint.y = targetRenderer.bounds.min.y;
            return rendererGroundPoint;
        }

        return target.transform.position;
    }
}
