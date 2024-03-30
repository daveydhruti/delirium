using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Cinemachine;

public class ChaseState1 : State
{
    private Transform player;
    public IdleState1 idleState;
    public NavMeshAgent agent;
    public GameObject capsule;
    public FollowState1 FollowState1;
    private float chaseRange = 15.0f;
    private Animator animator;
    private AudioSource licking;

    // death camera
    public CinemachineVirtualCamera deathCamera;
    public CinemachineVirtualCamera mainCamera;


    void Awake()
    {
        agent = GetComponentInParent<NavMeshAgent>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        animator = capsule.GetComponent<Animator>();
        licking = capsule.GetComponent<AudioSource>();
    }

    public override State RunCurrentState()
    {
        float distanceToPlayer = Vector3.Distance(capsule.transform.position, player.position);
        Vector3 lookDirection = new Vector3(player.position.x, capsule.transform.position.y, player.position.z);
        capsule.transform.LookAt(lookDirection);

        // set the destination of the agent
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;
        bool isHit = Physics.Raycast(ray, out hit, 500f, LayerMask.GetMask("Lurker"));
        if (distanceToPlayer <= 1.5f)
        {
            animator.SetTrigger("death");
            agent.isStopped = true;
            Debug.Log("Player is dead");
            SwitchToDeathCamera();
            return this;
        }
        else if (isHit)
        {
            animator.SetBool("idle", true);
            agent.isStopped = true;
            return idleState;
        }
        else if (distanceToPlayer >= chaseRange)
        {
            animator.SetBool("idle", false);
            return FollowState1;
        }
        else
        {
            animator.SetBool("idle", false);
            if (!licking.isPlaying)
            {
                licking.Play();
            }
            agent.SetDestination(player.position);
            return this;
        }
    }

    public void SwitchToDeathCamera()
    {
        deathCamera.Priority = 11;
        mainCamera.Priority = 10;
    }

    public void SwitchToMainCamera()
    {
        deathCamera.Priority = 10;
        mainCamera.Priority = 11;
    }
}

/*
    fix lurker sfae room
    death cam  
    
*/