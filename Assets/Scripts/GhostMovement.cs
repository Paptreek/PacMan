using UnityEngine;
using System.Collections;

public class GhostMovement : MonoBehaviour
{
    [SerializeField] private Pathfinding _pathFinding;
    [SerializeField] private Transform _playerTransform;
    private bool _moving;
    private float _wrapTimer;

    void Update()
    {
        _wrapTimer -= Time.deltaTime;

        if (_playerTransform != null)
        {
            _pathFinding.GetPath(transform.position, GetGridCenteredPosition(_playerTransform.position));

            if (!_moving)
            {
                if (Mathf.Abs(transform.position.x) == 17 && _wrapTimer <= 0)
                {
                    transform.position = -transform.position;
                    _wrapTimer = 0.25f;
                }

                if (_pathFinding.NodePath != null && _pathFinding.NodePath.Count > 0)
                {
                    StartCoroutine(Move());
                }
            }
        }

    }

    private IEnumerator Move()
    {
        Vector3 nextNode = _pathFinding.NodePath[0].WorldPosition;

        while (transform.position != nextNode)
        {
            transform.position = Vector3.MoveTowards(transform.position, nextNode, 5.25f * Time.deltaTime);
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
