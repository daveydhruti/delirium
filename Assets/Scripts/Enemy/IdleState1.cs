using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IdleState1 : State
{
    public State chaseState;
    public Transform player;
    private float detected = 15.0f;
    private float looking = 130.0f;
    // private Animator animator;

    public override State RunCurrentState()
    {
        return this;
    }
}
