using UnityEngine;

[CreateAssetMenu(menuName = "ComiketMapSettings")]
public class ComiketMapSettings : ScriptableObject
{
    [Header("Scene生成場所")]
    [SerializeField] private string sceneFolderPath = "Assets/MapEditScenes";
    
    public string SceneFolderPath => sceneFolderPath;
}
