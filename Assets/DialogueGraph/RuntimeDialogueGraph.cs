using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;


public class RuntimeDialogueGraph : ScriptableObject
{
    public string EntryNodeID;
    public List<RuntimeDialogueNode> AllNodes = new List<RuntimeDialogueNode>();
}


[Serializable]
public class RuntimeDialogueNode
{
    public string NodeId;
    public string SpeakerName;
    public string DialogueText;

    public List<ChoiceData> Choices = new List<ChoiceData>();
    public string NextNodeId;

}


[Serializable]
public class ChoiceData
{
    public string ChoiceText;
    public string DestnationNodeID;
}