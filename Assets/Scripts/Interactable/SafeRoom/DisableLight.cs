using UnityEngine;

public class DisableLight : MonoBehaviour
{
    public GameObject greenLightRoom;
    public GameObject noLightRoom ;

    void Start()
    {
        DisableEmissionProperty();
    }

    void DisableEmissionProperty()
    {
        if (greenLightMaterial != null)
        {
            greenLightMaterial.DisableKeyword("_EMISSION");
        }
        else
        {
            Debug.LogError("GreenLight material not assigned!");
        }
    }
}
