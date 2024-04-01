using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SanityManager : MonoBehaviour
{
    [SerializeField] private float sanity = 100f; 
    [SerializeField] private float decayRate = 0.65f; 
    [SerializeField] private SanitySlider sanitySliderUI;

    void Update()
    {

        if (sanity > 0){
            sanity -= decayRate * Time.deltaTime; 
        }
        else{
            sanity = 0;

        }
        if (sanitySliderUI != null){
            sanitySliderUI.SetSanityLevel(sanity);
        }
    }
}
