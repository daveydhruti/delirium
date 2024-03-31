using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;
using System;

public class AdapterMain : MonoBehaviour, InterfacePuzzle
{
    public Receiver[] receivers;
    public event Action OnPuzzleCompleted;
    [SerializeField] private LockerController lockerController;
    void Update()
    {
        if (AreAllReceiversActivated())
        {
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
