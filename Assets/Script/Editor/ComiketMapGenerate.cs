using System;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UIElements;
using UnityEditor.UIElements;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;
public class ComiketMapGenerate : EditorWindow
{
    [MenuItem("ComiketMap/新マップ作成")]
    private static void ShowWindow()
    {
        var window = GetWindow<ComiketMapGenerate>();
        window.titleContent = new GUIContent("ComiketMapGenerate");
        window.Show();
    }
    
    [Header("UI設定")]
    [SerializeField] private VisualTreeAsset _rootVisualTreeAsset;
    [SerializeField] private StyleSheet _rootStyleSheet;
    
    [Header("ホールSceneを生成するパス")]
    [SerializeField] private ComiketMapSettings _mapSettings;
    private void CreateGUI()
    {
        _rootVisualTreeAsset.CloneTree(rootVisualElement);
        rootVisualElement.styleSheets.Add(_rootStyleSheet);
        
        // マップ生成
        var mapGenButton = rootVisualElement.Q<Button>("createButton");
        mapGenButton.clicked += () =>
        {
            // 開催回読み取り
            int comiketEdition = rootVisualElement.Q<IntegerField>("comiketEdition").value;
            // Assets/Scenes/C(開催回)とフォルダを作成
            string generateFolderPath = $"{_mapSettings.SceneFolderPath}/C{comiketEdition}";
            if (!AssetDatabase.IsValidFolder(generateFolderPath))
            {
                AssetDatabase.CreateFolder(_mapSettings.SceneFolderPath, $"C{comiketEdition}");
            }
            
            // C(開催回)フォルダの中にホールSceneを作成する
            // どのホールを作成するか確認
            bool makeEast123 = rootVisualElement.Q<Toggle>("use_east123").value;
            bool makeEast456 = rootVisualElement.Q<Toggle>("use_east456").value;
            bool makeEast7   = rootVisualElement.Q<Toggle>("use_east7").value;
            bool makeWest    = rootVisualElement.Q<Toggle>("use_west").value;
            bool makeSouth   = rootVisualElement.Q<Toggle>("use_south").value;

            if (makeEast123)
            {
                CreateScene($"{generateFolderPath}/East123.unity");
            }
            if (makeEast456)
            {
                CreateScene($"{generateFolderPath}/East456.unity");
            }
            if (makeEast7)
            {
                CreateScene($"{generateFolderPath}/East7.unity");
            }
            if (makeWest)
            {
                CreateScene($"{generateFolderPath}/West.unity");
            }
            if (makeSouth)
            {
                CreateScene($"{generateFolderPath}/South.unity");
            }
        };
    }
    
    // Sceneを作成する関数
    private void CreateScene(string scenePath)
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) != null)
        {
            Debug.LogWarning("Scene already exists: " + scenePath);
        }
        Scene newScene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Additive);
        EditorSceneManager.SaveScene(newScene, scenePath);
    }
}