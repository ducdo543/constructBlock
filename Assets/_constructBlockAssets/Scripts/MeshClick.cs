using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class MeshClick : MonoBehaviour
{
    public GameObject parentObject;

    public void OnPointerClick(PointerEventData eventData)
    {
        // Forward the click event to the parent object
        ExecuteEvents.Execute(parentObject, eventData, ExecuteEvents.pointerClickHandler);
    }
}
