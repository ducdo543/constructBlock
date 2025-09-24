using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class GhostClick : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private GameObject realObject;
    public void OnPointerClick(PointerEventData eventData)
    {
        gameObject.SetActive(false);
        realObject.SetActive(true);
    }    
}
    
    

