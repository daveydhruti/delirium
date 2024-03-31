using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lever : InteractionMaster
{
    private bool isFlipped;
    private Animator animator;
    [SerializeField] private SequencePuzzleManager puzzleManager;

    private void Awake()
    {
        isFlipped = false;
        isPickupable = false;
        animator = GetComponent<Animator>();
    }
    protected override void Interact(){
        animator.SetTrigger("isFlipped");
        isFlipped = !isFlipped;
        if(isFlipped){
            puzzleManager.StartPuzzle();
        }

    }
}
