using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Emitter : PickUpItem
{
    public bool isPlaced = true;
    public Transform rodEnd;
    private emitterLaser redirectedLaser = null;

    void Awake(){
        isPickupable = true;
        isOneTimeUse = false;
    }
    

    public override void Use(){
        RotateReflector();
    }

    protected override void OnPickup()
    {
        base.OnPickup(); // Call the base class pickup logic
        isPlaced = false; // Mark the emitter as not placed when picked up
        // Clean up the redirected beam
        if (redirectedLaser != null)
        {
            redirectedLaser.audioSource.Stop();
            Destroy(redirectedLaser.gameObject); // Destroy the redirected laser GameObject
            redirectedLaser = null; // Reset the reference
        }
    }

    void RotateReflector(){        
        transform.Rotate(0, 0, 45);
    }
public void HandleLaserHit(emitterLaser originalLaser, Vector3 hitPoint)
{
    if (!isPlaced) return;

    Vector3 newDirection = rodEnd.up;

    if (redirectedLaser == null)
    {
        redirectedLaser = Instantiate(originalLaser, rodEnd.position, Quaternion.LookRotation(newDirection));
    }
    else
    {
        redirectedLaser.audioSource.Stop();
        Destroy(redirectedLaser.gameObject); // Destroy the redirected laser GameObject
        redirectedLaser = null; // Reset the reference
        redirectedLaser = Instantiate(originalLaser, rodEnd.position, Quaternion.LookRotation(newDirection));
    }

    redirectedLaser.EmitBeam(rodEnd.position, newDirection);
}
}
