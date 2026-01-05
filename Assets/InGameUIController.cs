using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using UnityEngine;

public class InGameUIController : MonoBehaviour
{
    
    //button function
    public void ToLevelSelectionMenu()
    {
        //UnityEngine.SceneManagement.SceneManager.LoadScene("LevelSelectionMenu");
        SceneLoader.LoadSceneCustom("LevelSelectionMenu");
    }
}
