using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FleshTest : InteractionMaster
{
    private void Start()
    {
        isPickupable = true; 
    }

    protected override void OnPickup()
    {
        base.OnPickup();
    }
}
