using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class EditRaycastsInfo : MonoBehaviour
{
    [SerializeField] private RayCastDataSO data;
    public void SaveToData()
    {
        data.groups.Clear();

        foreach (Transform group in transform)
        {
            var groupData = new RayCastGroupData();
            groupData.pointerLocalPositions = new List<Vector3>();
            groupData.pointersPairIndices = new List<PointerPairIndices>();

            foreach (Transform pointer in group)
            {
                groupData.pointerLocalPositions.Add(pointer.localPosition);

                // store pairIndicesBelongTo of registPointer
                RegistPointer registPointer = pointer.GetComponent<RegistPointer>();
                if (registPointer != null)
                {
                    PointerPairIndices pointerPairIndices = new PointerPairIndices();
                    pointerPairIndices.pairIndices = new List<int>(registPointer.GetPairIndicesBelongTo());

                    // store pairIndices in groupData
                    groupData.pointersPairIndices.Add(pointerPairIndices);
                }
            }

            var prototypeRay = group.GetComponent<PrototypeRay>();
            groupData.direction = prototypeRay.direction;
            groupData.layerMask = prototypeRay.layerMask;
            groupData.rayDistance = prototypeRay.rayDistance;
            //deep copy of listOfPairs
            groupData.listOfPairs = new List<PairOfPointer>();

            foreach (var sourcePair in prototypeRay.listOfPairs)
            {
                PairOfPointer newPair = sourcePair;
                newPair.pointers = new List<Transform>(); // NEW list

                groupData.listOfPairs.Add(newPair);
            }
            


            data.groups.Add(groupData);
        }
#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(data);
#endif
    }

#if UNITY_EDITOR
    [CustomEditor(typeof(EditRaycastsInfo))]
    public class EditRaycastsInfoEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            EditRaycastsInfo myScript = (EditRaycastsInfo)target;
            if (GUILayout.Button("Save Raycasts Info to Data"))
            {
                myScript.SaveToData();
            }
        }
    }
#endif
}
