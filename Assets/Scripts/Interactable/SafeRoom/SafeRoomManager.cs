using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SafeRoomManager : MonoBehaviour
{
    // or you can use a list which is a serializable class
    [SerializeField] private List<SafeRoom> safeRooms;
    [SerializeField] private GameManager gameManager;



    public bool lightOn = true;

    public void ToggleSafeRoomLight(bool isOn)
    {
        foreach (SafeRoom safeRoom in safeRooms)
        {
            safeRoom.ToggleSafeRoomLight(isOn);
        }
    }

    void Update() {
        if (gameManager.playerInTimerRunning && gameManager.playerOutTimerRunning) {
            if (!lightOn) {
                ToggleSafeRoomLight(true);
                lightOn = true;
            }
        } else if (gameManager.playerInTimerRunning) {
            ToggleSafeRoomLight(true);
            if (!lightOn) {
                ToggleSafeRoomLight(true);
                lightOn = true;
            }
        } else if (gameManager.playerOutTimerRunning) {
            if (lightOn) {
                ToggleSafeRoomLight(false);
                lightOn = false;
            }
        } else {
            if (gameManager.isPlayerInSafeRoom) { 
                if (lightOn) {
                    ToggleSafeRoomLight(false);
                    lightOn = false;
                }
            } else {
                if (!lightOn) {
                    ToggleSafeRoomLight(true);
                    lightOn = true;
                }
            }
        }
    }
}
