using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class StateManager : MonoBehaviour
{
    public State currentState;
    private GameManager gameManager;
    // Safe Room 
    public bool isPlayerInSpawnRoom = true;
    public bool isPlayerInSafeRoom = false;
    public bool playerInTimerRunning = false; // Flag to track if the player in timer is running
    public bool playerOutTimerRunning = false; // Flag to track if the player out timer is running


    // waypoint 
    private GameObject[] waypoints;

    private Vector3 nextWaypoint;
    private bool first = false;

    public bool following = false;

    private Vector3 GetRandomWaypoint() {
        GameObject waypoint = waypoints[Random.Range(0, waypoints.Length)];
        Vector3 waypointPosition = new Vector3(waypoint.transform.position.x, capsule.transform.position.y, waypoint.transform.position.z);
        return waypointPosition;
    } 
        
        
    private bool HasReachedDestination() => Vector3.Distance(capsule.transform.position, agent.destination) < 1.0f;  

    [SerializeField] private GameObject capsule;
    [SerializeField] private NavMeshAgent agent;

    void GetAllWaypoints() {
        this.waypoints = GameObject.FindGameObjectsWithTag("Waypoint");
    }

    void Awake() {
        GetAllWaypoints();
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    void Update()
    {
        RunStateMachine();
    }
    
    void GoToNextState() {
        // assign next state as value returned from running the method RunCurrentState() of the current state
        State nextState = currentState?.RunCurrentState();
        if (nextState != null)
        {
            first = false; 
            SwitchToNextState(nextState);
        }
    }


    private void RunStateMachine() 
    {
        if (isPlayerInSpawnRoom) {
            GoToWaypoint();
            return;
        }
        
        if (isPlayerInSafeRoom)
        {
            if (!playerInTimerRunning)
            {
                GoToNextState();
                following = true;
            } else {
                GoToWaypoint();
                following = false;
            }
        }
        else
        {
            // Player is not in safe room, chase the player
            GoToNextState();
            following = true;
        }
    }



    private void SwitchToNextState(State nextState)
    {
        // Set the current state to the next state
        currentState = nextState;
    
    }
  
 

    private void GoToWaypoint() {
        
        if (HasReachedDestination() || !first) {
           first = true;   
           nextWaypoint = GetRandomWaypoint();
           agent.SetDestination(nextWaypoint);
       }
    }
    

}

