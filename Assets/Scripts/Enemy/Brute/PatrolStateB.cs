using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SoundNS;


public class PatrolStateB : State
{

    private Animator animator;
    private NavMeshAgent agent;
    private GameObject capsule;
    
    // States 
    public SearchStateB searchStateB;
    public ChaseStateB chaseStateB;

    private GameObject player;
    public float agentRunSpeed = 6.0f;
    public float agentWalkSpeed = 3.5f;

    private float playerVicinity = 35.0f;
    private float soundRange = 10.0f;

    // Sound 
    private List<Sound.SoundType> soundTypes = new List<Sound.SoundType> { Sound.SoundType.Test, Sound.SoundType.Breathing, Sound.SoundType.Throwable };
    public Sound mostRecentSound;
    [SerializeField] AudioSource growl;


    // Waypoints 
    private List<Vector3> waypoints = new List<Vector3>();

    // Sight
    private float fieldOfViewAngle = 180f; 



    private Vector3 GetRandomWaypoint() => waypoints[Random.Range(0, waypoints.Count)];
    
    private bool IsInPlayerVicinity() => Vector3.Distance(agent.destination, player.transform.position) < playerVicinity;

    private bool HasReachedDestination() => Vector3.Distance(capsule.transform.position, agent.destination) < 1.0f;  


    void Awake() {
        capsule = transform.parent.parent.gameObject;
        animator = GetComponentInParent<Animator>();
        agent = GetComponentInParent<NavMeshAgent>();
        player = GameObject.Find("Player");
    }

    /*
        This function will be used to get the new waypoints and remove old ones for the enemy incase one or more go out of the player's vicinity
    */
    void UpdatePatrolWaypoints() {
        GameObject[] waypoints = GameObject.FindGameObjectsWithTag("Waypoint");
        foreach (GameObject waypoint in waypoints) {
            Vector3 waypointPosition = new Vector3(waypoint.transform.position.x, capsule.transform.position.y, waypoint.transform.position.z);
            float distanceToPlayer = Vector3.Distance(waypointPosition, player.transform.position);
            if (distanceToPlayer < playerVicinity) {
                if (!this.waypoints.Contains(waypointPosition)) {
                    this.waypoints.Add(waypointPosition);
                }
            } else {
                if (this.waypoints.Contains(waypointPosition)) {
                    this.waypoints.Remove(waypointPosition);
                }
            }
        }

    }

    /*
        Get sound from the AudioReceiver script and set search to true
    */
    public bool HeardSound() {
        AudioReceiver audioReceiver = GetComponentInParent<AudioReceiver>();
        Sound sound = audioReceiver.GetSound();
        if (sound == null) {
            return false;
        }
        bool soundHeard = soundTypes.Contains(sound.soundType);
        return soundHeard;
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

    public override State RunCurrentState() {
        Debug.Log("Patrol State");
        if (!growl.isPlaying)
        {
            float distance = Vector3.Distance(capsule.transform.position, player.transform.position); 
            float volume = 1f - Mathf.Clamp01(distance / soundRange); 
            growl.volume = volume;
            growl.Play();
        }

        UpdatePatrolWaypoints();

        if (IsPlayerInSight()) {
            Debug.Log("Patrol: I see you!");
            animator.SetBool("run", true);
            animator.SetBool("idle", false);

            agent.speed = agentRunSpeed;
            return chaseStateB;
        }
    
        animator.SetBool("run", false);
        animator.SetBool("idle", false);
        agent.speed = agentWalkSpeed;

        if (HeardSound()) {
            Debug.Log("Patrol: I hear a " + soundTypes + " sound");
            return searchStateB;
        }
        
        if (!IsInPlayerVicinity() || HasReachedDestination()) {
            animator.SetBool("idle", true);
            agent.SetDestination(GetRandomWaypoint()); // Get new waypoint 
        }

        return this;
    }
}

/* Notes: 
    Step 1:
    Getting in the player's vicinity and pashould be within playerVicinity)
    Keep an array of waypoints, update if it goes out of vicinity and add new waypoints 

    Idea 2: trolling 

    Idea 1: 
    Find nearest waypoints to the player. (Waypoints 
    Use SetDestination to get close to the player. 
    Patrol to random locations within vicinity, or random directions 

    Step 2: 
    Patrolling, but listening for sound as well 

    if sound is heard: or if player is too close: 
        investigate (search state)
    else 
        keep patrolling 

    What does each state mean?
    - Patrol: Stay in player's vicinity, and go to random spots here (waypoints better) if sound is heard, switch to search 
    - Search: If sound is heard, then go towards sound, if player is in sight, then chase,
                if player is not in sight and nothing is sound inspected area, 
                patrol
    - Chase: If sound was heard and player is sight, chase
            If player is out of sight, search 

    do not use player location for finding the player. 

 */