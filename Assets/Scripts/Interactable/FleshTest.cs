using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FleshTest : PickUpItem
{
    private void Start()
    {
        isPickupable = true;
    }

    // Provide a simple 'Use' implementation for testing
    public override void Use()
    {
        Debug.Log("TestItem used");
        
        // If the item is a one-time use, deactivate it after use
        if (isOneTimeUse)
        {
            gameObject.SetActive(false);
        }
    }
}
