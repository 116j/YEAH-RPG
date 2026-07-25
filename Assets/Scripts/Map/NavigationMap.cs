using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

public class NavigationMap : MonoBehaviour
{
    [SerializeField]
    TileData[] _tileData;

    public static NavigationMap Instance { get; private set; }

    Dictionary<TileBase, TileData> _tileToTileData = new Dictionary<TileBase, TileData>();
    NavigationMapLevel[] _mapLevels;

    public int LevelCount => _mapLevels.Length;

    void Awake()
    {
        foreach (var tileData in _tileData)
        {
            foreach (var tile in tileData.tiles)
            {
                _tileToTileData[tile] = tileData;
            }
        }

        if (Instance == null)
        {
            Instance = this;
        }

        GenerateMap();
    }

    public void GenerateMap()
    {
        Tilemap[] tilemaps = FindObjectsByType<Tilemap>().OrderBy(t => t.gameObject.layer).ToArray();
        _mapLevels = new NavigationMapLevel[tilemaps.Length];

        for (int i = tilemaps.Length - 1; i >= 0; i--)
        {
            if (_mapLevels[i] == null)
            {
                _mapLevels[i] = new NavigationMapLevel(tilemaps[i]);
            }

            foreach (var tilePos in tilemaps[i].cellBounds.allPositionsWithin)
            {
                TileBase tile = tilemaps[i].GetTile(tilePos);
                //if there's tile above - don't add
                if (tile != null && !HasTileAbove(i + 1, tilePos))
                {
                    if (_tileToTileData.TryGetValue(tile, out TileData data))
                    {
                        //if transition - add on both levels - current and lower
                        if (data.isTransition && i > 0)
                        {
                            TileData newData = ScriptableObject.CreateInstance<TileData>();
                            newData.height = data.height;
                            newData.isTransition = true;
                            newData.transitionDirection = data.transitionDirection;
                            newData.IsAscending = false;

                            _mapLevels[i].AddTile(tilePos, newData);
                            if (_mapLevels[i - 1] == null)
                            {
                                _mapLevels[i - 1] = new NavigationMapLevel(tilemaps[i - 1]);
                            }

                            data.IsAscending = true;
                            _mapLevels[i - 1].AddTile(tilePos, data);
                        }
                        else
                        {
                            _mapLevels[i].AddTile(tilePos, data);
                        }
                    }
                    else
                    {
                        //if there's no tileData - tile is not walkable
                        data = ScriptableObject.CreateInstance<TileData>();
                        data.isBlocked = true;
                        _mapLevels[i].AddTile(tilePos, data);
                    }
                }
            }
        }
    }
    /// <summary>
    /// If there is a tile above in the upper level
    /// </summary>
    /// <param name="levelNum">upper level num</param>
    /// <param name="tilePos"></param>
    /// <returns></returns>
    bool HasTileAbove(int levelNum, Vector3Int tilePos)
    {
        if (levelNum < _mapLevels.Length)
        {
            return _mapLevels[levelNum].HasTileOnPosition(tilePos);
        }

        return false;
    }

    public TileData GetTileData(Vector3Int tilePos, int levelNum)
    {
        if (_mapLevels == null)
        {
            GenerateMap();
        }
        if (_mapLevels.Length > levelNum && levelNum >= 0 && _mapLevels[levelNum].HasTileOnPosition(tilePos))
        {
            return _mapLevels[levelNum].GetTile(tilePos);
        }
        return null;
    }

    public Vector3 GetTileWorldPosition(Vector3Int tilePos, int levelNum)
    {
        if (_mapLevels[levelNum].HasTileOnPosition(tilePos))
        {
            return _mapLevels[levelNum].tilemap.CellToWorld(tilePos) + Vector3.up * _mapLevels[levelNum].GetTile(tilePos).centerHeight;
        }

        return Vector3.zero;
    }
}
