using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class RegistPointer : MonoBehaviour
{
    //[SerializeField]
    //[Range(0, 10)] int pairIndexBelongTo = 0;
    [SerializeField] List<int> pairIndicesBelongTo = new List<int>();

    private GameObject parentObj;
    private void OnValidate()
    {
        AddAllChildrenToPair();

    }

    private void OnEnable()
    {
        AddAllChildrenToPair();
    }

    private void AddAllChildrenToPair()
    {
        // the default of the first Index in the List is 0
        if (pairIndicesBelongTo.Count == 0)
        {
            pairIndicesBelongTo.Add(0);
        }

        if (transform.parent == null)
        {
            return;
        }
        parentObj = transform.parent.gameObject;

        PrototypeRay prototypeRay = parentObj.GetComponent<PrototypeRay>();
        prototypeRay.AddingAllChildrenToPair();
    }    

    public List<int> GetPairIndicesBelongTo()
    {
        return pairIndicesBelongTo;
    }
}
