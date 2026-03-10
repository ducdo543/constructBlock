using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoseUIController : MonoBehaviour
{
    public float fadeTime = 0.3f;
    public float delayBeforeRetryLevel = 3.5f;
    public CanvasGroup loseCanvasGroup;
    public RectTransform failTextRect;

    private void Start()
    {
        StartCoroutine(ShowLoseSequence());
    }
    public IEnumerator ElementsFadeIn()
    {
        TimeManager.Instance.RequestInScenePause();
        loseCanvasGroup.alpha = 0f;
        failTextRect.localScale = Vector3.zero;

        loseCanvasGroup.DOFade(1f, fadeTime).SetUpdate(true);
        failTextRect.DOScale(Vector3.one, fadeTime).SetEase(Ease.InOutSine).SetUpdate(true);
        
        yield return new WaitForSecondsRealtime(fadeTime);

        StartLoop();

    }

    private void StartLoop()
    {
        failTextRect.DOScale(0.8f, 0.6f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetUpdate(true);
    }    
    
    private IEnumerator ShowLoseSequence()
    {
        // play sound effect for losing
        AudioManager.Instance.PlaySound(AudioManager.SoundType.Lose);

        StartCoroutine(ElementsFadeIn());
        yield return new WaitForSecondsRealtime(delayBeforeRetryLevel);

        TimeManager.Instance.ReleaseInScenePause();
        UIManager.Instance.RetryLevel();
    }
    
}
