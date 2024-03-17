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

    // private void Awake()
    // {
    //     animator = GetComponent<Animator>();
    // }


    public override State RunCurrentState()
    {
        if(Vector3.Distance(transform.position, player.position) < detected){
            Vector3 enemDir = (transform.position - player.position).normalized;
            float angle = Vector3.Angle(player.forward, enemDir);
            Debug.Log(angle);

            // greater than 130
            if(angle > looking){
                Debug.Log("Idle");
                return this;
            }
        }
        else{
            return chaseState;
        }
        
        // return this;
    }
}
