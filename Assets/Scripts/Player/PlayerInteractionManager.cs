using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerInteractionManager : MonoBehaviour{
    [SerializeField] private float distance = 3.0f;
    private LayerMask mask;
    private PlayerUI playerUI;
    private InputManager inputManager;
    private PlayerAnimations animManager;
    private PlayerInventory playerInventory;

    private void Awake()
    {
        mask = LayerMask.GetMask("Interactable");
        playerUI = GetComponent<PlayerUI>();
        inputManager = GetComponent<InputManager>();
        playerInventory = GetComponent<PlayerInventory>();
        animManager = GameObject.FindGameObjectWithTag("Hands").GetComponent<PlayerAnimations>();
    }
    private void Update()
    {
        playerUI.updateInteractText(string.Empty);
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        Debug.DrawRay(ray.origin,ray.direction*distance, Color.red);
        RaycastHit hitInfo;
        bool hit = Physics.Raycast(ray, out hitInfo,distance,mask);
        if(hit){
            if(hitInfo.collider.GetComponent<InteractionMaster>() != null){
                InteractionMaster interactionMaster = hitInfo.collider.GetComponent<InteractionMaster>();
                playerUI.updateInteractText(interactionMaster.message);
                if(inputManager.isInteract()){
                    animManager.playInteractionAnim();
                    if(interactionMaster.isPickupable && interactionMaster is PickUpItem pickUpItem){
                        GetComponent<PlayerInventory>().PickupItem(pickUpItem);
                    }
                    else{
                        interactionMaster.Interactable();
                    }
                }
            }

        }
        else{
            playerUI.updateInteractText("");
        }
        if(inputManager.isUse()){
            playerInventory.UseCurrentItem();
        }
        if(inputManager.dropItem()){
            playerInventory.DropCurrentItem();
        }
    }

}
