using System.Collections;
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

    private static readonly string chosenLevelName = "Level 1"; // change later
    private static readonly float orbSpawnY = 1.5f;
    private Level currentLevel;
    private float secondsPerBeat;
    private int beat;
    private int lastBeat;
    private readonly Dictionary<string, Level> levelDict = new();
    private Dictionary<int, Orb> orbDict = new(); // maps beat number to orbs
    private WaitForSeconds wait;
    private Coroutine orbSpawningCoroutine;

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
        wait = new WaitForSeconds(secondsPerBeat);

        foreach (Orb orb in currentLevel.orbs)
        {
            // assumes only one orb spawns per beat
            orbDict[orb.beatsFromStart] = orb;
        }
    }

    private void StartLevel()
    {
        MusicPlayer.Instance.PlaySong(currentLevel.songName, currentLevel.songOffset);
        orbSpawningCoroutine = StartCoroutine(OrbSpawner());
    }

    IEnumerator OrbSpawner()
    {
        while (beat <= lastBeat)
        {
            print("Coroutine is running");
            if (orbDict.ContainsKey(beat))
            {
                print($"Orb spawned at beat {beat}");
                SpawnOrb(orbDict[beat]);
            }
            beat++;
            yield return wait;
        }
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

    private void OnEnable()
    {
        EventSystem.LevelStartEvent += StartLevel;
    }

    private void OnDisable()
    {
        EventSystem.LevelStartEvent -= StartLevel;
    }
}
