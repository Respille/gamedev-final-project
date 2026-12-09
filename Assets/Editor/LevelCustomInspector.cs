using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Level))]
public class LevelCustomInspector : Editor
{
    private static readonly Dictionary<string, OrbType> orbDict = new() {
        { "s", OrbType.SliceableOrb }, { "g", OrbType.ShootableOrb }
    };

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        if (!GUILayout.Button("Import CSV")) return;

        Level catalog = (Level) target;
        if (catalog.csv == null)
        {
            Debug.LogError("Please assign a CSV file");
            return;
        }

        string[] lines = catalog.csv.text.Split(
            new[] { '\r', '\n' },
            StringSplitOptions.RemoveEmptyEntries
        );

        List<Orb> imported = new();

        // skip header row (row 0)
        for (int i = 1; i < lines.Length; i++)
        {
            string[] columns = lines[i].Split(',');

            if (columns.Length < 3)
            {
                Debug.LogWarning($"In CSV, row {i + 1} is in the wrong format");
                continue;
            }

            string orbKey = columns[1].Trim();
            if (!orbDict.ContainsKey(orbKey))
            {
                Debug.LogWarning($"In CSV, row {i + 1} has invalid orb type");
                continue;
            }

            imported.Add(new Orb
            {
                beatsFromStart = int.Parse(columns[0].Trim(), CultureInfo.InvariantCulture),
                type = orbDict[orbKey],
                xCoordinate = float.Parse(columns[2].Trim(), CultureInfo.InvariantCulture),
                yCoordinate = float.Parse(columns[3].Trim(), CultureInfo.InvariantCulture),
            });
        }

        Undo.RecordObject(catalog, "Import CSV");
        catalog.orbs = imported;
        EditorUtility.SetDirty(catalog);
        AssetDatabase.SaveAssets();
    }
}
