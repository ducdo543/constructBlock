using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;
using System.Text.RegularExpressions;
using Utilities;

public class WinUIController : MonoBehaviour
{
    [Header("Confetti Binder")]
    [SerializeField] private ConfettiBinder confettiBinder;

    [Header("WinUI fade serializeField")]
    
    public GameObject confettiLeft;
    public GameObject confettiRight;
    [SerializeField] private float waitBeforeFadeIn = 1.5f;

    [SerializeField] private UIFadeGroup uiFadeGroup;

    // WinUI Elements folder
    [SerializeField] private GameObject winUIElements;

    [Header("Typewriter Effect Settings")]
    [SerializeField] private UITypeWriterEffect textSequence;
    [SerializeField] private float delayBeforeTypewriter = 0.1f;


    private void OnValidate()
    {
        // run confetti binder to bind confetti objects
        if (confettiBinder == null)
        {
            confettiBinder = GetComponent<ConfettiBinder>();
        }
        if (confettiBinder != null)
        {
            confettiBinder.winUIController = this;
            //confettiBinder.CheckOnValidate();
            // actually we don't need to use confettiBinder,
            // just leave it here for later revision
        }
    }
    void Start()
    {
        StartCoroutine(ShowWinSequence());
    }


    private IEnumerator ShowWinSequence()
    {
        // play sound effect for winning
        AudioManager.Instance.PlaySound(AudioManager.SoundType.ConfettiPop);

        TimeManager.Instance.RequestInScenePause();
        winUIElements.SetActive(false);
        confettiLeft.SetActive(true);
        confettiRight.SetActive(true);
        yield return new WaitForSecondsRealtime(waitBeforeFadeIn);

        winUIElements.SetActive(true);
        yield return StartCoroutine(uiFadeGroup.FadeIn());
        yield return new WaitForSecondsRealtime(delayBeforeTypewriter);

        if (textSequence != null)
        {
            yield return StartCoroutine(textSequence.TypeWriterEffect());
        }
    }


    // button function
    public void NextLevel()
    {
        TimeManager.Instance.ReleaseAllInScenePauses();
        //int currentSceneIndex = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
        //SceneLoader.LoadSceneCustom("Level" + (currentSceneIndex + 1).ToString("D2"));

        string currentSceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        Match match = Regex.Match(currentSceneName, @"\d+$");

        if (match.Success)
        {
            int currentLevelNumber = int.Parse(match.Value);
            int nextLevelNumber = currentLevelNumber + 1;
            string stringNextSceneID = "Level" + nextLevelNumber;
            SceneID nextSceneID = (SceneID)System.Enum.Parse(typeof(SceneID), stringNextSceneID);
            SceneLoader.LoadSceneCustom(nextSceneID);
        }
        else
        {
            Debug.LogError("Current scene name does not contain a level number.");
        }

    }
}


//#if UNITY_EDITOR

//using System.IO;
//using UnityEngine;
//using UnityEngine.SceneManagement;
//using UnityEditor;
//using UnityEditor.SceneManagement;

//class PrefabSceneBatcher : ScriptableObject
//{

//    [MenuItem("Assets/Create Prefab-Scene Batcher")] // don't need to put in class PrefabScene
//    static void CreateAssetWithSelection()
//    {
//        string folder = AssetDatabase.GetAssetPath(Selection.activeObject);
//        if (string.IsNullOrEmpty(folder))
//        {
//            folder = "Assets";
//        }
//        else if (!Directory.Exists(folder))
//        {
//            folder = Path.GetDirectoryName(folder);
//        }
//        AssetDatabase.CreateAsset(Selection.activeObject = CreateInstance<PrefabSceneBatcher>(), folder + "/Batcher.asset");
//    }

//    [CustomEditor(typeof(PrefabSceneBatcher))] // don't need to put in class PrefabSceneBatcher
//    class CustomIntpector : Editor
//    {

//        public override void OnInspectorGUI()
//        {
//            EditorGUILayout.PropertyField(serializedObject.FindProperty("m_prefab"));
//            EditorGUILayout.PropertyField(serializedObject.FindProperty("m_scenes"));
//            serializedObject.ApplyModifiedProperties();
//            if (GUILayout.Button("Batch") && EditorUtility.DisplayDialog("Batch", "Can't be undo!", "Batch", "Cancel"))
//            {
//                (target as PrefabSceneBatcher).Batch();
//            }
//        }
//    }

//    void Batch()
//    {
//        foreach (SceneAsset sceneAsset in m_scenes)
//        {
//            Scene scene = EditorSceneManager.OpenScene(AssetDatabase.GetAssetPath(sceneAsset), OpenSceneMode.Additive);
//            PrefabUtility.InstantiatePrefab(m_prefab, scene);
//            EditorSceneManager.SaveScene(scene);
//            EditorSceneManager.CloseScene(scene, true);
//        }
//    }

//    [SerializeField] GameObject m_prefab = null;
//    [SerializeField] SceneAsset[] m_scenes = new SceneAsset[0];
//}

//#endif


