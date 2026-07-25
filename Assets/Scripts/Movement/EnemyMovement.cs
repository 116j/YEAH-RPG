using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : Movement
{
    protected override void Start()
    {
        base.Start();
        _character = GetComponent<EnemyCharacter>();
    }

    public Vector3 GetClosestCell(Vector3Int targetCell, int levelNum, int actionPoints)
    {
        List<PathNode> path = _pathfinding.FindPath(_currentCell, _currentLevelNum, targetCell, levelNum);
        if (path == null || path.Count == 0)
        {
            return transform.position;
        }
        if (actionPoints >= path.Count - 1)
        {
            return path[path.Count - 1].tilePos;
        }
        return path[path.Count - actionPoints - 1].tilePos;
    }
}
