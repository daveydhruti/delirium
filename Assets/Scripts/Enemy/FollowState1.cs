using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class FollowState1 : State
{
    public Transform player;
    public Transform capsule;
    public NavMeshAgent agent;
    public ChaseState1 chaseState;
    private float chaseRange = 15.0f;
    [SerializeField] Animator animator;

    void Awake()
    {
        agent = GetComponentInParent<NavMeshAgent>();
        animator = capsule.GetComponent<Animator>();
    }
    public override State RunCurrentState()
    {
        float distanceToPlayer = Vector3.Distance(capsule.transform.position, player.position);
        Debug.Log("Distance to player: " + distanceToPlayer);

        if (distanceToPlayer < chaseRange)
        {
            agent.speed = 5f;
            agent.SetDestination(player.position);
            return chaseState;
        }
        else{
            return this;
        }
    }
}
