using System.Collections.Generic;
using UnityEngine;

public class LevelPlayer : MonoBehaviour
{
    [System.Serializable]
    public struct LevelEntry
    {
        public string name;
        public Level level;
    }

    [SerializeField] private List<LevelEntry> levelList;

    private bool ongoing = false;
    private bool justStarted = false;
    private static readonly string chosenLevelName = "Level 1"; // change later
    private static readonly float orbSpawnY = 1.5f;
    private Level currentLevel;
    private double secondsPerBeat;
    private int beat;
    private int lastBeat;
    private readonly Dictionary<string, Level> levelDict = new();
    private Dictionary<int, Orb> orbDict = new(); // maps beat number to orbs
    private double timeSinceLastBeat;

    private void Awake()
    {
        foreach (var entry in levelList)
        {
            levelDict[entry.name] = entry.level;
        }
    }

    private void Start()
    {
        currentLevel = levelDict[chosenLevelName];
        secondsPerBeat = 1 / currentLevel.songBpm * 60;
        beat = 0;
        lastBeat = currentLevel.lastBeat;

        foreach (Orb orb in currentLevel.orbs)
        {
            // assumes only one orb spawns per beat
            orbDict[orb.beatsFromStart] = orb;
        }
    }

    private void Update()
    {
        if (!ongoing) return;

        if (justStarted)
        {
            SpawnOrbIfOnBeat(); // spawn orb at beat 0
            justStarted = false;
        }
        else
        {
            //timeSinceLastBeat += Time.deltaTime;
            ResyncToMusic();
        }

        if (timeSinceLastBeat >= secondsPerBeat)
        {
            timeSinceLastBeat -= secondsPerBeat;
            beat++;
            SpawnOrbIfOnBeat();
        }
    }

    private void StartLevel()
    {
        MusicPlayer.Instance.PlaySong(currentLevel.songName, currentLevel.songOffset);
        ongoing = true;
        justStarted = true;
        timeSinceLastBeat = 0f; // increase this for orbs to spawn earlier
    }

    private void SpawnOrb(Orb orb)
    {
        GameObject prefab = orb.type.GetPrefab();
        float normX = orb.xCoordinate;
        float normZ = orb.yCoordinate;
        Vector3 pos = GroundInfoManager.GetCoordsFromNormalized(normX, normZ);
        pos.y = orbSpawnY;
        Instantiate(prefab, pos, Quaternion.identity);
    }

    private void SpawnOrbIfOnBeat()
    {
        if (orbDict.ContainsKey(beat))
        {
            print($"Orb spawned at beat {beat}");
            SpawnOrb(orbDict[beat]);
        }
    }

    private void ResyncToMusic()
    {
        double timeElapsed = MusicPlayer.GetTime();
        timeSinceLastBeat = timeElapsed - beat * secondsPerBeat - 0.15;
    }

    private void OnEnable()
    {
        EventSystem.LevelStartEvent += StartLevel;
    }

    private void OnDisable()
    {
        EventSystem.LevelStartEvent -= StartLevel;
    }
}
