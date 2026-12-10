using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Custom/Level")]
public class Level : ScriptableObject
{
    public string songName; // should be a key for Music Player
    public double songOffset;
    public double songBpm;
    public double beatOffset; // when orbs should spawn compared to the beat
    public int lastBeat;
    public TextAsset csv;
    public List<Orb> orbs = new();
}
