using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class AngryBird : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public Vector3 launchPosition; // chỗ đứng của con chim
    public float launchPower = 10f;

    private Vector3 dragStartPos;
    private Vector3 currentDragPos;
    private bool isDragging = false;
    private Rigidbody rb;

    void Start()
    {
        launchPosition = transform.position;
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; // ban đầu giữ nguyên
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (rb.isKinematic == false) return; // nếu đã phóng thì không kéo nữa
        isDragging = true;
        dragStartPos = GetMouseWorldPos(eventData);
        rb.isKinematic = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging) return;

        currentDragPos = GetMouseWorldPos(eventData);

        // Giới hạn độ kéo (nếu muốn)
        Vector3 dragVector = currentDragPos - launchPosition;
        dragVector = Vector3.ClampMagnitude(dragVector, 2f);

        // Cập nhật vị trí visual (chim bị kéo)
        transform.position = launchPosition + dragVector; 
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!isDragging) return;
        isDragging = false;

        // Tính hướng và lực phóng
        Vector3 launchDir = (launchPosition - transform.position).normalized;
        float distance = Vector3.Distance(launchPosition, transform.position);

        rb.isKinematic = false;
        rb.AddForce(launchDir * distance * launchPower, ForceMode.Impulse);

        // tuỳ chọn: reset lại dây, visual v.v.
    }

    private Vector3 GetMouseWorldPos(PointerEventData eventData)
    {
        var cam = Camera.main;
        var ray = cam.ScreenPointToRay(eventData.position);
        Plane plane = new Plane(Vector3.forward, launchPosition);
        plane.Raycast(ray, out float dist);
        return ray.GetPoint(dist);
    }
}
