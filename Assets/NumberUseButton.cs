using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NumberUseButton : MonoBehaviour
{
    // SO reference to display number remain
    [SerializeField] private LimitedUseSO limitedUseSO;

    [SerializeField] private Text textNumberRemain;

    void Start()
    {
        UpdateNumberRemainUI();
    }

    public void UpdateNumberRemainUI()
    {
        int numberRemain = limitedUseSO.GetNumberOfLimitedUsesRemain();
        textNumberRemain.text = numberRemain.ToString();
    }

}
