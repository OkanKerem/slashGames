using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class LevelDataStaticCreator : Editor
{
    [MenuItem("TileMatch/Create Example Level")]
    public static void CreateExampleLevel()
    {
        // 1. Create the Instance
        LevelDataSO newLevel = ScriptableObject.CreateInstance<LevelDataSO>();
        newLevel.tilesInLevel = new List<LevelDataSO.TilePositionData>();

        // 2. Find your TileTypeSO assets by name
      
        TileTypeSO hotdogtype = FindTileType("HotDog");
        TileTypeSO pizzatype = FindTileType("Pizza");

        if (hotdogtype == null || pizzatype == null)
        {
            Debug.LogError("Could not find TileTypeSO assets named 'Apple' or 'Orange'. Please create them first.");
            return;
        }

       

        // Index 0: Bottom Left Apple
        newLevel.tilesInLevel.Add(new LevelDataSO.TilePositionData
        {
            tileType = hotdogtype,
            position = new Vector3(0, 0, 0),
            layer = 0,
            initialBlockingCount = 1, // Blocked by Index 2
            tilesUnderMeIndices = new List<int>()
        });

        // Index 1: Bottom Right Apple
        newLevel.tilesInLevel.Add(new LevelDataSO.TilePositionData
        {
            tileType = hotdogtype,
            position = new Vector3(1.2f, 0, 0),
            layer = 0,
            initialBlockingCount = 1, // Blocked by Index 2
            tilesUnderMeIndices = new List<int>()
        });

        // Index 2: Top Apple (The Blocker)
        newLevel.tilesInLevel.Add(new LevelDataSO.TilePositionData
        {
            tileType = hotdogtype,
            position = new Vector3(0.6f, 0.4f, 0),
            layer = 1,
            initialBlockingCount = 0, // Top tile is free
            tilesUnderMeIndices = new List<int> { 0, 1 } // Blocks 0 and 1
        });

        // --- STACK B (ORANGE) ---

        // Index 3: Bottom Left Orange
        newLevel.tilesInLevel.Add(new LevelDataSO.TilePositionData
        {
            tileType = pizzatype,
            position = new Vector3(3f, 0, 0),
            layer = 0,
            initialBlockingCount = 1, // Blocked by Index 5
            tilesUnderMeIndices = new List<int>()
        });

        // Index 4: Bottom Right Orange
        newLevel.tilesInLevel.Add(new LevelDataSO.TilePositionData
        {
            tileType = pizzatype,
            position = new Vector3(4.2f, 0, 0),
            layer = 0,
            initialBlockingCount = 1, // Blocked by Index 5
            tilesUnderMeIndices = new List<int>()
        });

        // Index 5: Top Orange (The Blocker)
        newLevel.tilesInLevel.Add(new LevelDataSO.TilePositionData
        {
            tileType = pizzatype,
            position = new Vector3(3.6f, 0.4f, 0),
            layer = 1,
            initialBlockingCount = 0, // Top tile is free
            tilesUnderMeIndices = new List<int> { 3, 4 } // Blocks 3 and 4
        });

        // 3. Save the Asset to the Project
        AssetDatabase.CreateAsset(newLevel, "Assets/Resources/ExampleLevel_1.asset");
        AssetDatabase.SaveAssets();

        EditorUtility.FocusProjectWindow();
        Selection.activeObject = newLevel;

        Debug.Log("Example Level Created successfully at Assets/Resources/ExampleLevel_1.asset");
    }

    private static TileTypeSO FindTileType(string name)
    {
        string[] guids = AssetDatabase.FindAssets($"{name} t:TileTypeSO");
        if (guids.Length > 0)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[0]);
            return AssetDatabase.LoadAssetAtPath<TileTypeSO>(path);
        }
        return null;
    }
}