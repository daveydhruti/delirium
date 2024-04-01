using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.SceneManagement;
using UnityEngine;

public class CoreHeap : InteractionMaster
{
    private int totalWorldSize;
    [SerializeField] private List<GameObject> coreTracker;
    [SerializeField] private GameObject core; 
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private SequencePuzzleManager puzzleManager;

    private void Awake()
    {
        totalWorldSize = 4;
        coreTracker = new List<GameObject>(4);
        isPickupable = false;
    }
    protected override void Interact(){
        if(coreTracker.Count == totalWorldSize){
            destroyCore();
        }
        GameObject temp = Instantiate(core);
        coreTracker.Add(temp);
        Debug.Log("Picked");
        playerInventory.PickupItem(temp.GetComponent<corePickup>());
    }
    public void destroyCore(){
        GameObject remove = coreTracker[0];
        coreTracker.RemoveAt(0);
        Destroy(remove);

    }
}
