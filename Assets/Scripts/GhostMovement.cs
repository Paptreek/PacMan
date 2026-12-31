using UnityEngine;
using System.Collections;

public class GhostMovement : MonoBehaviour
{
    [SerializeField] private Pathfinding _pathFinding;
    [SerializeField] private Transform _playerTransform;
    private bool _moving;

    void Update()
    {
        _pathFinding.GetPath(transform.position, GetGridCenteredPosition(_playerTransform.position));

        if (!_moving)
        {
            if (_pathFinding.NodePath != null && _pathFinding.NodePath.Count > 0)
            {
                StartCoroutine(Move());
            }
        }
    }

    private IEnumerator Move()
    {
        Vector3 targetPosition = _pathFinding.NodePath[0].WorldPosition;

        while (transform.position != targetPosition)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, 3f * Time.deltaTime);
            _moving = true;
            yield return null;
        }

        _moving = false;
    }

    private Vector3 GetGridCenteredPosition(Vector3 position)
    {
        float positionX = Mathf.RoundToInt(position.x);
        float positionY = Mathf.RoundToInt(position.y);

        return new Vector3(positionX, positionY, 0);
    }
}
