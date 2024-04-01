using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SafeRoom : MonoBehaviour
{
    // On trigger enter, set the isPlayerInSafeRoom to true


    [SerializeField] private GameManager gameManager;

    [SerializeField] private float safeRoomDuration = 30.0f;
    [SerializeField] private float outOfSafeRoomDuration = 20.0f;

    [SerializeField] private GameObject safeRoomLightOff;
    [SerializeField] private GameObject safeRoomLightOn;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            gameManager.isPlayerInSafeRoom = true;

            // Start player in timer if not already running
            if (!gameManager.playerInTimerRunning)
            {
                StartCoroutine(PlayerInTimer());
            }
        }
    }

    // On trigger exit, set the isPlayerInSafeRoom to false
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            gameManager.isPlayerInSafeRoom = false;

            // Start player out timer if not already running
            if (!gameManager.playerOutTimerRunning)
            {
                StartCoroutine(PlayerOutTimer());
            }
        }
    }

    private IEnumerator PlayerInTimer()
    {
        gameManager.playerInTimerRunning = true;
        yield return new WaitForSeconds(safeRoomDuration);
        gameManager.playerInTimerRunning = false;

    }

    private IEnumerator PlayerOutTimer()
    {
        gameManager.playerOutTimerRunning = true;
        yield return new WaitForSeconds(outOfSafeRoomDuration);
        gameManager.playerOutTimerRunning = false;
    }


    public void ToggleSafeRoomLight(bool isOn)
    {
        safeRoomLightOff.SetActive(!isOn);
        safeRoomLightOn.SetActive(isOn);
    }

}
