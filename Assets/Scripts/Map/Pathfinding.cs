using System.Collections.Generic;
using UnityEngine;

public class Pathfinding
{
    const float MOVE_STRAIGHT_COST = 1f;
    const float MOVE_DIAGONAL_COST = 1.414f;
    const float MOVE_LEVEL_COST = 1.5f;
    NavigationMap _map;
    List<PathNode> _openList = new List<PathNode>();
    List<PathNode> _closedList = new List<PathNode>();
    Dictionary<Vector3Int, PathNode> _allNodes = new Dictionary<Vector3Int, PathNode>();

    List<PathNode> _pathNodes = new List<PathNode>();
    List<PathNode> _neighbors = new List<PathNode>();

    Vector3Int[] _neighborOffsets = new Vector3Int[]
    {
        new Vector3Int(1,0, 0),
        new Vector3Int(1,1, 0),
        new Vector3Int(0,1, 0),
        new Vector3Int(-1,1, 0),
        new Vector3Int(-1,0, 0),
        new Vector3Int(-1,-1, 0),
        new Vector3Int(0,-1, 0),
        new Vector3Int(1,-1, 0),
    };

    public Pathfinding()
    {
        _map = NavigationMap.Instance;
    }

    public List<PathNode> FindPath(Vector3Int start, int startLevel, Vector3Int end, int endLevel)
    {
        if (_map.GetTileData(end, endLevel) == null || _map.GetTileData(end, endLevel).isBlocked)
            return null;

        _openList.Clear();
        _closedList.Clear();
        _allNodes.Clear();

        PathNode startNode = GetOrCreateNode(start, startLevel);
        PathNode endNode = GetOrCreateNode(end, endLevel);

        startNode.gCost = 0;
        startNode.hCost = CalculateHCost(startNode, endNode);
        _openList.Add(startNode);

        while (_openList.Count > 0)
        {
            PathNode currentNode = GetLowestFCostNode(_openList);
            if (currentNode == endNode)
            {
                return CalculatePath(endNode);
            }

            _openList.Remove(currentNode);
            _closedList.Add(currentNode);

            foreach (var neighbor in GetNeighbors(currentNode, endNode))
            {
                if (_closedList.Contains(neighbor))
                    continue;

                float newGCost = currentNode.gCost + GetGCost(currentNode, neighbor);
                if (newGCost < neighbor.gCost)
                {
                    neighbor.prevNode = currentNode;
                    neighbor.gCost = newGCost;
                    neighbor.hCost = CalculateHCost(neighbor, endNode);

                    if (!_openList.Contains(neighbor))
                    {
                        _openList.Add(neighbor);
                    }
                }
            }
        }

        return null;
    }

    List<PathNode> CalculatePath(PathNode endNode)
    {
        _pathNodes.Clear();
        PathNode currentNode = endNode;
        while (currentNode.prevNode != null)
        {
            _pathNodes.Add(currentNode);
            currentNode = currentNode.prevNode;
        }
        _pathNodes.Reverse();
        return new List<PathNode>(_pathNodes);
    }

    List<PathNode> GetNeighbors(PathNode currentNode, PathNode endNode)
    {
        _neighbors.Clear();
        foreach (var offset in _neighborOffsets)
        {
            Vector3Int neighborPos = currentNode.tilePos + offset;
            TileData neighborData = _map.GetTileData(neighborPos, currentNode.levelNum);
            PathNode currentNeighbor;
            if (neighborData != null)
            {

                currentNeighbor = GetOrCreateNode(neighborPos, currentNode.levelNum);

                if (neighborData.isBlocked||
                    (endNode.tilePos!=neighborPos&&endNode.levelNum!=currentNode.levelNum&&MapNavigation.Instance.GetEnemyOnCell(neighborPos, currentNode.levelNum)!=null))
                {
                    _closedList.Add(currentNeighbor);
                }
                else if (offset.y != 0 && offset.x != 0)
                {

                    TileData yNextLvlNeighbor = _map.GetTileData(currentNode.tilePos + offset.y * Vector3Int.up, currentNode.levelNum + 1);
                    TileData xNextLvlNeighbor = _map.GetTileData(currentNode.tilePos + offset.x * Vector3Int.right, currentNode.levelNum + 1);

                    if (yNextLvlNeighbor != null && IsBlocked(yNextLvlNeighbor, offset.y * Vector3Int.up) ||
                        xNextLvlNeighbor != null && IsBlocked(xNextLvlNeighbor, offset.x * Vector3Int.right))
                    {
                        continue;
                    }
                }
                else if (IsBlocked(neighborData, offset))
                    continue;

                if (neighborData.isTransition)
                {
                    int targetLevel = currentNode.levelNum + (neighborData.IsAscending ? 1 : -1);
                    PathNode anotherLvlTransition = GetOrCreateNode(neighborPos, currentNode.levelNum);
                    if (_closedList.Contains(anotherLvlTransition))
                    {
                        continue;
                    }

                    currentNeighbor = GetOrCreateNode(neighborPos, targetLevel);
                }

                _neighbors.Add(currentNeighbor);
            }
        }

        return _neighbors;
    }

    bool IsBlocked(TileData data, Vector3Int offset)
    {
        return data.isBlocked || data.isTransition && !CanEnterTransition(offset, data.transitionDirection);
    }

    bool CanEnterTransition(Vector3Int directionPos, Direction tranmsitionDirection)
    {
        Direction currentDirection = Direction.None;
        if (directionPos.x == 1) currentDirection |= Direction.Front;
        if (directionPos.x == -1) currentDirection |= Direction.Back;
        if (directionPos.y == 1) currentDirection |= Direction.Right;
        if (directionPos.y == -1) currentDirection |= Direction.Left;

        return (tranmsitionDirection & currentDirection) != 0;
    }

    float GetGCost(PathNode from, PathNode to)
    {
        float cost = MOVE_STRAIGHT_COST;

        if (Mathf.Abs(from.tilePos.x - to.tilePos.x) != 0 && Mathf.Abs(from.tilePos.y - to.tilePos.y) != 0)
        {
            cost = MOVE_DIAGONAL_COST;
        }

        if (from.levelNum != to.levelNum)
        {
            cost += MOVE_LEVEL_COST;
        }

        return cost;
    }

    PathNode GetLowestFCostNode(List<PathNode> pathNodes)
    {
        PathNode lowestFCostNode = pathNodes[0];
        for (int i = 1; i < pathNodes.Count; i++)
        {
            if (pathNodes[i].fCost < lowestFCostNode.fCost ||
                pathNodes[i].fCost == lowestFCostNode.fCost && pathNodes[i].hCost < lowestFCostNode.hCost)
            {
                lowestFCostNode = pathNodes[i];
            }
        }
        return lowestFCostNode;
    }

    float CalculateHCost(PathNode from, PathNode to)
    {
        int dx = Mathf.Abs(from.tilePos.x - to.tilePos.x);
        int dy = Mathf.Abs(from.tilePos.y - to.tilePos.y);
        int dl = Mathf.Abs(from.levelNum - to.levelNum);

        int diagonal = Mathf.Min(dx, dy);
        int remaining = Mathf.Abs(dx - dy);

        return diagonal * MOVE_DIAGONAL_COST + remaining * MOVE_STRAIGHT_COST + dl * MOVE_LEVEL_COST;
    }

    PathNode GetOrCreateNode(Vector3Int pos, int level)
    {
        Vector3Int posKey = new Vector3Int(pos.x, pos.y, level);
        if (!_allNodes.ContainsKey(posKey))
        {
            _allNodes[posKey] = new PathNode(pos, level);
            _allNodes[posKey].worldPosition = _map.GetTileWorldPosition(pos, level);
        }
        return _allNodes[posKey];
    }
}
