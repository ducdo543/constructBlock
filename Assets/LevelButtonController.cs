using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelButtonController : MonoBehaviour
{
    [SerializeField] private NumberOfLevel numberOfLevel;

    public void SwitchLevel()
    {
        string sceneName = "Level" + numberOfLevel.numberLevel.ToString();
        Debug.Log(numberOfLevel.numberLevel);
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);

    }
}
