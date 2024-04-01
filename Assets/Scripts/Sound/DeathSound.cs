using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathSound : MonoBehaviour
{
    [SerializeField] private AudioSource deathRoar;

    public void PlayDeathRoar()
    {
        deathRoar.Play();
    }
}
