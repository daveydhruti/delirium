using System.Collections;
using System.Collections.Generic;
using Unity.PlasticSCM.Editor.WebApi;
using UnityEngine;
using System;

public class PlayerInventory : MonoBehaviour{
    public PickUpItem currentItem;
    [SerializeField] private Transform handTransform;
    [SerializeField] private Transform dropPoint;
    [SerializeField] private float dropForce = 2.0f;
    [SerializeField] private PlayerAnimations anim;
    public event Action OnGunPickedUp;
    public void PickupItem(PickUpItem item){
        item.Interactable();
        if (currentItem != null){
            if(anim.isHoldingLazer()){
                anim.setHoldingLazer(false);
            }
            DropCurrentItem();
        }
        currentItem = item;
        if(currentItem.CompareTag("Lazer")){
            OnGunPickedUp?.Invoke();
            anim.setHoldingLazer(true);
        }
        currentItem.transform.SetParent(handTransform);
        currentItem.transform.localPosition = Vector3.zero;
        currentItem.transform.localRotation = Quaternion.identity;
        item.transform.localPosition = item.heldPosition;
        item.transform.localEulerAngles = item.heldRotation;
        item.transform.localScale = item.heldScale;

        currentItem.gameObject.SetActive(true);   
        Rigidbody itemRb = currentItem.GetComponent<Rigidbody>();
        if (itemRb != null){
            itemRb.isKinematic = true;
        }
        if (currentItem.GetComponent<Collider>()){
            currentItem.GetComponent<Collider>().enabled = false;
        }
        if(currentItem.GetComponent<MeshCollider>()){
            currentItem.GetComponent<MeshCollider>().enabled = false;
        }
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
            if(currentItem.isThrowable){
                currentItem = null;
            }
        }
    }

    public void DropCurrentItem()
    {
        if (currentItem != null)
        {
            currentItem.transform.SetParent(null);

            Rigidbody itemRb = currentItem.GetComponent<Rigidbody>();
            if (itemRb != null)
            {
                itemRb.isKinematic = false;
                itemRb.AddForce(dropPoint.gameObject.transform.forward * dropForce, ForceMode.Impulse);
            }
            if (currentItem.GetComponent<Collider>()){
                currentItem.GetComponent<Collider>().enabled = true;
            }
            if(currentItem.GetComponent<MeshCollider>()){
                currentItem.GetComponent<MeshCollider>().enabled = true;
            }
            currentItem.gameObject.SetActive(true);
            if(currentItem.originalScale != Vector3.zero){
                currentItem.transform.localScale = currentItem.originalScale;
            }
            currentItem.transform.position = dropPoint.gameObject.transform.position+ dropPoint.gameObject.transform.forward;
            currentItem = null;
            anim.setHoldingLazer(false);
        }
    }

}
