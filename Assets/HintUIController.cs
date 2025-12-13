using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class HintUIController : MonoBehaviour
{
    public float intervalBetweenAnimations = 1.5f;
    public float holdingTime = 0.5f;
    public RectTransform hintTextRect;

    [SerializeField] private OutlineHint outlineHint;

    private void Start()
    {
        StartCoroutine(StartHintLoop());
    }

    private IEnumerator StartHintLoop()
    {
        Sequence hintSequence = DOTween.Sequence();
        hintSequence.Append(hintTextRect.DOScale(0.8f, 0.05f).SetEase(Ease.InOutSine))
            .AppendCallback(outlineHint.ShowOutline)
            .AppendInterval(holdingTime)
            .Append(hintTextRect.DOScale(1f, 0.05f).SetEase(Ease.InOutSine))
            .AppendCallback(outlineHint.HideOutline)
            .AppendInterval(intervalBetweenAnimations)
            .SetLoops(-1, LoopType.Restart);

        yield return hintSequence.WaitForKill(); // Keep the coroutine alive to later use yield return, actually not needed IEnumerator right now
    }    
}
