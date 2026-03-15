using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using UnityEngine;
using Utilities;

public class InGameUIController : MonoBehaviour
{
    [SerializeField] private GameObject HintButton;
    private TextNumberButtonUpdate textNumberButtonUpdate;

    private void Start()
    {
        textNumberButtonUpdate = HintButton.GetComponent<TextNumberButtonUpdate>();
    }

    //button function
    public void ToLevelSelectionMenu()
    {
        //UnityEngine.SceneManagement.SceneManager.LoadScene("LevelSelectionMenu");
        SceneLoader.LoadSceneCustom(SceneID.LevelSelectionMenu);
    }

    public void ShowRewardedAd()
    {
        AdmobAdsScript.Instance.ShowRewardedAd(textNumberButtonUpdate.PlusNumberData);
    }    
}
