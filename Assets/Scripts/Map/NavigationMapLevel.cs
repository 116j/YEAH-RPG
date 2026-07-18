using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class NavigationMapLevel
{
    readonly Dictionary<Vector3Int, TileData> _cells = new();

    public readonly Tilemap tilemap;

    public NavigationMapLevel(Tilemap tilemap)
    {
        this.tilemap = tilemap;
    }

    public void AddTile(Vector3Int tilePos, TileData data)
    {
        _cells[tilePos] = data;
    }

    public TileData GetTile(Vector3Int tilePos)
    {
        return _cells[tilePos];
    }

    public bool HasTileOnPosition(Vector3Int tilePos)
    {
        return _cells.ContainsKey(tilePos);
    }
}
