using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class FollowState1 : State
{
    private Transform player;
    public Transform capsule;
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Animator animator;
    
    public ChaseState1 chaseState;
    private float chaseRange = 10.0f;
    private float maxHearingDistance = 20.0f;
    private AudioSource licking;


    void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        licking = capsule.GetComponent<AudioSource>();
        this.chaseState.SwitchToMainCamera();
    }

    public override State RunCurrentState()
    {
        float distanceToPlayer = Vector3.Distance(capsule.transform.position, player.position);
        Debug.Log("Distance to player: " + distanceToPlayer);

        float volume = Mathf.Clamp01(1 - (distanceToPlayer / maxHearingDistance));
        agent.isStopped = false;
        animator.SetBool("idle", false);
        agent.SetDestination(player.position);
        if (distanceToPlayer < chaseRange)
        {
            agent.speed = 6.0f;
            Debug.Log("Follow: going to Chase state");
            return chaseState;
        }
        else {
            Debug.Log("Follow: looking for");
            
            if (licking.isPlaying)
            {
                licking.Stop();
            }
            agent.speed = 3.5f;
            return this;
        }
    }
}
