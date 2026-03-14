using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

//public static class SceneLoader
//{
//    private static Scene currentScene;

//    public static void LoadSceneCustom(string newSceneName)
//    {
//        // get currentScene if it's not set
//        if (!currentScene.IsValid())
//        {
//            currentScene = SceneManager.GetActiveScene();
//        }

//        // load new scene additively
//        SceneManager.LoadSceneAsync(newSceneName, LoadSceneMode.Additive)
//            .completed += (op) =>
//            {
//                Scene newScene = SceneManager.GetSceneByName(newSceneName);
//                // set new scene as active scene
//                SceneManager.SetActiveScene(newScene);

//                // unload previous scene if it's not PersistentScene
//                if (currentScene.name != "PersistentScene")
//                {
//                    SceneManager.UnloadSceneAsync(currentScene)
//                        .completed += (unloadOp) =>
//                        {
//                            Debugger.LogAllLoadedScenes();
//                        };
//                }

//                // update current scene
//                currentScene = newScene;
//            };

//    }
//}

namespace Utilities
{
    public static class SceneLoader
    {
        private static Scene currentScene;

        public static void LoadSceneCustom(string newSceneName)
        {
            // get currentScene if it's not assigned
            if (!currentScene.IsValid())
            {
                currentScene = SceneManager.GetActiveScene();
            }

            // if current scene is PersistentScene, just load new scene additively and set it as active scene
            if (currentScene.name == "PersistentScene")
            {
                SceneManager.LoadSceneAsync(newSceneName, LoadSceneMode.Additive)
                    .completed += (op) =>
                    {
                        Scene newScene = SceneManager.GetSceneByName(newSceneName);
                        // set new scene as active scene
                        SceneManager.SetActiveScene(newScene);
                        Debugger.LogAllLoadedScenes();
                        // update current scene
                        currentScene = newScene;
                    };
                return;
            }

            // set active scene to PersistentScene temporarily to avoid issues when unloading current scene
            SceneManager.SetActiveScene(SceneManager.GetSceneByName("PersistentScene"));

            // unload current scene if it's not PersistentScene
            if (currentScene.name != "PersistentScene")
            {
                SceneManager.UnloadSceneAsync(currentScene)
                    .completed += (unloadOp) =>
                    {
                        // load new scene additively
                        SceneManager.LoadSceneAsync(newSceneName, LoadSceneMode.Additive)
                            .completed += (op) =>
                            {
                                Scene newScene = SceneManager.GetSceneByName(newSceneName);
                                // set new scene as active scene
                                SceneManager.SetActiveScene(newScene);
                                Debugger.LogAllLoadedScenes();
                                // update current scene
                                currentScene = newScene;
                            };
                    };
            }
        }

        public static AsyncOperation LoadFirstSceneCustom(string newSceneName)
        {
            // we are currently in PersistentScene, just load first scene additively and set it as active scene

            // load first scene additively
            var loadOp = SceneManager.LoadSceneAsync(newSceneName, LoadSceneMode.Additive);
            loadOp.completed += (op) =>
            {
                Scene newScene = SceneManager.GetSceneByName(newSceneName);
                // set new scene as active scene
                SceneManager.SetActiveScene(newScene);
                Debugger.LogAllLoadedScenes();
                // update current scene
                currentScene = newScene;
            };
            return loadOp;
        }
    }

    //    public static class SceneLoader
    //{
    //    private static Scene currentScene;

    //    public static void LoadSceneCustom(MonoBehaviour runner, string newSceneName)
    //    {
    //        if (!currentScene.IsValid())
    //        {
    //            currentScene = SceneManager.GetActiveScene();
    //        }

    //        runner.StartCoroutine(LoadSceneCoroutine(newSceneName));
    //    }

    //    private static IEnumerator LoadSceneCoroutine(string newSceneName)
    //    {
    //        var loadOp = SceneManager.LoadSceneAsync(newSceneName, LoadSceneMode.Additive);
    //        loadOp.allowSceneActivation = false;

    //        while (loadOp.progress < 0.9f)
    //        {
    //            yield return null;
    //        }

    //        Scene newScene = SceneManager.GetSceneByName(newSceneName);

    //        //SceneManager.SetActiveScene(newScene);

    //        if (currentScene.name != "PersistentScene")
    //        {
    //            yield return SceneManager.UnloadSceneAsync(currentScene);
    //        }


    //        loadOp.allowSceneActivation = true;
    //        while (!loadOp.isDone)
    //        {
    //            yield return null;
    //        }
    //        SceneManager.SetActiveScene(newScene);
    //        currentScene = newScene;

    //        Debugger.LogAllLoadedScenes();


    //    }
    //}

    //public static class SceneLoader
    //{
    //    private static string currentSceneName = "";

    //    public static void LoadSceneCustom(string newSceneName)
    //    {
    //        // get name of current active scene
    //        if (string.IsNullOrEmpty(currentSceneName))
    //        {
    //            currentSceneName = SceneManager.GetActiveScene().name;
    //            Debug.Log(currentSceneName);
    //        }

    //        // if current scene name is same as new scene name, unload current scene first
    //        if (currentSceneName == newSceneName)
    //        {
    //            SceneManager.UnloadSceneAsync(currentSceneName);
    //        }

    //        // load new scene additively
    //        SceneManager.LoadSceneAsync(newSceneName, LoadSceneMode.Additive)
    //            .completed += (op) =>
    //            {
    //                // set new scene as active scene
    //                SceneManager.SetActiveScene(SceneManager.GetSceneByName(newSceneName));

    //                // unload previous scene if it's different from new scene and not PersistentScene
    //                if (currentSceneName != newSceneName && currentSceneName != "PersistentScene")
    //                {
    //                    SceneManager.UnloadSceneAsync(currentSceneName)
    //                        .completed += (unloadOp) =>
    //                        {
    //                            Debugger.LogAllLoadedScenes();
    //                        };
    //                }

    //                // update current scene name
    //                currentSceneName = newSceneName;
    //            };

    //    }
    //}
    //public static class SceneLoader
    //{
    //    private static string currentSceneName = "";
    //    public static void LoadSceneCustom(string newSceneName)
    //    {
    //        // get name of current active scene
    //        if (string.IsNullOrEmpty(currentSceneName))
    //        {
    //            currentSceneName = SceneManager.GetActiveScene().name;
    //            Debug.Log(currentSceneName);
    //        }

    //        // if current scene name is same as new scene name, unload current scene first
    //        if (currentSceneName != "PersistentScene")
    //        {
    //            SceneManager.SetActiveScene(SceneManager.GetSceneByName("PersistentScene"));
    //            SceneManager.UnloadSceneAsync(currentSceneName);
    //        }

    //        // load new scene additively
    //        SceneManager.LoadSceneAsync(newSceneName, LoadSceneMode.Additive)
    //            .completed += (op) =>
    //            {
    //                // set new scene as active scene
    //                SceneManager.SetActiveScene(SceneManager.GetSceneByName(newSceneName));
    //                Debugger.LogAllLoadedScenes();

    //                // update current scene name
    //                currentSceneName = newSceneName;
    //            };
    //    }
    //}
}