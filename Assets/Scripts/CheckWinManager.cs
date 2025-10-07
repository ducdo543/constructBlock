using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CheckWinManager : MonoBehaviour
{
    public static CheckWinManager Instance { get; private set; }

   
    private List<RealObject> realObjectList = new List<RealObject>();
    private List<PrototypeRay> prototypeRayList = new List<PrototypeRay>();

    private bool isWin = true;
    private bool isLose = true;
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

        //foreach (RealObject obj in realObjectList)
        //{
        //    if (obj.IsDisposable())
        //    {
        //        continue;
        //    }
        //    if (!obj.GetComponent<PrototypeRay>().IsWinnable())
        //    {


        //        isWin = false;
        //        break;
        //    }
        //}

        // Check win condition
        foreach (PrototypeRay prototypeRay in prototypeRayList)
        {
            if (!prototypeRay.IsWinnable())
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

            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
            Time.timeScale = 1f;
            return;
        }
        else
        {
            isWin = true;
        }


        // Check lose condition
        //foreach (RealObject realObject in realObjectList)
        //{
        //    if (realObject.IsDisposable() && realObject.OutOfCamera())
        //        continue;

        //    if (!realObject.CheckStopAfterRender())
        //    {
        //        isLose = false;
        //        break;
        //    }
        //}

        //foreach (RealObject realObject in realObjectList)
        //{
        //    if (!realObject.IsDisposable() && realObject.OutOfCamera())
        //    {
        //        isLose = true;
        //        break;
        //    }
        //}

        CheckLose();
        if (isLose)
        {
            Time.timeScale = 0f;
            UIManager.Instance.CallLoseUI();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            Time.timeScale = 1f;
            return;
        }
        else
        {
            isLose = true;
        }
    }

    private void CheckLose()
    {
        foreach (RealObject realObject in realObjectList)
        {
            if (realObject.OutOfCamera() && !realObject.IsDisposable())
            {
                isLose = true;
                return;
            }
        }
        foreach (RealObject realObject in realObjectList)
        {
            if (!realObject.CheckStopAfterRender())
            {
                isLose = false;
                return;
            }
        }
    }
    public void PrototypeRayRegistry(PrototypeRay prototypeRay)
    {
        prototypeRayList.Add(prototypeRay);
    }
    public void RealObjectRegistry(RealObject realObject)
    {
        realObjectList.Add(realObject);
    }
}
