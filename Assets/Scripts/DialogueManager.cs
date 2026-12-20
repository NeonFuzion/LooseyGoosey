using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    [Header("UI Components")]
    [SerializeField] GameObject DialoguePanel, SpeakerPanel;
    [SerializeField] TextMeshProUGUI SpeakerNameText, DialogueText;
    [SerializeField] Image SpeakerSprite;

    [Header("Choice UI")]
    [SerializeField] GameObject ChoiceButtonPrefab;
    [SerializeField] Transform ChoiceButtonParent;

    [Header("Quest UI")]
    [SerializeField] Checklist checklist;

    [Header("Events")]
    [SerializeField] UnityEvent onDialogueStarted;
    [SerializeField] UnityEvent onDialogueEnded;

    private Dictionary<string, RuntimeNode> _nodeLookup = new ();
    private RuntimeNode _currentNode;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void CreateButton(string text, UnityAction unityAction)
    {
        GameObject button = Instantiate(ChoiceButtonPrefab, ChoiceButtonParent);
        button.GetComponentInChildren<TextMeshProUGUI>().SetText(text);
        button.GetComponent<Button>().onClick.AddListener(unityAction);
    }

    void ProcessRuntimeNode(string nodeID)
    {
        if (!string.IsNullOrEmpty(nodeID) && _nodeLookup.ContainsKey(nodeID))
        {
            ShowNode(nodeID);
        }
        else
        {
            EndDialogue();
        }
    }

    void ShowNode(string nodeID)
    {
        _currentNode = _nodeLookup[nodeID];

        foreach (Transform child in ChoiceButtonParent)
        {
            Destroy(child.gameObject);
        }

        if (_currentNode is RuntimeSpeakerNode speakerNode) ShowSpeakerNode(speakerNode);
        switch (_currentNode)
        {
            case RuntimeChoiceNode choiceNode: ShowChoiceNode(choiceNode); break;
            case RuntimeProgressNode questProgressNode: ShowProgressNode(questProgressNode); break;
            case RuntimeCheckItemNode checkItemNode: ShowItemCheckNode(checkItemNode); break;
            case RuntimeAddItemNode addItemNode: ShowAddItemNode(addItemNode); break;
        }
    }

    void ShowSpeakerNode(RuntimeSpeakerNode dialogueNode)
    {
        DialogueText.SetText(dialogueNode.DialogueText);
        if (dialogueNode.Speaker is Speaker speaker)
        {
            SpeakerPanel.SetActive(true);
            SpeakerNameText.SetText(speaker.Name);
            SpeakerSprite.sprite = speaker.Sprite;
        }
        else
        {
            SpeakerPanel.SetActive(false);
        }
    }

    void ShowChoiceNode(RuntimeChoiceNode choiceNode)
    {
        foreach (ChoiceData choice in choiceNode.Choices)
        {
            CreateButton(choice.ChoiceText, () => ProcessRuntimeNode(choice.DestinationNodeID));
        }
    }

    void ShowProgressNode(RuntimeProgressNode progressNode)
    {
        switch (progressNode.ProgressData)
        {
            case QuestSO quest: ShowQuestNodeHelper(quest, progressNode); break;
            case UnlockableSO unlockable: ShowUnlockableNodeHelper(unlockable, progressNode); break;
        }
    }

    void ShowQuestNodeHelper(QuestSO quest, RuntimeProgressNode progressNode)
    {
        if (checklist.IsVisible)
        {
            checklist.HideChecklist();
            ProcessRuntimeNode(progressNode.NextNodeID);
        }
        else
        {
            checklist.CreateNewChecklist(quest.Name, quest.Tasks[0].Goods, QuestState.NotStarted);
            ProgressManager.Instance.UpdateProgress(quest);
        }
    }

    void ShowUnlockableNodeHelper(UnlockableSO unlockable, RuntimeProgressNode progressNode)
    {
        EventManager.Instance.OnUnlock?.Invoke(unlockable);
        ProcessRuntimeNode(progressNode.NextNodeID);
    }

    void ShowItemCheckNode(RuntimeCheckItemNode itemCheckNode)
    {
        string nextNodeID = itemCheckNode.SuccessNodeID;
        foreach (ItemToCount item in itemCheckNode.Ingredients)
        {
            if (Player.InventoryInstance.GetItemCount(item.Item) >= item.Count) continue;
            nextNodeID = itemCheckNode.FailNodeID;
            break;
        }

        checklist.CreateNewChecklist(itemCheckNode.ChecklistTitle, itemCheckNode.Ingredients.ToArray(), QuestState.InProgress);

        CreateButton("Submit", () =>
        {
            checklist.HideChecklist();
            if (itemCheckNode.IsRemoving)
            {
                foreach (ItemToCount item in itemCheckNode.Ingredients)
                {
                    Player.InventoryInstance.RemoveItem(item.Item, item.Count);
                }
            }
            ProcessRuntimeNode(nextNodeID);
        });

        CreateButton("Decline", () =>
        {
            checklist.HideChecklist();
            ProcessRuntimeNode(itemCheckNode.FailNodeID);
        });
    }

    private void ShowAddItemNode(RuntimeAddItemNode addItemNode)
    {
        foreach (ItemToCount item in addItemNode.Items)
        {
            Player.InventoryInstance.AddItem(item.Item, item.Count);
        }
        ProcessRuntimeNode(addItemNode.NextNodeID);
    }

    void EndDialogue()
    {
        _currentNode = null;
        _nodeLookup.Clear();

        foreach (Transform child in ChoiceButtonParent)
        {
            Destroy(child.gameObject);
        }

        onDialogueEnded?.Invoke();
        DialoguePanel.SetActive(false);
    }

    public void StartDialogue(RuntimeDialogueGraph runtimeGraph)
    {
        foreach (RuntimeDialogueNode node in runtimeGraph.DialogueNodes)
        {
            _nodeLookup[node.NodeID] = node;
        }
        foreach (RuntimeChoiceNode node in runtimeGraph.ChoiceNodes)
        {
            _nodeLookup[node.NodeID] = node;
        }
        foreach (RuntimeCheckItemNode node in runtimeGraph.CheckItemNodes)
        {
            _nodeLookup[node.NodeID] = node;
        }
        foreach (RuntimeProgressNode node in runtimeGraph.QuestProgressNodes)
        {
            _nodeLookup[node.NodeID] = node;
        }
        foreach (RuntimeAddItemNode node in runtimeGraph.AddItemNodes)
        {
            _nodeLookup[node.NodeID] = node;
        }

        DialoguePanel.SetActive(true);
        onDialogueStarted?.Invoke();
        ProcessRuntimeNode(runtimeGraph.EntryNodeID);
    }

    public void HandleContinueDialogueInput()
    {
        switch (_currentNode)
        {
            case RuntimeDialogueNode dialogueNode: ProcessRuntimeNode(dialogueNode.NextNodeID); break;
            case RuntimeProgressNode progressNode: ShowProgressNode(progressNode); break;
        }
    }

    public void HandleDeclineInput()
    {
        if (_currentNode is RuntimeChoiceNode choiceNode)
        {
            ProcessRuntimeNode(choiceNode.Choices.Last().DestinationNodeID);
        }
    }
}
