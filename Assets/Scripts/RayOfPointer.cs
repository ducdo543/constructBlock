using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RayOfPointer : MonoBehaviour
{
    public enum Direction
    {
        Up,
        Down,
        Left,
        Right
    }
    [SerializeField] private Direction direction;

    [SerializeField] private Collider colliderTarget;

    [SerializeField] private float rayDistance;


    void Update()
    {
        Vector3 dir = GetDirection(direction);
        bool isHit = Physics.Raycast(transform.position, dir, out RaycastHit hitInfo, rayDistance);

        if ((!isHit) || (hitInfo.collider != colliderTarget))
        {
            CheckWinManager.Instance.NoWin();
        }
        //if ((isHit) && (hitInfo.collider == colliderTarget))
        //{
        //    Debug.Log("Hit " + colliderTarget.name);
        //}
    }

    private Vector3 GetDirection(Direction _direction)
    {
        switch(_direction)
        {
            case Direction.Up:
                return transform.up;
            case Direction.Down:
                return -transform.up;
            case Direction.Left:
                return -transform.right;
            case Direction.Right:
                return transform.right;
            default:                 
                return Vector3.zero;
        }
    }    

    private void OnDrawGizmos()
    {
        Vector3 dir = GetDirection(direction);
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, dir * rayDistance);
    }

}
