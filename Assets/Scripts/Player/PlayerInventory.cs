using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour{
    public PickUpItem currentItem;

    public void PickupItem(PickUpItem item)
    {
        if (currentItem != null)
        {
            DropCurrentItem();
        }

        currentItem = item;
        item.gameObject.SetActive(false);
        // Optional: Attach the item to the player's hand visually
    }

    public void UseCurrentItem()
    {
        if (currentItem != null)
        {
            currentItem.Use();
            if (currentItem.isOneTimeUse)
            {
                currentItem = null;
            }
        }
    }

    public void DropCurrentItem()
    {
        if (currentItem != null)
        {
            currentItem.gameObject.SetActive(true);
            currentItem.transform.position = transform.position + transform.forward;
            currentItem = null;
        }
    }
}
