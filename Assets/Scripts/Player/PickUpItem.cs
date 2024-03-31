using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class PickUpItem : InteractionMaster
{
    public Vector3 heldPosition;
    public Vector3 heldRotation;
    public Vector3 heldScale;
    public Vector3 originalScale;
    public bool isOneTimeUse = false;
    public bool isThrowable = false;
    public abstract void Use();
    
}
