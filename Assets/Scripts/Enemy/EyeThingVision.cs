using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EyeThingVision : MonoBehaviour
{
    public float viewRadius;
    public float viewAngle;
    public LayerMask playerLayer;
    public LayerMask obstacleLayer;
    public AudioClip laughClip;
    private Animator animator;
    public float rotationSpeed;
    private AudioSource audioSource;
    private bool hasSeenPlayer = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        DetectPlayer();
    animator.SetBool("SeePlayer", hasSeenPlayer);  // Update animation state based on hasSeenPlayer

    if (hasSeenPlayer && !audioSource.isPlaying){
        audioSource.PlayOneShot(laughClip);
    }
    }
// void OnDrawGizmosSelected()
// {
//     Gizmos.color = Color.white;
//     Gizmos.DrawWireSphere(transform.position, viewRadius);

//     Vector3 viewAngleA = DirFromAngle(-viewAngle / 2, false);
//     Vector3 viewAngleB = DirFromAngle(viewAngle / 2, false);

//     Gizmos.DrawLine(transform.position, transform.position + viewAngleA * viewRadius);
//     Gizmos.DrawLine(transform.position, transform.position + viewAngleB * viewRadius);

//     // Draw field of view
//     Gizmos.color = Color.yellow;
//     float stepSize = viewAngle / 10;
//     for (float step = -viewAngle / 2; step <= viewAngle / 2; step += stepSize)
//     {
//         Vector3 direction = DirFromAngle(step, false);
//         Gizmos.DrawLine(transform.position, transform.position + direction * viewRadius);
//     }
// }

// Helper method to get a direction vector from an angle
public Vector3 DirFromAngle(float angleInDegrees, bool angleIsGlobal)
{
    if (!angleIsGlobal)
    {
        angleInDegrees += transform.eulerAngles.y;
    }
    return new Vector3(Mathf.Sin(angleInDegrees * Mathf.Deg2Rad), 0, Mathf.Cos(angleInDegrees * Mathf.Deg2Rad));
}

    void DetectPlayer()
    {
    bool playerSeenThisFrame = false;
    Collider[] playersInView = Physics.OverlapSphere(transform.position, viewRadius, playerLayer);

    foreach (var player in playersInView)
    {
        Vector3 dirToPlayer = (player.transform.position - transform.position).normalized;
        if (Vector3.Angle(transform.forward, dirToPlayer) < viewAngle / 2)
        {
            if (!Physics.Raycast(transform.position, dirToPlayer, out RaycastHit hit, viewRadius, obstacleLayer))
            {
                playerSeenThisFrame = true;

                if (!hasSeenPlayer)
                {
                    Debug.Log("Player detected by imp!");
                    hasSeenPlayer = true;
                    animator.SetBool("SeePlayer", true); // Using SetBool for continuous state
                    if (!audioSource.isPlaying)
                    {
                        audioSource.PlayOneShot(laughClip);
                    }
                }

                // Rotate imp to face the player
// Rotate imp to face the player
                Quaternion lookRotation = Quaternion.LookRotation(dirToPlayer);
                transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSpeed);

                break; // Stop checking after the first player is found
            }
        }
    }

    if (hasSeenPlayer && !playerSeenThisFrame)
    {
        hasSeenPlayer = false;
        animator.SetBool("SeePlayer", false); // Reset the animation state
        audioSource.Stop(); // Stop the audio when the player is out of sight
    }
}   
}
