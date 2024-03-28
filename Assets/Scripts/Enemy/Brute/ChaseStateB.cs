using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SoundNS;

public class ChaseStateB : State
{

    public GameObject capsule;
    private Animator animator;
    private NavMeshAgent agent;

    [SerializeField] private AudioSource source = null;
    [SerializeField] private float soundRange = 25f;

    private bool played = false;
    private GameObject player;
    
    private bool gameOver = false;

    public SearchStateB searchStateB;
    public PatrolStateB patrolStateB;

     // sight 
    public float fieldOfViewAngle = 90f;

    void Awake()
    {
        animator = GetComponentInParent<Animator>();
        agent = GetComponentInParent<NavMeshAgent>();
        player = GameObject.Find("Player");
    }

    public override State RunCurrentState() {
        Debug.Log("Chase State");

        if (gameOver) {
            Debug.Log("ChaseStateB: Game over");
            // stop the enemy from moving
            agent.isStopped = true;
            return this;
        }

        if (HeardSound()) {
            Debug.Log("ChaseStateB: Heard sound");
        }


        if (!source.isPlaying && !played) //If already playing a sound, don't allow overlapping sounds 
            source.Play();

        // while the player is in sight, chase the player
        if (IsPlayerInSight()) {
            // Print the distance between the player and the enemy
            Debug.Log(Vector3.Distance(capsule.transform.position, player.transform.position));


            agent.destination = player.transform.position;
            // animator.SetBool("idle", false);
            // animator.SetBool("Run", true);

            // check if enemy has reached player
            if (Vector3.Distance(capsule.transform.position, player.transform.position) < 2.0f) {
                Debug.Log("ChaseStateB: Caught player");
                gameOver = true;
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
            // animator.SetBool("idle", true);
            // animator.SetBool("Run", false);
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

    IEnumerator ForgetSoundAfter5Seconds (float delay)
    {
        yield return new WaitForSeconds(delay);
        patrolStateB.mostRecentSound = null;
        Debug.Log("Sound forgotten after 5 seconds");
    }

}
