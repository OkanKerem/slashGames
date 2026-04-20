using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class LevelEditorWindow : EditorWindow
{
    private LevelDataSO currentLevel;
    private TileTypeSO selectedTileType;
    private int currentLayer = 0;
    private float gridSnap = 1.0f;

    [MenuItem("Window/Tile Match/Level Designer")]
    public static void ShowWindow() => GetWindow<LevelEditorWindow>("Level Designer");

    private void OnEnable() => SceneView.duringSceneGui += OnSceneGUI;
    private void OnDisable() => SceneView.duringSceneGui -= OnSceneGUI;

    private void OnGUI()
    {
        currentLevel = (LevelDataSO)EditorGUILayout.ObjectField("Level Data", currentLevel, typeof(LevelDataSO), false);
        selectedTileType = (TileTypeSO)EditorGUILayout.ObjectField("Tile Type", selectedTileType, typeof(TileTypeSO), false);
        currentLayer = EditorGUILayout.IntField("Current Layer", currentLayer);
        gridSnap = EditorGUILayout.FloatField("Grid Snap", gridSnap);

        if (GUILayout.Button("Auto-Calculate Blocking Logic")) CalculateBlocking();
        
        EditorGUILayout.HelpBox(
            "USAGE:\n1. Click the Scene view to focus it.\n2. SHIFT + Left Click: add tile\n3. ALT + Left Click: remove tile",
            MessageType.Info);
    }

private void OnSceneGUI(SceneView sceneView)
{
    if (currentLevel == null) return;

    Event e = Event.current;
    int controlID = GUIUtility.GetControlID(FocusType.Passive);

    // 1. Draw existing tiles
    if (currentLevel.tilesInLevel != null)
    {
        foreach (var tile in currentLevel.tilesInLevel)
        {
            if (tile.tileType == null) continue;

            // Visualization: wire cube size is always 1
            Handles.color = (tile.layer == currentLayer) ? Color.yellow : new Color(1, 1, 1, 0.3f);
            Handles.DrawWireCube(tile.position, new Vector3(1f, 1f, 0.1f));

            GUIStyle textStyle = new GUIStyle();
            textStyle.normal.textColor = Handles.color;
            textStyle.alignment = TextAnchor.MiddleCenter;
            Handles.Label(tile.position, tile.tileType.name, textStyle);
        }
    }

    // 2. Mouse ray and snap (0.5 step in scene)
    Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);
    Plane groundPlane = new Plane(Vector3.forward, Vector3.zero);
    
    if (groundPlane.Raycast(ray, out float distance))
    {
        Vector3 worldPos = ray.GetPoint(distance);
        
        // Fixed 0.5 snap for placement preview
        float snapValue = 0.5f;
        Vector3 snappedPos = new Vector3(
            Mathf.Round(worldPos.x / snapValue) * snapValue,
            Mathf.Round(worldPos.y / snapValue) * snapValue,
            0
        );

        // Preview wire cube (size: 1)
        Handles.color = e.alt ? Color.red : Color.cyan;
        Handles.DrawWireCube(snappedPos, new Vector3(1f, 1f, 0.1f));
        Handles.Label(snappedPos + Vector3.up * 0.7f, $"Snap: 0.5 | Layer: {currentLayer}");

        // 3. Paint with shift (add) / alt (remove)
        if ((e.type == EventType.MouseDown || e.type == EventType.MouseDrag) && e.button == 0)
        {
            if (e.shift)
            {
                GUIUtility.hotControl = controlID;
                AddTile(snappedPos);
                e.Use();
            }
            else if (e.alt)
            {
                GUIUtility.hotControl = controlID;
                RemoveTile(snappedPos);
                e.Use();
            }
        }
    }
    
    if (e.type == EventType.MouseUp) GUIUtility.hotControl = 0;
    sceneView.Repaint();
}
private void AddTile(Vector3 pos)
{
    if (currentLevel == null || selectedTileType == null) return;

    if (currentLevel.tilesInLevel == null)
    {
        currentLevel.tilesInLevel = new List<LevelDataSO.TilePositionData>();
    }

    bool exists = currentLevel.tilesInLevel.Exists(t =>
        t.layer == currentLayer &&
        Mathf.Abs(t.position.x - pos.x) < 1f &&
        Mathf.Abs(t.position.y - pos.y) < 1f
    );

    if (exists)
    {
        Debug.LogWarning("A tile already exists at this position on the current layer.");
        return;
    }

    Undo.RecordObject(currentLevel, "Add Tile");

    LevelDataSO.TilePositionData newData = new LevelDataSO.TilePositionData
    {
        tileType = selectedTileType,
        position = pos,
        layer = currentLayer,
        tilesUnderMeIndices = new List<int>(),
        initialBlockingCount = 0
    };

    currentLevel.tilesInLevel.Add(newData);

    EditorUtility.SetDirty(currentLevel);
    AssetDatabase.SaveAssets();
}

    private void RemoveTile(Vector3 pos)
    {
        Undo.RecordObject(currentLevel, "Remove Tile");
        currentLevel.tilesInLevel.RemoveAll(t => Vector2.Distance(t.position, pos) < 0.1f && t.layer == currentLayer);
        EditorUtility.SetDirty(currentLevel);
    }

  private void CalculateBlocking()
{
    if (currentLevel == null || currentLevel.tilesInLevel == null)
    {
        Debug.LogWarning("Level asset or tile list is missing.");
        return;
    }

    Undo.RecordObject(currentLevel, "Calculate Blocking");

    List<LevelDataSO.TilePositionData> tiles = currentLevel.tilesInLevel;

    // 1. Reset dependency lists and blocking counts
    for (int i = 0; i < tiles.Count; i++)
    {
        if (tiles[i] == null)
            continue;

        if (tiles[i].tilesUnderMeIndices == null)
        {
            tiles[i].tilesUnderMeIndices = new List<int>();
        }
        else
        {
            tiles[i].tilesUnderMeIndices.Clear();
        }

        tiles[i].initialBlockingCount = 0;
    }

    // 2. Build blocking graph: upper tiles list lower tiles beneath them
    for (int i = 0; i < tiles.Count; i++)
    {
        if (tiles[i] == null)
            continue;

        Vector3 currentPos = tiles[i].position;
        int currentLayer = tiles[i].layer;

        for (int j = 0; j < tiles.Count; j++)
        {
            if (i == j || tiles[j] == null)
                continue;

            // Only tiles strictly below current layer can sit under tile i
            if (tiles[j].layer >= currentLayer)
                continue;

            Vector3 otherPos = tiles[j].position;

            bool isTouchingOnX = Mathf.Abs(otherPos.x - currentPos.x) <= 0.8f;
            bool isTouchingOnY = Mathf.Abs(otherPos.y - currentPos.y) <= 0.8f;

            if (isTouchingOnX && isTouchingOnY)
            {
                // Tile i covers tile j in XY; record j under i
                tiles[i].tilesUnderMeIndices.Add(j);

                // Tile j gains one blocking tile above it
                tiles[j].initialBlockingCount++;
            }
        }
    }

    EditorUtility.SetDirty(currentLevel);
    AssetDatabase.SaveAssets();

    Debug.Log($"Blocking Calculated! Tile Count: {tiles.Count}");
}
}