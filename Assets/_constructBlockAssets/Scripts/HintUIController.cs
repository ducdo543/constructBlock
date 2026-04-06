using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HintUIController : MonoBehaviour
{
    public float intervalBetweenAnimations = 1.5f;
    public float holdingTime = 0.5f;
    public RectTransform hintFingerRect;
    public RectTransform canvasRootRect;

    [SerializeField] private List<Transform> hintObjTransfs;
    private OutlineHint outlineCurrent;

    public static bool canStartHint = false;
    public static HintUIController Instance;
    private bool moveNextHint = false;
    private int currentHintIndex = 0;
    private Sequence hintSequence = null;
    //[SerializeField] private OutlineHint outlineHint;

    // offset multiplier for hint finger position, can be adjusted in inspector
    [SerializeField] private Vector2 offSetMultiplier = new Vector2(0.5f, 0.5f);

    private void Awake()
    {

        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        //// hintSequence initialization
        //hintSequence = DOTween.Sequence();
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
        while (currentHintIndex <= hintObjTransfs.Count)
        {
            //if (moveNextHint == false)
            //{
            //    yield return null;
            //}

            while (!moveNextHint)
            {
                yield return null;
            }

            // hide previous outline
            if (outlineCurrent != null)
            {
                outlineCurrent.HideOutline();
            }

            // cleanup after all hints are done
            if (currentHintIndex == hintObjTransfs.Count)
            {
                if (hintSequence != null)
                {
                    hintSequence.Kill();
                    hintSequence = null;
                }
                gameObject.SetActive(false);
                break;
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
            Vector2 offSet = hintFingerRect.rect.size * offSetMultiplier;
            hintFingerRect.anchoredPosition += new Vector2(offSet.x, -offSet.y);

            // Get the new OutlineHint component
            outlineCurrent = hintObjTransfs[currentHintIndex].GetComponent<OutlineHint>();
            if (outlineCurrent == null)
            {
                Debug.LogError($"Missing OutlineHint on {hintObjTransfs[currentHintIndex].name}");
                break;
            }
            // animate the hintFinger
            if (hintSequence == null)
            {
                hintSequence = DOTween.Sequence();
                hintSequence.Append(hintFingerRect.DOScale(0.8f, 0.05f).SetEase(Ease.InOutSine))
                    .AppendCallback(() =>
                        outlineCurrent.ShowOutline())
                    .AppendInterval(holdingTime)
                    .Append(hintFingerRect.DOScale(1f, 0.05f).SetEase(Ease.InOutSine))
                    .AppendCallback(() =>
                        outlineCurrent.HideOutline())
                    .AppendInterval(intervalBetweenAnimations)
                    .SetLoops(-1, LoopType.Restart);
            }

            currentHintIndex++;
            moveNextHint = false;

            yield return null;
        }
    }

    public void ShowHintInNextObject()
    {
        moveNextHint = true;
    }

    // Retry the current level with hint
    public void RetryLevelWithHint()
    {
        canStartHint = true;
        TimeManager.Instance.RequestInScenePause();
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneFader.Instance.FadeToScene(currentSceneName);
    }
}
