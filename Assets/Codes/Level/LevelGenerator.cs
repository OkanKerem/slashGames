using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [Header("Settings")]
    public GameObject tilePrefab;
    public Transform boardParent;
    [Header("Sorting")]
    [SerializeField] private int layerPriorityStep = 10000;
    [SerializeField] private int ySortPrecision = 100;

    private List<TileController> spawnedTiles = new List<TileController>();

    // Adding ContextMenu so you can right-click the component in Inspector and select "Test Generate"
    [ContextMenu("Test Generate")]
    public void GenerateLevel()
    {
        LevelDataSO currentLevel = GameManager.Instance != null ? GameManager.Instance.CurrentLevelData : null;

        if (currentLevel == null)
        {
            Debug.LogError("LevelGenerator: Current level is missing on GameManager.");
            return;
        }

        if (currentLevel.tilesInLevel == null || currentLevel.tilesInLevel.Count == 0)
        {
            
            return;
        }

        if (tilePrefab == null)
        {
           
            return;
        }

        // Clear existing board
        ClearBoard();

        

        // 1. First pass: Spawn
        for (int i = 0; i < currentLevel.tilesInLevel.Count; i++)
        {
            var data = currentLevel.tilesInLevel[i];

            if (data.tileType == null)
            {
               
                continue;
            }

            GameObject tileObj = Instantiate(tilePrefab, data.position, Quaternion.identity, boardParent);
            TileController controller = tileObj.GetComponent<TileController>();

            if (controller == null)
            {
                
                continue;
            }

            controller.Initialize(data.tileType, data.layer);
            controller.ApplySortingBase(CalculateSortingBase(data.layer, data.position.y));
            controller.SetInitialBlockState(data.initialBlockingCount);

            spawnedTiles.Add(controller);
           
        }

        // 2. Second pass: Links
        
        for (int i = 0; i < currentLevel.tilesInLevel.Count; i++)
        {
            var data = currentLevel.tilesInLevel[i];
            foreach (int underIndex in data.tilesUnderMeIndices)
            {
                if (underIndex >= 0 && underIndex < spawnedTiles.Count)
                {
                    spawnedTiles[i].AddTileToDependencyList(spawnedTiles[underIndex]);
                }
                else
                {
                    Debug.LogWarning($"LevelGenerator: Tile index {i} tried to link to invalid index {underIndex}.");
                }
            }
        }

       
    }

    private int CalculateSortingBase(int layer, float yPosition)
    {
        // Layer is the strongest factor. Y only sorts inside the same layer band.
        // Higher Y should be lower sorting order.
        int layerBase = layer * layerPriorityStep;
        int yOffset = -Mathf.RoundToInt(yPosition * ySortPrecision);
        return layerBase + yOffset;
    }

    private void ClearBoard()
    {
        int childCount = boardParent != null ? boardParent.childCount : 0;
        if (boardParent != null)
        {
            foreach (Transform child in boardParent)
            {
                Destroy(child.gameObject);
            }
        }
        spawnedTiles.Clear();
       
    }

    // Add this to see it in action as soon as the game starts
    private void Start()
    {
        GenerateLevel();
    }
}