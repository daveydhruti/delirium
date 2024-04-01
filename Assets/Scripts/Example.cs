using UnityEngine;

public class Example : MonoBehaviour
{
    private void Start()
    {
        ChromaticAberrationEffect[] script1s = FindObjectsOfType<ChromaticAberrationEffect>();
        foreach (ChromaticAberrationEffect script1 in script1s)
        {
            // Log the name of the GameObject with Script1 attached
            Debug.Log("Found GameObject with Script1: " + script1.gameObject.name);
        }
    }
}
