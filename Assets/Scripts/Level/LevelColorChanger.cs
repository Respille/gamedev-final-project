using System.Collections.Generic;
using UnityEngine;
using GLI = GlobalLevelInfo;
using System.Linq;

public class LevelColorChanger : MonoBehaviour
{
    [SerializeField] private new Camera camera;
    [SerializeField] private Renderer groundRenderer;

    private Color lastBackgroundColor;
    private double lastBackgroundColorTime;
    private Color nextBackgroundColor;
    private double nextBackgroundColorTime;
    // index of nextBackgroundColor in the level's list
    private int backgroundColorIndex;
    private Color lastFloorColor;
    private double lastFloorColorTime;
    private Color nextFloorColor;
    private double nextFloorColorTime;
    // index of nextFloorColor in the level's list
    private int floorColorIndex;

    private List<ColorEntry> backgroundColors;
    private List<ColorEntry> floorColors;
    private Material groundMaterial;

    private void Start()
    {
        groundMaterial = groundRenderer.material;
        PopulateBackgroundAndFloorColorLists(GLI.CurrentLevel.colors);
        
        lastBackgroundColor = GLI.CurrentLevel.startingBackgroundColor;
        lastBackgroundColorTime = 0;
        backgroundColorIndex = 0;
        camera.backgroundColor = lastBackgroundColor;
        if (backgroundColors.Count > 0)
        {
            ColorEntry backgroundColorEntry = backgroundColors[0];
            nextBackgroundColor = backgroundColorEntry.color;
            nextBackgroundColorTime = backgroundColorEntry.timeInSong;
        }

        lastFloorColor = GLI.CurrentLevel.startingFloorColor;
        lastFloorColorTime = 0;
        floorColorIndex = 0;
        groundMaterial.color = lastFloorColor;
        if (floorColors.Count > 0)
        {
            ColorEntry floorColorEntry = floorColors[0];
            nextFloorColor = floorColorEntry.color;
            nextFloorColorTime = floorColorEntry.timeInSong;
        }
    }

    // LateUpdate so LevelPlayer can change GLI.timeElapsed first
    private void LateUpdate()
    {
        if (!GLI.isMusicPlaying)
        {
            return;
        }

        //print($"GLI.timeElapsed: {GLI.timeElapsed}, lastBackgroundColorTime: {lastBackgroundColorTime}, " +
        //    $"lastFloorColorTime: {lastFloorColorTime}, " +
        //    $"nextBackgroundColorTime: {nextBackgroundColorTime}, " +
        //    $"nextFloorColorTime: {nextFloorColorTime}");

        if (backgroundColorIndex < backgroundColors.Count)
        {
            if (GLI.timeElapsed > nextBackgroundColorTime)
            {
                lastBackgroundColor = nextBackgroundColor;
                lastBackgroundColorTime = nextBackgroundColorTime;
                camera.backgroundColor = lastBackgroundColor;

                backgroundColorIndex++;
                if (backgroundColorIndex < backgroundColors.Count) // after incrementing
                {
                    ColorEntry backgroundColorEntry = backgroundColors[backgroundColorIndex];
                    nextBackgroundColor = backgroundColorEntry.color;
                    nextBackgroundColorTime = backgroundColorEntry.timeInSong;
                    ChangeBackgroundColor();
                }
            }
            else
            {
                ChangeBackgroundColor();
            }
        }

        if (floorColorIndex < floorColors.Count)
        {
            if (GLI.timeElapsed > nextFloorColorTime)
            {
                lastFloorColor = nextFloorColor;
                lastFloorColorTime = nextFloorColorTime;
                groundMaterial.color = lastFloorColor;

                floorColorIndex++;
                if (floorColorIndex < floorColors.Count) // after incrementing
                {
                    ColorEntry floorColorEntry = floorColors[floorColorIndex];
                    nextFloorColor = floorColorEntry.color;
                    nextFloorColorTime = floorColorEntry.timeInSong;
                    ChangeFloorColor();
                }
            }
            else
            {
                ChangeFloorColor();
            }
        }
    }

    private void ChangeBackgroundColor()
    {
        if (lastBackgroundColorTime == nextBackgroundColorTime) return;
        double elapsed = GLI.timeElapsed - lastBackgroundColorTime;
        double duration = nextBackgroundColorTime - lastBackgroundColorTime;
        camera.backgroundColor = Color.Lerp(lastBackgroundColor,
            nextBackgroundColor, (float)(elapsed / duration));
    }

    private void ChangeFloorColor()
    {
        if (lastFloorColorTime == nextFloorColorTime) return;
        double elapsed = GLI.timeElapsed - lastFloorColorTime;
        double duration = nextFloorColorTime - lastFloorColorTime;
        groundMaterial.color = Color.Lerp(lastFloorColor,
            nextFloorColor, (float)(elapsed / duration));
    }

    private double BeatToTimeElapsed(float beat)
    {
        return beat * GLI.SecondsPerBeat - GLI.CurrentLevel.beatOffset;
    }

    private void PopulateBackgroundAndFloorColorLists(List<ColorBeatEntry> colorBeatEntries)
    {
        backgroundColors = new();
        floorColors = new();

        foreach (var entry in colorBeatEntries)
        {
            double time = BeatToTimeElapsed(entry.beat);
            if (!entry.ignoreBackgroundColor)
            {
                backgroundColors.Add(new ColorEntry
                {
                    timeInSong = time,
                    color = entry.backgroundColor
                });
            }
            if (!entry.ignoreFloorColor)
            {
                floorColors.Add(new ColorEntry
                {
                    timeInSong = time,
                    color = entry.floorColor
                });
            }
        }
    }
}