using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Door : InteractionMaster{
    private bool open;
    private bool isClosing = false;
    [SerializeField] private bool hasKey = false;
    private bool isUnlocked = false;
    [SerializeField] private KeypadController keypadController;

    private Animator animator;
    void OnEnable()
    {
        keypadController.IsUnlocked += () => OnUnlocked();
    }
    private void Awake()
    {
        
        animator = GetComponent<Animator>();
    }
    private void OnUnlocked(){
        isUnlocked = true;
    }
    protected override void Interact(){
        // get the message in the InteractionMaster class
        if(!hasKey){
            message = "F to " + (open ? "Open" : "Close");      
            Debug.Log("heree");
            open = !open;
            animator.SetBool("isOpen",open);
        }
        else{
            if(!isUnlocked){
                message = "Locked";
            }
            else{
                message = "F to " + (open ? "Open" : "Close");
                open = !open;
                animator.SetBool("isOpen",open);
            }


            }
        }

    void OnControllerColliderHit(ControllerColliderHit hit){
        if (hit.gameObject == gameObject && isClosing){
            Vector3 pushDirection = hit.moveDirection;
            pushDirection.y = 0;
            hit.controller.Move(pushDirection * Time.deltaTime);
        }
    }
}
