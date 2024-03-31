using System.Collections.Generic;
using UnityEngine;

public class AdapterMain : MonoBehaviour
{
    public Receiver[] receivers;
    [SerializeField] private LockerController lockerController;

    void Update()
    {
        if (AreAllReceiversActivated())
        {
            lockerController.OpenLocker();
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
