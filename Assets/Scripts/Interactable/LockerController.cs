using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LockerController : MonoBehaviour
{
    private Animator animator;
    private AudioSource audioSource;
    
    void Awake()
    {
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    public void OpenLocker()
    {
        animator.SetTrigger("open");
        audioSource.Play();
    }
}
