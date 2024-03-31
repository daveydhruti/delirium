using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public bool gameOver = false;

    public GameOver gameOverScreen;

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(3);
        gameOverScreen.Setup();
    }

    public void GameOver() {
        gameOver = true;
        StartCoroutine(Wait());
    }
 
 
}
