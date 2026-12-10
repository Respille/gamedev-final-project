using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct ColorEntry
{
    public double timeInSong;
    public Color color;
}

[System.Serializable]
public struct ColorBeatEntry
{
    public float beat;
    public Color color;
}

[CreateAssetMenu(menuName = "Custom/Level")]
public class Level : ScriptableObject
{
    public string songName; // should be a key for Music Player
    public double songOffset;
    public double songBpm;
    [Range(0.1f, 2f)] public double orbSpawnDuration; // orbs spawn this many seconds before the beat
    [Range(0.1f, 2f)] public double orbHittableDuration; // orbs can be hit for points for this many seconds
    public double beatOffset; // when orbs should become hittable compared to the beat
    public int lastBeat;
    public TextAsset csv;
    public List<Orb> orbs = new();
    public Color startingBackgroundColor;
    public List<ColorBeatEntry> backgroundColors;
    public Color startingFloorColor;
    public List<ColorBeatEntry> floorColors;
}
