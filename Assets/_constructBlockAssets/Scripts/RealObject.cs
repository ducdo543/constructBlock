using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RealObject : MonoBehaviour
{
    private Renderer objectRenderer;
    private Collider[] childColliders;
    private Rigidbody objectRigidbody;

    private bool isRegistered = false;

    private float checkIntervalStop = 0.2f;
    private bool checkedStopped = false;

    [SerializeField] private bool disposable = false;

    void Awake()
    {
        objectRenderer = GetComponent<Renderer>();
        childColliders = GetComponentsInChildren<Collider>();
        objectRigidbody = GetComponent<Rigidbody>();

    }

    void Start()
    {
        objectRigidbody.sleepThreshold = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        if (!isRegistered)
        {
            CheckWinManager.Instance.RealObjectRegistry(this);
            isRegistered = true;
        }

        // Check if the object has stopped moving at regular intervals
        if (objectRenderer.enabled && objectRigidbody.isKinematic == false)
        {
            if (objectRigidbody.velocity.sqrMagnitude < 0.001f)
            {
                checkIntervalStop -= Time.deltaTime;
                if (checkIntervalStop <= 0f)
                {
                    checkedStopped = true;
                }
            }
        }
        if (objectRigidbody.velocity.sqrMagnitude >= 0.001f)
        {
            
            checkIntervalStop = 0.5f; // reset the interval if the object is moving
            checkedStopped = false;
        }
    }

    public void DisableObject()
    {
        // disable the real object at the start if have ghost object
        objectRenderer.enabled = false;
        foreach (var col in childColliders) 
        { 
            col.enabled = false; 
        }
        objectRigidbody.isKinematic = true;
    }
    public void EnableObject()
    {
        // enable the real object when called
        gameObject.SetActive(true); // Ensure the real object is active
        objectRenderer.enabled = true;
        foreach (var col in childColliders) 
        { 
            col.enabled = true; 
        }
        objectRigidbody.isKinematic = false;
    }

    public bool CheckStopAfterRender()
    {
        return checkedStopped;
    }    

    public bool IsDisposable()
    {
        return disposable;
    }

    public bool OutOfCamera()
    {
        if (transform.position.y < -6f)
        {
            return true;
        }
        return false;
    }
}
