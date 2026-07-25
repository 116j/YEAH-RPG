using UnityEngine;
using UnityEngine.Tilemaps;

public class MapHighlight : MonoBehaviour
{
    [SerializeField]
    Color _highlightColor;
    [SerializeField]
    MouseText _mouseText;

    public static MapHighlight Instance { get; private set; }

    Vector3Int _hoverCell;
    Vector3 _hoverPos;
    Vector3Int _selectedCell;
    Vector3 _selectedPos;
    GameObject _hoverEnemy;
    GameObject _selectedEnemy;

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
        if (PlayerInput.Instance != null)
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(PlayerInput.Instance.MousePosition);
            SetHighlight(mousePos, ref _selectedHighlighted, ref _selectedPos, ref _selectedCell, ref _selectedEnemy);
        }
    }

    public void SetHover(Vector2 mousePos, bool active)
    {
        if (active)
        {
            SetHighlight(mousePos, ref _hoverHighlighted, ref _hoverPos, ref _hoverCell, ref _hoverEnemy, true);
        }
        else
        {
            ClearHighlight(_hoverPos, ref _hoverEnemy, ref _hoverHighlighted, true);
        }
    }

    public void SetHighlight(Vector2 mousePos, ref bool highlighted, ref Vector3 pos, ref Vector3Int cell, ref GameObject enemy, bool hover = false)
    {
        GameObject newEnemy = MapNavigation.Instance.GetEnemy(mousePos);

        if (newEnemy != null)
        {
            HighlightEnemy(mousePos, ref highlighted, pos, newEnemy, ref enemy, hover);
        }
        else if (MapNavigation.Instance.GetCellPosition(mousePos, out Tilemap tilemap, out int levelNum, out Vector3Int newCell))
        {
            newEnemy = MapNavigation.Instance.GetEnemyOnCell(newCell, levelNum);

            if (newEnemy != null)
            {
                HighlightEnemy(mousePos, ref highlighted, pos, newEnemy, ref enemy, hover);
                return;
            }
            else if ((hover || !hover && _hoverCell != newCell || highlighted && newCell != cell) && tilemap.GetTile(newCell) != null)
            {
                if (highlighted)
                {
                    ClearHighlight(pos, ref enemy, ref highlighted);
                }
                pos = mousePos;
                cell = newCell;
                highlighted = true;
                tilemap.SetColor(newCell, _highlightColor);
                if (!hover && BattleManager.Instance.GetCurrentState() == BattleState.WaitingPlayerActions && PlayerCharacter.Instance.IsAlive)
                {
                    _mouseText.SetActive(true);
                    if (PlayerCharacter.Instance.SkillSelected)
                    {
                        _mouseText.SetText("This action doesn't work on the floor");
                    }
                    else
                    {
                        _mouseText.SetText(PlayerCharacter.Instance.GetAPToCell(cell, levelNum));
                    }
                }
            }
        }
        else
        {
            ClearHighlight(pos, ref enemy, ref highlighted);
        }
    }

    void HighlightEnemy(Vector2 mousePos, ref bool highlighted, Vector3 pos, GameObject newEnemy, ref GameObject enemy, bool hover)
    {
        if (hover || !hover && _hoverEnemy != enemy || highlighted && enemy != newEnemy)
        {
            if (highlighted)
            {
                ClearHighlight(pos, ref enemy, ref highlighted);
            }
            enemy = newEnemy;
            highlighted = true;
            enemy.GetComponent<SpriteRenderer>().color = _highlightColor;
            if (!hover && BattleManager.Instance.GetCurrentState() == BattleState.WaitingPlayerActions && PlayerCharacter.Instance.IsAlive)
            {
                _mouseText.SetActive(true);
                _mouseText.SetText(PlayerCharacter.Instance.GetAPToEnemy(mousePos));
            }
        }
    }

    public void ClearHighlight(Vector2 cellPos, ref GameObject enemy, ref bool highlighted, bool hover = false)
    {
        if (highlighted)
        {
            if (enemy != null && (hover || !hover && _hoverEnemy != enemy))
            {
                enemy.GetComponent<SpriteRenderer>().color = _originColor;
                enemy = null;
                if (!hover && _mouseText.gameObject.activeInHierarchy)
                {
                    _mouseText.SetActive(false);
                }
            }
        }
        if (MapNavigation.Instance.GetCellPosition(cellPos, out Tilemap tilemap, out int levelNum, out Vector3Int newCell))
        {
            if ((hover || !hover && _hoverCell != newCell) && tilemap.GetTile(newCell) != null)
            {
                tilemap.SetColor(newCell, _originColor);

                if (!hover && _mouseText.gameObject.activeInHierarchy)
                {
                    _mouseText.SetActive(false);
                }
            }
        }
        highlighted = false;
    }

}
