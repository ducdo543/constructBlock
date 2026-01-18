using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class EditRaycastsBuilder : MonoBehaviour
{
    [SerializeField] Transform rayCastGroupRoot;
    [SerializeField] GameObject rayCastGroupPrefab;
    [SerializeField] GameObject pointerPrefab;

    [SerializeField] private RayCastDataSO data;

    // deactivate EditRayCastGroupRoot and set active real RayCastGroupRoot when playing
    private void Awake()
    {
        gameObject.SetActive(false);
        rayCastGroupRoot.gameObject.SetActive(true);
    }
    public void Build()
    {
        Clear();

        foreach (var groupData in data.groups)
        {
            GameObject groupObj = Instantiate(rayCastGroupPrefab, rayCastGroupRoot);

            PrototypeRay prototypeRay = groupObj.GetComponent<PrototypeRay>();
            prototypeRay.direction = groupData.direction;
            prototypeRay.layerMask = groupData.layerMask;
            prototypeRay.rayDistance = groupData.rayDistance;
            //deep copy of listOfPairs
            prototypeRay.listOfPairs = new List<PairOfPointer>();

            foreach (var sourcePair in groupData.listOfPairs)
            {
                PairOfPointer newPair = sourcePair;
                newPair.pointers = new List<Transform>(); // NEW list

                prototypeRay.listOfPairs.Add(newPair);
            }


            foreach (var localPos in groupData.pointerLocalPositions)
            {
                GameObject pointerObj = Instantiate(pointerPrefab, groupObj.transform);
                pointerObj.transform.localPosition = localPos;
            }
        }

    }    

    private void Clear()
    {
        for (int i = rayCastGroupRoot.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(rayCastGroupRoot.GetChild(i).gameObject);
        }
    }

#if UNITY_EDITOR
    [CustomEditor(typeof(EditRaycastsBuilder))]
    public class EditRaycastsBuilderEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            EditRaycastsBuilder myScript = (EditRaycastsBuilder)target;
            if (GUILayout.Button("Build Raycasts from Data"))
            {
                myScript.Build();
            }
        }
    }
#endif
}
