using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class RemoveObjectTool
{
    [MenuItem("Tools/Remove Objects From Selected Scenes")]
    public static void RemoveObjects()
    {
        RemoveObjectConfig config = Selection.activeObject as RemoveObjectConfig;
        if (config == null)
        {
            Debug.LogError("Please select a RemoveObjectConfig asset.");
            return;
        }

        if (config.scenesAsset == null || config.scenesAsset.Count == 0)
        {
            Debug.LogError("Haven't chosen any scenes in the config.");
            return;
        }

        string targetName = config.objectNameToRemove;
        if (string.IsNullOrEmpty(targetName))
        {
            Debug.LogWarning("Object name to remove is empty.");
            return;
        }

        int removedTotal = 0;

        foreach (SceneAsset sceneAsset in config.scenesAsset)
        {
            if (sceneAsset == null) continue;

            string scenePath = AssetDatabase.GetAssetPath(sceneAsset);
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);


            GameObject[] allObjects = scene.GetRootGameObjects();
            int removedInScene = 0;


            foreach (var obj in allObjects)
            {
                RemoveMatchingChildren(obj, targetName, ref removedInScene);
            }

            if (removedInScene > 0)
            {
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }

            removedTotal += removedInScene;
            Debug.Log($"Scene {scene.name}: Removed {removedInScene} objects.");
        }

        Debug.Log($"Total removed objects: {removedTotal}");
    }

    private static void RemoveMatchingChildren(GameObject obj, string targetName, ref int count)
    {
        if (obj.name == targetName)
        {
            Object.DestroyImmediate(obj);
            count++;
            return;
        }

        foreach (Transform child in obj.transform)
        {
            RemoveMatchingChildren(child.gameObject, targetName, ref count);
        }
    }
}
