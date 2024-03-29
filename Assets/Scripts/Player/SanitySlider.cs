using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SanitySlider : MonoBehaviour
{
    private Slider sanitySlider;

    void Awake()
    {
        sanitySlider = GetComponent<Slider>();
    }

    public void SetSanityLevel(float sanity)
    {
        if (sanitySlider != null){
            sanitySlider.value = sanity;
        }
    }
}
