using System.Collections.Generic;
using UnityEngine;

public class Pathfinding : MonoBehaviour
{
    private NodeGrid _nodeGrid;
    private Dictionary<Node, Node> _cameFrom;
    public List<Node> NodePath { get; private set; }

    private void Awake()
    {
        _nodeGrid = GetComponent<NodeGrid>();
    }

    public void GetPath(Vector3 startPosition, Vector3 targetPosition)
    {
        Node startNode = _nodeGrid.GetNodeFromWorldPosition(startPosition);

        Queue<Node> nodesToSearch = new();
        nodesToSearch.Enqueue(startNode);

        _cameFrom = new();
        _cameFrom[startNode] = null;

        while (nodesToSearch.Count > 0)
        {
            Node currentNode = nodesToSearch.Dequeue();

            if (currentNode.WorldPosition == targetPosition)
            {
                TracePath(startPosition, targetPosition);
                break;
            }

            foreach (Node neighbor in _nodeGrid.GetNeighborNodes(currentNode))
            {
                if (!_cameFrom.ContainsKey(neighbor) && neighbor.Passable)
                {
                    nodesToSearch.Enqueue(neighbor);
                    _cameFrom[neighbor] = currentNode;
                }
            }
        }
    }

    private List<Node> TracePath(Vector3 start, Vector3 goal)
    {
        Node startNode = _nodeGrid.GetNodeFromWorldPosition(start);
        Node goalNode = _nodeGrid.GetNodeFromWorldPosition(goal);

        Node currentNode = goalNode;

        NodePath = new();

        while (currentNode != startNode)
        {
            NodePath.Add(currentNode);
            currentNode = _cameFrom[currentNode];
        }

        NodePath.Reverse();

        return NodePath;
    }

    private void OnDrawGizmos()
    {
        if (_cameFrom != null)
        {
            foreach (Node node in _cameFrom.Keys)
            {
                Gizmos.color = Color.crimson;
                Gizmos.DrawWireSphere(node.WorldPosition, 0.4f);
            }
        }

        if (NodePath != null)
        {
            foreach (Node node in NodePath)
            {
                Gizmos.color = Color.gold;
                Gizmos.DrawCube(node.WorldPosition, new Vector3(0.25f, 0.25f, 0));
            }
        }
    }
}
