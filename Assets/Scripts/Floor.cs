using UnityEngine;
using UnityEngine.Tilemaps;

public class Floor : MonoBehaviour
{

    public Tilemap tilemap; // The Tilemap to draw tiles on
    public AnimatedTile floorTile; // The Tile to use for the floor
    public Color tileColor;

    void Start()
    {
        
    }

    public void GenerateFloor(int width, int height)
    {
        // Clear the tilemap before generating the new floor
        tilemap.ClearAllTiles();

        // Loop through the specified width and height to set tiles
        for (int x = -width/2; x < width/2; x++)
        {
            for (int y = -height/2; y < height/2; y++)
            {
                Vector3Int tilePosition = new Vector3Int(x, y, 0);
                tilemap.SetTile(tilePosition, floorTile);
                tilemap.SetColor(tilePosition, tileColor);
            }
        }
    }
}

