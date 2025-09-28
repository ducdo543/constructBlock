using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HoverHighlight : MonoBehaviour
{
    [SerializeField] private Material hightlightMaterial;

    private Renderer rend;
    private Material originalMaterial;


    void Awake()
    { 
        rend = GetComponent<Renderer>();
        originalMaterial = rend.material;
    }

    void OnMouseEnter()
    {
        rend.material = hightlightMaterial;
    }

    void OnMouseExit()
    {
        rend.material = originalMaterial;
    }
}
