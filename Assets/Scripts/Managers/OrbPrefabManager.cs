using System.Collections.Generic;
using UnityEngine;

public class OrbPrefabManager : MonoBehaviour
{

    [System.Serializable]
    public struct OrbPrefabEntry
    {
        public OrbType type;
        public GameObject prefab;
    }

    [SerializeField] private List<OrbPrefabEntry> entries;
    private Dictionary<OrbType, GameObject> orbPrefabDict = new();

    private static bool done = false;

    private void Start()
    {
        if (done) return;
        done = true;

        foreach (var entry in entries)
        {
            orbPrefabDict[entry.type] = entry.prefab;
        }

        PrefabRegistry.orbPrefabDict = orbPrefabDict;
    }
}
