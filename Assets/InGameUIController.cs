using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using UnityEngine;

public class InGameUIController : MonoBehaviour
{
    [SerializeField] private GameObject hintUI;
    [SerializeField] private LimitedUseSO limitedUseSO;
    void Start()
    {
        // checking if hintUI can be started
        if (HintUIController.canStartHint)
        {
            hintUI.SetActive(true);
            limitedUseSO.Consume();
            // reset the static variable canStartHint
            HintUIController.canStartHint = false;
        }
    }


    //button function
    public void ToLevelSelectionMenu()
    {
        //UnityEngine.SceneManagement.SceneManager.LoadScene("LevelSelectionMenu");
        SceneLoader.LoadSceneCustom("LevelSelectionMenu");
    }
}
