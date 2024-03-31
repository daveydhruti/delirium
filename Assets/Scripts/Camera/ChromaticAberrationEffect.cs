using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class ChromaticAberrationEffect : MonoBehaviour
{
    public Volume volume; // The Volume component where the Chromatic Aberration effect is applied

    private void Start()
    {
        // Start the effect coroutine
        StartCoroutine(ChromaticAberrationSequence());
    }

    private IEnumerator ChromaticAberrationSequence()
    {
        // Wait for 27 seconds before starting the effect
        yield return new WaitForSeconds(27f);

        // Assuming you want to rapidly change the intensity here,
        // we will toggle the effect within short intervals
        float startTime = Time.time;
        float endTime = startTime + 63f; // 27 seconds passed + 63 seconds = 90 seconds
        ChromaticAberration chromaticAberration;

        if (volume.profile.TryGet(out chromaticAberration))
        {
            while (Time.time < endTime)
            {
                // Ramp the intensity up and down over time
                float elapsedTime = Time.time - startTime;
                float intensity = Mathf.PingPong(elapsedTime * 2f, 1f); // Change '2f' to modify the speed of change

                chromaticAberration.intensity.value = intensity;

                // Wait for the next frame
                yield return null;
            }

            // Ensure the value is set to 0 at the end
            chromaticAberration.intensity.value = 0f;
        }
        else
        {
            Debug.LogWarning("Chromatic Aberration effect not found on the Volume component.");
        }
    }
}
