using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SoundNS;


public class SearchStateB : State
{
    private Animator animator;
    private NavMeshAgent agent;
    public GameObject capsule;

    private GameObject player;

    public ChaseStateB chaseStateB;
    public PatrolStateB patrolStateB;

    // sight 
    private float fieldOfViewAngle = 180f;

    // sound 
    private List<Sound.SoundType> soundTypes = new List<Sound.SoundType> { Sound.SoundType.Test, Sound.SoundType.Breathing, Sound.SoundType.Throwable };
    private bool throwable = false;
    private float soundRange = 25f;
    
    [SerializeField] AudioSource growl;

    private float agentWalkSpeed = 3.5f;
    private float agentRunSpeed = 6.0f;


    void Awake()
    {
        agent = GetComponentInParent<UnityEngine.AI.NavMeshAgent>();
        animator = GetComponentInParent<Animator>();
        player = GameObject.Find("Player");
        // capsule is the parent of the enemy

    }

    public override State RunCurrentState()
    {
        Debug.Log("Search State");
        HeardSound();
        if (!growl.isPlaying)
        {
            growl.Play();
        }

        // if the player is in sight, chase the player
        if (IsPlayerInSight()) {
            Debug.Log("SearchStateB: Player in sight");
            animator.SetBool("run", true);
            animator.SetBool("idle", false);
            agent.speed = agentRunSpeed;
            return chaseStateB;
        }

        animator.SetBool("run", false);
        animator.SetBool("idle", false);
        agent.speed = agentWalkSpeed;

        if (patrolStateB.mostRecentSound == null) {
            Debug.Log("SearchStateB: No sound heard");
            return patrolStateB;
        }

        // check if the enemy has reached the sound
        if (Vector3.Distance(capsule.transform.position, agent.destination) < 1.0f) {
            Debug.Log("SearchStateB: Reached sound and found nothing");
            patrolStateB.mostRecentSound = null;
            return patrolStateB;
        }
        
        Debug.Log("SearchStateB: Going to sound");
        agent.SetDestination(patrolStateB.mostRecentSound.position);

        return this;
    } 

    /*
        Get sound from the AudioReceiver script and set search to true
    */
    public void HeardSound() {
        AudioReceiver audioReceiver = transform.parent.GetComponentInParent<AudioReceiver>();
        Sound sound = audioReceiver.GetSound();
        if (sound != null) {
            if (sound.soundType == Sound.SoundType.Test) {
                throwable = true;
                StartCoroutine(ThrowableBuffer(1f));
                this.patrolStateB.mostRecentSound = sound;
            } 
            else if (!throwable && soundTypes.Contains(sound.soundType)) {
                this.patrolStateB.mostRecentSound = sound;
            }
            audioReceiver.ResetSound();
        }    
    }

    /*
        Check if player is in sight
    */
    private bool IsPlayerInSight()
    {
        Vector3 direction = player.transform.position - transform.position;
        float angle = Vector3.Angle(direction, transform.forward);
        if (angle <= fieldOfViewAngle * 0.5f) {

            RaycastHit hit;

            if (Physics.Raycast(transform.position, direction, out hit, soundRange))
            {
                if (hit.collider.gameObject.CompareTag("Player"))
                {
                    Debug.Log("SearchStateB: Raycast hit player");
                    return true;
                }
            }
        }
        return false;
    }

    // Throwable buffer for 1 second
    IEnumerator ThrowableBuffer (float delay)
    {
        yield return new WaitForSeconds(delay);
        throwable = false;
    }

}

