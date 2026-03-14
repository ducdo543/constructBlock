using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Patrol : MonoBehaviour
{
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField][Min(0.1f)] private float speed = 2f;
    [SerializeField][Min(0.1f)] private float waitTime = 1f;

    private Rigidbody rb;

    // Making movement for children objects 
    [SerializeField] private Rigidbody[] childRigidbodies;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; // make sure the rigidbody is kinematic
    }
    void Start()
    {
        StartCoroutine(PatrolLoop());

        // Remove child objects from parent to avoid inheriting transform
        foreach (Rigidbody childRb in childRigidbodies)
        {
            if (childRb != null)
            {
                childRb.transform.parent = null;
            }
        }
    }

    private IEnumerator PatrolLoop()
    {
        while (true)
        {
            yield return MoveTo(pointA);
            yield return new WaitForSeconds(waitTime);
            yield return MoveTo(pointB);
            yield return new WaitForSeconds(waitTime);
        }
        
    }

    private IEnumerator MoveTo(Transform target)
    {
        while (true) // (Vector3.Distance(transform.position, target.position) > 0.05f)
        {
            // calculate distance on x axis only
            Vector3 currentX = new Vector3(transform.position.x, 0f, 0f);
            Vector3 targetX = new Vector3(target.position.x, 0f, 0f);

            float distanceX = Vector3.Distance(currentX, targetX);
            // break if close enough
            if (distanceX < 0.05f) break;

            // move towards target on x axis only
            Vector3 currentPos = transform.position;
            float newX = Mathf.MoveTowards(currentPos.x, target.position.x, speed * Time.fixedDeltaTime);

            // deltaX for moving child rigidbodies
            float deltaX = newX - currentPos.x;

            Vector3 newPos = new Vector3(newX, currentPos.y, currentPos.z);
            rb.MovePosition(newPos);

            MovingChildRigidbodies(deltaX);
            yield return new WaitForFixedUpdate();
        }
        Vector3 targetPositionX = new Vector3(target.position.x, transform.position.y, transform.position.z);// Ensure exact position
        rb.MovePosition(targetPositionX);
    }    

    private void MovingChildRigidbodies(float deltaX)
    {
        foreach (Rigidbody childRb in childRigidbodies)
        {
            if (childRb != null)
            {
                Vector3 childNewPos = childRb.position + new Vector3(deltaX, 0f, 0f);
                childRb.MovePosition(childNewPos);
            }
        }
    }
}
