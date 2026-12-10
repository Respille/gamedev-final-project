using System.Collections.Generic;
using UnityEngine;
using GLI = GlobalLevelInfo;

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
    private static readonly float orbSpawnY = 1.5f;
    private int beat;
    private int lastBeat;
    private readonly Dictionary<string, Level> levelDict = new();
    private readonly Dictionary<int, Orb> orbDict = new(); // maps beat number to orbs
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
        GLI.CurrentLevel = levelDict[GLI.chosenLevelName];
        beat = 0;
        lastBeat = GLI.CurrentLevel.lastBeat;

        foreach (Orb orb in GLI.CurrentLevel.orbs)
        {
            // assumes only one orb spawns per beat
            orbDict[orb.beatsFromStart] = orb;
        }
    }

    private void Update()
    {
        if (!ongoing) return;

        ResyncToMusic(GLI.CurrentLevel.beatOffset);

        if (timeSinceLastBeat >= GLI.SecondsPerBeat)
        {
            timeSinceLastBeat -= GLI.SecondsPerBeat;
            beat++;
            SpawnOrbIfOnBeat();
            EventSystem.InvokeBeatEvent(beat);
        }

        if (beat > lastBeat)
        {
            ongoing = false; // level complete
        }
    }

    private void StartLevel()
    {
        MusicPlayer.Instance.PlaySong(GLI.CurrentLevel.songName, GLI.CurrentLevel.songOffset);
        ongoing = true;
        timeSinceLastBeat = 0f; // increase this for orbs to spawn earlier
    }

    private void SpawnOrb(Orb orb)
    {
        GameObject prefab = orb.type.GetPrefab();
        float normX = orb.xCoordinate;
        float normZ = orb.yCoordinate;
        Vector3 pos = GroundInfoManager.GetCoordsFromNormalized(normX, normZ);
        pos.y = orbSpawnY;
        GameObject orbObj = Instantiate(prefab, pos, Quaternion.identity);

        if (orbObj.TryGetComponent<OrbBehavior>(out OrbBehavior behavior))
        {
            behavior.targetBeat = beat + 1;
        }
        else
        {
            Debug.LogWarning("Orb has no behavior script attached");
        }
    }

    private void SpawnOrbIfOnBeat()
    {
        if (orbDict.ContainsKey(beat))
        {
            print($"Orb spawned at beat {beat}");
            SpawnOrb(orbDict[beat]);
        }
    }

    private void ResyncToMusic(double beatOffset)
    {
        double timeElapsed = MusicPlayer.GetTime();
        timeSinceLastBeat = timeElapsed - beat * GLI.SecondsPerBeat + beatOffset;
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
