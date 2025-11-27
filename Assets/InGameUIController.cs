using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InGameUIController : MonoBehaviour
{
    //button function
    public void RetryLevel()
    {
        int currentSceneIndex = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
        UnityEngine.SceneManagement.SceneManager.LoadScene(currentSceneIndex);
    }

    public void ToLevelSelectionMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("LevelSelectionMenu");
    }
}
