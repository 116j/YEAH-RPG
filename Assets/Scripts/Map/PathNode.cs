using UnityEngine;

public class PathNode
{
    public Vector3 worldPosition;
    public Vector3Int tilePos;
    public int levelNum;

    public PathNode prevNode;

    public float gCost = int.MaxValue;
    public float hCost;
    public float fCost => gCost + hCost;

    public PathNode(Vector3Int tilePos, int levelNum)
    {
        this.tilePos = tilePos;
        this.levelNum = levelNum;
    }
}
