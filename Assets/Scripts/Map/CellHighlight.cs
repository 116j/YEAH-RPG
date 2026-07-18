using UnityEngine;
using UnityEngine.Tilemaps;

public class CellHighlight : MonoBehaviour
{
    [SerializeField]
    Color _highlightColor;

    public static CellHighlight Instance { get; private set; }

    Vector3Int _hoverCell;
    Vector3 _hoverPos;
    Vector3Int _selectedCell;
    Vector3 _selectedPos;

    bool _selectedHighlighted;
    bool _hoverHighlighted;

    Color _originColor = Color.white;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    void Update()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(PlayerInput.Instance.MousePosition);
        SetHighlight(mousePos, ref _selectedHighlighted, ref _selectedPos, ref _selectedCell);
    }

    public void SetHover(bool active)
    {
        if (active)
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(PlayerInput.Instance.MousePosition);

            SetHighlight(mousePos, ref _hoverHighlighted, ref _hoverPos, ref _hoverCell, true);
        }
        else
        {
            ClearHighlight(_hoverPos, ref _hoverHighlighted, true);
        }
    }

    public void SetHighlight(Vector2 cellPos, ref bool highlighted, ref Vector3 pos, ref Vector3Int cell, bool hover = false)
    {
        if (TilemapNavigation.Instance.GetCellPosition(cellPos, out Tilemap tilemap, out int levelNum, out Vector3Int newCell))
        {
            if ((hover || !hover && _hoverCell!=newCell) && tilemap.GetTile(newCell) != null)
            {
                if (highlighted)
                {
                    ClearHighlight(pos, ref highlighted);
                }
                pos = cellPos;
                cell = newCell;
                highlighted = true;
                tilemap.SetColor(newCell, _highlightColor);
            }
        }
        else
        {
            ClearHighlight(pos, ref highlighted);
        }
    }

    public void ClearHighlight(Vector2 cellPos, ref bool highlighted, bool hover = false)
    {
        if (TilemapNavigation.Instance.GetCellPosition(cellPos, out Tilemap tilemap, out int levelNum, out Vector3Int newCell))
        {
            if ((hover || !hover && _hoverCell!=newCell) && tilemap.GetTile(newCell) != null)
            {
                if (hover)
                {
                    Debug.Log("Cleared");
                }
                highlighted = false;
                tilemap.SetColor(newCell, _originColor);
            }
        }
    }

}
