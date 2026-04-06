using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class IncisorUIController : MonoBehaviour
{
    public float fadeTime = 1f;
    public CanvasGroup incisorCanvasGroup;
    public RectTransform panelRect;
    public CanvasGroup panelCanvasGroup;

    public void ElementsFadeIn()
    {
        // play sound effect
        AudioManager.Instance.PlaySound(AudioManager.SoundType.NormalTap);


        SetActiveAllChildren();

        // regist cross-scene pause 
        TimeManager.Instance.RequestCrossScenePause();

        incisorCanvasGroup.alpha = 0f;
        panelRect.anchoredPosition = new Vector2(0, -1000); // -1000 is pixel value in Canvas; not in world space
        panelCanvasGroup.interactable = false;

        panelRect.DOAnchorPos(Vector2.zero, fadeTime).SetEase(Ease.OutElastic).SetUpdate(true)
            .OnComplete(() =>
            {
                panelCanvasGroup.interactable = true;
            });
        incisorCanvasGroup.DOFade(1f, fadeTime).SetUpdate(true);
    }    

    public void ElementsFadeOut()
    {
        // play sound effect
        AudioManager.Instance.PlaySound(AudioManager.SoundType.Close);

        panelRect.DOAnchorPos(new Vector2(0, -1000), fadeTime).SetEase(Ease.InOutQuint).SetUpdate(true); // -1000 is pixel value in Canvas; not in world space
        incisorCanvasGroup.DOFade(0f, fadeTime).SetUpdate(true)
            .OnComplete(() =>
            {
                DeActivateAllChildren();
                TimeManager.Instance.ReleaseCrossScenePause();
            });

        // set all buttons non-interactable in panel
        panelCanvasGroup.interactable = false;
    }

    private void SetActiveAllChildren()
    {
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(true);
        }
    }

    private void DeActivateAllChildren()
    {
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(false);
        }
    }    
}
