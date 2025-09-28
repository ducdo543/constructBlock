using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckWinManager : MonoBehaviour
{
    public static CheckWinManager Instance { get; private set; }

    private List<RayOfPointer> rayOfPointerList = new List<RayOfPointer>();


    private bool isWin = true;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    
    private void LateUpdate()
    {
        
        foreach (RayOfPointer pointer in rayOfPointerList)
        {
            
            if (!pointer.CheckHit())
            {
                isWin = false;
                break;
            }
        }


        // After checking, determine win status
        if (isWin)
        {
            Time.timeScale = 0f;
            UIManager.Instance.CallWinUI();
        }
        else
        {
            isWin = true;
        }
    }


    public void PointerRegistry(RayOfPointer pointer)
    {
        rayOfPointerList.Add(pointer);
    }    
}
