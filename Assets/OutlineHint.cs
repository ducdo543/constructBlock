using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class OutlineHint : MonoBehaviour
{
    private Material targetMat;
    private void Awake()
    {
        var rend = GetComponent<Renderer>();
        var mats = rend.materials;

        if (mats.Length > 1)
        {
            targetMat = mats[1];
            if (targetMat.name != "OutlineShader (Instance)")
            {
                Debug.LogError("The second material is not OutlineShader.");
            }
        }
    }

    public void ShowOutline()
    {
        targetMat.EnableKeyword("_OUTLINESWITCH");
    }

    public void HideOutline()
    {
        targetMat.DisableKeyword("_OUTLINESWITCH");
    }
}
