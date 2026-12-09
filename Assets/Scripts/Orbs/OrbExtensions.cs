using UnityEngine;

public static class OrbExtensions
{
    public static GameObject GetPrefab(this OrbType orbType)
    {
        return PrefabRegistry.orbPrefabDict[orbType];
    }
}
