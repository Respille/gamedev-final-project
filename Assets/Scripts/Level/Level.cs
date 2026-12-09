using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Custom/Level")]
public class Level : ScriptableObject
{
    public TextAsset csv;
    public List<Orb> orbs = new();
}
