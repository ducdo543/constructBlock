using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class DoubleCanvasWidth : MonoBehaviour
{
    RectTransform rt;

    private void OnRectTransformDimensionsChange()
    {
        Debug.Log("OnRectTransformDimensionsChange change width for both parent and children called in DoubleCanvasWidth");
        Apply();
        ApplyForChildren();
    }

    void Apply()
    {
        var canvas = GetComponentInParent<Canvas>();
        var canvasRT = canvas.GetComponent<RectTransform>();

        rt = GetComponent<RectTransform>();
        float w = canvasRT.rect.width;

        rt.sizeDelta = new Vector2(w * 2, rt.sizeDelta.y);
    }

    // children should resize rt.sizeDelta = new Vector2(w, h);
    void ApplyForChildren()
    {
        foreach (Transform child in transform)
        {
            var childRT = child.GetComponent<RectTransform>();
            if (childRT != null)
            {
                var canvas = GetComponentInParent<Canvas>();
                var canvasRT = canvas.GetComponent<RectTransform>();

                
                float w = canvasRT.rect.width;
                float h = canvasRT.rect.height;

                childRT.sizeDelta = new Vector2(w, h);
            }
        }
    }
}
