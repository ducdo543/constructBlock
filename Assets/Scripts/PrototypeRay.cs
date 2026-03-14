using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public struct PairOfPointer
{
    public List<Transform> pointers;
}

public class PrototypeRay : MonoBehaviour
{
    public List<PairOfPointer> listOfPairs = new List<PairOfPointer>();
    // still need ListOfPairs even we have multiple RayCastGroups,
    // because 4 RayCastGroups means we need all 4 to be winnable, 
    // but just 1 PairOfPointer (don't need all Pair) in each RayCastGroup is enough for that RayCastGroup to be winnable.
    public enum Direction
    {
        Up,
        Down,
        Left,
        Right
    }

    public Direction direction;

    public LayerMask layerMask;

    [Min(0.03f)] public float rayDistance;

    private float offSetX = 0f;
    private float offSetY = 0f;
    private Vector3 halfExtents; //length of raycast using in BoxCast() built-in method
    private Vector3 dir;
    private Vector3 offset;
    private bool winnable = true;

    private bool isRegistered = false;

    private void OnValidate()
    {
        GetOffSet();
        halfExtents = new Vector3(0.00001f, 0.00001f, 1f);
        dir = GetDirection(direction);
        offset = new Vector3(offSetX, offSetY, 0f);

        AddingAllChildrenToPair();

        
    }

    private void Update()
    {
        if (!isRegistered)
        {
            CheckWinManager.Instance.PrototypeRayRegistry(this);
            isRegistered = true;
        }

        bool isHit = false;
        foreach (PairOfPointer eachPair in listOfPairs)
        {
            if (eachPair.pointers.Count == 1)
            { 
                isHit = CheckHitOnePointer(eachPair.pointers[0]);
            }
            else if (eachPair.pointers.Count == 2)
            {
                isHit = CheckHitFivePointer(eachPair.pointers[0], eachPair.pointers[1]);
            }

            if (!isHit)
            {
                winnable = false;
            }
            else
            {
                winnable = true;
                break;
            }
        }
    }

    private bool CheckHitOnePointer(Transform pointer)
    {
        bool isHit = Physics.BoxCast(pointer.position - offset, halfExtents, dir, out RaycastHit hitInfo, Quaternion.identity, rayDistance, layerMask);
        return isHit;
    }

    private bool CheckHitFivePointer(Transform pointer1, Transform pointer2)
    {
        int count = 0;
        // create 5 pointers between pointer1 and pointer2
        for (int i = 0; i < 5; i++)
        {
            Vector3 pos = Vector3.Lerp(pointer1.position, pointer2.position, i / 4f);
            bool isDetect = Physics.BoxCast(pos - offset, halfExtents, dir, out RaycastHit hitInfo, Quaternion.identity, rayDistance, layerMask);
            if (isDetect)
            {
                count++;
            }
            if (count == 2)
            {
                return true;
            }
        }


        return false;
    }

    public bool IsWinnable()
    {
        return winnable;
    }


    private Vector3 GetDirection(Direction _direction)
    {
        switch (_direction)
        {
            case Direction.Up:
                return Vector3.up;
            case Direction.Down:
                return Vector3.down;
            case Direction.Left:
                return Vector3.left;
            case Direction.Right:
                return Vector3.right;
            default:
                return Vector3.zero;
        }
    }

    private void GetOffSet()
    {
        if (direction == Direction.Up)
        {
            offSetY = 0.02f;
        }
        else if (direction == Direction.Down)
        {
            offSetY = -0.02f;
        }
        else if (direction == Direction.Left)
        {
            offSetX = -0.02f;
        }
        else if (direction == Direction.Right)
        {
            offSetX = 0.02f;
        }
    }

    public void AddingAllChildrenToPair()
    {
        // clear previous regist first
        foreach (PairOfPointer pair in listOfPairs)
        {
            pair.pointers.Clear();
        }
        foreach (Transform child in transform)
        {
            RegistPointer registPointer = child.GetComponent<RegistPointer>();
            if (registPointer == null)
            {
                return;
            }

            List<int> pairIndices = registPointer.GetPairIndicesBelongTo();
            foreach (int index in pairIndices)
            {
                if (index < 0 || index >= listOfPairs.Count)
                {
                    Debug.LogWarning($"Index {index} of pointer is out of range for listOfPairs.");
                    continue;
                }
                var pointers = listOfPairs[index].pointers;
                // Add if missing
                if (!pointers.Contains(child))
                {
                    pointers.Add(child);
                }
            }
        }
    }    

    private void OnDrawGizmos()
    {
        if (listOfPairs == null) return;

        foreach (var eachPair in listOfPairs)
        {
            if (eachPair.pointers == null || eachPair.pointers.Count == 0)
                continue;

            // 1 pointer → just draw 1 boxcast
            if (eachPair.pointers.Count == 1)
            {
                DrawBoxCast(eachPair.pointers[0].position);
            }
            // 2 pointers → draw multiple boxcasts along the line of connection
            else if (eachPair.pointers.Count == 2)
            {
                Transform p1 = eachPair.pointers[0];
                Transform p2 = eachPair.pointers[1];
                if (p1 == null || p2 == null) continue;

                for (int i = 0; i < 5; i++)
                {
                    Vector3 pos = Vector3.Lerp(p1.position, p2.position, i / 4f);
                    DrawBoxCast(pos);
                }
            }
        }
    }

    private void DrawBoxCast(Vector3 pos)
    {
        // actually, these lines don't form into a boxcast, just for visualizing in editor
        Vector3 origin = pos - offset;

        // draw ray
        Gizmos.color = Color.red;
        Gizmos.DrawLine(origin, origin + dir * rayDistance);

        // draw box (need to reset matrix for each box)
        Gizmos.matrix = Matrix4x4.identity;
        Gizmos.DrawWireCube(origin, halfExtents * 2);
    }
}
