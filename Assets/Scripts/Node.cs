using UnityEngine;

public class Node
{
    public Vector3 WorldPosition { get; private set; }
    public bool Passable { get; private set; }
    public int Y { get; private set; }
    public int X { get; private set; }

    public Node(Vector3 worldPosition, bool passable, int x, int y)
    {
        Passable = passable;
        WorldPosition = worldPosition;
        X = x;
        Y = y;
    }
}
