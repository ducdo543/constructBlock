using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject winUI;
    [SerializeField] private GameObject loseUI;
    public HintUIController hintUI;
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

    // hintUI
    public void CallHintUI()
    {
        if (hintUI != null)
        {
            hintUI.gameObject.SetActive(true);
        }
    }    
    public void ShowHintForNextObj()
    {
        if (hintUI != null)
        {
            hintUI.ShowHintInNextObject();
        }
    }    

    // Retry the current level
    public void RetryLevel()
    {
        // kill DOTween animations
        DOTween.KillAll(true);

        // reload the current scene
        Time.timeScale = 0f;
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneFader.Instance.FadeToScene(currentSceneName);
    }
}
