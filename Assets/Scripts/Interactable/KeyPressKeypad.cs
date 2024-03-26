using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : InteractionMaster
{
    [SerializeField] private string digit;
    private KeypadController keypadController; 
    private Animator animator;    
    private AudioSource audioSource;
    [SerializeField] private AudioClip press;
    void Awake(){
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        keypadController = GetComponentInParent<KeypadController>();
    }

    protected override void Interact()
    {
        base.Interact();
        keypadController.ButtonPressed(digit);
        animator.Play(digit);
        audioSource.PlayOneShot(press);

        
    }
}
