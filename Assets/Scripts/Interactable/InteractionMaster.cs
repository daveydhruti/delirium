using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class InteractionMaster : MonoBehaviour
{
    private  bool isPicked = false;
    public string message;
    public void interactable(){
        Interact();
    }
    protected virtual void Interact(){

    }
    public virtual void pickUp(){
        isPicked = true;
    }
    public virtual void drop(){
        isPicked = false;
    }
}
