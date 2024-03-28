using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AsteroidTask : InteractionMaster
{
    private bool open;
    private bool isClosing = false;

    public GameObject TaskScreen;
    public GameObject AsteroidGame;

    private bool taskStarted;
    private void Awake()
    {
        //animator = GetComponent<Animator>();
        //TaskScreen = GameObject.Find("AsteroidTaskScreen");

        //Find object with name
    }
    protected override void Interact()
    {
        Debug.Log("heree");
        open = !open;
        //animator.SetBool("isOpen", open);
        TaskScreen.SetActive(open);

        AsteroidGame.GetComponent<DeployAsteroids>().GameStarted = open;
        AsteroidGame.GetComponent<DeployAsteroids>().spawning = open;

    }
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject == gameObject && isClosing)
        {
            Vector3 pushDirection = hit.moveDirection;
            pushDirection.y = 0;
            hit.controller.Move(pushDirection * Time.deltaTime);
        }
    }
}
