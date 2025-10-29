using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WinUIController : MonoBehaviour
{
    [Header("WinUI fade serializeField")]
    [SerializeField] private UIFadeGroup uiFadeGroup;

    [Header("Typewriter Effect Settings")]
    [SerializeField] private UITypeWriterEffect textSequence;
    [SerializeField] private float delayBeforeTypewriter = 0.1f;

    
    void Awake()
    {
        StartCoroutine(ShowWinSequence());
    }


    private IEnumerator ShowWinSequence()
    {
        yield return StartCoroutine(uiFadeGroup.FadeIn());
        yield return new WaitForSecondsRealtime(delayBeforeTypewriter);

        if (textSequence != null)
        {
            yield return StartCoroutine(textSequence.TypeWriterEffect());
        }
    }

    // button function
    public void NextLevel()
    {
        Time.timeScale = 1f;
        int currentSceneIndex = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
        UnityEngine.SceneManagement.SceneManager.LoadScene(currentSceneIndex + 1);
        
    }
}
