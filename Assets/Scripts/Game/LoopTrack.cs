using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoopTrack : MonoBehaviour
{
   [SerializeField] private AudioSource source = null;

    void Start()
    {
        source.loop = true;
    }

    void Update()
    {
        if (!source.isPlaying)
        {
            source.Play();
        }
    }
}
