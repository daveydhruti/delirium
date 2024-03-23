using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ChaseState1 : State
{
    public Transform player;
    public IdleState1 idleState;
    public NavMeshAgent agent;
    public GameObject capsule;
    // public IdleState1 idleState;
    public GameObject cameraObj;
    [SerializeField] Animator animator;

    void Awake()
    {
        agent = GetComponentInParent<UnityEngine.AI.NavMeshAgent>();
        animator = capsule.GetComponent<Animator>();
    }

    // void OnDrawGizmos()
    // {
    //     Debug.DrawRay(cameraObj.transform.position, cameraObj.transform.forward, Color.red);
    // }
    public override State RunCurrentState()
    {
        // Debug.DrawRay(cameraObj.transform.position, cameraObj.transform.forward * 100, Color.red); // Extend the length as needed


        Vector3 lookDirection = new Vector3(player.position.x, capsule.transform.position.y, player.position.z);
        capsule.transform.LookAt(lookDirection);

        // set the destination of the agent
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;
        bool isHit = Physics.Raycast(ray, out hit, 500f, LayerMask.GetMask("Lurker"));
        if (isHit)
        {
            animator.SetBool("idle", true);
            agent.isStopped = true;
            return idleState;
        }
        else
        {
            animator.SetBool("idle", false);
            agent.SetDestination(player.position);
            return this;
        }
    }
}
