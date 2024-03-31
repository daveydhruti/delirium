using System.Collections;
using System.Collections.Generic;
using UnityEditor.ShaderGraph.Internal;
using UnityEditorInternal;
using UnityEngine;
using System;

public class eyeGuy : MonoBehaviour
{
    [SerializeField] private float heath;
    [SerializeField] private GameObject brokenPrefab;
    [SerializeField] private float breakForce;
    [SerializeField] private GameObject Blood;
    [SerializeField] private ParticleSystem Guts;
    [SerializeField] private AudioClip Gush;
    private bool isBroken;
    private Animator anim;
    public event Action eyeGuyKilled;



    private void Awake()
    {
        isBroken = false;
        anim = GetComponent<Animator>();
    }
    private void Update()
    {
    }
    public void takeDmg(float dmg){
        heath = heath - dmg;
        if(heath <= 0){
            die();

        }
    }
    private void destroyEyeGuy(){
        eyeGuyKilled?.Invoke();
    }
    private void die(){
        if(isBroken) return;
        isBroken = true;
        var brokenguy = Instantiate(brokenPrefab,transform.position,transform.rotation);
        AudioSource audioSource= brokenguy.AddComponent<AudioSource>();
        audioSource.PlayOneShot(Gush);
        var rbs = brokenguy.GetComponentsInChildren<Rigidbody>();
        
        foreach(var rb in rbs){
            rb.AddExplosionForce(5f, transform.position, 5f, 0.4f, ForceMode.Impulse);
        }
        if (Blood != null)
        {
            GameObject instantiatedBlood = Instantiate(Blood, transform.position, Quaternion.identity);
            foreach (var ps in instantiatedBlood.GetComponentsInChildren<ParticleSystem>())
            {
                ps.Play();
            }
        }

        if (Guts != null)
        {
            ParticleSystem instantiatedGuts = Instantiate(Guts, transform.position, Quaternion.identity);
            instantiatedGuts.Play();
        }
        destroyEyeGuy();
    }
}
