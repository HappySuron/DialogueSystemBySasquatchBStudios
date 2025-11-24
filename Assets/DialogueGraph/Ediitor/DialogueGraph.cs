using UnityEngine;
using Unity.GraphToolkit.Editor;
using UnityEditor;
using Unity.VisualScripting;
using System;


[Serializable]
[Graph(AssetExtension)]

public class DialogueGraph : Unity.GraphToolkit.Editor.Graph
{

    public const string AssetExtension = "dialoguegraph";

    [MenuItem("Assets/Create/Dialogue Graph", false)]
    private static void CreateAssetFile(){
        GraphDatabase.PromptInProjectBrowserToCreateNewAsset<DialogueGraph>();
    }
    
}
