using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Patrol : MonoBehaviour
{
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField][Min(0.1f)] private float speed = 2f;
    [SerializeField][Min(0.1f)] private float waitTime = 1f;

    void Start()
    {
        StartCoroutine(PatrolLoop());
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
        while (Vector3.Distance(transform.position, target.position) > 0.05f)
        {
            Vector3 currentPos = transform.position;
            float newX = Mathf.MoveTowards(currentPos.x, target.position.x, speed * Time.deltaTime);
            transform.position = new Vector3(newX, currentPos.y, currentPos.z);
            yield return null;
        }
        transform.position = target.position; // Ensure exact position
    }    

}
