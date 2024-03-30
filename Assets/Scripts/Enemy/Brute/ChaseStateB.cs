using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Cinemachine;
using SoundNS;

public class ChaseStateB : State
{

    [SerializeField] private GameObject capsule;
    [SerializeField] private Animator animator;
    [SerializeField] private NavMeshAgent agent;

    [SerializeField] private AudioSource source = null;
    [SerializeField] private float soundRange = 25f;

    private GameObject player;
    
    private bool gameOver = false;
    private bool exitGame = false;

    public SearchStateB searchStateB;
    public PatrolStateB patrolStateB;

    public float agentRunSpeed = 6.0f;
    public float agentWalkSpeed = 3.5f;

     // sight 
    private float fieldOfViewAngle = 180f;
    
    // death camera
    public CinemachineVirtualCamera deathCamera;
    public CinemachineVirtualCamera mainCamera;

    // sound 
    private bool isGrowl = false;
    [SerializeField] private AudioSource deathRoar;
    void Awake()
    {
        player = GameObject.Find("Player");
    }

    public override State RunCurrentState() {
        Debug.Log("Chase State");

        if (this.exitGame)
            return this;

        if (gameOver && !this.exitGame) {
            Debug.Log("ChaseStateB: Game over");
            animator.SetTrigger("dead");
            this.SwitchToDeathCamera();
            agent.speed = 0f;
            // stop the enemy from moving
            agent.isStopped = true;
            this.exitGame = true;
            deathRoar.Play();
            return this;
        }


        animator.SetBool("idle", false);
        animator.SetBool("run", true);
        agent.speed = agentRunSpeed;


        if (HeardSound()) {
            Debug.Log("ChaseStateB: Heard sound");
        }


        if (!source.isPlaying && !isGrowl) {
            // distance between player and enemy
            isGrowl = true;
            float distance = Vector3.Distance(capsule.transform.position, player.transform.position); 
            float volume = 1f - Mathf.Clamp01(distance / soundRange); // Adjust volume based on distance
            source.volume = volume;
            source.Play();
            StartCoroutine(WaitForGrowl());
        } else {

        }

        // while the player is in sight, chase the player
        if (IsPlayerInSight()) {
            // Print the distance between the player and the enemy
            Debug.Log(Vector3.Distance(capsule.transform.position, player.transform.position));

            agent.destination = player.transform.position;

            // check if enemy has reached player
            if (Vector3.Distance(capsule.transform.position, player.transform.position) < 2.0f) {
                // look at player when caught
                Debug.Log("ChaseStateB: Caught player");
                gameOver = true;
                // switchToDeathCamera();
                return this;
            }

            Debug.Log("ChaseStateB: Player in sight");
            return this;
        } 

        // if the player is not in sight, but the enemy heard a sound, go to the sound
        if (patrolStateB.mostRecentSound != null) {
            Debug.Log("ChaseStateB: Lost player, going to last sound location");
            agent.SetDestination(patrolStateB.mostRecentSound.position);
            // animator.SetBool("idle", false);
            // animator.SetBool("Run", true);
            return searchStateB;
        }

        Debug.Log("ChaseStateB: Lost player, going back to patrol");
        // if the player is not in sight and the enemy did not hear a sound, go back to patrolling
        return patrolStateB;
    }

    /*
        Check if player is in sight
    */
    private bool IsPlayerInSight() {
        Vector3 direction = player.transform.position - transform.position;
        float angle = Vector3.Angle(direction, transform.forward);
        if (angle <= fieldOfViewAngle * 0.5f) {

            RaycastHit hit;

            if (Physics.Raycast(transform.position, direction, out hit, soundRange))
            {
                if (hit.collider.gameObject.CompareTag("Player"))
                {
                    return true;
                }
            }
        }
        return false;
    }

    /*
        Get sound from the AudioReceiver script and set search to true
    */
    public bool HeardSound() {
        AudioReceiver audioReceiver = transform.parent.GetComponentInParent<AudioReceiver>();
        Sound sound = audioReceiver.GetSound();
        if (sound == null) {
            return false;
        }
        this.patrolStateB.mostRecentSound = sound;
        
        return false;
    }

    public void SwitchToDeathCamera() {
        deathCamera.Priority = 11;
        mainCamera.Priority = 10;
    }

    public void SwitchToMainCamera() {
        deathCamera.Priority = 10;
        mainCamera.Priority = 11;
    }

    IEnumerator WaitForGrowl() {
        yield return new WaitForSeconds(5);
        isGrowl = false;
    }
}
