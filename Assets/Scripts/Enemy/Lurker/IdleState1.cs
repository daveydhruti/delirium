using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IdleState1 : State
{
    public State chaseState;
    private Transform player;
    public GameObject capsule;
    public FollowState1 FollowState1;
    private Animator animator;
    private float chaseRange = 15.0f;
    private AudioSource licking;

    void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        animator = capsule.GetComponent<Animator>();
        licking = capsule.GetComponent<AudioSource>();
    }

    public override State RunCurrentState()
    {
        float distanceToPlayer = Vector3.Distance(capsule.transform.position, player.position);
        if (licking.isPlaying){
                licking.Stop();
        }
        // cast a ray from the camera's position forward
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;
        bool isHit = Physics.Raycast(ray, out hit, 500f, LayerMask.GetMask("Lurker"));
        if (isHit)
        {
            animator.SetBool("idle", true);
            return this;
        }
        else if(distanceToPlayer >= chaseRange)
        {
            animator.SetBool("idle", false);
            return FollowState1;
        }
        else
        {
            animator.SetBool("idle", false);
            return chaseState;

        }
    }
}
