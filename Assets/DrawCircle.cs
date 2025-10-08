using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DrawCircle : MonoBehaviour
{
    [SerializeField] private Transform pointerCenterTransform;
    public float radius = 2f;
    public int segments = 100;
    private LineRenderer line;
    private Vector3 originPos;

    void Awake()
    {
        originPos = pointerCenterTransform.position;

        line = GetComponent<LineRenderer>();
        line.useWorldSpace = true;

        line.positionCount = segments + 1;

        for (int i = 0; i <= segments; i++)
        {
            float angle = ((float)i / segments) * Mathf.PI * 2f;
            float x = Mathf.Sin(angle) * radius + originPos.x;
            float y = Mathf.Cos(angle) * radius + originPos.y;
            line.SetPosition(i, new Vector3(x, y, originPos.z));
        }

        // draw vertical cross
        line.positionCount += 1;
        line.SetPosition(segments + 1, new Vector3(originPos.x, originPos.y - radius, originPos.z));
    }

    public void OnDisable()
    {
        line.enabled = false;
    }

}
