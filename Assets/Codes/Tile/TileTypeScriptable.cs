using UnityEngine;

[CreateAssetMenu(fileName = "NewTileType", menuName = "TileMatch/TileType")]
public class TileTypeSO : ScriptableObject
{
    [Header("Identity")]

    public string tileId; 

    [Header("Visuals")]
    public string typeName; 
    public Sprite icon;
 
}
