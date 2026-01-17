using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RegistPointer : MonoBehaviour
{
    [SerializeField]
    [Range(0, 10)] int pairIndexBelongTo = 0;

    private GameObject parentObj;
    private void OnValidate()
    {
        Regist();
    }

    private void Reset()
    {
        Regist();
    }

    public void Regist()
    {
        parentObj = transform.parent.gameObject;

        PrototypeRay prototypeRay = parentObj.GetComponent<PrototypeRay>();
        if (prototypeRay != null)
        {
            if (pairIndexBelongTo < prototypeRay.listOfPairs.Count)
            {
                prototypeRay.PointerRegistry(this.gameObject.transform, pairIndexBelongTo);
            }
        }

    }    
}
