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
        gameObject.SetActive(true);

        // regist cross-scene pause 
        TimeManager.Instance.RequestCrossScenePause();

        incisorCanvasGroup.alpha = 0f;
        panelRect.anchoredPosition = new Vector2(0, -1000);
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
        panelRect.DOAnchorPos(new Vector2(0, -1000), fadeTime).SetEase(Ease.InOutQuint).SetUpdate(true);
        incisorCanvasGroup.DOFade(0f, fadeTime).SetUpdate(true)
            .OnComplete(() =>
            {
                gameObject.SetActive(false);
                TimeManager.Instance.ReleaseCrossScenePause();
            });

        // set all buttons non-interactable in panel
        panelCanvasGroup.interactable = false;
    }
}
