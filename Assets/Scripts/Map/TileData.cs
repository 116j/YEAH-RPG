using System;
using UnityEngine;
using UnityEngine.Tilemaps;

[Flags]
public enum Direction
{
    None = 0,
    Front = 1 << 0,
    Right = 1 << 1,
    Back = 1 << 2,
    Left = 1 << 3
}

[CreateAssetMenu(fileName = "TileData", menuName = "Scriptable Objects/TileData")]
public class TileData : ScriptableObject
{
    public TileBase[] tiles;
    
    public bool isBlocked;

    public float height;

    public float centerHeight;

    public bool isTransition;
    public Direction transitionDirection;
    public bool IsAscending;
}
