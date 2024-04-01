using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SafeRoomManager : MonoBehaviour
{
    // or you can use a list which is a serializable class
    [SerializeField] private List<SafeRoom> safeRooms;
    [SerializeField] private GameManager gameManager;

    public void ToggleSafeRoomLight(bool isOn)
    {
        foreach (SafeRoom safeRoom in safeRooms)
        {
            safeRoom.ToggleSafeRoomLight(isOn);
        }
    }

    void Update() {
        if (gameManager.playerInTimerRunning && gameManager.playerOutTimerRunning) {
            if (!gameManager.isSafeRoomActive) {
                ToggleSafeRoomLight(true);
                gameManager.isSafeRoomActive = true;
            }
        } else if (gameManager.playerInTimerRunning) {
            ToggleSafeRoomLight(true);
            if (!gameManager.isSafeRoomActive) {
                ToggleSafeRoomLight(true);
                gameManager.isSafeRoomActive = true;
            }
        } else if (gameManager.playerOutTimerRunning) {
            if (gameManager.isSafeRoomActive) {
                ToggleSafeRoomLight(false);
                gameManager.isSafeRoomActive = false;
            }
        } else {
            if (gameManager.isPlayerInSafeRoom) { 
                if (gameManager.isSafeRoomActive) {
                    ToggleSafeRoomLight(false);
                    gameManager.isSafeRoomActive = false;
                }
            } else {
                if (!gameManager.isSafeRoomActive) {
                    ToggleSafeRoomLight(true);
                    gameManager.isSafeRoomActive = true;
                }
            }
        }
    }
}
