using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class StateManager : MonoBehaviour
{
    public State currentState;
    private GameManager gameManager;

    // Safe Room 
    public bool isPlayerInSafeRoom = false;

    // waypoint 
    private GameObject[] waypoints;

    private Vector3 nextWaypoint;
    private bool first = false;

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
    
    private void RunStateMachine()
    {
        // assign next state as value returned from running the method RunCurrentState() of the current state
        if (!isPlayerInSafeRoom) {
            State nextState = currentState?.RunCurrentState();
            if (nextState != null)
            {
                    first = false; 
                    SwitchToNextState(nextState);
                    Debug.Log("Not in safe room");
            }
        } // Switch to the next state
        else {
            GoToWaypoint();
            Debug.Log("In safe room");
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
