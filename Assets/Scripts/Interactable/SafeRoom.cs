using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SafeRoom : MonoBehaviour
{
    [SerializeField] private GameObject capsuleBrute;
    [SerializeField] private GameObject capsuleLurker;
    // On trigger enter, set the isPlayerInSafeRoom to true


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            capsuleBrute.GetComponent<StateManager>().isPlayerInSafeRoom = true;
            capsuleLurker.GetComponent<StateManager>().isPlayerInSafeRoom = true;
        }
    }

    // On trigger exit, set the isPlayerInSafeRoom to false
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            capsuleBrute.GetComponent<StateManager>().isPlayerInSafeRoom = false;
            capsuleLurker.GetComponent<StateManager>().isPlayerInSafeRoom = false;
        }
    }

}
