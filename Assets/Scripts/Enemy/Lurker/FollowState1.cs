using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class FollowState1 : State
{
    public Transform player;
    public Transform capsule;
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Animator animator;
    
    public ChaseState1 chaseState;
    private float chaseRange = 15.0f;
    private float maxHearingDistance = 20.0f;


    void Awake()
    {
        this.chaseState.SwitchToMainCamera();
    }
    public override State RunCurrentState()
    {
        float distanceToPlayer = Vector3.Distance(capsule.transform.position, player.position);
        Debug.Log("Distance to player: " + distanceToPlayer);

        float volume = Mathf.Clamp01(1 - (distanceToPlayer / maxHearingDistance));

        if (distanceToPlayer < chaseRange)
        {
            return chaseState;
        }
        else{
            agent.speed =0.3f;
            agent.SetDestination(player.position);
            return this;
        }
    }
}
