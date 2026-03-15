using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Utilities;

public class LoadingScene : MonoBehaviour
{
    public Image loadingBarFill;

    // To Deactivate
    public GameObject gameObjectsToDeactivate;

    void Start()
    {
        // if Scene active is not PersistentScene, just deactivate gameObjects and UILoadingSceneCanvas of loading screen
        if (SceneManager.GetActiveScene().name != "PersistentScene")
        {
            gameObjectsToDeactivate.SetActive(false);
            gameObject.SetActive(false);
            return;
        }

        StartCoroutine(LoadFirstScene());
    }

    IEnumerator LoadFirstScene()
    {
        // set loading bar to 0 at the start
        loadingBarFill.fillAmount = 0f;

        // Simulate loading time
        yield return new WaitForSecondsRealtime(3f);


        AsyncOperation op = SceneLoader.LoadFirstSceneCustom(SceneID.Level1);

        while (!op.isDone)
        {
            // update a loading progress bar here using op.progress
            float progressValue = Mathf.Clamp01(op.progress / 0.9f);
            loadingBarFill.fillAmount = progressValue;
            yield return null;
        }

        // Deactivate game objects and UILoadingSceneCanvas of loading screen after loading is complete
        gameObjectsToDeactivate.SetActive(false);
        gameObject.SetActive(false);
    }


}
