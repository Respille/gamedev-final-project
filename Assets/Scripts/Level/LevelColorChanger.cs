using System.Collections.Generic;
using UnityEngine;
using GLI = GlobalLevelInfo;

public class LevelColorChanger : MonoBehaviour
{
    [SerializeField] private new Camera camera;
    [SerializeField] private Renderer groundRenderer;

    private static readonly float pulseBrightness = 0.15f;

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

    private float backgroundBrightness = 0;
    private float floorBrightness = 0;
    private int backgroundPulseIndex = 0;
    private int floorPulseIndex = 0;
    private List<double> backgroundPulses;
    private List<double> floorPulses;
    // infinity so they don't pulse by default
    private double currentBackgroundPulseDuration = Mathf.Infinity;
    private double currentFloorPulseDuration = Mathf.Infinity;


    private List<ColorEntry> backgroundColors;
    private List<ColorEntry> floorColors;
    private Material groundMaterial;
    private double pulseDuration;

    private void Start()
    {
        groundMaterial = groundRenderer.material;
        pulseDuration = GLI.CurrentLevel.pulseDuration;
        PopulateBackgroundAndFloorColorLists(GLI.CurrentLevel.timedColors);
        PopulatePulseLists(GLI.CurrentLevel.timedPulses);
        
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

        // background pulse
        if (backgroundPulseIndex < backgroundPulses.Count)
        {
            if (GLI.timeElapsed > backgroundPulses[backgroundPulseIndex])
            {
                currentBackgroundPulseDuration = 0;
                backgroundPulseIndex++;
            }
        }
        if (currentBackgroundPulseDuration < pulseDuration)
        {
            backgroundBrightness = Mathf.Lerp(pulseBrightness, 0,
                (float)(currentBackgroundPulseDuration / pulseDuration));
            currentBackgroundPulseDuration += Time.deltaTime;
        }

        // floor pulse
        if (floorPulseIndex < floorPulses.Count)
        {
            if (GLI.timeElapsed > floorPulses[floorPulseIndex])
            {
                currentFloorPulseDuration = 0;
                floorPulseIndex++;
            }
        }
        if (currentFloorPulseDuration < pulseDuration)
        {
            floorBrightness = Mathf.Lerp(pulseBrightness, 0,
                (float)(currentFloorPulseDuration / pulseDuration));
            currentFloorPulseDuration += Time.deltaTime;
        }

        // background color
        if (backgroundColorIndex < backgroundColors.Count)
        {
            if (GLI.timeElapsed > nextBackgroundColorTime)
            {
                lastBackgroundColor = nextBackgroundColor;
                lastBackgroundColorTime = nextBackgroundColorTime;
                ChangeBackgroundColor(lastBackgroundColor);

                backgroundColorIndex++;
                if (backgroundColorIndex < backgroundColors.Count) // after incrementing
                {
                    ColorEntry backgroundColorEntry = backgroundColors[backgroundColorIndex];
                    nextBackgroundColor = backgroundColorEntry.color;
                    nextBackgroundColorTime = backgroundColorEntry.timeInSong;
                    TransitionBackgroundColor();
                }
            }
            else
            {
                TransitionBackgroundColor();
            }
        }

        // floor color
        if (floorColorIndex < floorColors.Count)
        {
            if (GLI.timeElapsed > nextFloorColorTime)
            {
                lastFloorColor = nextFloorColor;
                lastFloorColorTime = nextFloorColorTime;
                ChangeFloorColor(lastFloorColor);

                floorColorIndex++;
                if (floorColorIndex < floorColors.Count) // after incrementing
                {
                    ColorEntry floorColorEntry = floorColors[floorColorIndex];
                    nextFloorColor = floorColorEntry.color;
                    nextFloorColorTime = floorColorEntry.timeInSong;
                    TransitionFloorColor();
                }
            }
            else
            {
                TransitionFloorColor();
            }
        }
    }

    private void ChangeBackgroundColor(Color color)
    {
        camera.backgroundColor = color.Brighten(backgroundBrightness);
    }

    private void ChangeFloorColor(Color color)
    {
        groundMaterial.color = color.Brighten(floorBrightness);
    }

    private void TransitionBackgroundColor()
    {
        if (lastBackgroundColorTime == nextBackgroundColorTime) return;
        double elapsed = GLI.timeElapsed - lastBackgroundColorTime;
        double duration = nextBackgroundColorTime - lastBackgroundColorTime;
        ChangeBackgroundColor(Color.Lerp(lastBackgroundColor,
            nextBackgroundColor, (float)(elapsed / duration)));
    }

    private void TransitionFloorColor()
    {
        if (lastFloorColorTime == nextFloorColorTime) return;
        double elapsed = GLI.timeElapsed - lastFloorColorTime;
        double duration = nextFloorColorTime - lastFloorColorTime;
        ChangeFloorColor(Color.Lerp(lastFloorColor,
            nextFloorColor, (float)(elapsed / duration)));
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

    private void PopulatePulseLists(List<PulseEntry> pulseEntries)
    {
        backgroundPulses = new();
        floorPulses = new();

        foreach (var entry in pulseEntries)
        {
            double time = BeatToTimeElapsed(entry.beat);
            if (entry.backgroundPulse)
            {
                backgroundPulses.Add(time);
            }
            if (entry.floorPulse)
            {
                floorPulses.Add(time);
            }
        }
    }
}