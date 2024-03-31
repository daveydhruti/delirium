using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

public class Receiver : MonoBehaviour
{
    public bool isActivated = false;

    [SerializeField] private ScreenControl screen; 
    private AudioSource audioSource;

    private bool isHitByBeam = false;
    void Awake()
    {
        audioSource = GetComponent<AudioSource>();   
    }

    private void Start()
    {
        UpdateIndicator();
    }
    private void Update()
    {
        if (isHitByBeam)
        {
            if (!isActivated)
            {
                ActivateReceiver();
            }
        }
        else if (isActivated)
        {
            DeactivateReceiver();
        }
        isHitByBeam = false; 
    }

    private void UpdateIndicator()
    {
        if (screen != null)
        {
            if(isActivated){
                screen.setGreen();
            }
            else{
                screen.setStatic();
            }
        }
    }

    public void ActivateReceiver()
    {
        audioSource.Play();
        isActivated = true;
        screen.setGreen();
    }
    private void DeactivateReceiver()
    {
        isActivated = false;
        screen.setStatic();
    }
    public void HitByBeam()
    {
        isHitByBeam = true;
    }
}
