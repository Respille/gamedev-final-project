using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Custom/Level")]
public class Level : ScriptableObject
{
    public string songName; // should be a key for Music Player
    public float songOffset;
    public float songBpm;
    public int lastBeat;
    public TextAsset csv;
    public List<Orb> orbs = new();
}
