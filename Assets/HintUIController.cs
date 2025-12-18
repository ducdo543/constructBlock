using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public class HintUIController : MonoBehaviour
{
    public float intervalBetweenAnimations = 1.5f;
    public float holdingTime = 0.5f;
    public RectTransform hintFingerRect;
    public RectTransform canvasRootRect;

    [SerializeField] private List<Transform> hintObjTransfs;
    private OutlineHint outlineCurrent;

    public static HintUIController Instance;
    private bool moveNextHint = false;
    private int currentHintIndex = 0;
    private Sequence hintSequence = null;
    //[SerializeField] private OutlineHint outlineHint;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        //Disable all colliders of hintObjects
        foreach (Transform hintObjTransf in hintObjTransfs)
        {
            var collider = hintObjTransf.GetComponent<WorkingChildColliders>();
            if (collider != null)
            {
                collider.SetAllColliders(hintObjTransf, false);
            }
        }

        // first hintObj is ready
        moveNextHint = true;

        StartCoroutine(StartHintLoop());
    }

    private IEnumerator StartHintLoop()
    {
        while (currentHintIndex < hintObjTransfs.Count)
        {
            //if (moveNextHint == false)
            //{
            //    yield return null;
            //}

            while (!moveNextHint)
            {
                yield return null;
            }


            // Enable collider of the current hint object
            var collider = hintObjTransfs[currentHintIndex].GetComponent<WorkingChildColliders>();
            if (collider != null)
            {
                collider.SetAllColliders(hintObjTransfs[currentHintIndex], true);
            }

            // Set hint finger position
            Vector3 screenPos = Camera.main.WorldToScreenPoint(hintObjTransfs[currentHintIndex].position);

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRootRect,
                screenPos,
                null,
                out Vector2 localPos
            );

            //Vector2 localPos = (screenPos - new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0f)) * scale;

            hintFingerRect.anchoredPosition = localPos;

            // offset for finger
            Vector2 halfSize = hintFingerRect.rect.size * 0.5f;
            hintFingerRect.anchoredPosition += new Vector2(halfSize.x, -halfSize.y);

            // Get the OutlineHint component
            outlineCurrent = hintObjTransfs[currentHintIndex].GetComponent<OutlineHint>();
            if (outlineCurrent == null)
            {
                Debug.LogError($"Missing OutlineHint on {hintObjTransfs[currentHintIndex].name}");
                break;
            }
            // animate the hintFinger
            hintSequence = DOTween.Sequence();
            hintSequence.Append(hintFingerRect.DOScale(0.8f, 0.05f).SetEase(Ease.InOutSine))
                .AppendCallback(outlineCurrent.ShowOutline)
                .AppendInterval(holdingTime)
                .Append(hintFingerRect.DOScale(1f, 0.05f).SetEase(Ease.InOutSine))
                .AppendCallback(outlineCurrent.HideOutline)
                .AppendInterval(intervalBetweenAnimations)
                .SetLoops(-1, LoopType.Restart);

            currentHintIndex++;
            moveNextHint = false;

            yield return null;
        }

        //for (int i = 0; i < hintObjTransfs.Count; i++)
        //{
        //    {
        //        // Enable collider of the current hint object
        //        var collider = hintObjTransfs[i].GetComponent<WorkingChildColliders>();
        //        if (collider != null)
        //        {
        //            collider.SetAllColliders(hintObjTransfs[i], true);
        //        }

        //        // Set hint finger position
        //        hintFingerRect.position = (Vector2)Camera.main.WorldToScreenPoint(hintObjTransfs[i].position);

        //        // Get the OutlineHint component
        //        outlineCurrent = hintObjTransfs[i].GetComponent<OutlineHint>();

        //        // animation the hintFinger
        //        Sequence hintSequence = DOTween.Sequence();
        //        hintSequence.Append(hintFingerRect.DOScale(0.8f, 0.05f).SetEase(Ease.InOutSine))
        //            .AppendCallback(outlineCurrent.ShowOutline)
        //            .AppendInterval(holdingTime)
        //            .Append(hintFingerRect.DOScale(1f, 0.05f).SetEase(Ease.InOutSine))
        //            .AppendCallback(outlineCurrent.HideOutline)
        //            .AppendInterval(intervalBetweenAnimations)
        //            .SetLoops(-1, LoopType.Restart);

        //        if (moveNextHint == true)
        //        {
        //            moveNextHint = false;
        //            // kill current hintSequence
        //            hintSequence.Kill();
        //            i += 1;
        //        }

        //        yield return null;
        //    }
        //}
    }    
    //private IEnumerator StartHintLoop()
    //{
    //    Sequence hintSequence = DOTween.Sequence();
    //    hintSequence.Append(hintTextRect.DOScale(0.8f, 0.05f).SetEase(Ease.InOutSine))
    //        .AppendCallback(outlineHint.ShowOutline)
    //        .AppendInterval(holdingTime)
    //        .Append(hintTextRect.DOScale(1f, 0.05f).SetEase(Ease.InOutSine))
    //        .AppendCallback(outlineHint.HideOutline)
    //        .AppendInterval(intervalBetweenAnimations)
    //        .SetLoops(-1, LoopType.Restart);

    //    yield return hintSequence.WaitForKill(); // Keep the coroutine alive to later use yield return, actually not needed IEnumerator right now
    //}    

    public void ShowHintInNextObject()
    {
        moveNextHint = true;
    }    
}
