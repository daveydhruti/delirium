using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;
using System;

public class AdapterMain : MonoBehaviour
{
    public Receiver[] receivers;
    public event Action OnPuzzleCompleted;
    [SerializeField] private LockerController lockerController;
    [SerializeField] bool hacks = false;
    private bool isComplete = false;
    void Update()
    {
        if ((AreAllReceiversActivated() && !isComplete) ||( hacks && !isComplete))
        {
            isComplete = true;
            lockerController.OpenLocker();

            OnPuzzleCompleted?.Invoke();
        }
    }

    bool AreAllReceiversActivated()
    {
        foreach (var receiver in receivers)
        {
            if (!receiver.isActivated) return false;
        }
        return true;
    }

}
