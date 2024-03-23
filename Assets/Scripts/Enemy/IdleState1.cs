using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IdleState1 : State
{
    public State chaseState;
    public Transform player;
    public GameObject capsule;
    public GameObject cameraObj;
    // private float detected = 15.0f;
    // private float looking = 130.0f;
    private Animator animator;

    void Awake()
    {
        animator = capsule.GetComponent<Animator>();
    }

    public override State RunCurrentState()
    {
        // cast a ray from the camera's position forward
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;
        bool isHit = Physics.Raycast(ray, out hit, 500f, LayerMask.GetMask("Lurker"));
        if (isHit)
        {
            Debug.Log("returning idle from idle state");
            animator.SetBool("idle", true);
            return this;
        }
        else
        {
            Debug.Log("returning chase from idle state");
            animator.SetBool("idle", false);
            return chaseState;

        }
    }
}
