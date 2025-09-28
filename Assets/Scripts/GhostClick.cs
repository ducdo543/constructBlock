using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class GhostClick : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private GameObject realObject;

    private void Awake()
    {
        // disable the real object at the start
        realObject.GetComponent<Renderer>().enabled = false;
        realObject.GetComponent<Collider>().enabled = false;
        realObject.GetComponent<Rigidbody>().isKinematic = true;
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        gameObject.SetActive(false);
        // enable the real object when clicked
        realObject.SetActive(true); // Ensure the real object is active
        realObject.GetComponent<Renderer>().enabled = true;
        realObject.GetComponent<Collider>().enabled = true;
        realObject.GetComponent<Rigidbody>().isKinematic = false;
    }
}
    
    

