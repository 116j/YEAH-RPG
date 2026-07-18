using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TilemapNavigation : MonoBehaviour
{
    [SerializeField]
    ContactFilter2D _mapLayer;

    public static TilemapNavigation Instance { get; private set; }

    Collider2D[] _allHits = new Collider2D[10];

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


    public bool GetCellPosition(Vector3 mousePos, out Tilemap tilemap, out int levelNum, out Vector3Int cellPos)
    {
        for (int i = 0; i < _allHits.Length; i++)
        {
            _allHits[i] = null;
        }
        int hits = Physics2D.OverlapPoint(mousePos, _mapLayer, _allHits);
        _allHits = _allHits.OrderByDescending(h => h==null? -1: h.gameObject.layer).ToArray();

        if (hits > 0)
        {
            tilemap = _allHits[0].GetComponent<Tilemap>();
            levelNum = tilemap.gameObject.layer - LayerMask.NameToLayer("Level0");
            cellPos = GetCell(tilemap, mousePos, levelNum);
            return true;
        }

        levelNum = 0;
        tilemap = null;
        cellPos = Vector3Int.zero;

        return false;
    }

    public Vector3Int GetCellUnderPosition(Vector3 pos, ref int levelNum)
    {
        RaycastHit2D hit = Physics2D.Raycast(
            pos,
            Vector2.down,
            .5f,
            _mapLayer.layerMask
        );

        if (hit.collider != null)
        {
            Vector3 hitPoint = hit.point;
            Tilemap tilemap = hit.collider.gameObject.GetComponent<Tilemap>();
            levelNum = tilemap.gameObject.layer - LayerMask.NameToLayer("Level0");
            Vector3Int cell = tilemap.WorldToCell(hitPoint);
            return cell;
        }
        return Vector3Int.zero;
    }
}
