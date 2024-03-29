using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerInteractionManager : MonoBehaviour{
    [SerializeField] private float distance = 3.0f;
    private LayerMask mask;
    private PlayerUI playerUI;
    private InputManager inputManager;
    private PlayerAnimations animManager;
    private PlayerInventory playerInventory;

    private void Awake()
    {
        mask = LayerMask.GetMask("Interactable") | LayerMask.GetMask("grid");
        playerUI = GetComponent<PlayerUI>();
        inputManager = GetComponent<InputManager>();
        playerInventory = GetComponent<PlayerInventory>();
        animManager = GameObject.FindGameObjectWithTag("Hands").GetComponent<PlayerAnimations>();
    }
    void PlaceReflectorOnGrid(Emitter reflector, Vector3 hitPoint){
        if (reflector != null)
        {
            reflector.transform.SetParent(null);
            reflector.transform.position = hitPoint + new Vector3(0, 0.13f, 0); 
            reflector.transform.rotation = Quaternion.Euler(90,0,0);
            reflector.isPlaced = true;
            reflector.GetComponent<BoxCollider>().enabled = true;
            reflector.transform.localScale = new Vector3 (0.6442025f,0.64420250f,0.6442025f);
            playerInventory.currentItem = null;
        }
    }
    private void Update()
{
    playerUI.updateInteractText(string.Empty);
    Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
    Debug.DrawRay(ray.origin, ray.direction * distance, Color.red);
    RaycastHit hitInfo;
    bool hit = Physics.Raycast(ray, out hitInfo, distance, mask);

    if (hit)
    {
        Emitter emitter = hitInfo.collider.GetComponent<Emitter>();
        if (emitter != null && emitter.isPlaced)
        {
            playerUI.updateInteractText("Click To Rotate");

            if (inputManager.isUse())
            {
                emitter.Use();
                return;
            }
            if(inputManager.isInteract()){
                playerInventory.PickupItem(emitter);
                return;
            }
        }
        InteractionMaster interactionMaster = hitInfo.collider.GetComponent<InteractionMaster>();

        if (hitInfo.collider.gameObject.layer == LayerMask.NameToLayer("grid") && playerInventory.currentItem != null && playerInventory.currentItem.CompareTag("Emitter"))
        {
            playerUI.updateInteractText("Place Reflector"); 

            if (inputManager.isInteract())
            {
                PlaceReflectorOnGrid(playerInventory.currentItem as Emitter, hitInfo.point);
                animManager.playInteractionAnim();
            }
        }
        else if (interactionMaster != null && (emitter == null || !emitter.isPlaced))
        {
            playerUI.updateInteractText(interactionMaster.message);

            if (inputManager.isInteract())
            {
                animManager.playInteractionAnim();

                if (interactionMaster.isPickupable && interactionMaster is PickUpItem pickUpItem)
                {
                    playerInventory.PickupItem(pickUpItem);
                }
                else
                {
                    interactionMaster.Interactable();
                }
            }
        }
    }
    else
    {
        playerUI.updateInteractText("");
    }

    if (inputManager.isUse() && !(playerInventory.currentItem is Emitter emitterins))
    {
        playerInventory.UseCurrentItem();
    }
    if (inputManager.dropItem())
    {
        playerInventory.DropCurrentItem();
    }
}

}
