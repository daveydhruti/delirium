using UnityEngine;
using UnityEngine.Rendering;
using System.Collections;
using UnityEngine.Rendering.Universal;

public class CutsceneEffectsController : MonoBehaviour
{
        public Volume volume;
        private ChromaticAberration chromaticAberration;
        private LensDistortion lensDistortion;
        private Vignette vignette;

        private void Start()
        {
            // Make sure volume is not null
            if (volume == null)
            {
                Debug.LogError("Volume not set on the script.");
                return;
            }

            // Get the settings from the volume
            if (!volume.profile.TryGet(out chromaticAberration))
                Debug.LogError("ChromaticAberration is not set on the volume.");
            
            if (!volume.profile.TryGet(out lensDistortion))
                Debug.LogError("LensDistortion is not set on the volume.");
            
            if (!volume.profile.TryGet(out vignette))
                Debug.LogError("Vignette is not set on the volume.");

            // Start the effect coroutines
            StartCoroutine(RandomChromaticAberrationAndLensDistortion(27f));
            StartCoroutine(GradualVignetteIntensity(17.6667f, 28f - 17.6667f, 0.2f, 1f));
        }

    private IEnumerator RandomChromaticAberrationAndLensDistortion(float duration)
    {
        float endTime = Time.time + duration;

        while (Time.time < endTime)
        {
            chromaticAberration.intensity.value = Random.Range(0f, 1f);
            lensDistortion.intensity.value = Random.Range(-0.3f, 0.3f);
            yield return null; // wait for the next frame
        }

        // Reset the values after the effect
        chromaticAberration.intensity.value = 0.155f;
        lensDistortion.intensity.value = 0f;
    }

    private IEnumerator GradualVignetteIntensity(float startDelay, float duration, float startIntensity, float endIntensity)
    {
        // Wait for the start delay
        yield return new WaitForSeconds(startDelay);

        float startTime = Time.time;
        float endTime = Time.time + duration;

        while (Time.time < endTime)
        {
            float t = (Time.time - startTime) / duration;
            vignette.intensity.value = Mathf.Lerp(startIntensity, endIntensity, t);
            yield return null; // wait for the next frame
        }

        // Keep the vignette at full intensity for 2 seconds
        yield return new WaitForSeconds(5f);

        // Then bring it back down to the original intensity rapidly
        startTime = Time.time;
        endTime = Time.time + 1f; // 1 second for rapid change

        while (Time.time < endTime)
        {
            float t = (Time.time - startTime);
            vignette.intensity.value = Mathf.Lerp(endIntensity, startIntensity, t);
            yield return null; // wait for the next frame
        }

        // Ensure it's set to the exact starting value after the effect
        vignette.intensity.value = startIntensity;
    }
}
