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


    private float chaseRange = 10.0f;
    private bool exitGame = false;


    private GameManager gameManager;

    
    [SerializeField] private AudioSource deathScream;
    private AudioSource licking;
    private Animator animator;
    [Header("Camera")]
    private CameraShake cameraShake;
    public CinemachineVirtualCamera deathCamera;


    void Awake()
    {
        agent = GetComponentInParent<NavMeshAgent>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        animator = capsule.GetComponent<Animator>();
        licking = capsule.GetComponent<AudioSource>();
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        cameraShake = deathCamera.GetComponent<CameraShake>();     
    }

    private void StartDeathAnimation()
    {
        animator.SetBool("death", true);
        SwitchToDeathCamera();
        deathScream.Play();
        // stop playing licking sound
        licking.Stop();
    }

    private void StopAgent()
    {
        agent.speed = 0f;
        agent.isStopped = true;
        animator.SetBool("idle", true);
    }

    public override State RunCurrentState()
    {
        if (exitGame)
            return this;
        
        float distanceToPlayer = Vector3.Distance(capsule.transform.position, player.position);
        Vector3 lookDirection = new Vector3(player.position.x, capsule.transform.position.y, player.position.z);
        capsule.transform.LookAt(lookDirection);

        // set the destination of the agent
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;
        bool isHit = Physics.Raycast(ray, out hit, 500f, LayerMask.GetMask("Lurker"));
        if (distanceToPlayer <= 3f)
        {
            StopAgent();
            
            StartDeathAnimation();
            Debug.Log("Player is dead");
            
            exitGame = true;

            player.GetComponent<PlayerController>().enabled = false;
            gameManager.GameOver();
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
            return FollowState1;
        }
        else
        {
            animator.SetBool("idle", false);
            if (!licking.isPlaying)
            {
                Debug.Log("licking");
                licking.Play();
            }
            agent.speed = 6.0f;
            agent.SetDestination(player.position);
            return this;
        }
    }

    public void SwitchToDeathCamera()
    {
        deathCamera.Priority = 11;
        StartCoroutine(TurnOffShake());

    }

    public void SwitchToMainCamera()
    {
        deathCamera.Priority = 9;
    }
    
    IEnumerator TurnOffShake() {
        cameraShake.shake = true;
        yield return new WaitForSeconds(2);
        cameraShake.shake = false;
    }
}

