using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LazerGun : PickUpItem
{
    [SerializeField] private Transform muzzlePoint;
    private LineRenderer lineRenderer;
    private InputManager inputManager;
    [SerializeField] float beamLength;
    void Awake()
    {
        lineRenderer = GetComponentInChildren<LineRenderer>();
        inputManager = GameObject.FindGameObjectWithTag("Player").GetComponent<InputManager>();
        lineRenderer.enabled = false;

    }

    void Start()
    {
        isPickupable = true;
        
        
    }
    void Update()
    {
        if(inputManager.lazerHeld()){
            FireLaser();

        }
        else {
            stopLazer();
        }
    }
    private void FireLaser(){
        lineRenderer.enabled = true;
        lineRenderer.SetPosition(0, muzzlePoint.position);
        lineRenderer.SetPosition(1, muzzlePoint.position + muzzlePoint.forward * beamLength); 
    }
    private void stopLazer(){
        lineRenderer.enabled = false;

    }
    private void FixedUpdate()
    {
        if(!lineRenderer.enabled) return;

        Ray ray = new Ray(muzzlePoint.position, muzzlePoint.forward);
        RaycastHit hit;
        bool raycastInfo = Physics.Raycast(ray, out hit, beamLength);
        Vector3 hitpos = raycastInfo ? hit.point : muzzlePoint.position + muzzlePoint.forward * beamLength;
        lineRenderer.SetPosition(0,muzzlePoint.position);
        lineRenderer.SetPosition(1,hitpos);

    }
    public override void Use(){ 
    }
}
