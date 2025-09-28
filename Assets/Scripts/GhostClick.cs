using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class GhostClick : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private GameObject realObject;

    private void Awake()
    {

    }
    public void OnPointerClick(PointerEventData eventData)
    {
        // enable the real object when clicked
        realObject.GetComponent<RealObject>().EnableObject();
        gameObject.SetActive(false);
    }
}
    
    

