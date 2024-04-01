using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawn : MonoBehaviour
{
    [SerializeField] private StateManager lurkerStateManager;
    [SerializeField] private StateManager bruteStateManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Player entered spawn room
            lurkerStateManager.isPlayerInSpawnRoom = true;
            bruteStateManager.isPlayerInSpawnRoom = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Player left spawn room
            lurkerStateManager.isPlayerInSpawnRoom = false;
            bruteStateManager.isPlayerInSpawnRoom = false;
        }
    }
}
