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

        // reload the current scene
        TimeManager.Instance.RequestInScenePause();
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneFader.Instance.FadeToScene(currentSceneName);
    }

    //play sound effect for button click
    public void PlayButtonClickSound()
    {
        AudioManager.Instance.PlaySound(AudioManager.SoundType.NormalTap);
    }
}
