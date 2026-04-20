using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewLevel", menuName = "TileMatch/LevelData")]
public class LevelDataSO : ScriptableObject
{
    public List<TilePositionData> tilesInLevel; 
    public List<OrderData> orders;

    [System.Serializable]
    public class OrderData
    {
        public TileTypeSO tileType;
        [Min(1)] public int amount = 3;
    }

    [System.Serializable]
    public class TilePositionData
    {
        public TileTypeSO tileType;
        public Vector3 position;
        public int layer; 

       
        public List<int> tilesUnderMeIndices; 
        public int initialBlockingCount; 
    }
}