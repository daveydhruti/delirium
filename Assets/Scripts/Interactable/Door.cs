using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : InteractionMaster{
    private bool open;
    private bool isClosing = false;

    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    protected override void Interact(){
        // get the message in the InteractionMaster class
        message = "F to " + (open ? "Open" : "Close");
        
        Debug.Log("heree");
        open = !open;
        animator.SetBool("isOpen",open);

    }
    void OnControllerColliderHit(ControllerColliderHit hit){
        if (hit.gameObject == gameObject && isClosing){
            Vector3 pushDirection = hit.moveDirection;
            pushDirection.y = 0;
            hit.controller.Move(pushDirection * Time.deltaTime);
        }
    }
}
