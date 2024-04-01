using UnityEngine;
using UnityEngine.Rendering;
using System.Collections;
using UnityEngine.Rendering.Universal;

public class GameEffectsManager : MonoBehaviour
{
    public Volume volume;
    private ChromaticAberration chromaticAberration;
    private LensDistortion lensDistortion;
    private Vignette vignette;

    private SanityManager sanityManager;
    private void Awake()
    {
        sanityManager = GetComponent<SanityManager>();
    }

    private void Start()
    {
        // Make sure volume is not null
        if (volume == null)
        {
            Debug.LogError("Volume not set on the script.");
            return;
        }

        if (!volume.profile.TryGet(out chromaticAberration))
            Debug.LogError("ChromaticAberration is not set on the volume.");
        
        if (!volume.profile.TryGet(out lensDistortion))
            Debug.LogError("LensDistortion is not set on the volume.");
        
        if (!volume.profile.TryGet(out vignette))
            Debug.LogError("Vignette is not set on the volume.");
        
    }

    private void Update() {
        GradualVignetteIntensity(sanityManager.sanity);
    }

    private void GradualVignetteIntensity(float sanityLevel)
    {
        if (sanityLevel < 70)
        {
            vignette.intensity.value = (100 - sanityLevel) / 100;
            chromaticAberration.intensity.value = (100 - sanityLevel) / 100;
            lensDistortion.intensity.value = lensDistortion.intensity.value;
        }
    }
}
