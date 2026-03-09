using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class TextNumberButtonUpdate : MonoBehaviour
{
    [SerializeField] private GameObject hintUI;
    // SO reference to display number remain
    [SerializeField] private LimitedUseSO limitedUseSO;

    [SerializeField] private Text textNumberRemain;

    void Start()
    {
        // checking if hintUI can be started
        if (HintUIController.canStartHint)
        {
            
            hintUI.SetActive(true);
            limitedUseSO.Consume();
            // reset the static variable canStartHint
            HintUIController.canStartHint = false;
        }

        UpdateNumberRemainUI();

        // disable the button if no remaining uses
        if (limitedUseSO.GetNumberOfLimitedUsesRemain() <= 0)
        {
            // disable canvas group to make the button semi-transparent and non-interactable
            CanvasGroup canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0.8f;
                canvasGroup.interactable = false;
            }
        }
    }

    private void UpdateNumberRemainUI()
    {
        int numberRemain = limitedUseSO.GetNumberOfLimitedUsesRemain();
        textNumberRemain.text = numberRemain.ToString();

    }

    public void PlusNumberData()
    {
        limitedUseSO.Plus();
        UpdateNumberRemainUI();
    }    

}
