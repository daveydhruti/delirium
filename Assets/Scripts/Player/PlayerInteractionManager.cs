using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerInteractionManager : MonoBehaviour{
    [SerializeField] private float distance = 3.0f;
    LayerMask mask;
    private void Awake()
    {
        mask = LayerMask.GetMask("Interactable");
    }
    private void Update()
    {
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        Debug.DrawRay(ray.origin,ray.direction*distance, Color.red);
        RaycastHit hitInfo;
        bool hit = Physics.Raycast(ray, out hitInfo,distance,mask);
        if(hit){
            if(hitInfo.collider.GetComponent<InteractionMaster>() != null){
                Debug.Log(hitInfo.collider.GetComponent<InteractionMaster>().message);
            }

        }
    }

}
