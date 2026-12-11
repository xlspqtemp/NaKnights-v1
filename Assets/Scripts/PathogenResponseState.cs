using UnityEngine;

/// <summary>Stores whether an individual pathogen has received a deployment response.</summary>
[DisallowMultipleComponent]
public sealed class PathogenResponseState : MonoBehaviour
{
    public bool hasBeenRespondedTo;
}
