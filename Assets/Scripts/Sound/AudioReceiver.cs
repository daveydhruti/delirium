using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SoundNS;

public class AudioReceiver : MonoBehaviour, IHear
{
    private Sound sound;

    public void RespondToSound(Sound sound) {
        this.sound = sound;
    }

    public Sound GetSound() => this.sound;
    
    public void ResetSound() {
        this.sound = null;
    }
}