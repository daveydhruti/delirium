using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SequenceButton : InteractionMaster
{
    [SerializeField] private int index;
    [SerializeField] private SequencePuzzleManager puzzleManager;
    private Animator animator;
    private void Awake()
    {
        isPickupable = false;
        animator = GetComponent<Animator>();
    }
    protected override void Interact(){
        animator.SetTrigger("Pressed");
        puzzleManager.OnButtonPressed(index);
    }
}
