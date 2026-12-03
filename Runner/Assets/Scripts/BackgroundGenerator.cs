using System.Collections.Generic;
using UnityEngine;

public class BackgroundGenerator : MonoBehaviour
{
    public GameObject[] objects;
    [Min(0)] public int childrenToDeactivate = 5;

    readonly List<GameObject> childObjects = new List<GameObject>();
    readonly List<bool> originalActiveStates = new List<bool>();
    bool childrenCached;

    void Start()
    {
        RandomizeChildren();
    }

    public void RandomizeChildren()
    {
        if (!childrenCached)
        {
            CacheChildren();
        }

        List<GameObject> candidates = new List<GameObject>();
        for (int i = 0; i < childObjects.Count; i++)
        {
            GameObject child = childObjects[i];
            if (child == null)
            {
                continue;
            }

            bool wasActive = originalActiveStates[i];
            child.SetActive(wasActive);
            if (wasActive)
            {
                candidates.Add(child);
            }
        }

        int numberToDeactivate = Mathf.Min(Mathf.Max(0, childrenToDeactivate), candidates.Count);
        for (int i = 0; i < numberToDeactivate; i++)
        {
            int randomIndex = Random.Range(i, candidates.Count);
            GameObject temporary = candidates[i];
            candidates[i] = candidates[randomIndex];
            candidates[randomIndex] = temporary;

            candidates[i].SetActive(false);
        }
    }

    void CacheChildren()
    {
        HashSet<GameObject> uniqueChildren = new HashSet<GameObject>();

        if (objects == null || objects.Length == 0)
        {
            AddChildren(transform, uniqueChildren);
        }
        else
        {
            foreach (GameObject parentObject in objects)
            {
                if (parentObject != null)
                {
                    AddChildren(parentObject.transform, uniqueChildren);
                }
            }
        }

        childrenCached = true;
    }

    void AddChildren(Transform parent, HashSet<GameObject> uniqueChildren)
    {
        foreach (Transform child in parent)
        {
            if (uniqueChildren.Add(child.gameObject))
            {
                childObjects.Add(child.gameObject);
                originalActiveStates.Add(child.gameObject.activeSelf);
            }
        }
    }
}
