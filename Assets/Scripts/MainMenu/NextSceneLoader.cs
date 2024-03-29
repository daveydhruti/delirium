using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NextSceneLoader : MonoBehaviour
{

    [SerializeField] private GameObject loadingScreen; 
    [SerializeField] private GameObject mainMenu;

    void OnEnable() {
        Debug.Log("OnEnable called");
        LoadLevelBtn("SpaceMap");
    }

    public void LoadLevelBtn(string levelToLoad) {
        Debug.Log("LoadLevelBtn called");        
        mainMenu.SetActive(false);
        loadingScreen.SetActive(true);

        StartCoroutine(LoadLevelAsync(levelToLoad));
    }

    
    IEnumerator LoadLevelAsync(string levelToLoad) {
        AsyncOperation loadOperation = SceneManager.LoadSceneAsync(levelToLoad);
        while (!loadOperation.isDone) {
            yield return null;
        }
    }
}
