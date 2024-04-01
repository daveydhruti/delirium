using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class finalcutscene : MonoBehaviour
{

    public LayerMask triggerLayer; // Set this in the Inspector to the layer your player is on

    void Update()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, 1f, triggerLayer);
        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.gameObject.CompareTag("Player")) // Make sure your player GameObject has the "Player" tag
            {
                SceneManager.LoadScene("FinalCutscene");
                break; // Load scene and exit loop if the player is found
            }
        }
    }
}
