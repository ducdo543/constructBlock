using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[System.Serializable]
public struct PointerPairIndices
{
    public List<int> pairIndices;
}


[System.Serializable]
public class RayCastGroupData
{
    public List<Vector3> pointerLocalPositions;
    public List<PointerPairIndices> pointersPairIndices;
    public List<PairOfPointer> listOfPairs;
    public PrototypeRay.Direction direction;
    public LayerMask layerMask;
    [Min(0.03f)] public float rayDistance;
}

[CreateAssetMenu(fileName = "RayCastDataSO", menuName = "ScriptableObjects/RayCastDataSO", order = 1)]
public class RayCastDataSO : ScriptableObject
{
    public List<RayCastGroupData> groups = new List<RayCastGroupData>();
}
