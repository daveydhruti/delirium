using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalCutSceneToMainMenu : MonoBehaviour
{
    void Start()
    {
        // Start the coroutine to switch scenes
        StartCoroutine(SwitchSceneAfterDelay(36)); // 30 seconds delay
    }

    IEnumerator SwitchSceneAfterDelay(float delay)
    {
        // Wait for the specified delay
        yield return new WaitForSeconds(delay);

        // Replace 'YourNextSceneName' with the name of the scene you want to load
        SceneManager.LoadScene("MenuScreen");
    }
}
