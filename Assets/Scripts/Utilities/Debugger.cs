using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Utilities
{
    public static class Debugger
    {
        public static void LogAllLoadedScenes()
        {
            int count = SceneManager.sceneCount;
            Debug.Log("---- LOADED SCENES ----");

            for (int i = 0; i < count; i++)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                Debug.Log($"{i}: {scene.name} (isLoaded: {scene.isLoaded})");
            }
            Debug.Log("------------------------");
        }
    }
}
