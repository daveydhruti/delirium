using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class StateManager : MonoBehaviour
{
    public State currentState;

     void Update()
    {
        RunStateMachine();
    }
    
    private void RunStateMachine()
    {
        // assign next state as value returned from running the method RunCurrentState() of the current state
        State nextState = currentState?.RunCurrentState();
        if (nextState != null)
        {
            // Switch to the next state
            SwitchToNextState(nextState);
        }
    }

    private void SwitchToNextState(State nextState)
    {
        // Set the current state to the next state
        currentState = nextState;
    }
}
