using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorkingChildColliders : MonoBehaviour
{
    public void SetAllColliders(Transform root, bool enable)
    {
        Collider[] colliders = root.GetComponentsInChildren<Collider>(true);

        foreach (Collider col in colliders)
        {
            col.enabled = enable;
        }
    }

}
