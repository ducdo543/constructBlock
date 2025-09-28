using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckWinManager : MonoBehaviour
{
    public static CheckWinManager Instance { get; private set; }

    private List<RayOfPointer> rayOfPointerList = new List<RayOfPointer>();
    private List<RealObject> realObjectList = new List<RealObject>();

    private bool isWin = true;
    private bool isLose = false;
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
            return;
        }
        else
        {
            isWin = true;
        }

        foreach (RealObject realObject in realObjectList)
        {
            if (!realObject.CheckStop())
            {
                return;
            }
        }
        isLose = true;

        if (isLose)
        {
            Time.timeScale = 0f;
            UIManager.Instance.CallLoseUI();
            return;
        }
        else
        {
            isLose = false;
        }
    }


    public void PointerRegistry(RayOfPointer pointer)
    {
        rayOfPointerList.Add(pointer);
    }    

    public void RealObjectRegistry(RealObject realObject)
    {
        realObjectList.Add(realObject);
    }
}
