using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class MeshHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject parentObject;

    public void OnPointerEnter(PointerEventData eventData)
    {
        
        ExecuteEvents.Execute(parentObject, eventData, ExecuteEvents.pointerEnterHandler);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        
        ExecuteEvents.Execute(parentObject, eventData, ExecuteEvents.pointerExitHandler);
    }
}

