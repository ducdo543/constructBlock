using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckWinManager : MonoBehaviour
{
    public static CheckWinManager Instance { get; private set; }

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

    // Update is called once per frame
    void LateUpdate()
    {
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

    public void NoWin()
    {
        isWin = false;
    }    
}
