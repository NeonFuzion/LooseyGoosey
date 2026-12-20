using UnityEngine;
using UnityEngine.Events;

public class Unlockable : MonoBehaviour
{
    [SerializeField] RuntimeDialogueGraph dialogue;
    [SerializeField] UnlockableSO unlockableSO;
    [SerializeField] UnityEvent onUnlock;

    bool isUnlocked;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EventManager.Instance.OnUnlock?.AddListener(OnUnlock);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnInteract()
    {
        EventManager.Instance.OnDialogue?.Invoke(dialogue);
    }

    public void OnUnlock(UnlockableSO unlockableSO)
    {
        if (isUnlocked) return;
        if (!this.unlockableSO.Equals(unlockableSO)) return;
        isUnlocked = true;
        onUnlock?.Invoke();
    }
}
