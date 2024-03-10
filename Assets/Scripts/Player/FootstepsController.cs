using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class FootstepData{
    public PhysicMaterial terrainMaterial;
    public AudioClip[] stepClips;
}

public class FootstepsController : MonoBehaviour{
    private CharacterController characterController;
    private AudioSource audioSource;
    private InputManager inputManager;
    private float lastFootstepTime;
    [SerializeField] private List<FootstepData> footstepDataList = new List<FootstepData>();
    [SerializeField] private float footstepCooldown;
    [SerializeField] private float walkFootstepCooldown = 0.5f;
    [SerializeField] private float sprintingFootstepCooldown = 0.3f;
    private Dictionary<PhysicMaterial, AudioClip[]> footstepSounds = new Dictionary<PhysicMaterial, AudioClip[]>();
    private Coroutine fadeOutCoroutine;
    private int lastPlayed = 999;

    private void Awake(){
        inputManager = GetComponent<InputManager>();
        audioSource = GetComponent<AudioSource>();
        characterController = GetComponent<CharacterController>();
    }

    private void Start(){
        foreach (var data in footstepDataList){
            footstepSounds[data.terrainMaterial] = data.stepClips;
        }
    }

    void OnControllerColliderHit(ControllerColliderHit hit){
        footstepCooldown = inputManager.isSprint() ? sprintingFootstepCooldown : walkFootstepCooldown;
        Debug.Log(footstepCooldown);
        if (Time.time - lastFootstepTime >= footstepCooldown && characterController.velocity.magnitude > 0.1f){
            float characterBottom = transform.position.y - characterController.height / 2;
            float tolerance = 0.1f;
            if (hit.point.y < characterBottom + tolerance){
                PhysicMaterial groundMaterial = hit.collider.sharedMaterial;
                if (groundMaterial != null && footstepSounds.ContainsKey(groundMaterial)){
                    if (fadeOutCoroutine != null){
                        StopCoroutine(fadeOutCoroutine);
                        audioSource.Stop();
                    }
                    PlayFootstepSound(footstepSounds[groundMaterial]);
                    lastFootstepTime = Time.time;
                }
            }
        }
    }

    void PlayFootstepSound(AudioClip[] clips){
        int index = Random.Range(0, clips.Length);
        while(lastPlayed == index){
            index = Random.Range(0,clips.Length);
        }
        audioSource.pitch = inputManager.isSprint() ? 1.6f : 1.0f;
        audioSource.PlayOneShot(clips[index]);
        lastPlayed = index;
        StartCoroutine(FadeOutSound(audioSource, 0.4f)); 
    }

    IEnumerator FadeOutSound(AudioSource source, float fadeTime){
        float startVolume = source.volume;
        while (source.volume > 0){
            source.volume -= startVolume * Time.deltaTime / fadeTime;
            yield return null;
        }
        source.Stop();
        source.volume = startVolume; 
    }
}