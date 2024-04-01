using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public bool gameOver = false;

    public GameOver gameOverScreen;

    public bool isPlayerInSafeRoom = false;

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
