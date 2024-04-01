using UnityEngine;
using System.Collections;

public class FlickerControl : MonoBehaviour
{
    public Material emissiveMaterial; // Assign the white emissive material here
    public Light directionalLight; // Assign your directional light here

    public float flickerDuration = 15f; // Duration of flicker effect
    public float emissionIntensity = 1.5f; // Intensity of the emission (for materials that support it)

    private Color originalEmissionColor; // To store the original emission color

    void Start()
    {
        // If the material is not set, try to get it from the Renderer component if it exists
        if (emissiveMaterial == null)
        {
            Renderer renderer = GetComponent<Renderer>();
            if (renderer != null)
                emissiveMaterial = renderer.material;
        }

        // Store the original emission color
        if (emissiveMaterial != null)
            originalEmissionColor = emissiveMaterial.GetColor("_EmissionColor");

        // Start the flicker effect
        StartCoroutine(FlickerEffect());
    }

    IEnumerator FlickerEffect()
    {
        float elapsed = 0f; // Timer to keep track of the flickering duration
        float flickerInterval = 0.5f; // Interval at which the flicker happens

        // Loop for the duration of the flicker effect
        while (elapsed < flickerDuration)
        {
            // Flicker emission
            if (emissiveMaterial != null)
            {
                // Toggle emission by setting the color to black (off) or to its original value (on)
                bool isEmissionOff = emissiveMaterial.GetColor("_EmissionColor") == Color.black;
                emissiveMaterial.SetColor("_EmissionColor", isEmissionOff ? originalEmissionColor * emissionIntensity : Color.black);
                
                // Update GI in case it's being used
                if(GetComponent<Renderer>() != null)
                {
                    GetComponent<Renderer>().UpdateGIMaterials();
                }
            }

            // Flicker directional light
            if (directionalLight != null)
            {
                directionalLight.enabled = !directionalLight.enabled;
            }

            // Wait for the flicker interval before continuing the loop
            yield return new WaitForSeconds(flickerInterval);

            // Increment the elapsed time by the flicker interval
            elapsed += flickerInterval;
        }

        // After the flicker duration, keep the emission and light on
        if (emissiveMaterial != null)
        {
            emissiveMaterial.SetColor("_EmissionColor", originalEmissionColor * emissionIntensity);
            if(GetComponent<Renderer>() != null)
            {
                GetComponent<Renderer>().UpdateGIMaterials();
            }
        }

        if (directionalLight != null)
        {
            directionalLight.enabled = true;
        }
    }
}
