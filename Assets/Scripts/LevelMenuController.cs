using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class LevelMenuController : MonoBehaviour
{
    public int currentLevel = 1;
    public int previousLevel = 0;
    private bool shouldDelay = false;
    [SerializeField] private List<Button> levelButtons;
    private Color greyColor = new Color32(101, 101, 101, 255);

    private void OnValidate()
    {
        //// clear levelButtons array
        //levelButtons = new List<Button>();
        //// Getting buttons from children
        //for (int i = 0; i < transform.childCount; i++)
        //{
        //    Transform levelGrid = transform.GetChild(i);
        //    // Getting buttons from children
        //    Button[] levelButtonsInEachGrid = levelGrid.GetComponentsInChildren<Button>();
        //    levelButtons.AddRange(levelButtonsInEachGrid);
        //}
    }
    private void Awake()
    {
        // clear levelButtons array
        levelButtons = new List<Button>();
        // Getting buttons from children
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform levelGrid = transform.GetChild(i);
            // Getting buttons from children
            Button[] levelButtonsInEachGrid = levelGrid.GetComponentsInChildren<Button>();
            levelButtons.AddRange(levelButtonsInEachGrid);
        }

        // setting flashing, setting interactable or non-interactable for buttons
        shouldDelay = (currentLevel != previousLevel);

        for (int i = 0; i < levelButtons.Count; i++)
        {
            Button btn = levelButtons[i];
            NumberOfLevel btnNumberInstance = btn.GetComponent<NumberOfLevel>();
            int btnNumber = btnNumberInstance.numberLevel;
            Animator anim = btn.GetComponent<Animator>();
            anim.enabled = false;

            if (btnNumber < currentLevel)
            {
                btn.interactable = true;
                btn.transition = Selectable.Transition.ColorTint;
            }
            else if (btnNumber == currentLevel)
            {
                btn.interactable = true;
                btn.image.color = greyColor;

                if (shouldDelay)
                {
                    StartCoroutine(StartFlashingAfterDelay(anim, 1f));
                }
                else
                {
                    anim.enabled = true;
                }
            }
            else
            {
                btn.interactable = false;
                btn.transition = Selectable.Transition.ColorTint;
            }
        } 
    }

    private IEnumerator StartFlashingAfterDelay(Animator anim, float delay)
    {
        yield return new WaitForSeconds(delay);
        anim.enabled = true;
    }
}
