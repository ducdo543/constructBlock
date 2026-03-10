using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UITypeWriterEffect : MonoBehaviour
{
    public TMP_Text tmp;
    public List<string> winMesseges;
    private string fullText;
    public float popDuration = 0.1f;

    [SerializeField]
    private AnimationCurve scaleCurve =
        new AnimationCurve(
            new Keyframe(0f, 0.5f),
            new Keyframe(0.7f, 1.1f),
            new Keyframe(1f, 1.0f)
        );
    public IEnumerator TypeWriterEffect()
    {
        // play sound effect for typewriter
        AudioManager.Instance.PlaySound(AudioManager.SoundType.Typing);

        fullText = winMesseges[Random.Range(0, winMesseges.Count)];
        tmp.text = fullText;
        tmp.maxVisibleCharacters = 0;
        for (int i = 0; i < fullText.Length; i++)
        {
            tmp.maxVisibleCharacters = i + 1;
            tmp.ForceMeshUpdate();

            StartCoroutine(PopScale(i));

            yield return new WaitForSecondsRealtime(popDuration);
        }
    }

    IEnumerator PopScale(int charIndex)
    {
        TMP_TextInfo textInfo = tmp.textInfo;
        var charInfo = textInfo.characterInfo[charIndex];
        if (!charInfo.isVisible) yield break;

        int matIndex = charInfo.materialReferenceIndex;
        int vertIndex = charInfo.vertexIndex;

        Vector3[] vertices = textInfo.meshInfo[matIndex].vertices;

        Vector3[] sourceVertices = textInfo.meshInfo[matIndex].vertices;
        Vector3[] initialVertices = new Vector3[4];
        for (int j = 0; j < 4; j++)
            initialVertices[j] = sourceVertices[vertIndex + j];

        Vector3 charMid = (initialVertices[0] + initialVertices[2]) / 2f;

        float elapsed = 0f;
        while (elapsed < popDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / popDuration);

            float scale = scaleCurve.Evaluate(t);

            for (int j = 0; j < 4; j++)
            {
                vertices[vertIndex + j] = charMid + (initialVertices[j] - charMid) * scale;
            }

            tmp.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
            yield return null;
        }
    }
}

//int currentLevel = PlayerPrefs.GetInt("CurrentLevel", 0);
//int previousLevel = PlayerPrefs.GetInt("PreviousLevel", -1);

//bool shouldDelay = (currentLevel != previousLevel);

//for(int i =0; i < fullText.Length; i++)
//{
//    Button btn = buttons[i];
//    Animator anim = btn.GetComponent<Animator>();
//    anim.enabled = false;

//    if(i < currentLevel)
//    {
//        btn.interactable = true;
//        anim.enabled = false;
//        btn.image.color = Color.yellow;
//    }
//    else if(i == currentLevel)
//    {
//        btn.interactable = true;
//        btn.image.color = Color.gray;

//        if(shouldDelay)
//        {
//            StartCoroutine(StartFlashingAfterDelay(anim, 1f));
//        }
//        else
//        {
//            anim.enabled = true;
//        }
//    }
//    else
//    {
//        btn.interactable = false;
//        btn.image.color = Color.grey;
//    }

//}

//PlayerPrefs.SetInt("PreviousLevel", currentLevel);
//PlayerPrefs.Save();

//IEnumerator StartFlashingAfterDelay(Animator anim, float delay)
//{
//    yield return new WaitForSeconds(delay);
//    anim.enabled = true;
//}













// scale prototype

//float startScale = 0.5f;
//float peakScale = 1.4f;
//float endScale = 1.0f;
//float duration = popDuration;

//float totalChange = (peakScale - startScale) + (peakScale - endScale);
//float t = Mathf.Clamp01(elapsedTime / duration);
//float distance = t * totalChange;

//float scale;
//if (distance <= (peakScale - startScale))
//{
//    // Pha đi lên
//    scale = startScale + distance;
//}
//else
//{
//    // Pha đi xuống
//    scale = peakScale - (distance - (peakScale - startScale));
//}

