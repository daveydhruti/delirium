using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;


public class GameOver : MonoBehaviour
{
    // restart button, to display after a delay
    [SerializeField] private GameObject restartButton;


    public void Setup ()
    {
        
        gameObject.SetActive(true);

        // set the restart button to be interactable after a delay
        StartCoroutine(EnableRestartButton());

    }

    IEnumerator EnableRestartButton()
    {
        yield return new WaitForSeconds(2);
        restartButton.SetActive(true);
    }

    public void RestartGame()
    {
        // reload the scene
        UnityEngine.SceneManagement.SceneManager.LoadScene("SpaceMap");
    }
}
