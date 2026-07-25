using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

public class MapNavigation : MonoBehaviour
{
    [SerializeField]
    ContactFilter2D _mapLayer;
    [SerializeField]
    ContactFilter2D _enemyLayer;

    public static MapNavigation Instance { get; private set; }

    Collider2D[] _allHits = new Collider2D[3];

    Tilemap[] _tilemaps;

    Vector3Int _cellBelow = new Vector3Int(-1, -1, 0);
    Vector3Int _cellRight = new Vector3Int(1, 0, 0);
    Vector3Int _cellLeft = new Vector3Int(-1, 0, 0);

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    public void UpdateTilemaps()
    {
        _tilemaps = FindObjectsByType<Tilemap>().OrderBy(t => t.gameObject.layer).ToArray();
    }

    Vector3Int GetCell(Tilemap tilemap, Vector3 worldPos, int level)
    {
        TileData data = NavigationMap.Instance.GetTileData(tilemap.WorldToCell(worldPos), level);
        if (data != null)
        {
            //if flat floor - exact cell
            if (data.height < 0.5f)
            {
                return tilemap.WorldToCell(worldPos);
            }
            //if points to left halfblock but is in the current - move to cell left
            if (data.height > 0f)
            {
                if (CheckNeighborCell(tilemap.WorldToCell(worldPos) + _cellBelow, level, 0.5f))
                {
                    return tilemap.WorldToCell(worldPos) + _cellBelow;
                }

                if (CheckNeighborCell(tilemap.WorldToCell(worldPos) + _cellLeft, level, 0))
                {
                    return tilemap.WorldToCell(worldPos) + _cellLeft;
                }
            }
        }
        //if point to the current but is in cell above - move to cell below
        if (CheckNeighborCell(tilemap.WorldToCell(worldPos) + _cellBelow, level, 0.5f))
        {
            return tilemap.WorldToCell(worldPos) + _cellBelow;
        }
        //if point to the current but is in cell right - move to cell left
        if (CheckNeighborCell(tilemap.WorldToCell(worldPos) + _cellLeft, level, 0))
        {
            return tilemap.WorldToCell(worldPos) + _cellLeft;
        }
        //if point to the current but is in cell left - move to cell right
        if (CheckNeighborCell(tilemap.WorldToCell(worldPos) + _cellRight, level, 0))
        {
            return tilemap.WorldToCell(worldPos) + _cellRight;
        }
        //if is null or points to the current
        return tilemap.WorldToCell(worldPos);
    }

    bool CheckNeighborCell(Vector3Int cellPos, int level, float height)
    {
        TileData data = NavigationMap.Instance.GetTileData(cellPos, level);
        return data != null && data.height > height;
    }
    public bool GetCellPosition(Vector2 cellWorldPos, out Tilemap tilemap, out int levelNum, out Vector3Int cellPos)
    {
        cellWorldPos += new Vector2(0.0001111f, 0.000111f);
        for (int i = 0; i < _allHits.Length; i++)
        {
            _allHits[i] = null;
        }
        int hits = Physics2D.OverlapPoint(cellWorldPos, _mapLayer, _allHits);
        _allHits = _allHits.OrderByDescending(h => h == null ? -1 : h.gameObject.layer).ToArray();
        if (hits > 0)
        {
            tilemap = _allHits[0].GetComponent<Tilemap>();
            levelNum = tilemap.gameObject.layer - LayerMask.NameToLayer("Level0");
            cellPos = GetCell(tilemap, cellWorldPos, levelNum);
            return true;
        }
        //for (int i = _tilemaps.Length - 1; i >= 0; i--)
        //{
        //    cellPos = _tilemaps[i].WorldToCell(cellWorldPos);
        //    if (_tilemaps[i].GetTile(cellPos) != null)
        //    {
        //        tilemap = _tilemaps[i];
        //        levelNum = i;
        //        cellPos = GetCell(tilemap, cellWorldPos, levelNum);
        //        return true;
        //    }
        //}

        levelNum = 0;
        tilemap = null;
        cellPos = Vector3Int.one;

        return false;
    }

    public GameObject GetEnemy(Vector3 mousePos)
    {
        for (int i = 0; i < _allHits.Length; i++)
        {
            _allHits[i] = null;
        }
        int hits = Physics2D.OverlapPoint(mousePos, _enemyLayer, _allHits);
        if (hits > 0)
        {
            return _allHits[0].gameObject;
        }
        else
        {
            return null;
        }
    }

    public GameObject GetEnemyOnCell(Vector3Int cell, int levelNum)
    {
        Vector3 cellCenetrPos = NavigationMap.Instance.GetTileWorldPosition(cell, levelNum);
        return GetEnemy(cellCenetrPos);
    }
}
