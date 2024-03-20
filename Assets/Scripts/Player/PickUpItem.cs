using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class PickUpItem : InteractionMaster
{
    public bool isOneTimeUse = false;

    public abstract void Use();
    
}
