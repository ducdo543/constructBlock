//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public class RayOfPointer : MonoBehaviour
//{
//    public enum Direction
//    {
//        Up,
//        Down,
//        Left,
//        Right
//    }

//    [SerializeField] private GameObject realObject;

//    [SerializeField] private Direction direction;

//    [SerializeField] private LayerMask layerMask;

//    [SerializeField][Min(0.05f)] private float rayDistance;

//    private float offSetX = 0f;
//    private float offSetY = 0f;
//    private Vector3 halfExtents;
//    private Vector3 dir;
//    private Vector3 offset;

//    private bool isRegistered = false;

//    private void Awake()
//    {
//        GetOffSet();

//        halfExtents = new Vector3(0.00001f, 0.00001f, 1f);
//        dir = GetDirection(direction);
//        offset = new Vector3(offSetX, offSetY, 0f);
//    }

//    private void Update()
//    {
//        if (!isRegistered)
//        {
//            CheckWinManager.Instance.PointerRegistry(this);
//            isRegistered = true;
//        }
//    }

//    public bool CheckHit()
//    {
//        if (realObject != null)
//        {
//            if (!realObject.GetComponent<Renderer>().enabled)
//            {
//                return false;
//            }
//        }

//        bool isHit = Physics.BoxCast(transform.position - offset, halfExtents, dir, out RaycastHit hitInfo, Quaternion.identity, rayDistance, layerMask);
//        return isHit;
//    }

//    private Vector3 GetDirection(Direction _direction)
//    {
//        switch(_direction)
//        {
//            case Direction.Up:
//                return Vector3.up;
//            case Direction.Down:
//                return Vector3.down;
//            case Direction.Left:
//                return Vector3.left;
//            case Direction.Right:
//                return Vector3.right;
//            default:                 
//                return Vector3.zero;
//        }
//    }    

//    private void GetOffSet()
//    {
//        if (direction == Direction.Up)
//        {
//            offSetY = 0.02f;
//        }
//        else if (direction == Direction.Down)
//        {
//            offSetY = -0.02f;
//        }
//        else if (direction == Direction.Left)
//        {
//            offSetX = -0.02f;
//        }
//        else if (direction == Direction.Right)
//        {
//            offSetX = 0.02f;
//        }
//    }


//    private void OnDrawGizmos()
//    {
//        Vector3 start = transform.position - offset;
//        Vector3 end = start + dir * rayDistance;

//        // 
//        Gizmos.color = Color.red;

//        // 
//        Matrix4x4 oldMatrix = Gizmos.matrix;
//        Gizmos.matrix = Matrix4x4.TRS(start, Quaternion.identity, Vector3.one);
//        Gizmos.DrawWireCube(Vector3.zero, halfExtents * 2f);

//        // 
//        Gizmos.matrix = Matrix4x4.TRS(end, Quaternion.identity, Vector3.one);
//        Gizmos.DrawWireCube(Vector3.zero, halfExtents * 2f);

//        // 
//        Gizmos.matrix = oldMatrix;
//        Gizmos.DrawLine(start, end);

//        Gizmos.color = Color.white;
//    }

//}
