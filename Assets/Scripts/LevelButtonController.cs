using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Utilities;
public class LevelButtonController : MonoBehaviour
{
    [SerializeField] private NumberOfLevel numberOfLevel;

    public void SwitchLevel()
    {
        string sceneName = "Level" + numberOfLevel.numberLevel.ToString();
        SceneLoader.LoadSceneCustom(sceneName);

        // play sound effect
        AudioManager.Instance.PlaySound(AudioManager.SoundType.NormalTap);
    }
}
