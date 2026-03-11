using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScrollViewArrowControl : MonoBehaviour
{
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private Button leftArrowButton;
    [SerializeField] private Button rightArrowButton;
    [SerializeField] private float duration = 0.25f;

    [SerializeField] private Transform contentTransform;

    private int totalPages;
    private int currentPage = 1;

    Coroutine scrollRoutine;

    private void Awake()
    {
        totalPages = contentTransform.childCount;

        UpdateArrowInteraction();
    }
    public void NextPage()
    {
        currentPage = Mathf.Min(currentPage + 1, totalPages);
        ScrollToPage(currentPage);

        UpdateArrowInteraction();

        // play sound effect for tapping arrow button
        AudioManager.Instance.PlaySound(AudioManager.SoundType.Close);
    }

    public void PrevPage()
    {
        currentPage = Mathf.Max(currentPage - 1, 1);
        ScrollToPage(currentPage);

        UpdateArrowInteraction();

        // play sound effect for tapping arrow button
        AudioManager.Instance.PlaySound(AudioManager.SoundType.Close);
    }

    private void ScrollToPage(int page)
    {
        float target = (totalPages <= 1) ? 0f : (float)(page - 1) / (totalPages - 1);
        ScrollTo(target);
    }    

    private void ScrollTo(float target)
    {
        if (scrollRoutine != null)
        {
            StopCoroutine(scrollRoutine);
        }

        scrollRoutine = StartCoroutine(AnimateScroll(target));
    }    

    IEnumerator AnimateScroll(float target)
    {
        float start = scrollRect.horizontalNormalizedPosition;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / duration;
            scrollRect.horizontalNormalizedPosition = Mathf.Lerp(start, target, t);
            yield return null;
        }

        scrollRect.horizontalNormalizedPosition = target;
    }    

    // set interactble and non-interactable for left and right arrow
    private void TurnOffInteractionArrowLeft()
    {
        leftArrowButton.interactable = false;
    }    

    private void TurnOffInteractionArrowRight()
    {
        rightArrowButton.interactable = false;
    }    

    private void TurnOnInteractionArrowLeft()
    {
        leftArrowButton.interactable = true;
    }

    private void TurnOnInteractionArrowRight()
    {
        rightArrowButton.interactable = true;
    }
    // check and update arrow interactable state
    private void UpdateArrowInteraction()
    {
        if (currentPage == 1)
        {
            TurnOffInteractionArrowLeft();
        }
        else
        {
            TurnOnInteractionArrowLeft();
        }
        if (currentPage == totalPages)
        {
            TurnOffInteractionArrowRight();
        }
        else
        {
            TurnOnInteractionArrowRight();
        }
    }
}
