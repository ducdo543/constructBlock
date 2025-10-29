using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UITypeWriterEffect : MonoBehaviour
{
    public TMP_Text tmp;
    public string fullText;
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

