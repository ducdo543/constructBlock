using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RealObject : MonoBehaviour
{
    private Renderer objectRenderer;
    private Collider objectCollider;
    private Rigidbody objectRigidbody;

    private bool isRegistered = false;

    void Awake()
    {
        objectRenderer = GetComponent<Renderer>();
        objectCollider = GetComponent<Collider>();
        objectRigidbody = GetComponent<Rigidbody>();

        // disable the real object at the start
        objectRenderer.enabled = false;
        objectCollider.enabled = false;
        objectRigidbody.isKinematic = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (!isRegistered)
        {
            CheckWinManager.Instance.RealObjectRegistry(this);
            isRegistered = true;
        }
    }

    public void EnableObject()
    {
        // enable the real object when called
        gameObject.SetActive(true); // Ensure the real object is active
        objectRenderer.enabled = true;
        objectCollider.enabled = true;
        objectRigidbody.isKinematic = false;
    }

    public bool CheckStop()
    {
        if (objectRenderer.enabled)
        {
            if (objectRigidbody.velocity == Vector3.zero)
            {
                return true;
            }
        }
        return false;
    }    
}
