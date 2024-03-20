using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class InteractionMaster : MonoBehaviour{
    public bool isPickupable = false;
    public string message;

    public void Interactable(){
        if (isPickupable){
            OnPickup(); 
        }
        else{
            Interact(); 
        }
    }

    protected virtual void Interact(){
    }

    protected virtual void OnPickup(){
        gameObject.SetActive(false);
        Debug.Log("Picked up: " + gameObject.name);
    }
}
