using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]   
public class Pair
{
    public List<string> keys;
}

public class ExampleList : MonoBehaviour
{

    [SerializeField] private List<Pair> pairs = new List<Pair>();

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
