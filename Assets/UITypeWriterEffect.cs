using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UITypeWriterEffect : MonoBehaviour
{
    public TMP_Text tmp;
    public string fullText;
    public float delay = 0.1f;
    public IEnumerator TypeWriterEffect()
    {
        tmp.text = fullText;
        tmp.maxVisibleCharacters = 0;
        for (int i = 0; i <= fullText.Length; i++)
        {
            tmp.maxVisibleCharacters = i;
            yield return new WaitForSeconds(delay);
        }
    }    
}
