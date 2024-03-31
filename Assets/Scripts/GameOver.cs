using UnityEngine;
using UnityEngine.UI;
using System.Collections;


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
        yield return new WaitForSeconds(3);
        restartButton.SetActive(true);
    }
}
