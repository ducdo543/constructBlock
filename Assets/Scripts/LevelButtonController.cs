using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Utilities;
public class LevelButtonController : MonoBehaviour
{
    [SerializeField] private NumberOfLevel numberOfLevel;

    public void SwitchLevel()
    {
        string stringSceneID = "Level" + numberOfLevel.numberLevel.ToString();
        SceneID sceneID = (SceneID)System.Enum.Parse(typeof(SceneID), stringSceneID);
        SceneLoader.LoadSceneCustom(sceneID);

        // play sound effect
        AudioManager.Instance.PlaySound(AudioManager.SoundType.NormalTap);
    }
}
