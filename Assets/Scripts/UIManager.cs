using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject winUI;
    [SerializeField] private GameObject loseUI;
    public static UIManager Instance;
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

    
    public void CallWinUI()
    {
        winUI.SetActive(true);
    }

    public void CallLoseUI()
    {
        loseUI.SetActive(true);
    }

    // Retry the current level
    public void RetryLevel()
    {
        Time.timeScale = 1f;
        int currentSceneIndex = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
        SceneFader.Instance.FadeToScene(sceneIndex: currentSceneIndex);
    }
}
