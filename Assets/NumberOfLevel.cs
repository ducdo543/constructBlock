using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class NumberOfLevel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI tmpro;

    [SerializeField] public int numberLevel = 0;

    // we use ChangeNumberOfLevel to change numberLevel in editor
    // using serializeField for numberLevel to retain value.
    // if we mistakenly change the numberLevel, use OnValidate() below to receive number again from tmpro
    public void ChangeNumberOfLevel(int level)
    {
        numberLevel = level;
        tmpro.text = numberLevel.ToString();
    }

    private void OnValidate()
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
