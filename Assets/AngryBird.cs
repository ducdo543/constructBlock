using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class AngryBird : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public Vector3 launchPosition; // the initial position of the object
    public float launchPower = 10f;

    private Vector3 dragStartPos;
    private Vector3 currentDragPos;
    private bool isDragging = false;
    private Rigidbody rb;

    // trajectory preview and Circle
    [SerializeField] private TrajectoryPreview trajectoryPreview;
    [SerializeField] private DrawCircle drawCircle;
    // expected direction and force to calculate trajectory
    private Vector3 launchDir;
    private float distance;
    private Vector3 Force;
    private Vector3 initialVelocity;
    void Start()
    {
        launchPosition = transform.position;
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; // initially kinematic so it doesn't fall
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (rb.isKinematic == false) return; // if it's already launched, can't drag again
        isDragging = true;
        dragStartPos = GetMouseWorldPos(eventData);
        rb.isKinematic = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging) return;

        currentDragPos = GetMouseWorldPos(eventData);

        // Limit the drag distance
        Vector3 dragVector = currentDragPos - launchPosition;
        dragVector = Vector3.ClampMagnitude(dragVector, 2f);

        // update position of the object 
        transform.position = launchPosition + dragVector;


        // Trajectory preview
        launchDir = (launchPosition - transform.position).normalized;
        distance = Vector3.Distance(launchPosition, transform.position);
        Force = launchPower * distance * launchDir;
        initialVelocity = Force / rb.mass;
        trajectoryPreview.ShowTrajectory(transform.position, initialVelocity);

    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!isDragging) return;
        isDragging = false;

        rb.isKinematic = false;

        rb.AddForce(Force, ForceMode.Impulse);

        // remove trajectory preview and circle
        trajectoryPreview.ClearTrajectory();
        drawCircle.OnDisable();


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
