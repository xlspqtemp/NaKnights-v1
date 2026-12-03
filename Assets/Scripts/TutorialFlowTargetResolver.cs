using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Resolves a scene GameObject by hierarchy path or exact object name.</summary>
[Serializable]
public sealed class TutorialFlowTargetResolver
{
    [SerializeField] private string hierarchyPath;
    [SerializeField] private string objectName;
    [SerializeField] private int index;
    [SerializeField] private string childName;

    /// <summary>Creates an empty resolver for Unity serialization.</summary>
    public TutorialFlowTargetResolver()
    {
        hierarchyPath = string.Empty;
        objectName = string.Empty;
        index = 0;
        childName = string.Empty;
    }

    /// <summary>Creates a resolver for a hierarchy path or exact object name.</summary>
    public TutorialFlowTargetResolver(string hierarchyPath, string objectName, int index, string childName)
    {
        this.hierarchyPath = hierarchyPath;
        this.objectName = objectName;
        this.index = Mathf.Max(0, index);
        this.childName = childName;
    }

    /// <summary>Finds the requested target among loaded scene objects, including inactive objects.</summary>
    public GameObject Resolve()
    {
        string normalizedPath = NormalizePath(hierarchyPath);
        List<GameObject> matches = new List<GameObject>();
        GameObject[] sceneObjects = Resources.FindObjectsOfTypeAll<GameObject>();
        for (int objectIndex = 0; objectIndex < sceneObjects.Length; objectIndex++)
        {
            GameObject sceneObject = sceneObjects[objectIndex];
            if (sceneObject == null || !sceneObject.scene.IsValid())
                continue;

            bool pathMatches = !string.IsNullOrEmpty(normalizedPath) &&
                               string.Equals(GetHierarchyPath(sceneObject.transform), normalizedPath, StringComparison.Ordinal);
            bool nameMatches = string.IsNullOrEmpty(normalizedPath) && !string.IsNullOrEmpty(objectName) &&
                               string.Equals(sceneObject.name, objectName, StringComparison.Ordinal);
            if (pathMatches || nameMatches)
                matches.Add(sceneObject);
        }

        matches.Sort((first, second) => string.CompareOrdinal(
            GetHierarchyPath(first.transform), GetHierarchyPath(second.transform)));
        if (index < 0 || index >= matches.Count)
            return null;

        GameObject target = matches[index];
        if (!string.IsNullOrEmpty(childName))
        {
            Transform child = target.transform.Find(childName);
            target = child != null ? child.gameObject : null;
        }

        return target;
    }

    private static string NormalizePath(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return null;

        return path.Trim().Trim('/');
    }

    private static string GetHierarchyPath(Transform target)
    {
        string path = target.name;
        Transform parent = target.parent;
        while (parent != null)
        {
            path = parent.name + "/" + path;
            parent = parent.parent;
        }

        return path;
    }
}