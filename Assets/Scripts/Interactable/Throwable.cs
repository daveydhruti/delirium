using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Throwable : PickUpItem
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
        if (GetComponent<Rigidbody>()){
            var rb = GetComponent<Rigidbody>();
            rb.isKinematic = false;
            rb.AddForce(transform.forward * throwForce, ForceMode.Impulse);
        }

        if (GetComponent<Collider>()){
            GetComponent<Collider>().enabled = true;
        }
    }
}
