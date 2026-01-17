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

            foreach (Transform pointer in group)
            {
                groupData.pointerLocalPositions.Add(pointer.localPosition);
            }

            var prototypeRay = group.GetComponent<PrototypeRay>();
            groupData.direction = prototypeRay.direction;
            groupData.layerMask = prototypeRay.layerMask;
            groupData.rayDistance = prototypeRay.rayDistance;
            groupData.listOfPairs = new List<PairOfPointer>(prototypeRay.listOfPairs); // Deep copy of listOfPairs

            // debug log
            foreach (var pair in groupData.listOfPairs)
            {
                Debug.Log($"Pair has {pair.pointers.Count} pointers.");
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
