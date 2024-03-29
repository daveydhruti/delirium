using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LazerGun : PickUpItem
{
    [SerializeField] private Transform muzzlePoint;
    private LineRenderer lineRenderer;
    private InputManager inputManager;
    private PlayerInventory playerInventory;
    [SerializeField] private float beamLength = 100f;
    [SerializeField] private ParticleSystem muzzleParticle;
    [SerializeField] private ParticleSystem hitParticle;
    [SerializeField] private float dmg;
    private Vector3 previousHitPosition = Vector3.positiveInfinity; // Initialize to a position that's guaranteed to be different

    void Awake()
    {
        lineRenderer = GetComponentInChildren<LineRenderer>();
        inputManager = GameObject.FindGameObjectWithTag("Player").GetComponent<InputManager>();
        playerInventory = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInventory>();
        lineRenderer.enabled = false;
    }

    void Start()
    {
        isPickupable = true;
    }

    void Update()
    {
        if (inputManager.lazerHeld() && playerInventory.currentItem == this)
        {
            FireLaser();
            UpdateHitParticlePosition();
        }
        else
        {
            StopLazer();
        }
    }

    private void FireLaser()
    {
        lineRenderer.enabled = true;
        lineRenderer.SetPosition(0, muzzlePoint.position);

        if (!muzzleParticle.isPlaying)
        {
            muzzleParticle.Play();
        }
    }

    private void UpdateHitParticlePosition()
    {
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, beamLength))
        {
            if (hit.collider.CompareTag("eyeGuy")){
                eyeGuy eyeGuy = hit.collider.GetComponent<eyeGuy>();
            if (eyeGuy != null){
                // Debug.Log("EEYEGUYNONILL");
                eyeGuy.takeDmg(dmg); 
            }
        }
            if (hitParticle && Vector3.Distance(previousHitPosition, hit.point) > 0.01f)
            {
                hitParticle.transform.position = hit.point;
                if (!hitParticle.isPlaying)
                {
                    hitParticle.Play();
                }
                previousHitPosition = hit.point;
            }
            lineRenderer.SetPosition(1, hit.point);
        }
        else
        {
            lineRenderer.SetPosition(1, ray.GetPoint(beamLength));
        }
    }

    private void StopLazer()
    {
        if (lineRenderer.enabled)
        {
            lineRenderer.enabled = false;
            muzzleParticle.Stop();
            hitParticle.Stop();
            previousHitPosition = Vector3.positiveInfinity; // Reset to ensure hit particle position is updated next time
        }
    }

    public override void Use()
    {
        // Implement specific 'Use' behavior for the LazerGun here if needed
    }
}
