using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SafeRoom : MonoBehaviour
{
    [SerializeField] private GameObject capsuleBrute;
    [SerializeField] private GameObject capsuleLurker;
    // On trigger enter, set the isPlayerInSafeRoom to true

    private StateManager bruteStateManager;
    private StateManager lurkerStateManager;

    [SerializeField] private float safeRoomDuration = 10.0f;
    [SerializeField] private float outOfSafeRoomDuration = 5.0f;

    

    void Awake()
    {
        bruteStateManager = capsuleBrute.GetComponent<StateManager>();
        lurkerStateManager = capsuleLurker.GetComponent<StateManager>();
    }

    void TriggerEnterStateManager(StateManager stateManager)
    {
        stateManager.isPlayerInSafeRoom = true;

        // Stop player out timer
        if (!stateManager.playerOutTimerRunning) {

        }

        // Start player in timer if not already running
        if (!stateManager.playerInTimerRunning)
        {
            StartCoroutine(PlayerInTimer());
        }
    }

    void TriggerExitStateManager(StateManager stateManager) {
        // Player left safe room
        stateManager.isPlayerInSafeRoom = false;

        // Start player out timer if not already running
        if (!stateManager.playerOutTimerRunning)
        {
            StartCoroutine(PlayerOutTimer());
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            TriggerEnterStateManager(bruteStateManager);
            TriggerEnterStateManager(lurkerStateManager);
        }
    }

    // On trigger exit, set the isPlayerInSafeRoom to false
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            TriggerExitStateManager(bruteStateManager);
            TriggerExitStateManager(lurkerStateManager);
        }
    }

    private IEnumerator PlayerInTimer()
    {
        bruteStateManager.playerInTimerRunning = true;
        lurkerStateManager.playerInTimerRunning = true;
        yield return new WaitForSeconds(safeRoomDuration);
        bruteStateManager.playerInTimerRunning = false;
        lurkerStateManager.playerInTimerRunning = false;

    }

    private IEnumerator PlayerOutTimer()
    {
        bruteStateManager.playerOutTimerRunning = true;
        lurkerStateManager.playerOutTimerRunning = true;
        yield return new WaitForSeconds(outOfSafeRoomDuration);
        bruteStateManager.playerOutTimerRunning = false;
        lurkerStateManager.playerOutTimerRunning = false;
    }

}
