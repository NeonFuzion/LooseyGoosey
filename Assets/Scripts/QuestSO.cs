using UnityEngine;

[CreateAssetMenu(menuName = "Progress/Quest")]
public class QuestSO : ProgressDataSO
{
    public string Name;
    public Speaker QuestGiver;
    public QuestTask[] Tasks;
}

public enum QuestState { None, NotStarted, InProgress, Complete }

[System.Serializable]
public class QuestTask
{
    public Speaker Target;
    public ItemToCount[] Goods;
}