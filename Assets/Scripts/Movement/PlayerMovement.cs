using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.Tilemaps;


public class PlayerMovement : MonoBehaviour
{
    Pathfinding _pathfinding;

    readonly float _walkSpeed = 3f;
    readonly float _runSpeed = 5f;

    bool _canMove = true;
    bool _isMoving;
    float _currentSpeed;
    CancellationTokenSource _transitionCancel;

    Vector3Int _currentCell;
    Vector3 _targetPos;
    int _currentLevelNum;


    void Start()
    {
        _pathfinding = new Pathfinding();
        _currentCell = TilemapNavigation.Instance.GetCellUnderPosition(transform.position, ref _currentLevelNum);
    }

    void Update()
    {
        if (_canMove && PlayerInput.Instance.Click)
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(PlayerInput.Instance.MousePosition);

            if (TilemapNavigation.Instance.GetCellPosition(mousePos, out Tilemap tilemap, out int levelNum, out Vector3Int cellPos))
            {
                _transitionCancel?.Cancel();
                _transitionCancel?.Dispose();
                _transitionCancel = new CancellationTokenSource();
                _targetPos = mousePos;
                MoveToTargetTile(cellPos, levelNum, _transitionCancel.Token).Forget();
                _currentSpeed = _walkSpeed;
                Debug.Log(cellPos);
                Debug.Log(tilemap);
            }
        }

        if (PlayerInput.Instance.DoubleClick)
        {
            _currentSpeed = _runSpeed;
        }
    }

    async UniTaskVoid MoveToTargetTile(Vector3Int tilePos, int levelNum, CancellationToken token)
    {
        await UniTask.WaitUntil(() => !_isMoving);
        CellHighlight.Instance.SetHover(true);

        List<PathNode> path = _pathfinding.FindPath(_currentCell, _currentLevelNum, tilePos, levelNum);
        if (path == null || path.Count == 0)
        {
            Debug.Log("No path found");
            CellHighlight.Instance.SetHover(false);
            return;
        }
        _isMoving = true;
        foreach (var node in path)
        {
            if (token.IsCancellationRequested)
            {
                _isMoving = false;
                CellHighlight.Instance.SetHover(false);
                return;
            }

            await MoveToPosition(node.worldPosition - Vector3Int.forward * node.levelNum);
            _currentCell = node.tilePos;
            _currentLevelNum = node.levelNum;
        }
        CellHighlight.Instance.SetHover(false);
        _isMoving = false;
    }

    async UniTask MoveToPosition(Vector3 targetPos)
    {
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
}
