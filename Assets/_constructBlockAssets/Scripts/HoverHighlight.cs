using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class HoverHighlight : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Material hightlightMaterial;

    private Renderer rend;
    private Material originalMaterial;


    void Awake()
    { 
        rend = GetComponent<Renderer>();
        originalMaterial = rend.material;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        rend.material = hightlightMaterial;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        rend.material = originalMaterial;
    }
}
