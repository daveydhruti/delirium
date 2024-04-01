using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SoundNS;

public class corePickup : PickUpItem
{
    public float throwForce = 10f; 
    void Start(){
        isPickupable = true;
        isThrowable = true;
    }

    public override void Use()
    { 
        Throw();    
        if (isOneTimeUse){
            gameObject.SetActive(false);
        }
    }

    void Throw()
    {
        transform.SetParent(null);
        Vector3 throwDirection = Camera.main.transform.forward;
        var rb = GetComponent<Rigidbody>();
        if (rb != null){
            rb.isKinematic = false;
            rb.AddForce(throwDirection * throwForce, ForceMode.Impulse);
        }
        var collider = GetComponent<Collider>();
        if (collider != null){
            collider.enabled = true;
        }
        var sound = new Sound(transform.position, 45f, Sound.SoundType.Throwable);
        Sounds.MakeSound(sound);
    }
}
