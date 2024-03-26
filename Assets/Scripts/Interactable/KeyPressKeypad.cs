using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : InteractionMaster
{
    [SerializeField] private string digit;
    private KeypadController keypadController; 
    private Animator animator;    
    void Awake(){
        animator = GetComponent<Animator>();
        keypadController = GetComponentInParent<KeypadController>();
    }

    protected override void Interact()
    {
        base.Interact();
        keypadController.ButtonPressed(digit);
        animator.Play(digit);

        
    }
}
