using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawn : MonoBehaviour
{
    [SerializeField] private StateManager lurkerStateManager;
    [SerializeField] private StateManager bruteStateManager;

    [SerializeField] private GameManager gameManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Player entered spawn room
            gameManager.isPlayerInSpawnRoom = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Player left spawn room
            gameManager.isPlayerInSpawnRoom = false;
        }
    }
}
