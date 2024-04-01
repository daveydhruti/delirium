using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public bool gameOver = false;

    public GameOver gameOverScreen;

    public bool isPlayerInSpawnRoom = true;
    public bool isPlayerInSafeRoom = false;
    public bool playerInTimerRunning = false; // Flag to track if the player in timer is running
    public bool playerOutTimerRunning = false; // Flag to track if the player out timer is running

    public bool isSafeRoomActive = true;


    IEnumerator Wait()
    {
        yield return new WaitForSeconds(2);
        gameOverScreen.Setup();
    }

    public void GameOver() {
        gameOver = true;
        StartCoroutine(Wait());
    }
 
 
}
