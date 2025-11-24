using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class NumberOfLevel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI tmpro;

    public int numberLevel { get; private set; } = 0;

    // we use ChangeNumberOfLevel to change numberLevel in editor
    // but in runtime, it's another instance, numberLevel is still 0
    public void ChangeNumberOfLevel(int level)
    {
        numberLevel = level;
        tmpro.text = numberLevel.ToString();
    }

    private void Awake()
    {
        // assign numberLevel from tmpro text
        if (tmpro != null)
        {
            if (int.TryParse(tmpro.text, out int level))
            {
                numberLevel = level;
            }
        }
    }
}
