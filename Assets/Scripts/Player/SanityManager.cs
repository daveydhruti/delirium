using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SanityManager : MonoBehaviour
{
    public float sanity = 100f; 
    [SerializeField] private float decayRate = 0.65f; 
    [SerializeField] private float increaseRate = 0.5f;
    [SerializeField] private SanitySlider sanitySliderUI;

    [SerializeField] private GameObject lurker;

    private GameManager gameManager;

    private bool isGameManagerNull = false;
    void Awake()
    {
        gameManager = GetComponent<GameManager>();
        if (gameManager == null){
            isGameManagerNull = true;
        }
    }

    void Update()
    {
        if (isGameManagerNull){
            return;
        }
        
        if (sanity < 50){
            // enable lurker 
            lurker.SetActive(true);
        }
        
        if (sanity > 0){
            if (gameManager.isPlayerInSafeRoom){
                sanity += increaseRate * Time.deltaTime;
            }
            else {
                sanity -= decayRate * Time.deltaTime; 
            }
        }
        else{
            sanity = 0;
            gameManager.GameOver();
        }

        if (sanitySliderUI != null){
            sanitySliderUI.SetSanityLevel(sanity);
        }
    }
}
