using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public class ProgressManager : MonoBehaviour
{
    public static ProgressManager Instance;

    Dictionary<QuestSO, QuestState> questStates;
    List<UnlockableSO> unlockStates;

    void Awake()
    {
        if (Instance) return;
        Instance = this;

        questStates = new Dictionary<QuestSO, QuestState>();
        unlockStates = new List<UnlockableSO>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateProgress(ProgressDataSO progressData)
    {
        switch (progressData)
        {
            case QuestSO quest: 
                if (!questStates.ContainsKey(quest)) questStates.Add(quest, QuestState.None);
                if (questStates[quest] == QuestState.Complete) return;
                questStates[quest]++;
                break;
            case UnlockableSO unlockable:
                if (unlockStates.Contains(unlockable)) return;
                unlockStates.Add(unlockable);
                EventManager.Instance.OnUnlock?.Invoke(unlockable);
                break;
        }
    }

    public QuestState GetQuestState(QuestSO quest)
    {
        if (!questStates.ContainsKey(quest)) return QuestState.None;
        return questStates[quest];
    }
}