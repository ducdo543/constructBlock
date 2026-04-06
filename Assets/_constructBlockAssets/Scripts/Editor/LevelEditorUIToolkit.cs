using UnityEngine;
using UnityEditor;
using UnityEngine.UIElements;
using UnityEditor.UIElements;

public class LevelEditorUIToolkit : EditorWindow
{
    [MenuItem("Tools/Level Editor UI Toolkit")]
    public static void ShowWindow()
    {
        LevelEditorUIToolkit wnd = GetWindow<LevelEditorUIToolkit>();
        wnd.titleContent = new GUIContent("Level Editor");
    }

    int rows = 13;
    int columns = 13;
    int startLevel = 1; // create 3 button level means startLevel=1, endLevel=3

    bool[,] selectedCells;

    ObjectField levelMenuCanvasField; // to contain the generated level grid
    VisualElement gridContainer;
    ObjectField prefabButtonField;
    ObjectField prefabImageField;
    Button applyButton;

    public void CreateGUI()
    {
        selectedCells = new bool[rows, columns];

        // Root container
        VisualElement root = rootVisualElement;
        root.style.paddingLeft = 10;
        root.style.paddingTop = 10;


        // Row & Column & StartNumberOfLevel fields
        IntegerField rowField = new IntegerField("Rows");
        rowField.value = rows;
        int halfWidth = (int)(position.width / 2);
        rowField.style.width = halfWidth;
        rowField.tooltip = "Allowed range: 1–30";
        rowField.RegisterValueChangedCallback(evt =>
        {
            int newValue = Mathf.Clamp(evt.newValue, 1, 30);

            if (newValue != evt.newValue)
            {
                rowField.SetValueWithoutNotify(newValue);
            }
            rows = newValue;
            RebuildGrid();
        });
        root.Add(rowField);

        root.RegisterCallback<GeometryChangedEvent>(evt =>
        {
            int halfWidth = (int)(position.width / 2);
            rowField.style.width = halfWidth;
        });

        IntegerField colField = new IntegerField("Columns");
        colField.value = columns;
        colField.RegisterValueChangedCallback(evt => {
            int newValue = Mathf.Clamp(evt.newValue, 1, 30);

            if (newValue != evt.newValue)
            {
                colField.SetValueWithoutNotify(newValue);
            }
            columns = newValue;
            RebuildGrid();
        });
        root.Add(colField);

        IntegerField startLevelField = new IntegerField("Start Number Of Level");
        startLevelField.value = startLevel;
        startLevelField.RegisterValueChangedCallback(evt =>
        {
            startLevel = evt.newValue;
        });
        root.Add(startLevelField);

        // LevelMenuCanvas selector
        levelMenuCanvasField = new ObjectField("GameobjectLevelMenuCanvas");
        levelMenuCanvasField.objectType = typeof(GameObject);
        root.Add(levelMenuCanvasField);
            // looking for a GameObject LevelMenuCanvas
        GameObject levelMenuCanvasGO = GameObject.Find("LevelMenuContent");
        if (levelMenuCanvasGO != null)
        {
            levelMenuCanvasField.SetValueWithoutNotify(levelMenuCanvasGO);
        }
        else
        {
            Debug.LogWarning("Couldn't find GameObject LevelMenuContent in the scene.");
        }



        // Prefab selectors
        prefabButtonField = new ObjectField("Button Prefab");
        prefabButtonField.objectType = typeof(GameObject);
        root.Add(prefabButtonField);
            // looking for a prefab ButtonLevel in Project
        string[] guids = AssetDatabase.FindAssets("LevelButton t:Prefab");
        if (guids.Length > 0)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[0]);
            GameObject buttonPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            prefabButtonField.SetValueWithoutNotify(buttonPrefab);
        }
        else
        {
            Debug.LogWarning("Couldn't find prefab ButtonLevel in the project.");
        }


        prefabImageField = new ObjectField("Image Prefab");
        prefabImageField.objectType = typeof(GameObject);
        root.Add(prefabImageField);

        // Grid container
        gridContainer = new VisualElement();
        gridContainer.style.flexDirection = FlexDirection.Column;
        gridContainer.style.marginTop = 10;
        root.Add(gridContainer);

        RebuildGrid();

        // Apply button
        applyButton = new Button(ApplyPrefabs) { text = "Apply" };
        applyButton.style.marginTop = 10;
        root.Add(applyButton);
    }

    void RebuildGrid()
    {
        gridContainer.Clear();
        selectedCells = new bool[rows, columns];

        for (int i = 0; i < rows; i++)
        {
            VisualElement rowContainer = new VisualElement();
            rowContainer.style.flexDirection = FlexDirection.Row;
            for (int j = 0; j < columns; j++)
            {
                Button cellBtn = new Button();
                cellBtn.style.width = 30;
                cellBtn.style.height = 30;
                cellBtn.style.marginRight = 2;
                cellBtn.style.marginBottom = 2;
                cellBtn.style.backgroundColor = new Color(1, 1, 1, 1); 
                int r = i, c = j;
                cellBtn.clicked += () =>
                {
                    selectedCells[r, c] = !selectedCells[r, c];
                    cellBtn.style.backgroundColor = selectedCells[r, c] ? Color.green : Color.white;
                };
                rowContainer.Add(cellBtn);
            }
            gridContainer.Add(rowContainer);
        }
    }

    void ApplyPrefabs()
    {
        GameObject parent = new GameObject("LevelGrid", typeof(RectTransform));
        RectTransform parentRT = parent.GetComponent<RectTransform>();
        parentRT.anchorMin = Vector2.zero;   // (0,0) bottom-left
        parentRT.anchorMax = Vector2.one;    // (1,1) top-right
        parentRT.pivot = new Vector2(0.5f, 0.5f);
        // when putting LevelGrid under HorizontalLayoutGroup, set sizeDelta as canvas size
        Canvas canvas = FindObjectOfType<Canvas>();
        RectTransform canvasRT = canvas.GetComponent<RectTransform>();
        parentRT.sizeDelta = new Vector2(canvasRT.rect.width, canvasRT.rect.height);



        // temp number of start level
        int tempStartLevel = startLevel;

        // creating gameobject prefab from prefabField
        GameObject selectedPrefab = prefabButtonField.value as GameObject ?? prefabImageField.value as GameObject;
        if (selectedPrefab == null)
        {
            Debug.LogWarning("haven't chosen prefab!");
            return;
        }

        // get size of prefab
        GameObject prefabInstance = GameObject.Instantiate(selectedPrefab);
        RectTransform rect = prefabInstance.GetComponent<RectTransform>();
        Vector2 size = Vector2.zero;
        if (rect != null)
        {
            size = rect.rect.size;
            Debug.Log("Prefab size: " + size);
        }
        GameObject.DestroyImmediate(prefabInstance);


        // offset positions (center button is the center of LevelGrid)
        Vector2 offset = new Vector2((columns - 1) / 2.0f, (rows - 1) / 2.0f);

        // create instances based on selected cells
        for (int i = rows - 1; i>= 0; i--)
        {
            for (int j = 0; j < columns; j++)
            {
                if (selectedCells[i, j])
                {
                    GameObject obj = (GameObject)PrefabUtility.InstantiatePrefab(selectedPrefab, parentRT);

                    RectTransform objRT = obj.GetComponent<RectTransform>();
                    if (objRT != null)
                    {
                        objRT.anchoredPosition = new Vector2((j - offset.x) * size.x, -(i - offset.y) * size.y);
                    }

                    // change number of level of button
                    NumberOfLevel numberOfLevel = obj.GetComponent<NumberOfLevel>();
                    if (numberOfLevel != null)
                    {
                        numberOfLevel.ChangeNumberOfLevel(tempStartLevel);
                    }
                    tempStartLevel++;

                }
            }
        }

        if (levelMenuCanvasField?.value != null)
        {
            GameObject levelMenuCanvas = levelMenuCanvasField.value as GameObject;
            RectTransform levelMenuCanvasRT = levelMenuCanvas.GetComponent<RectTransform>();
            parentRT.SetParent(levelMenuCanvasRT, false);
        }
    }
}
