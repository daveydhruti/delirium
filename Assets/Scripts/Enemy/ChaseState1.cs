using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChaseState1 : State
{
     private float detected = 15.0f;
     public Transform player;

    public IdleState1 idleState;
    public override State RunCurrentState()
    {
        if(Vector3.Distance(transform.position, player.position) > detected){
            Debug.Log("Chase");
            return this;
        }
        else{
            return idleState;
        }
        
        
    }
}
