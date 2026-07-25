using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Movement : MonoBehaviour
{
    protected Pathfinding _pathfinding;

    protected readonly float _walkSpeed = 3f;
    protected bool _canMove = true;
    protected bool _initialized;

    protected bool _isMoving;
    protected float _currentSpeed = 3f;
    protected CancellationTokenSource _movementCancel = new CancellationTokenSource();

    protected Vector3Int _currentCell;
    protected int _currentLevelNum;
    protected Character _character;

    public bool IsMoving => _isMoving;

    protected virtual void Start()
    {
        _pathfinding = new Pathfinding();
        _character = GetComponent<Character>();
        UpdateCurrentCell();
    }

    protected virtual void Update()
    {
    }

    public void UpdateCurrentCell()
    {
        MapNavigation.Instance.GetCellPosition(transform.position, out Tilemap tilemap, out _currentLevelNum, out _currentCell);
    }

    public void StopMovement()
    {
        _movementCancel?.Cancel();
        _movementCancel?.Dispose();
        _movementCancel = new CancellationTokenSource();
    }

    /// <summary>
    /// Move along the path
    /// </summary>
    /// <param name="targetCell"></param>
    /// <param name="levelNum"></param>
    /// <param name="token">Cancelation token</param>
    /// <returns></returns>
    protected async UniTask MoveToTargetTileAsync(Vector2 mousePos, Vector3Int targetCell, int levelNum, CancellationToken token, bool highlight = false)
    {
        try
        {
            await UniTask.WaitUntil(() => !_isMoving);
            if (highlight)
            {
                MapHighlight.Instance.SetHover(mousePos, true);
            }
            List<PathNode> path = _pathfinding.FindPath(_currentCell, _currentLevelNum, targetCell, levelNum);
            if (path == null)
            {
                Debug.Log("No path found");
                MapHighlight.Instance.SetHover(mousePos, false);
                return;
            }
            _isMoving = true;
            for (int i = 0; i < path.Count; i++)
            {
                await MoveToPosition(path[i].worldPosition - Vector3Int.forward * path[i].levelNum);
                _currentCell = path[i].tilePos;
                _currentLevelNum = path[i].levelNum;
                if (token.IsCancellationRequested)
                {
                    _isMoving = false;
                    if (highlight)
                    {
                        MapHighlight.Instance.SetHover(mousePos, false);
                    }
                    return;
                }
            }
            if (highlight)
            {
                MapHighlight.Instance.SetHover(mousePos, false);
            }
            _isMoving = false;
        }
        catch (Exception e)
        {
            Debug.Log(e);
            MapHighlight.Instance.SetHover(mousePos, false);
        }
    }
    /// <summary>
    /// Move along the path
    /// </summary>
    /// <param name="targetCell"></param>
    /// <param name="levelNum"></param>
    /// <param name="token">Cancelation token</param>
    /// <returns></returns>
    protected async UniTaskVoid MoveToTargetTile(Vector2 mousePos, Vector3Int targetCell, int levelNum, CancellationToken token, bool highlight = false)
    {
        try
        {
            await UniTask.WaitUntil(() => !_isMoving);
            if (highlight)
            {
                MapHighlight.Instance.SetHover(mousePos, true);
            }
            List<PathNode> path = _pathfinding.FindPath(_currentCell, _currentLevelNum, targetCell, levelNum);
            if (path == null || path.Count == 0)
            {
                Debug.Log("No path found");
                MapHighlight.Instance.SetHover(mousePos, false);
                return;
            }
            bool battleStarted = BattleManager.Instance.GetCurrentState() != BattleState.Exploration;
            _isMoving = true;
            for (int i = 0; i < path.Count; i++)
            {
                await MoveToPosition(path[i].worldPosition - Vector3Int.forward * path[i].levelNum);
                _currentCell = path[i].tilePos;
                _currentLevelNum = path[i].levelNum;
                if (token.IsCancellationRequested)
                {
                    _isMoving = false;
                    if (highlight)
                    {
                        MapHighlight.Instance.SetHover(mousePos, false);
                    }
                    return;
                }
            }
            if (highlight)
            {
                MapHighlight.Instance.SetHover(mousePos, false);
            }
            if (battleStarted)
            {
                _character.BattleMove(path.Count);
            }
            _isMoving = false;
        }
        catch (Exception e)
        {
            Debug.Log(e);
            MapHighlight.Instance.SetHover(mousePos, false);
        }
    }
    /// <summary>
    /// Move to the next path node
    /// </summary>
    /// <param name="targetPos"></param>
    /// <returns></returns>
    protected async UniTask MoveToPosition(Vector3 targetPos)
    {
        _character.PlayFootstep();
        while (Vector3.Distance(transform.position, targetPos) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPos,
                _currentSpeed * Time.deltaTime);

            await UniTask.Yield();
        }

        transform.position = targetPos;
    }

    internal void SetMove(bool canMove)
    {
        _canMove = canMove;
    }

    public int GetCellsCountToCellPosition(Vector3 mousePos)
    {
        if (!MapNavigation.Instance.GetCellPosition(mousePos, out Tilemap tilemap, out int levelNum, out Vector3Int cellPos))
        {
            return -1;
        }
        List<PathNode> path = _pathfinding.FindPath(_currentCell, _currentLevelNum, cellPos, levelNum);
        if (path == null)
        {
            return -1;
        }

        return path.Count;
    }

    public int GetCellsCountToCell(Vector3Int cellPos, int levelNum)
    {
        List<PathNode> path = _pathfinding.FindPath(_currentCell, _currentLevelNum, cellPos, levelNum);
        if (path == null)
        {
            return -1;
        }

        return path.Count;
    }

    public Vector3Int GetTargetCell(Vector3 target, ref int levelNum)
    {
        MapNavigation.Instance.GetCellPosition(target, out Tilemap tilemap, out levelNum, out Vector3Int targetCell);
        List<PathNode> path = _pathfinding.FindPath(_currentCell, _currentLevelNum, targetCell, levelNum);
        if (path == null || path.Count < 2)
        {
            levelNum = _currentLevelNum;
            return _currentCell;
        }
        levelNum = path[path.Count - 2].levelNum;
        return path[path.Count - 2].tilePos;
    }

    public async UniTask MoveToTargetCell(Vector3Int targetCell, int levelNum)
    {
        StopMovement();
        await MoveToTargetTileAsync(transform.position, targetCell, levelNum, _movementCancel.Token);
    }

    private void OnDestroy()
    {
        if (_movementCancel != null)
        {
            _movementCancel.Cancel();
            _movementCancel.Dispose();
        }
    }
}
