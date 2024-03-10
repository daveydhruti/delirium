using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class InteractionMaster : MonoBehaviour
{
    public string message;
    public void interactable(){
        Interact();
    }
    protected virtual void Interact(){
        
    }
}
