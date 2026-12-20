using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class RuntimeDialogueGraph : ScriptableObject
{
    public string EntryNodeID;

    public List<RuntimeDialogueNode> DialogueNodes = new List<RuntimeDialogueNode>();
    public List<RuntimeChoiceNode> ChoiceNodes = new List<RuntimeChoiceNode>();
    public List<RuntimeProgressNode> QuestProgressNodes = new List<RuntimeProgressNode>();
    public List<RuntimeCheckItemNode> CheckItemNodes = new List<RuntimeCheckItemNode>();
    public List<RuntimeAddItemNode> AddItemNodes = new List<RuntimeAddItemNode>();
}

[System.Serializable]
public class RuntimeNode
{
    public string NodeID;
}

[System.Serializable]
public class RuntimeSpeakerNode : RuntimeNode
{
    public Speaker Speaker;
    public string DialogueText;
}

[System.Serializable]
public class RuntimeDialogueNode : RuntimeSpeakerNode
{
    public string NextNodeID;
}

[System.Serializable]
public class RuntimeChoiceNode : RuntimeSpeakerNode
{
    public List<ChoiceData> Choices = new ();
}

[System.Serializable]
public class ChoiceData
{
    public string ChoiceText, DestinationNodeID;
}

[System.Serializable]
public class RuntimeProgressNode : RuntimeNode
{
    public string NextNodeID;
    public ProgressDataSO ProgressData;
}

[System.Serializable]
public class RuntimeCheckItemNode : RuntimeNode
{
    public bool IsRemoving;
    public string SuccessNodeID, FailNodeID, ChecklistTitle;
    public List<ItemToCount> Ingredients = new List<ItemToCount>();
}

[System.Serializable]
public class RuntimeAddItemNode : RuntimeNode
{
    public string NextNodeID;
    public List<ItemToCount> Items = new List<ItemToCount>();
}