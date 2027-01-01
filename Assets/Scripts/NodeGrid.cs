using System.Collections.Generic;
using UnityEngine;

public class NodeGrid : MonoBehaviour
{
    private Vector3 _worldSize = new Vector3(35, 25, 0);
    private int _gridSizeX, _gridSizeY;
    private Node[,] _nodeGrid;
    private float _nodeRadius = 0.5f;
    private float _nodeDiameter;


    private void Start()
    {
        _nodeDiameter = _nodeRadius * 2;
        _gridSizeX = Mathf.RoundToInt(_worldSize.x / _nodeDiameter);
        _gridSizeY = Mathf.RoundToInt(_worldSize.y / _nodeDiameter);

        CreateGrid();
    }

    public List<Node> GetNeighborNodes(Node currentNode)
    {
        List<Node> neighbors = new();

        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                if (x == 0 && y == 0 || Mathf.Abs(x) == 1 && Mathf.Abs(y) == 1)
                {
                    continue;
                }

                int xToCheck = currentNode.X + x;
                int yToCheck = currentNode.Y + y;

                if (xToCheck == _worldSize.x)
                {
                    xToCheck = 0;
                }

                if (xToCheck == -1)
                {
                    xToCheck = (int)_worldSize.x - 1;
                }

                //Debug.Log(xToCheck);

                if (xToCheck >= 0 && xToCheck < _gridSizeX && yToCheck >= 0 && yToCheck < _gridSizeY)
                {
                    neighbors.Add(_nodeGrid[xToCheck, yToCheck]);
                }
            }
        }

        return neighbors;
    }

    public Node GetNodeFromWorldPosition(Vector3 position)
    {
        float positionAsPercentOnGridX = Mathf.Clamp01(position.x / _worldSize.x + 0.5f);
        float positionAsPercentOnGridY = Mathf.Clamp01(position.y / _worldSize.y + 0.5f);

        int x = Mathf.RoundToInt((_gridSizeX - 1) * positionAsPercentOnGridX);
        int y = Mathf.RoundToInt((_gridSizeY - 1) * positionAsPercentOnGridY);

        return _nodeGrid[x, y];
    }

    private void CreateGrid()
    {
        _nodeGrid = new Node[_gridSizeX, _gridSizeY];

        Vector3 worldBottomLeft = transform.position - Vector3.right * _worldSize.x / 2 - Vector3.up * _worldSize.y / 2;

        for (int x = 0; x < _gridSizeX; x++)
        {
            for (int y = 0; y < _gridSizeY; y++)
            {
                Vector3 nodePosition = worldBottomLeft + Vector3.right * (x * _nodeDiameter + _nodeRadius) + Vector3.up * (y * _nodeDiameter + _nodeRadius);
                bool passable = !Physics2D.BoxCast(nodePosition, new Vector2(0.9f, 0.9f), 0, Vector2.zero);
                _nodeGrid[x, y] = new Node(nodePosition, passable, x, y);
            }
        }
    }

    private void OnDrawGizmos()
    {
        if (_nodeGrid != null)
        {
            foreach (Node node in _nodeGrid)
            {
                if (node.Passable)
                {
                    Gizmos.color = Color.white;
                }
                else
                {
                    Gizmos.color = Color.red;
                }

                Gizmos.DrawCube(node.WorldPosition, Vector3.one * (_nodeDiameter - 0.5f));
            }
        }
    }
}
