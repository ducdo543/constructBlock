using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;
using System.Collections;

public class SceneFader : MonoBehaviour
{
    public static SceneFader Instance;

    [Header("Fade Settings")]
    public Image fadeImage;
    public float fadeTime = 0.5f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    private void Start()
    { 
        // transparent at start
        fadeImage.color = new Color(0, 0, 0, 0);

        // inactive at start
        gameObject.SetActive(false);
        Debug.Log("deactivate scene fader");
    }

    /// <summary>
    /// Fade to scene with fade out -> load scene -> fade in
    /// </summary>

    public void FadeToScene(string sceneName = null, int sceneIndex = -1)
    {
        gameObject.SetActive(true);

        if (fadeImage == null)
        {
            if (!string.IsNullOrEmpty(sceneName))
                SceneManager.LoadScene(sceneName);
            else if (sceneIndex >= 0)
                SceneManager.LoadScene(sceneIndex);
            else
                Debug.LogWarning("FadeToScene: no sceneName or sceneIndex provided.");
            return;
        }

        // Fade out, to black
        fadeImage.DOFade(1f, fadeTime).SetUpdate(true).OnComplete(() =>
        {
            // Load Scene async
            StartCoroutine(LoadSceneAsync(sceneName, sceneIndex));
        });
    }

    private IEnumerator LoadSceneAsync(string sceneName, int sceneIndex)
    {
        AsyncOperation op;
        if (!string.IsNullOrEmpty(sceneName))
            op = SceneManager.LoadSceneAsync(sceneName);
        else
            op = SceneManager.LoadSceneAsync(sceneIndex);

        op.allowSceneActivation = false;
        while (op.progress < 0.9f)
        {
            yield return null;
        }

        op.allowSceneActivation = true;

        yield return null;

        //yield return null;
        fadeImage.DOFade(0f, fadeTime).SetUpdate(true);
        yield return new WaitForSecondsRealtime(fadeTime);
        gameObject.SetActive(false);
    }
}
