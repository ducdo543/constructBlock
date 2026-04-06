using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;
using System.Collections;
using Utilities;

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
            //DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    private void Start()
    { 
        // transparent at start, looking at alpha
        fadeImage.color = new Color(0, 0, 0, 0);

        // inactive at start
        gameObject.SetActive(false);
        Debug.Log("deactivate scene fader");
    }

    /// <summary>
    /// Fade to scene with fade out -> load scene -> fade in
    /// </summary>

    public void FadeToScene(string stringSceneID = null)
    {
        // kill DOTween animations
        DOTween.KillAll(true);


        gameObject.SetActive(true);

        if (fadeImage == null)
        {
            if (!string.IsNullOrEmpty(stringSceneID))
            {
                SceneID sceneID = (SceneID)System.Enum.Parse(typeof(SceneID), stringSceneID);
                SceneLoader.LoadSceneCustom(sceneID);
            }
            else
            {
                Debug.LogWarning("FadeToScene: no sceneName");
            }
            return;
        }

        // Fade out, to black
        fadeImage.DOFade(1f, fadeTime).SetUpdate(true).OnComplete(() =>
        {
            // Load Scene async
            StartCoroutine(LoadSceneAsync(stringSceneID));
        });
    }

    private IEnumerator LoadSceneAsync(string stringSceneID)
    {
        // below is the old implementation of scene loading, but we have SceneLoader now, so we can just use that instead of doing things manually here

        //Scene currentScene = SceneManager.GetActiveScene();
        //// set active scene to PersistentScene temporarily to avoid issues when unloading current scene
        //var unLoadOp = SceneManager.UnloadSceneAsync(currentScene);
        //while (!unLoadOp.isDone)
        //{
        //    yield return null;
        //}

        //AsyncOperation op = null;
        //if (!string.IsNullOrEmpty(sceneName))
        //{
        //    op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        //}

        //if (op != null)
        //{
        //    op.allowSceneActivation = false;
        //}
        //else
        //{
        //    Debug.LogError("Scene name invalid!");
        //}

        //    while (op.progress < 0.9f)
        //    {
        //        yield return null;
        //    }

        //op.allowSceneActivation = true;

        //while (!op.isDone)
        //{
        //    yield return null;
        //}

        //// set the newly loaded scene as active
        //SceneManager.SetActiveScene(SceneManager.GetSceneByName(sceneName));

        SceneID sceneID = (SceneID)System.Enum.Parse(typeof(SceneID), stringSceneID);
        SceneLoader.LoadSceneCustom(sceneID);


        fadeImage.DOFade(0f, fadeTime).SetUpdate(true);
        yield return null; // wait a frame to ensure fadeImage start fading because DOTween is doing thing in the next frame
        yield return new WaitForSecondsRealtime(fadeTime);
        TimeManager.Instance.ReleaseAllInScenePauses();
        gameObject.SetActive(false);
    }
}
