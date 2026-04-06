using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CreateAssetMenu(fileName = "RemoveObjectConfig", menuName = "Tools/Remove Object Config")]
public class RemoveObjectConfig : ScriptableObject
{
    public string objectNameToRemove;

    // Draw Scenes in inspector
    public List<SceneAsset> scenesAsset = new List<SceneAsset>();
}
