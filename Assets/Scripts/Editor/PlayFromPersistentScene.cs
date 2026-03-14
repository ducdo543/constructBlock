using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using Utilities;

//[InitializeOnLoad]
public static class PlayFromPersistentScene
{
    private static string lastSceneName;

    static PlayFromPersistentScene()
    {
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingEditMode)
        {
            lastSceneName = SceneManager.GetActiveScene().name;
            Debug.Log("Last scene before play mode: " + lastSceneName);
        }

        if (state == PlayModeStateChange.EnteredPlayMode)
        {
            if (SceneManager.GetActiveScene().name == "PersistentScene")
            {
                return;
            }

            // Load the PersistentScene
            SceneManager.LoadScene("PersistentScene", LoadSceneMode.Additive);

            //// if we have a last scene path, load it additively
            //if (!string.IsNullOrEmpty(lastSceneName))
            //{
            //    SceneManager.LoadScene(lastSceneName, LoadSceneMode.Additive);
            //}

            //SceneManager.sceneLoaded += OnSceneLoaded;
        }
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "PersistentScene")
        {
            Debugger.LogAllLoadedScenes();
            //SceneManager.sceneLoaded -= OnSceneLoaded;

            //Debug.Log("PersistentScene loaded, now unloading...");

            //// Unload PersistentScene (objects in DontDestroyOnLoad still alive)
            //Scene persistent = SceneManager.GetSceneByName("PersistentScene");
            //if (persistent.IsValid())
            //    SceneManager.UnloadSceneAsync(persistent);
        }
    }
}

